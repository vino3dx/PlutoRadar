#include "plutoradar/common.h"
#include "plutoradar/config.h"
#include "plutoradar/engine.h"
#include "plutoradar/geometry.h"
#include "plutoradar/input.h"
#include "plutoradar/matrix.h"
#include "plutoradar/net.h"
#include "plutoradar/protocol.h"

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
    PointF p0 = PolarToCartesian(0.0f, 100.0f, 90, false, false);
    EXPECT(std::fabs(p0.x) < 0.01f && std::fabs(p0.y - 100.0f) < 0.01f);
    PointF pFlip = PolarToCartesian(0.0f, 100.0f, 0, true, true);
    EXPECT(std::fabs(pFlip.x - (-100.0f)) < 0.01f && std::fabs(pFlip.y) < 0.01f);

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

    std::array<PointF, 4> trap = {
        PointF(-800.0f, 100.0f),
        PointF(900.0f, 120.0f),
        PointF(1200.0f, 2100.0f),
        PointF(-1100.0f, 2000.0f),
    };
    Grid radar = QuadGrid(trap, 2);
    PointF out;
    EXPECT(CorrectMatrix(trap[0], radar, 2, 2, desktop, 5, 5, out));
    EXPECT(std::fabs(out.x - 100.0f) < 1.0f && std::fabs(out.y - 200.0f) < 1.0f);
    EXPECT(CorrectMatrix(trap[2], radar, 2, 2, desktop, 5, 5, out));
    EXPECT(std::fabs(out.x - 3940.0f) < 1.0f && std::fabs(out.y - 1640.0f) < 1.0f);

    PointF quadMid;
    GridUVAt(radar, 2, 2, 0.5f, 0.5f, quadMid);
    EXPECT(CorrectMatrix(quadMid, radar, 2, 2, desktop, 5, 5, out));
    EXPECT(std::fabs(out.x - 2020.0f) < 1.0f && std::fabs(out.y - 920.0f) < 1.0f);
    EXPECT(!CorrectMatrix(PointF(5000.0f, 5000.0f), radar, 2, 2, desktop, 5, 5, out));

    std::array<PointF, 4> sqSrc = {PointF(0, 0), PointF(100, 0), PointF(100, 100), PointF(0, 100)};
    std::array<PointF, 4> sqDst = {PointF(0, 0), PointF(1000, 0), PointF(1000, 500), PointF(0, 500)};
    PointF cp = CorrectPoint(PointF(25, 10), sqSrc, PointF(50, 50), sqDst, PointF(500, 250));
    EXPECT(std::fabs(cp.x - 250.0f) < 0.5f && std::fabs(cp.y - 50.0f) < 0.5f);

    PointF inter;
    EXPECT(GetIntersection(inter, PointF(0, 0), PointF(10, 10), PointF(0, 10), PointF(10, 0)));
    EXPECT(std::fabs(inter.x - 5.0f) < 0.01f && std::fabs(inter.y - 5.0f) < 0.01f);

    std::vector<PointF> poly = {PointF(0, 0), PointF(100, 0), PointF(100, 100), PointF(0, 100)};
    EXPECT(IsInPolygon(PointF(50, 50), poly));
    EXPECT(!IsInPolygon(PointF(150, 50), poly));

    std::vector<Point> ex = {Point(100, 100)};
    EXPECT(IsExcluded(Point(110, 110), ex, 30));
    EXPECT(!IsExcluded(Point(200, 200), ex, 30));

    auto packed = PackPoints({Point(123, 456), Point(789, 1011)});
    EXPECT(packed.size() == 2 + 16 && packed[0] == 2 && packed[1] == 0);
}

