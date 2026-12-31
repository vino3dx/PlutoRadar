#pragma once

#include "plutoradar/common.h"

#include <cstdint>
#include <string>
#include <vector>

namespace plutoradar {

enum class TransportKind {
    Tcp = 0,
    Udp = 1,
    Simulator = 2,
};

namespace RadarProtocol {
constexpr int Litra           = 1;  // Litra 系（TCP JSON-RPC + 长度前缀二进制流）
constexpr int Sdkeli          = 2;  // SDKELI 系（TCP 兼容流 / 自动识别 CoLa-A 帧）
constexpr int SickColaA       = 3;  // SICK TiM/LMS 系列（TCP CoLa-A ASCII LMDscandata）
constexpr int HokuyoScip2     = 4;  // Hokuyo UST/UTM 系列（TCP SCIP 2.0 MD 连续扫描）
constexpr int SlamtecRplidar  = 5;  // SLAMTEC RPLIDAR 系列（TCP 5 字节标准扫描包）
constexpr int Ydlidar         = 6;  // YDLIDAR 系列（TCP 0xAA55 三角测距包）
constexpr int UdpGenericPavo  = 7;  // Pavo / 通用 UDP 点云（UDP Pavo/二进制/JSON）
constexpr int JsonLines       = 8;  // 通用 JSON-Lines 协议（TCP 极坐标或笛卡尔点）
constexpr int BuiltinSim      = 9;  // 内置模拟雷达（免硬件实时演示）
constexpr int MinId           = 1;
constexpr int MaxId           = 9;
}  // namespace RadarProtocol

struct ProtocolSpec {
    int id = RadarProtocol::Sdkeli;
    const char* code = "sdkeli";
    const wchar_t* displayName = L"";
    const wchar_t* shortName = L"";
    const wchar_t* hint = L"";
    TransportKind transport = TransportKind::Tcp;
    int defaultPort = 2112;
};

struct PolarSample {
    float angleDeg = 0.0f;
    float distanceMm = 0.0f;
};

// 获取全部已注册协议规格（共 9 种）
const std::vector<ProtocolSpec>& AllProtocols();
const ProtocolSpec& GetProtocolSpec(int protocolId);

// 构造启动/停止采集命令（空表示该协议无需握手命令）
std::vector<uint8_t> BuildStartCommand(int protocolId);
std::vector<uint8_t> BuildStopCommand(int protocolId);

// 面向字节流/数据报的有状态拆帧与解析器：
// feed() 喂入任意长度网络字节，若拼出至少一帧完整点云，通过 outPoints 返回最近一帧（已应用旋转与翻转）
class ProtocolDecoder {
public:
    explicit ProtocolDecoder(int protocolId);

    void reset();
    void setProtocol(int protocolId);
    int protocolId() const { return m_protocolId; }

    // TCP 字节流模式：累积缓冲并按对应协议拆帧，返回解析出的完整帧数量
    int feedStream(const uint8_t* data, size_t len, int rotateDeg, bool flipX, bool flipY,
                   std::vector<Point>& latestPoints);

    // UDP 数据报模式：单包解析，成功返回 true
    bool decodeDatagram(const uint8_t* data, size_t len, int rotateDeg, bool flipX, bool flipY,
                        std::vector<Point>& outPoints);

private:
    bool decodeLengthPrefixedFrame(const uint8_t* payload, size_t len,
                                   int rotateDeg, bool flipX, bool flipY,
                                   std::vector<Point>& outPoints);
    bool decodeSickColaA(const std::string& asciiFrame, int rotateDeg, bool flipX, bool flipY,
                         std::vector<Point>& outPoints);
    bool decodeHokuyoScip2(const std::string& scipBlock, int rotateDeg, bool flipX, bool flipY,
                           std::vector<Point>& outPoints);
    bool decodeJsonLine(const std::string& line, int rotateDeg, bool flipX, bool flipY,
                        std::vector<Point>& outPoints);
    int feedRplidarStream(int rotateDeg, bool flipX, bool flipY, std::vector<Point>& latestPoints);
    int feedYdlidarStream(int rotateDeg, bool flipX, bool flipY, std::vector<Point>& latestPoints);

    int m_protocolId = RadarProtocol::Sdkeli;
    std::vector<uint8_t> m_buf;
    std::vector<PolarSample> m_accumPolar;
    float m_lastAngle = -1.0f;
};

// 生成一帧内置模拟雷达点云（用于 Protocol=BuiltinSim 免硬件演示与测试）
std::vector<Point> GenerateSimulatedScan(double timeSec, int rotateDeg, bool flipX, bool flipY);

}  // namespace plutoradar
