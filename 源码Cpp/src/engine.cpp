#include "engine.h"

#include "geometry.h"

#include <chrono>

Engine::Engine(std::function<void(const std::wstring&)> log) : m_log(std::move(log)) {}

Engine::~Engine() { shutdown(); }

void Engine::initialize() {
    std::string err;
    if (!NetInit(err)) { m_log(ToWide(err)); return; }

    loadConfig(err);
    loadMatrices(err);

    m_tuio = std::make_shared<TuioServer>(3333);
    m_broadcast = std::make_shared<UdpBroadcaster>();
    m_receiver = std::make_shared<UdpReceiver>(config.port);
    if (!m_receiver->start()) {
        m_log(L"端口被占用: " + std::to_wstring(config.port));
        m_receiver.reset();
    }

    for (size_t i = 0; i < radars.size(); ++i) startRadar(static_cast<int>(i));
}

void Engine::shutdown() {
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        for (auto& kv : m_clients) kv.second->stop();
        m_clients.clear();
    }
    if (m_receiver) m_receiver->stop();
    m_tuio.reset();
    m_broadcast.reset();
    NetCleanup();
}

bool Engine::loadConfig(std::string& err) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (!LoadConfig("Config.xml", config, radars, err)) {
        m_log(L"Config.xml 配置读取失败: " + ToWide(err));
        return false;
    }
    m_log(L"已加载 Config.xml，雷达数量：" + std::to_wstring(radars.size()));
    return true;
}

bool Engine::loadMatrices(std::string& err) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (!LoadMatrices("Matrix.mz", matrices, err)) {
        m_log(L"Matrix.mz 校正数据丢失: " + ToWide(err));
        return false;
    }
    m_log(L"已加载标定数据 Matrix.mz");
    return true;
}

void Engine::save() {
    std::lock_guard<std::mutex> lock(m_mutex);
    bool ok = SaveConfig("Config.xml", config, radars);
    bool ok2 = SaveMatrices("Matrix.mz", matrices);
    if (ok && ok2) m_log(L"配置已保存。");
    else m_log(L"保存失败! Matrix.mz Config.xml 被占用!");
}

void Engine::setScreenSize(float w, float h) {
    m_screenW = std::max(1.0f, w);
    m_screenH = std::max(1.0f, h);
}

void Engine::setRunMode(int mode) {
    std::lock_guard<std::mutex> lock(m_mutex);
    config.mode = mode;
}

void Engine::refreshDesktopMatrix(RadarInfo& info, const Rect& rect) {
    info.desktopRows = info.desktopCols = 5;
    info.desktopMatrix = RectGrid(rect, 5);
}

RadarInfo* Engine::infoFor(const RadarSetting& radar, bool create) {
    std::string key = RadarKey(radar);
    auto it = m_infos.find(key);
    if (it == m_infos.end()) {
        it = m_infos.find(radar.ip);
    }
    if (it == m_infos.end() && create) {
        RadarInfo info;
        info.mode = radar.mode;
        info.angle = radar.angle;
        info.flipX = radar.flipXBool();
        info.flipY = radar.flipYBool();
        info.exclude = matrices[key].exclude;
        if (info.exclude.empty()) info.exclude = matrices[radar.ip].exclude;

        SaveData* saved = nullptr;
        auto mi = matrices.find(key);
        if (mi == matrices.end()) mi = matrices.find(radar.ip);
        if (mi != matrices.end()) saved = &mi->second;

        if (saved && saved->rows >= 2 && saved->cols >= 2) {
            info.radarMatrix = saved->radar;
            info.radarRows = saved->rows;
            info.radarCols = saved->cols;
        }
        refreshDesktopMatrix(info, radar.rect);
        it = m_infos.emplace(key, std::move(info)).first;
    }
    return it == m_infos.end() ? nullptr : &it->second;
}

RadarInfo* Engine::infoForIndex(int index) {
    if (index < 0 || index >= static_cast<int>(radars.size())) return nullptr;
    return infoFor(radars[index], false);
}

