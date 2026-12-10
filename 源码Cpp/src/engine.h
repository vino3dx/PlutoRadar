#pragma once

#include "common.h"
#include "config.h"
#include "matrix.h"
#include "net.h"

#include <functional>
#include <map>
#include <memory>
#include <mutex>

struct RadarInfo {
    std::vector<Point> points;
    Grid radarMatrix;
    int radarRows = 0;
    int radarCols = 0;
    Grid desktopMatrix;
    int desktopRows = 5;
    int desktopCols = 5;
    std::vector<Point> exclude;
    int mode = 2;
    int angle = 0;
    bool flipX = false;
    bool flipY = false;
    Point origin;
    bool originSet = false;
};

class Engine {
public:
    explicit Engine(std::function<void(const std::wstring&)> log);
    ~Engine();

    void initialize();
    void shutdown();

    bool loadConfig(std::string& err);
    bool loadMatrices(std::string& err);
    void save();

    void addRadar();
    void deleteRadar(int index);
    void startRadar(int index);
    void applyRadar(int index, const std::string& name, const std::string& ip,
                    const std::string& port, int mode, int angle, bool flipX, bool flipY);
    void applyRect(int index, const Rect& rect);
    void setRunMode(int mode);
    void setScreenSize(float w, float h);

    void renderTick();
    void toggleActivate();
    void collectCalibration(int index, const Point& radarPoint, const Point& desktopPoint);

    std::vector<PointF> viewPoints(int index, float scale, int width, int height);

    Config config;
    std::vector<RadarSetting> radars;
    MatrixMap matrices;
    int selected = -1;
    float scale = 1.0f;
    bool activated = true;

private:
    RadarInfo* infoFor(const RadarSetting& radar, bool create);
    RadarInfo* infoForIndex(int index);
    void onFrame(const RadarSetting& radar, const std::vector<uint8_t>& frame);
    void forwardPoints(const std::vector<Point>& points);
    void refreshDesktopMatrix(RadarInfo& info, const Rect& rect);
    void keepAlive();

    std::function<void(const std::wstring&)> m_log;
    std::map<std::string, RadarInfo> m_infos;
    std::map<std::string, std::shared_ptr<RadarClient>> m_clients;
    std::shared_ptr<TuioServer> m_tuio;
    std::shared_ptr<UdpBroadcaster> m_broadcast;
    std::shared_ptr<UdpReceiver> m_receiver;
    std::mutex m_mutex;
    float m_screenW = 1920.0f;
    float m_screenH = 1080.0f;
    int m_tickCount = 0;
};
