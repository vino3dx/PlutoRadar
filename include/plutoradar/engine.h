#pragma once

#include "plutoradar/common.h"
#include "plutoradar/config.h"
#include "plutoradar/input.h"
#include "plutoradar/matrix.h"
#include "plutoradar/net.h"
#include "plutoradar/protocol.h"

#include <functional>
#include <map>
#include <memory>
#include <mutex>
#include <string>
#include <vector>

namespace plutoradar {

struct RadarInfo {
    std::vector<Point> points;
    Grid radarMatrix;
    int radarRows = 0;
    int radarCols = 0;
    Grid desktopMatrix;
    int desktopRows = 5;
    int desktopCols = 5;
    std::vector<Point> exclude;
    std::vector<PointF> calibCollected;
    ProtocolDecoder decoder{RadarProtocol::Sdkeli};
    int mode = RadarProtocol::Sdkeli;
    int angle = 0;
    bool flipX = false;
    bool flipY = false;
    Point origin;
    bool originSet = false;
};

struct ViewSnapshot {
    std::vector<PointF> screenPoints;
    std::vector<PointF> calibScreenPoints;
    std::vector<PointF> activeQuadScreenPoints;  // 已标定区域四顶点在画布上的投影
    size_t rawPointCount = 0;
    int protocolId = RadarProtocol::Sdkeli;
    bool online = false;
};

class Engine {
public:
    using LogCallback = std::function<void(const std::wstring&)>;
    using StatusCallback = std::function<void(bool online, const std::wstring& statusText)>;

    Engine(LogCallback log, StatusCallback status = nullptr);
    ~Engine();

    Engine(const Engine&) = delete;
    Engine& operator=(const Engine&) = delete;

    void initialize();
    void shutdown();

    bool loadConfig(std::string& err);
    bool loadMatrices(std::string& err);
    bool save();

    void addRadar();
    void deleteRadar(int index);
    void startRadar(int index);

    bool hasDuplicateEndpoint(int excludeIndex, const std::string& ip,
                              const std::string& port) const;
    void applyRadar(int index, const std::string& name, const std::string& ip,
                    const std::string& port, int mode, int angle, bool flipX, bool flipY);
    void applyRect(int index, const Rect& rect);

    void setRadarAngle(int index, int angle);
    void setRadarFlipX(int index, bool flipX);
    void setRadarFlipY(int index, bool flipY);
    void resetViewOrigin(int index);

    void setRunMode(int mode);
    void setScreenSize(float w, float h);

    void renderTick();
    void toggleActivate();
    bool isActivated() const;

    void collectCalibrationFromCanvas(int index, int canvasX, int canvasY,
                                      int canvasW, int canvasH, float scale);

    ViewSnapshot viewSnapshot(int index, float scale, int width, int height);
    bool isRadarOnline(int index) const;

    Config config;
    std::vector<RadarSetting> radars;
    MatrixMap matrices;
    int selected = -1;
    int excludeRadius = 30;

private:
    RadarInfo* infoFor(const RadarSetting& radar, bool create);
    RadarInfo* infoForIndex(int index);
    void onRawData(const std::string& radarKey, const uint8_t* data, size_t len, bool isDatagram);
    void onSimTick(const std::string& radarKey, double elapsedSec);
    void forwardPoints(const std::vector<Point>& points);
    void refreshDesktopMatrix(RadarInfo& info, const Rect& rect);
    void keepAlive();
    void notifyStatus(bool online, const std::wstring& text);

    LogCallback m_log;
    StatusCallback m_status;
    std::map<std::string, RadarInfo> m_infos;
    std::map<std::string, std::shared_ptr<RadarClient>> m_clients;
    std::shared_ptr<TuioServer> m_tuio;
    std::shared_ptr<UdpBroadcaster> m_broadcast;
    std::shared_ptr<UdpReceiver> m_receiver;
    MzMouse m_mouse;
    mutable std::mutex m_mutex;
    float m_screenW = 1920.0f;
    float m_screenH = 1080.0f;
    bool m_activated = true;
    bool m_hadTouch = false;
    int m_tickCount = 0;
};

}  // namespace plutoradar