void Engine::onFrame(const RadarSetting& radar, const std::vector<uint8_t>& frame) {
    std::lock_guard<std::mutex> lock(m_mutex);
    RadarInfo* info = infoFor(radar, true);
    if (!info) return;
    info->mode = radar.mode;
    info->angle = radar.angle;
    info->flipX = radar.flipXBool();
    info->flipY = radar.flipYBool();
    info->points = ParseFrame(frame, radar.angle, radar.flipXBool(), radar.flipYBool());

    if (info->radarMatrix.empty() && !info->points.empty()) {
        info->radarRows = info->radarCols = 2;
        info->radarMatrix = RadarGridFromPoints(info->points, 2);
    }
}

void Engine::startRadar(int index) {
    RadarSetting radar;
    std::string key;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        if (index < 0 || index >= static_cast<int>(radars.size())) return;
        radar = radars[index];
        key = RadarKey(radar);
        auto old = m_clients.find(key);
        if (old != m_clients.end()) { old->second->stop(); m_clients.erase(old); }
    }

    auto client = std::make_shared<RadarClient>(
        radar.ip, radar.portNumber(),
        [this, radar](const std::vector<uint8_t>& frame) { onFrame(radar, frame); },
        [this, key](bool online) {
            m_log(L"雷达 " + ToWide(key) + (online ? L" 已连接" : L" 已断开"));
        });
    if (!client->start()) {
        m_log(L"连接失败: " + ToWide(key));
        return;
    }
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        m_clients[key] = client;
        infoFor(radar, true);
    }
    m_log(L"雷达已连接: " + ToWide(key));
}

void Engine::addRadar() {
    std::lock_guard<std::mutex> lock(m_mutex);
    RadarSetting r;
    r.id = static_cast<int>(radars.size());
    r.name = "雷达" + std::to_string(radars.size() + 1);
    r.rect.w = static_cast<int>(m_screenW);
    r.rect.h = static_cast<int>(m_screenH);
    radars.push_back(r);
    selected = static_cast<int>(radars.size()) - 1;
    m_log(L"已增加雷达 ID: " + std::to_wstring(r.id));
}

void Engine::deleteRadar(int index) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (index < 0 || index >= static_cast<int>(radars.size())) return;
    RadarSetting radar = radars[index];
    std::string key = RadarKey(radar);
    auto it = m_clients.find(key);
    if (it != m_clients.end()) { it->second->stop(); m_clients.erase(it); }
    m_infos.erase(key);
    radars.erase(radars.begin() + index);
    selected = static_cast<int>(radars.size()) - 1;
    m_log(L"已删除雷达 ID: " + std::to_wstring(radar.id));
}

void Engine::applyRadar(int index, const std::string& name, const std::string& ip,
                        const std::string& port, int mode, int angle, bool flipX, bool flipY) {
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        if (index < 0 || index >= static_cast<int>(radars.size())) return;
        RadarSetting& r = radars[index];
        r.name = name;
        r.ip = ip;
        r.port = port;
        r.mode = mode;
        r.angle = angle;
        r.flipX = flipX ? 1 : 0;
        r.flipY = flipY ? 1 : 0;
    }
    startRadar(index);
    m_log(L"应用到雷达: ID: " + std::to_wstring(index));
}

void Engine::applyRect(int index, const Rect& rect) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (index < 0 || index >= static_cast<int>(radars.size())) return;
    radars[index].rect = rect;
    RadarInfo* info = infoFor(radars[index], true);
    if (info) refreshDesktopMatrix(*info, rect);
    m_log(L"已应用交互区域: " + std::to_wstring(rect.w) + L" x " + std::to_wstring(rect.h));
}

void Engine::toggleActivate() {
    std::lock_guard<std::mutex> lock(m_mutex);
    activated = !activated;
    m_log(activated ? L"雷达已启用" : L"雷达已暂停");
}

void Engine::keepAlive() {
    if (++m_tickCount % 125 != 0) return;
    std::vector<int> offline;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        for (size_t i = 0; i < radars.size(); ++i) {
            std::string key = RadarKey(radars[i]);
            auto it = m_clients.find(key);
            if (it == m_clients.end() || !it->second->online()) offline.push_back(static_cast<int>(i));
        }
    }
    for (int i : offline) startRadar(i);
}

