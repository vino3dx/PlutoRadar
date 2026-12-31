#include "plutoradar/engine.h"

#include "plutoradar/geometry.h"

#include <cmath>

namespace plutoradar {

Engine::Engine(LogCallback log, StatusCallback status)
    : m_log(std::move(log)), m_status(std::move(status)) {}

Engine::~Engine() { shutdown(); }

void Engine::notifyStatus(bool online, const std::wstring& text) {
    if (m_status) m_status(online, text);
}

void Engine::initialize() {
    std::string err;
    if (!NetInit(err)) {
        if (m_log) m_log(ToWide(err));
        return;
    }

    loadConfig(err);
    loadMatrices(err);

    m_tuio = std::make_shared<TuioServer>("255.255.255.255", 3333);
    m_broadcast = std::make_shared<UdpBroadcaster>();
    m_receiver = std::make_shared<UdpReceiver>(config.port);
    if (!m_receiver->start()) {
        if (m_log) m_log(L"端口被占用: " + std::to_wstring(config.port));
        m_receiver.reset();
    }

    for (size_t i = 0; i < radars.size(); ++i) {
        startRadar(static_cast<int>(i));
    }
}

void Engine::shutdown() {
    std::vector<std::shared_ptr<RadarClient>> toStop;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        for (auto& kv : m_clients) toStop.push_back(kv.second);
        m_clients.clear();
    }
    for (auto& c : toStop) c->stop();

    if (m_receiver) {
        m_receiver->stop();
        m_receiver.reset();
    }
    m_tuio.reset();
    m_broadcast.reset();
    NetCleanup();
}

bool Engine::loadConfig(std::string& err) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (!LoadConfig("Config.xml", config, radars, err)) {
        if (m_log) m_log(L"Config.xml 配置读取失败: " + ToWide(err));
        return false;
    }
    if (m_log) m_log(L"已加载 Config.xml，雷达数量：" + std::to_wstring(radars.size()));
    return true;
}

bool Engine::loadMatrices(std::string& err) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (!LoadMatrices("Matrix.mz", matrices, err)) {
        if (m_log) m_log(L"Matrix.mz 校正数据丢失: " + ToWide(err));
        return false;
    }
    if (m_log) m_log(L"已加载标定数据 Matrix.mz");
    return true;
}

bool Engine::save() {
    std::lock_guard<std::mutex> lock(m_mutex);
    bool ok1 = SaveConfig("Config.xml", config, radars);
    bool ok2 = SaveMatrices("Matrix.mz", matrices);
    if (ok1 && ok2) {
        if (m_log) m_log(L"配置已保存。");
        return true;
    }
    if (m_log) m_log(L"保存失败! Matrix.mz 或 Config.xml 被占用!");
    return false;
}

void Engine::setScreenSize(float w, float h) {
    std::lock_guard<std::mutex> lock(m_mutex);
    m_screenW = std::max(1.0f, w);
    m_screenH = std::max(1.0f, h);
}

void Engine::setRunMode(int mode) {
    std::lock_guard<std::mutex> lock(m_mutex);
    config.mode = std::max(RunModeKind::Broadcast, std::min(RunModeKind::DebugOnly, mode));
}

void Engine::refreshDesktopMatrix(RadarInfo& info, const Rect& rect) {
    info.desktopRows = 5;
    info.desktopCols = 5;
    info.desktopMatrix = RectGrid(rect, 5);
}

RadarInfo* Engine::infoFor(const RadarSetting& radar, bool create) {
    std::string key = RadarKey(radar);
    auto it = m_infos.find(key);
    if (it == m_infos.end() && create) {
        RadarInfo info;
        info.mode = radar.mode;
        info.decoder.setProtocol(radar.mode);
        info.angle = radar.angle;
        info.flipX = radar.flipXBool();
        info.flipY = radar.flipYBool();

        const SaveData* saved = nullptr;
        auto mi = matrices.find(key);
        if (mi == matrices.end()) mi = matrices.find(radar.ip);
        if (mi != matrices.end()) saved = &mi->second;

        if (saved) {
            info.exclude = saved->exclude;
            if (saved->rows >= 2 && saved->cols >= 2) {
                info.radarMatrix = saved->radar;
                info.radarRows = saved->rows;
                info.radarCols = saved->cols;
            }
        }
        refreshDesktopMatrix(info, radar.rect);
        it = m_infos.emplace(key, std::move(info)).first;
    }
    return it == m_infos.end() ? nullptr : &it->second;
}