void testAllNineProtocols() {
    EXPECT(AllProtocols().size() == 9);
    EXPECT(!BuildStartCommand(RadarProtocol::SickColaA).empty());
    EXPECT(!BuildStartCommand(RadarProtocol::HokuyoScip2).empty());
    EXPECT(BuildStartCommand(RadarProtocol::SlamtecRplidar).size() == 2);
    EXPECT(BuildStartCommand(RadarProtocol::Ydlidar).size() == 2);

    std::vector<Point> pts;

    // 1) SICK CoLa-A LMDscandata (0° -> 1000mm, 90° -> 500mm)
    {
        ProtocolDecoder dec(RadarProtocol::SickColaA);
        // startAngle = 0 (00000000), step = 90 deg = 900000 = 0x000DBBA0, count = 2, dist = 0x03E8 (1000), 0x01F4 (500)
        std::string pkt = "\x02sSN LMDscandata 1 1 1 DIST1 3F800000 00000000 00000000 000DBBA0 2 03E8 01F4\x03";
        int n = dec.feedStream(reinterpret_cast<const uint8_t*>(pkt.data()), pkt.size(), 0, false, false, pts);
        EXPECT(n == 1 && pts.size() == 2);
        if (pts.size() == 2) {
            EXPECT(pts[0] == Point(1000, 0));
            EXPECT(pts[1] == Point(0, 500));
        }
    }

    // 2) Hokuyo SCIP 2.0 (step 540 -> 0 deg, 3-char encoded 1000mm = (0<<12)|(15<<6)|40 => '0', '?', 'X')
    {
        ProtocolDecoder dec(RadarProtocol::HokuyoScip2);
        auto enc3 = [](int mm) {
            std::string s(3, '0');
            s[0] = static_cast<char>(((mm >> 12) & 0x3F) + 0x30);
            s[1] = static_cast<char>(((mm >> 6) & 0x3F) + 0x30);
            s[2] = static_cast<char>((mm & 0x3F) + 0x30);
            return s;
        };
        std::string scip = "MD0540054100000\n99b\n1234a\n" + enc3(1000) + enc3(2000) + "S\n\n";
        int n = dec.feedStream(reinterpret_cast<const uint8_t*>(scip.data()), scip.size(), 0, false, false, pts);
        EXPECT(n == 1 && pts.size() == 2);
        if (pts.size() == 2) {
            EXPECT(pts[0] == Point(1000, 0));
        }
    }

    // 3) SLAMTEC RPLIDAR 5-byte standard packets
    {
        ProtocolDecoder dec(RadarProtocol::SlamtecRplidar);
        auto mkPkt = [](bool newScan, float angleDeg, float distMm) {
            std::vector<uint8_t> b(5, 0);
            b[0] = newScan ? 0x01 : 0x02;  // S != !S
            uint16_t aQ6 = static_cast<uint16_t>(std::lround(angleDeg * 64.0f));
            uint16_t dQ2 = static_cast<uint16_t>(std::lround(distMm * 4.0f));
            b[1] = static_cast<uint8_t>(((aQ6 & 0x7F) << 1) | 0x01);  // check bit = 1
            b[2] = static_cast<uint8_t>((aQ6 >> 7) & 0xFF);
            b[3] = static_cast<uint8_t>(dQ2 & 0xFF);
            b[4] = static_cast<uint8_t>((dQ2 >> 8) & 0xFF);
            return b;
        };
        std::vector<uint8_t> stream = {0xA5, 0x5A, 0x05, 0x00, 0x00, 0x40, 0x81};  // 7B descriptor
        auto p1 = mkPkt(true, 0.0f, 400.0f);
        auto p2 = mkPkt(false, 90.0f, 800.0f);
        auto p3 = mkPkt(true, 0.0f, 400.0f);  // 触发上一圈输出
        stream.insert(stream.end(), p1.begin(), p1.end());
        stream.insert(stream.end(), p2.begin(), p2.end());
        stream.insert(stream.end(), p3.begin(), p3.end());
        int n = dec.feedStream(stream.data(), stream.size(), 0, false, false, pts);
        EXPECT(n == 1 && pts.size() == 2);
        if (pts.size() == 2) {
            EXPECT(pts[0] == Point(400, 0));
            EXPECT(pts[1] == Point(0, 800));
        }
    }

    // 4) YDLIDAR 0xAA 0x55 packet stream
    {
        ProtocolDecoder dec(RadarProtocol::Ydlidar);
        auto mkYd = [](uint8_t ct, float startDeg, float endDeg, const std::vector<float>& dists) {
            std::vector<uint8_t> b;
            b.push_back(0xAA); b.push_back(0x55);
            b.push_back(ct);
            b.push_back(static_cast<uint8_t>(dists.size()));
            uint16_t fsa = static_cast<uint16_t>((static_cast<uint16_t>(startDeg * 64.0f) << 1) | 1);
            uint16_t lsa = static_cast<uint16_t>((static_cast<uint16_t>(endDeg * 64.0f) << 1) | 1);
            b.push_back(static_cast<uint8_t>(fsa & 0xFF)); b.push_back(static_cast<uint8_t>(fsa >> 8));
            b.push_back(static_cast<uint8_t>(lsa & 0xFF)); b.push_back(static_cast<uint8_t>(lsa >> 8));
            b.push_back(0); b.push_back(0);  // CS
            for (float d : dists) {
                uint16_t q = static_cast<uint16_t>(std::lround(d * 4.0f));
                b.push_back(static_cast<uint8_t>(q & 0xFF));
                b.push_back(static_cast<uint8_t>(q >> 8));
            }
            return b;
        };
        auto y1 = mkYd(0x00, 0.0f, 90.0f, {300.0f, 600.0f});
        auto y2 = mkYd(0x01, 0.0f, 10.0f, {300.0f});  // 新一圈触发上一圈输出
        y1.insert(y1.end(), y2.begin(), y2.end());
        int n = dec.feedStream(y1.data(), y1.size(), 0, false, false, pts);
        EXPECT(n == 1 && pts.size() == 2);
        if (pts.size() == 2) {
            EXPECT(pts[0] == Point(300, 0));
            EXPECT(pts[1] == Point(0, 600));
        }
    }

    // 5) Pavo UDP datagram (0xFF 0xEE) + JSON UDP datagram
    {
        ProtocolDecoder dec(RadarProtocol::UdpGenericPavo);
        std::vector<uint8_t> pavo = {0xFF, 0xEE, 0x00, 0x00, 0xF4, 0x01, 0x80};  // 0 deg, 500*2 = 1000mm
        EXPECT(dec.decodeDatagram(pavo.data(), pavo.size(), 0, false, false, pts));
        EXPECT(pts.size() == 1 && pts[0] == Point(1000, 0));

        std::string js = "{\"points\":[[120,340],[-50,80]]}";
        EXPECT(dec.decodeDatagram(reinterpret_cast<const uint8_t*>(js.data()), js.size(), 0, false, false, pts));
        EXPECT(pts.size() == 2 && pts[0] == Point(120, 340) && pts[1] == Point(-50, 80));
    }

    // 6) JSON-Lines TCP stream (polar + cartesian)
    {
        ProtocolDecoder dec(RadarProtocol::JsonLines);
        std::string s = "{\"polar\":[[0,500],[90,700]]}\n";
        int n = dec.feedStream(reinterpret_cast<const uint8_t*>(s.data()), s.size(), 0, false, false, pts);
        EXPECT(n == 1 && pts.size() == 2);
        if (pts.size() == 2) {
            EXPECT(pts[0] == Point(500, 0));
            EXPECT(pts[1] == Point(0, 700));
        }
    }

    // 7) Built-in Simulator scan
    {
        auto simPts = GenerateSimulatedScan(1.5, 0, false, false);
        EXPECT(simPts.size() > 700);
    }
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
    EXPECT(tuio.frameId() == 1 && tuio.cursors().size() == 1);
    std::string s1(reinterpret_cast<const char*>(f1.data()), f1.size());
    EXPECT(s1.find("#bundle") == 0 && s1.find("alive") != std::string::npos && s1.find("fseq") != std::string::npos);

    tuio.initFrame();
    auto f2 = tuio.commitFrameBytes();
    EXPECT(tuio.frameId() == 2 && tuio.cursors().empty() && !f2.empty());
}