void Engine::forwardPoints(const std::vector<Point>& points) {
    if (points.empty()) return;
    if (config.mode == 2) {
        Point first = points.front();
        SetMousePos(first.x, first.y);
        if (m_tuio) {
            m_tuio->sendTouch(static_cast<float>(first.x) / m_screenW,
                              static_cast<float>(first.y) / m_screenH);
        }
    } else {
        if (m_broadcast) m_broadcast->send(PackPoints(points), config.port);
    }
}

void Engine::renderTick() {
    std::vector<Point> screenPoints;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        if (activated) {
            for (const auto& kv : m_infos) {
                RadarInfo& info = const_cast<RadarInfo&>(kv.second);
                if (info.points.size() < static_cast<size_t>(std::max(1, config.minPoint))) continue;
                if (info.radarMatrix.empty() || info.desktopMatrix.empty()) continue;
                for (const Point& p : info.points) {
                    if (IsExcluded(p, info.exclude, 30)) continue;
                    PointF out;
                    if (CorrectMatrix(PointF(static_cast<float>(p.x), static_cast<float>(p.y)),
                                      info.radarMatrix, info.radarRows, info.radarCols,
                                      info.desktopMatrix, info.desktopRows, info.desktopCols, out)) {
                        screenPoints.emplace_back(static_cast<int>(std::lround(out.x)),
                                                  static_cast<int>(std::lround(out.y)));
                    }
                }
            }
        }
    }
    if (!screenPoints.empty()) forwardPoints(screenPoints);
    keepAlive();
}

std::vector<PointF> Engine::viewPoints(int index, float scale, int width, int height) {
    std::lock_guard<std::mutex> lock(m_mutex);
    std::vector<PointF> out;
    RadarInfo* info = infoForIndex(index);
    if (!info || info->points.empty()) return out;

    if (!info->originSet) {
        long long sx = 0, sy = 0;
        for (const Point& p : info->points) { sx += p.x; sy += p.y; }
        info->origin = Point(static_cast<int>(sx / static_cast<long long>(info->points.size())),
                             static_cast<int>(sy / static_cast<long long>(info->points.size())));
        info->originSet = true;
    }
    double s = scale;
    out.reserve(info->points.size());
    for (const Point& p : info->points) {
        out.emplace_back(
            static_cast<float>(width / 2.0 + (p.x - info->origin.x) * s),
            static_cast<float>(height / 2.0 - (p.y - info->origin.y) * s));
    }
    return out;
}

void Engine::collectCalibration(int index, const Point& radarPoint, const Point& desktopPoint) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (index < 0 || index >= static_cast<int>(radars.size())) return;
    RadarSetting& radar = radars[index];
    RadarInfo* info = infoFor(radar, true);
    if (!info || info->points.empty()) {
        m_log(L"没有雷达数据，无法标定");
        return;
    }
    PointF snapped(radarPoint.x, radarPoint.y);
    double best = 1e18;
    for (const Point& p : info->points) {
        double d = (p.x - radarPoint.x) * (p.x - radarPoint.x) + (p.y - radarPoint.y) * (p.y - radarPoint.y);
        if (d < best) { best = d; snapped = PointF(static_cast<float>(p.x), static_cast<float>(p.y)); }
    }
    radar.rect.x = static_cast<int>(desktopPoint.x) - radar.rect.w / 2;
    radar.rect.y = static_cast<int>(desktopPoint.y) - radar.rect.h / 2;

    Grid grid = MakeGrid(2, 2);
    At(grid, 2, 2, 0, 0) = snapped;
    At(grid, 2, 2, 0, 1) = PointF(snapped.x + 100.0f, snapped.y);
    At(grid, 2, 2, 1, 1) = PointF(snapped.x + 100.0f, snapped.y + 100.0f);
    At(grid, 2, 2, 1, 0) = PointF(snapped.x, snapped.y + 100.0f);

    SaveData data;
    data.rows = data.cols = 2;
    data.radar = grid;
    data.exclude = info->exclude;
    matrices[RadarKey(radar)] = data;
    info->radarRows = info->radarCols = 2;
    info->radarMatrix = grid;
    refreshDesktopMatrix(*info, radar.rect);
    m_log(L"标定完成，已记录标定点");
}