RadarInfo* Engine::infoForIndex(int index) {
    if (index < 0 || index >= static_cast<int>(radars.size())) return nullptr;
    return infoFor(radars[static_cast<size_t>(index)], false);
}

void Engine::onRawData(const std::string& radarKey, const uint8_t* data, size_t len, bool isDatagram) {
    std::lock_guard<std::mutex> lock(m_mutex);
    auto it = m_infos.find(radarKey);
    if (it == m_infos.end()) return;

    int mode = it->second.mode;
    int angle = it->second.angle;
    bool flipX = it->second.flipX;
    bool flipY = it->second.flipY;
    for (const RadarSetting& r : radars) {
        if (RadarKey(r) == radarKey) {
            mode = r.mode;
            angle = r.angle;
            flipX = r.flipXBool();
            flipY = r.flipYBool();
            break;
        }
    }

    RadarInfo& info = it->second;
    info.mode = mode;
    info.angle = angle;
    info.flipX = flipX;
    info.flipY = flipY;
    info.decoder.setProtocol(mode);

    std::vector<Point> decoded;
    bool gotFrame = false;
    if (isDatagram) {
        gotFrame = info.decoder.decodeDatagram(data, len, angle, flipX, flipY, decoded);
    } else {
        gotFrame = info.decoder.feedStream(data, len, angle, flipX, flipY, decoded) > 0;
    }
    if (!gotFrame) return;

    info.points = std::move(decoded);
    if (info.radarMatrix.empty() && !info.points.empty()) {
        info.radarRows = 2;
        info.radarCols = 2;
        info.radarMatrix = RadarGridFromPoints(info.points, 2);
    }
}

void Engine::onSimTick(const std::string& radarKey, double elapsedSec) {
    std::lock_guard<std::mutex> lock(m_mutex);
    auto it = m_infos.find(radarKey);
    if (it == m_infos.end()) return;

    int angle = it->second.angle;
    bool flipX = it->second.flipX;
    bool flipY = it->second.flipY;
    for (const RadarSetting& r : radars) {
        if (RadarKey(r) == radarKey) {
            angle = r.angle;
            flipX = r.flipXBool();
            flipY = r.flipYBool();
            break;
        }
    }

    RadarInfo& info = it->second;
    info.angle = angle;
    info.flipX = flipX;
    info.flipY = flipY;
    info.points = GenerateSimulatedScan(elapsedSec, angle, flipX, flipY);
    if (info.radarMatrix.empty() && !info.points.empty()) {
        info.radarRows = 2;
        info.radarCols = 2;
        info.radarMatrix = RadarGridFromPoints(info.points, 2);
    }
}

void Engine::startRadar(int index) {
    RadarSetting radar;
    std::string key;
    std::shared_ptr<RadarClient> oldClient;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        if (index < 0 || index >= static_cast<int>(radars.size())) return;
        radar = radars[static_cast<size_t>(index)];
        key = RadarKey(radar);
        auto old = m_clients.find(key);
        if (old != m_clients.end()) {
            oldClient = old->second;
            m_clients.erase(old);
        }
        RadarInfo* info = infoFor(radar, true);
        if (info) {
            info->mode = radar.mode;
            info->decoder.setProtocol(radar.mode);
            info->decoder.reset();
        }
    }
    if (oldClient) oldClient->stop();

    const ProtocolSpec& spec = GetProtocolSpec(radar.mode);
    std::wstring protoName = spec.shortName;

    auto client = std::make_shared<RadarClient>(
        radar.ip, radar.portNumber(), radar.mode,
        [this, key](const uint8_t* data, size_t len, bool isDatagram) {
            onRawData(key, data, len, isDatagram);
        },
        [this, key, radar, protoName](bool online, bool connectFailed) {
            if (online) {
                if (m_log) {
                    m_log(L"雷达已连接 [" + protoName + L"]: " + ToWide(key));
                }
                notifyStatus(true, L"已连接");
            } else if (connectFailed) {
                if (m_log) {
                    m_log(L"连接失败 [" + protoName + L"]: " + ToWide(key));
                }
                notifyStatus(false, L"连接失败");
            } else {
                if (m_log) {
                    m_log(L"连接断开: ID: " + std::to_wstring(radar.id) + L" IP: " + ToWide(radar.ip));
                }
                notifyStatus(false, L"连接断开");
            }
        },
        [this, key](double elapsedSec) {
            onSimTick(key, elapsedSec);
        });

    {
        std::lock_guard<std::mutex> lock(m_mutex);
        m_clients[key] = client;
    }
    client->startAsync(900);
}