void testRadarClientTcpAndUdpLoopback() {
    std::string err;
    EXPECT(NetInit(err));

    // A) TCP 回环测试（Litra/SDKELI）
    SOCKET srv = ::socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
    EXPECT(srv != INVALID_SOCKET);
    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_addr.s_addr = htonl(INADDR_LOOPBACK);
    addr.sin_port = 0;
    EXPECT(::bind(srv, reinterpret_cast<sockaddr*>(&addr), sizeof(addr)) == 0);
    EXPECT(::listen(srv, 1) == 0);
    int addrLen = sizeof(addr);
    EXPECT(::getsockname(srv, reinterpret_cast<sockaddr*>(&addr), &addrLen) == 0);
    int tcpPort = ntohs(addr.sin_port);

    std::atomic<bool> gotStartCmd{false};
    std::thread serverThread([&]() {
        SOCKET c = ::accept(srv, nullptr, nullptr);
        if (c == INVALID_SOCKET) return;
        char req[256] = {};
        int n = ::recv(c, req, sizeof(req) - 1, 0);
        if (n > 0 && std::string(req, static_cast<size_t>(n)).find("scan/startStreaming") != std::string::npos) {
            gotStartCmd = true;
        }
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

    std::atomic<int> tcpFrames{0};
    std::atomic<bool> tcpOnline{false};
    ProtocolDecoder tcpDec(RadarProtocol::Sdkeli);
    {
        RadarClient client(
            "127.0.0.1", tcpPort, RadarProtocol::Sdkeli,
            [&](const uint8_t* data, size_t len, bool /*isDatagram*/) {
                std::vector<Point> pts;
                if (tcpDec.feedStream(data, len, 0, false, false, pts) > 0 && pts.size() == 3) {
                    ++tcpFrames;
                }
            },
            [&](bool online, bool /*failed*/) {
                if (online) tcpOnline = true;
            });
        client.startAsync(1000);
        for (int i = 0; i < 40 && tcpFrames.load() == 0; ++i) {
            std::this_thread::sleep_for(std::chrono::milliseconds(25));
        }
        client.stop();
    }
    ::closesocket(srv);
    serverThread.join();

    EXPECT(gotStartCmd.load());
    EXPECT(tcpOnline.load());
    EXPECT(tcpFrames.load() >= 1);

    // B) UDP 回环测试（Pavo / 通用 UDP 协议）
    std::atomic<int> udpFrames{0};
    std::atomic<bool> udpOnline{false};
    ProtocolDecoder udpDec(RadarProtocol::UdpGenericPavo);
    const int udpPort = 19368;
    {
        RadarClient udpClient(
            "127.0.0.1", udpPort, RadarProtocol::UdpGenericPavo,
            [&](const uint8_t* data, size_t len, bool isDatagram) {
                std::vector<Point> pts;
                if (isDatagram && udpDec.decodeDatagram(data, len, 0, false, false, pts) && pts.size() == 2) {
                    ++udpFrames;
                }
            },
            [&](bool online, bool /*failed*/) {
                if (online) udpOnline = true;
            });
        udpClient.startAsync(500);
        for (int i = 0; i < 20 && !udpOnline.load(); ++i) {
            std::this_thread::sleep_for(std::chrono::milliseconds(20));
        }
        std::string payload = "{\"points\":[[10,20],[30,40]]}";
        std::vector<uint8_t> bytes(payload.begin(), payload.end());
        UdpSendMessage("127.0.0.1", udpPort, bytes);
        for (int i = 0; i < 20 && udpFrames.load() == 0; ++i) {
            std::this_thread::sleep_for(std::chrono::milliseconds(25));
        }
        udpClient.stop();
    }
    EXPECT(udpOnline.load());
    EXPECT(udpFrames.load() >= 1);

    NetCleanup();
}

}  // namespace

int main() {
    testCommonHelpers();
    testConfigRoundTrip();
    testMatrixLegacyAndMzmx();
    testGeometryAndCalibration();
    testAllNineProtocols();
    testMouseLineHit();
    testOscAndTuio();
    testRadarClientTcpAndUdpLoopback();

    std::cout << "PlutoRadar C++ Tests: " << g_passed << " passed, " << g_failed << " failed.\n";
    return g_failed == 0 ? 0 : 1;
}
