#include "plutoradar/common.h"
#include "plutoradar/config.h"
#include "plutoradar/engine.h"
#include "plutoradar/geometry.h"
#include "plutoradar/input.h"
#include "plutoradar/matrix.h"
#include "plutoradar/net.h"

#include <atomic>
#include <chrono>
#include <cmath>
#include <cstdio>
#include <cstring>
#include <iostream>
#include <string>
#include <thread>
#include <vector>

using namespace plutoradar;

namespace {

int g_passed = 0;
int g_failed = 0;

void expect(bool cond, const char* expr, int line) {
    if (cond) {
        ++g_passed;
    } else {
        ++g_failed;
        std::cerr << "[FAIL] line " << line << ": " << expr << "\n";
    }
}

#define EXPECT(expr) expect((expr), #expr, __LINE__)

void testCommonHelpers() {
    EXPECT(IsValidIp("192.168.101.166"));
    EXPECT(IsValidIp("127.0.0.1"));
    EXPECT(IsValidIp("0.0.0.0"));
    EXPECT(!IsValidIp("999.1.1.1"));
    EXPECT(!IsValidIp("192.168.1"));
    EXPECT(!IsValidIp("192.168.1.1a"));
    EXPECT(!IsValidIp(""));

    int v = 0;
    EXPECT(TryParseInt("2112", v) && v == 2112);
    EXPECT(TryParseInt("-42", v) && v == -42);
    EXPECT(!TryParseInt("12px", v));
    EXPECT(!TryParseInt("", v));
}

void testConfigRoundTrip() {
    Config cfg;
    std::vector<RadarSetting> radars;
    std::string err;
    EXPECT(LoadConfig("Config.xml", cfg, radars, err));
    EXPECT(cfg.port == 8088);
    EXPECT(cfg.mode == RunModeKind::TouchForward);
    EXPECT(radars.size() == 1);
    if (!radars.empty()) {
        EXPECT(radars[0].ip == "192.168.101.166");
        EXPECT(radars[0].portNumber() == 2112);
        EXPECT(radars[0].angle == 138);
        EXPECT(radars[0].flipX == 0 && radars[0].flipY == 1);
        EXPECT(radars[0].rect.w == 3840 && radars[0].rect.h == 1440);
    }

    // 写入与特殊字符转义回读
    const std::string tmpPath = "test_tmp_config.xml";
    radars[0].name = "A&B <测试>";
    EXPECT(SaveConfig(tmpPath, cfg, radars));

    Config cfg2;
    std::vector<RadarSetting> radars2;
    EXPECT(LoadConfig(tmpPath, cfg2, radars2, err));
    EXPECT(radars2.size() == 1);
    if (!radars2.empty()) {
        EXPECT(radars2[0].name == "A&B <测试>");
        EXPECT(radars2[0].rect.w == 3840 && radars2[0].rect.h == 1440);
    }
    std::remove(tmpPath.c_str());
}

void testMatrixLegacyAndMzmx() {
    MatrixMap m;
    std::string err;
    EXPECT(LoadMatrices("Matrix.mz", m, err));
    EXPECT(m.size() == 1);
    auto it = m.find("192.168.101.166");
    EXPECT(it != m.end());
    if (it != m.end()) {
        EXPECT(it->second.rows == 2 && it->second.cols == 2);
        EXPECT(std::fabs(At(it->second.radar, 2, 2, 0, 0).x - (-1636.0f)) < 1.0f);
        EXPECT(std::fabs(At(it->second.radar, 2, 2, 0, 0).y - 316.0f) < 1.0f);
    }

    // MZMX 保存回读（含排除点）
    const std::string tmpPath = "test_tmp_matrix.mz";
    m["192.168.101.166"].exclude.emplace_back(123, -456);
    EXPECT(SaveMatrices(tmpPath, m));

    MatrixMap m2;
    EXPECT(LoadMatrices(tmpPath, m2, err));
    EXPECT(m2.count("192.168.101.166") == 1);
    if (m2.count("192.168.101.166") == 1) {
        const SaveData& d = m2["192.168.101.166"];
        EXPECT(d.rows == 2 && d.cols == 2);
        EXPECT(d.exclude.size() == 1 && d.exclude[0] == Point(123, -456));
    }
    std::remove(tmpPath.c_str());
}

void testGeometryAndCalibration() {
    // 1) PolarToCartesian & ParseFrame
    PointF p0 = PolarToCartesian(0.0f, 100.0f, 90, false, false);
    EXPECT(std::fabs(p0.x) < 0.01f && std::fabs(p0.y - 100.0f) < 0.01f);
    PointF pFlip = PolarToCartesian(0.0f, 100.0f, 0, true, true);
    EXPECT(std::fabs(pFlip.x - (-100.0f)) < 0.01f && std::fabs(pFlip.y) < 0.01f);

    std::vector<uint8_t> frame(4 + 4 * 2, 0);
    int32_t cnt = 2;
    uint16_t a0 = 0, d0 = 500;
    uint16_t a1 = 9000, d1 = 1000;
    std::memcpy(frame.data(), &cnt, 4);
    std::memcpy(frame.data() + 4, &a0, 2);
    std::memcpy(frame.data() + 6, &d0, 2);
    std::memcpy(frame.data() + 8, &a1, 2);
    std::memcpy(frame.data() + 10, &d1, 2);
    auto pts = ParseFrame(RadarProtocol::Sdkeli, frame, 0, false, false);
    EXPECT(pts.size() == 2);
    EXPECT(pts[0] == Point(500, 0));
    EXPECT(pts[1] == Point(0, 1000));

    // 2) RectGrid（重点验证非零起点 X/Y）
    Rect rc{100, 200, 3840, 1440};
    Grid desktop = RectGrid(rc, 5);
    PointF tl = At(desktop, 5, 5, 0, 0);
    PointF tr = At(desktop, 5, 5, 0, 4);
    PointF br = At(desktop, 5, 5, 4, 4);
    PointF bl = At(desktop, 5, 5, 4, 0);
    EXPECT(std::fabs(tl.x - 100.0f) < 0.01f && std::fabs(tl.y - 200.0f) < 0.01f);
    EXPECT(std::fabs(tr.x - 3940.0f) < 0.01f && std::fabs(tr.y - 200.0f) < 0.01f);
    EXPECT(std::fabs(br.x - 3940.0f) < 0.01f && std::fabs(br.y - 1640.0f) < 0.01f);
    EXPECT(std::fabs(bl.x - 100.0f) < 0.01f && std::fabs(bl.y - 1640.0f) < 0.01f);

    // 3) CorrectMatrix：2x2 梯形标定网格 -> 5x5 桌面网格（验证四角+中心+界外拒绝）
    std::array<PointF, 4> trap = {
        PointF(-800.0f, 100.0f),    // TL
        PointF(900.0f, 120.0f),     // TR
        PointF(1200.0f, 2100.0f),   // BR
        PointF(-1100.0f, 2000.0f),  // BL
    };
    Grid radar = QuadGrid(trap, 2);
    PointF out;
    EXPECT(CorrectMatrix(trap[0], radar, 2, 2, desktop, 5, 5, out));
    EXPECT(std::fabs(out.x - 100.0f) < 1.0f && std::fabs(out.y - 200.0f) < 1.0f);

    EXPECT(CorrectMatrix(trap[1], radar, 2, 2, desktop, 5, 5, out));
    EXPECT(std::fabs(out.x - 3940.0f) < 1.0f && std::fabs(out.y - 200.0f) < 1.0f);

    EXPECT(CorrectMatrix(trap[2], radar, 2, 2, desktop, 5, 5, out));
    EXPECT(std::fabs(out.x - 3940.0f) < 1.0f && std::fabs(out.y - 1640.0f) < 1.0f);

    EXPECT(CorrectMatrix(trap[3], radar, 2, 2, desktop, 5, 5, out));
    EXPECT(std::fabs(out.x - 100.0f) < 1.0f && std::fabs(out.y - 1640.0f) < 1.0f);

    // 双线性中心点 (u=0.5, v=0.5) 应精准映射到桌面中心 (2020, 920)
    PointF quadMid;
    GridUVAt(radar, 2, 2, 0.5f, 0.5f, quadMid);
    EXPECT(CorrectMatrix(quadMid, radar, 2, 2, desktop, 5, 5, out));
    EXPECT(std::fabs(out.x - 2020.0f) < 1.0f && std::fabs(out.y - 920.0f) < 1.0f);

    // 界外点应返回 false
    EXPECT(!CorrectMatrix(PointF(5000.0f, 5000.0f), radar, 2, 2, desktop, 5, 5, out));

    // 4) CorrectPoint（四象限映射）
    std::array<PointF, 4> sqSrc = {PointF(0, 0), PointF(100, 0), PointF(100, 100), PointF(0, 100)};
    std::array<PointF, 4> sqDst = {PointF(0, 0), PointF(1000, 0), PointF(1000, 500), PointF(0, 500)};
    PointF cp = CorrectPoint(PointF(25, 10), sqSrc, PointF(50, 50), sqDst, PointF(500, 250));
    EXPECT(std::fabs(cp.x - 250.0f) < 0.5f && std::fabs(cp.y - 50.0f) < 0.5f);

    // 5) 线段求交与多边形判定
    PointF inter;
    EXPECT(GetIntersection(inter, PointF(0, 0), PointF(10, 10), PointF(0, 10), PointF(10, 0)));
    EXPECT(std::fabs(inter.x - 5.0f) < 0.01f && std::fabs(inter.y - 5.0f) < 0.01f);
    EXPECT(!GetIntersection(inter, PointF(0, 0), PointF(5, 0), PointF(0, 5), PointF(5, 5)));

    std::vector<PointF> poly = {PointF(0, 0), PointF(100, 0), PointF(100, 100), PointF(0, 100)};
    EXPECT(IsInPolygon(PointF(50, 50), poly));
    EXPECT(!IsInPolygon(PointF(150, 50), poly));

    // 6) 排除半径与广播打包
    std::vector<Point> ex = {Point(100, 100)};
    EXPECT(IsExcluded(Point(110, 110), ex, 30));
    EXPECT(!IsExcluded(Point(200, 200), ex, 30));

    auto packed = PackPoints({Point(123, 456), Point(789, 1011)});
    EXPECT(packed.size() == 2 + 16);
    EXPECT(packed[0] == 2 && packed[1] == 0);
}

void testMouseLineHit() {
    std::vector<Point> line = {Point(0, 0), Point(100, 0), Point(100, 100)};
    Point hit;
    int idx = -1;
    EXPECT(MzMouse::MinLinePoint(line, Point(50, 5), hit, idx, 10));
    EXPECT(idx == 0 && hit == Point(50, 0));
    EXPECT(MzMouse::MinLinePoint(line, Point(96, 60), hit, idx, 10));
    EXPECT(idx == 1 && hit == Point(100, 60));
    EXPECT(!MzMouse::MinLinePoint(line, Point(50, 50), hit, idx, 10));
}

void testOscAndTuio() {
    OscMessage m("/tuio/2Dcur");
    m.addString("set").addInt(7).addFloat(0.25f).addFloat(0.75f).addFloat(0.0f).addFloat(0.0f).addFloat(0.0f);
    auto bytes = m.toBytes();
    EXPECT(bytes.size() % 4 == 0);
    std::string raw(reinterpret_cast<const char*>(bytes.data()), bytes.size());
    EXPECT(raw.find("/tuio/2Dcur") == 0);
    EXPECT(raw.find(",sifffff") != std::string::npos);
    EXPECT(raw.find("set") != std::string::npos);

    TuioServer tuio("127.0.0.1", 3333);
    tuio.initFrame();
    tuio.addCursor(0.5f, 0.5f);
    auto f1 = tuio.commitFrameBytes();
    EXPECT(tuio.frameId() == 1);
    EXPECT(tuio.cursors().size() == 1);
    std::string s1(reinterpret_cast<const char*>(f1.data()), f1.size());
    EXPECT(s1.find("#bundle") == 0);
    EXPECT(s1.find(",si") != std::string::npos);
    EXPECT(s1.find("alive") != std::string::npos);
    EXPECT(s1.find(",sifffff") != std::string::npos);
    EXPECT(s1.find("fseq") != std::string::npos);

    // 下一帧不更新光标 -> commitFrame 后自动清理失效光标
    tuio.initFrame();
    auto f2 = tuio.commitFrameBytes();
    EXPECT(tuio.frameId() == 2);
    EXPECT(tuio.cursors().empty());
    EXPECT(!f2.empty());
}

void testRadarClientLoopback() {
    std::string err;
    EXPECT(NetInit(err));

    // 建立临时本地模拟 TCP 雷达服务端
    SOCKET srv = ::socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
    EXPECT(srv != INVALID_SOCKET);
    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_addr.s_addr = htonl(INADDR_LOOPBACK);
    addr.sin_port = 0;  // 系统分配空闲端口
    EXPECT(::bind(srv, reinterpret_cast<sockaddr*>(&addr), sizeof(addr)) == 0);
    EXPECT(::listen(srv, 1) == 0);

    int addrLen = sizeof(addr);
    EXPECT(::getsockname(srv, reinterpret_cast<sockaddr*>(&addr), &addrLen) == 0);
    int port = ntohs(addr.sin_port);

    std::atomic<bool> gotStartCmd{false};
    std::thread serverThread([&]() {
        SOCKET c = ::accept(srv, nullptr, nullptr);
        if (c == INVALID_SOCKET) return;
        char req[256] = {};
        int n = ::recv(c, req, sizeof(req) - 1, 0);
        if (n > 0 && std::string(req, static_cast<size_t>(n)).find("scan/startStreaming") != std::string::npos) {
            gotStartCmd = true;
        }
        // 发送 1 帧包含 3 个点的雷达数据
        std::vector<uint8_t> body(4 + 3 * 4, 0);
        int32_t ptCount = 3;
        std::memcpy(body.data(), &ptCount, 4);
        for (int i = 0; i < 3; ++i) {
            uint16_t ang = static_cast<uint16_t>(i * 9000);
            uint16_t dist = 200;
            std::memcpy(body.data() + 4 + i * 4, &ang, 2);
            std::memcpy(body.data() + 6 + i * 4, &dist, 2);
        }
        int32_t len = static_cast<int32_t>(body.size());
        ::send(c, reinterpret_cast<const char*>(&len), 4, 0);
        ::send(c, reinterpret_cast<const char*>(body.data()), len, 0);
        std::this_thread::sleep_for(std::chrono::milliseconds(150));
        ::closesocket(c);
    });

    std::atomic<int> receivedFrames{0};
    std::atomic<bool> becameOnline{false};
    {
        RadarClient client(
            "127.0.0.1", port,
            [&](const std::vector<uint8_t>& frame) {
                auto pts = ParseFrame(RadarProtocol::Sdkeli, frame, 0, false, false);
                if (pts.size() == 3) ++receivedFrames;
            },
            [&](bool online, bool /*failed*/) {
                if (online) becameOnline = true;
            });
        client.startAsync(1000);
        for (int i = 0; i < 40 && receivedFrames.load() == 0; ++i) {
            std::this_thread::sleep_for(std::chrono::milliseconds(25));
        }
        client.stop();
    }

    ::closesocket(srv);
    serverThread.join();
    NetCleanup();

    EXPECT(gotStartCmd.load());
    EXPECT(becameOnline.load());
    EXPECT(receivedFrames.load() >= 1);
}

}  // namespace

int main() {
    testCommonHelpers();
    testConfigRoundTrip();
    testMatrixLegacyAndMzmx();
    testGeometryAndCalibration();
    testMouseLineHit();
    testOscAndTuio();
    testRadarClientLoopback();

    std::cout << "RadarStudio C++ Tests: " << g_passed << " passed, " << g_failed << " failed.\n";
    return g_failed == 0 ? 0 : 1;
}