void Engine::addRadar() {
    std::lock_guard<std::mutex> lock(m_mutex);
    RadarSetting r;
    r.id = static_cast<int>(radars.size());
    r.name = "雷达" + std::to_string(radars.size() + 1);
    r.rect.x = 0;
    r.rect.y = 0;
    r.rect.w = static_cast<int>(m_screenW);
    r.rect.h = static_cast<int>(m_screenH);
    radars.push_back(r);
    selected = static_cast<int>(radars.size()) - 1;
    if (m_log) m_log(L"已增加雷达 ID: " + std::to_wstring(r.id));
}

void Engine::deleteRadar(int index) {
    std::shared_ptr<RadarClient> toStop;
    int deletedId = -1;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        if (index < 0 || index >= static_cast<int>(radars.size())) return;
        RadarSetting radar = radars[static_cast<size_t>(index)];
        deletedId = radar.id;
        std::string key = RadarKey(radar);
        auto it = m_clients.find(key);
        if (it != m_clients.end()) {
            toStop = it->second;
            m_clients.erase(it);
        }
        m_infos.erase(key);
        radars.erase(radars.begin() + index);
        if (radars.empty()) selected = -1;
        else selected = std::min(index, static_cast<int>(radars.size()) - 1);
    }
    if (toStop) toStop->stop();
    if (m_log) m_log(L"已删除雷达 ID: " + std::to_wstring(deletedId));
}

bool Engine::hasDuplicateEndpoint(int excludeIndex, const std::string& ip,
                                  const std::string& port) const {
    std::lock_guard<std::mutex> lock(m_mutex);
    for (size_t i = 0; i < radars.size(); ++i) {
        if (static_cast<int>(i) == excludeIndex) continue;
        if (radars[i].ip == ip && radars[i].port == port) return true;
    }
    return false;
}

void Engine::applyRadar(int index, const std::string& name, const std::string& ip,
                        const std::string& port, int mode, int angle, bool flipX, bool flipY) {
    std::shared_ptr<RadarClient> oldClient;
    int radarId = 0;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        if (index < 0 || index >= static_cast<int>(radars.size())) return;
        RadarSetting& r = radars[static_cast<size_t>(index)];
        std::string oldKey = RadarKey(r);

        r.name = name;
        r.ip = ip;
        r.port = port;
        r.mode = std::max(RadarProtocol::MinId, std::min(RadarProtocol::MaxId, mode));
        r.angle = angle;
        r.flipX = flipX ? 1 : 0;
        r.flipY = flipY ? 1 : 0;
        radarId = r.id;

        std::string newKey = RadarKey(r);
        if (oldKey != newKey) {
            auto cit = m_clients.find(oldKey);
            if (cit != m_clients.end()) {
                oldClient = cit->second;
                m_clients.erase(cit);
            }
            auto iit = m_infos.find(oldKey);
            if (iit != m_infos.end()) {
                m_infos[newKey] = std::move(iit->second);
                m_infos.erase(iit);
            }
        }
    }
    if (oldClient) oldClient->stop();
    startRadar(index);
    const ProtocolSpec& spec = GetProtocolSpec(mode);
    if (m_log) {
        m_log(L"应用到雷达: ID: " + std::to_wstring(radarId) +
              L" · " + spec.shortName + L" · " + ToWide(ip) + L":" + ToWide(port));
    }
}

void Engine::applyRect(int index, const Rect& rect) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (index < 0 || index >= static_cast<int>(radars.size())) return;
    RadarSetting& r = radars[static_cast<size_t>(index)];
    r.rect = rect;
    RadarInfo* info = infoFor(r, true);
    if (info) refreshDesktopMatrix(*info, rect);
    if (m_log) m_log(L"已应用交互区域: " + std::to_wstring(rect.w) + L" × " + std::to_wstring(rect.h));
}

void Engine::setRadarAngle(int index, int angle) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (index < 0 || index >= static_cast<int>(radars.size())) return;
    radars[static_cast<size_t>(index)].angle = std::max(0, std::min(359, angle));
}

void Engine::setRadarFlipX(int index, bool flipX) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (index < 0 || index >= static_cast<int>(radars.size())) return;
    radars[static_cast<size_t>(index)].flipX = flipX ? 1 : 0;
}

void Engine::setRadarFlipY(int index, bool flipY) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (index < 0 || index >= static_cast<int>(radars.size())) return;
    radars[static_cast<size_t>(index)].flipY = flipY ? 1 : 0;
}

void Engine::resetViewOrigin(int index) {
    std::lock_guard<std::mutex> lock(m_mutex);
    RadarInfo* info = infoForIndex(index);
    if (info) {
        info->origin = Point(0, 0);
        info->originSet = false;
    }
    if (m_log) m_log(L"视图已重置（原点与缩放恢复默认）");
}

void Engine::toggleActivate() {
    bool now = false;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        m_activated = !m_activated;
        now = m_activated;
    }
    if (m_log) m_log(now ? L"雷达已启用" : L"雷达已暂停");
}

bool Engine::isActivated() const {
    std::lock_guard<std::mutex> lock(m_mutex);
    return m_activated;
}

void Engine::keepAlive() {
    if (++m_tickCount % 300 != 0) return;
    std::vector<int> offlineIndices;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        for (size_t i = 0; i < radars.size(); ++i) {
            std::string key = RadarKey(radars[i]);
            auto it = m_clients.find(key);
            if (it == m_clients.end() || (!it->second->online() && !it->second->active())) {
                offlineIndices.push_back(static_cast<int>(i));
            }
        }
    }
    for (int idx : offlineIndices) {
        startRadar(idx);
    }
}

void Engine::forwardPoints(const std::vector<Point>& points) {
    int mode = RunModeKind::TouchForward;
    int port = 8088;
    float screenW = 1920.0f;
    float screenH = 1080.0f;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        mode = config.mode;
        port = config.port;
        screenW = m_screenW;
        screenH = m_screenH;
    }

    if (mode == RunModeKind::DebugOnly) return;

    if (mode == RunModeKind::TouchForward) {
        if (points.empty()) {
            if (m_hadTouch && m_tuio) {
                m_tuio->initFrame();
                m_tuio->commitFrame();
                m_hadTouch = false;
            }
            return;
        }

        const Point& first = points.front();
        MzMouse::SetPos(first.x, first.y);

        if (m_tuio) {
            m_tuio->initFrame();
            float nx = static_cast<float>(first.x) / std::max(1.0f, screenW);
            float ny = static_cast<float>(first.y) / std::max(1.0f, screenH);
            if (m_tuio->cursors().empty()) {
                m_tuio->addCursor(nx, ny);
            } else {
                m_tuio->updateCursor(0, nx, ny);
            }
            m_tuio->commitFrame();
            m_hadTouch = true;
        }
    } else if (mode == RunModeKind::Broadcast) {
        if (!points.empty() && m_broadcast) {
            m_broadcast->send(PackPoints(points), port);
        }
    }
}

void Engine::renderTick() {
    std::vector<Point> screenPoints;
    bool active = false;
    {
        std::lock_guard<std::mutex> lock(m_mutex);
        active = m_activated;
        if (active) {
            for (const auto& kv : m_infos) {
                const RadarInfo& info = kv.second;
                if (info.points.size() < static_cast<size_t>(std::max(1, config.minPoint))) continue;
                if (info.radarMatrix.empty() || info.desktopMatrix.empty()) continue;
                for (const Point& p : info.points) {
                    if (IsExcluded(p, info.exclude, excludeRadius)) continue;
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

    if (active) {
        forwardPoints(screenPoints);
    }
    keepAlive();
}

ViewSnapshot Engine::viewSnapshot(int index, float scale, int width, int height) {
    std::lock_guard<std::mutex> lock(m_mutex);
    ViewSnapshot snap;
    if (index < 0 || index >= static_cast<int>(radars.size())) return snap;

    const RadarSetting& radar = radars[static_cast<size_t>(index)];
    snap.protocolId = radar.mode;
    std::string key = RadarKey(radar);
    auto cit = m_clients.find(key);
    snap.online = (cit != m_clients.end() && cit->second->online());

    RadarInfo* info = infoFor(radar, false);
    if (!info) return snap;

    snap.rawPointCount = info->points.size();
    if (!info->originSet && !info->points.empty()) {
        long long sx = 0, sy = 0;
        for (const Point& p : info->points) {
            sx += p.x;
            sy += p.y;
        }
        info->origin = Point(static_cast<int>(sx / static_cast<long long>(info->points.size())),
                             static_cast<int>(sy / static_cast<long long>(info->points.size())));
        info->originSet = true;
    }

    const double cx = static_cast<double>(width) * 0.5;
    const double cy = static_cast<double>(height) * 0.5;
    const double s = static_cast<double>(scale);
    auto toScreen = [&](float rx, float ry) {
        return PointF(static_cast<float>(cx + (rx - info->origin.x) * s),
                      static_cast<float>(cy - (ry - info->origin.y) * s));
    };

    snap.screenPoints.reserve(info->points.size());
    for (const Point& p : info->points) {
        snap.screenPoints.push_back(toScreen(static_cast<float>(p.x), static_cast<float>(p.y)));
    }

    snap.calibScreenPoints.reserve(info->calibCollected.size());
    for (const PointF& cp : info->calibCollected) {
        snap.calibScreenPoints.push_back(toScreen(cp.x, cp.y));
    }

    if (info->radarRows >= 2 && info->radarCols >= 2 &&
        info->radarMatrix.size() >= static_cast<size_t>(info->radarRows) * static_cast<size_t>(info->radarCols)) {
        const PointF& tl = At(info->radarMatrix, info->radarRows, info->radarCols, 0, 0);
        const PointF& tr = At(info->radarMatrix, info->radarRows, info->radarCols, 0, info->radarCols - 1);
        const PointF& br = At(info->radarMatrix, info->radarRows, info->radarCols, info->radarRows - 1, info->radarCols - 1);
        const PointF& bl = At(info->radarMatrix, info->radarRows, info->radarCols, info->radarRows - 1, 0);
        snap.activeQuadScreenPoints = {
            toScreen(tl.x, tl.y),
            toScreen(tr.x, tr.y),
            toScreen(br.x, br.y),
            toScreen(bl.x, bl.y),
        };
    }

    return snap;
}

bool Engine::isRadarOnline(int index) const {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (index < 0 || index >= static_cast<int>(radars.size())) return false;
    auto it = m_clients.find(RadarKey(radars[static_cast<size_t>(index)]));
    return it != m_clients.end() && it->second->online();
}

void Engine::collectCalibrationFromCanvas(int index, int canvasX, int canvasY,
                                          int canvasW, int canvasH, float scale) {
    std::lock_guard<std::mutex> lock(m_mutex);
    if (index < 0 || index >= static_cast<int>(radars.size())) {
        if (m_log) m_log(L"未选择雷达，无法采集标定点");
        return;
    }

    RadarSetting& radar = radars[static_cast<size_t>(index)];
    RadarInfo* info = infoFor(radar, true);
    if (!info) return;

    float safeScale = std::max(0.05f, scale);
    float rx = info->origin.x + (static_cast<float>(canvasX) - static_cast<float>(canvasW) * 0.5f) / safeScale;
    float ry = info->origin.y - (static_cast<float>(canvasY) - static_cast<float>(canvasH) * 0.5f) / safeScale;
    PointF picked(rx, ry);

    if (!info->points.empty()) {
        double bestDist2 = (30.0 / safeScale) * (30.0 / safeScale);
        for (const Point& p : info->points) {
            double dx = static_cast<double>(p.x) - rx;
            double dy = static_cast<double>(p.y) - ry;
            double d2 = dx * dx + dy * dy;
            if (d2 < bestDist2) {
                bestDist2 = d2;
                picked = PointF(static_cast<float>(p.x), static_cast<float>(p.y));
            }
        }
    }

    info->calibCollected.push_back(picked);
    size_t n = info->calibCollected.size();
    if (n < 4) {
        if (m_log) {
            m_log(L"已采集标定点 " + std::to_wstring(n) + L"/4 (" +
                  std::to_wstring(static_cast<int>(std::lround(picked.x))) + L", " +
                  std::to_wstring(static_cast<int>(std::lround(picked.y))) + L")");
        }
        return;
    }

    std::array<PointF, 4> quad = {
        info->calibCollected[0],
        info->calibCollected[1],
        info->calibCollected[2],
        info->calibCollected[3],
    };
    Grid grid = QuadGrid(quad, 2);

    SaveData data;
    data.rows = 2;
    data.cols = 2;
    data.radar = grid;
    data.exclude = info->exclude;

    matrices.erase(radar.ip);
    matrices[RadarKey(radar)] = data;
    info->radarRows = 2;
    info->radarCols = 2;
    info->radarMatrix = std::move(grid);
    refreshDesktopMatrix(*info, radar.rect);
    info->calibCollected.clear();

    if (m_log) m_log(L"标定完成，已记录 4 个点并更新标定矩阵（请点击“保存配置”写入磁盘）");
}

}  // namespace plutoradar
