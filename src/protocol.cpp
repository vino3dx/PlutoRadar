#include "plutoradar/protocol.h"

#include "plutoradar/geometry.h"

#include <algorithm>
#include <cctype>
#include <cmath>
#include <cstdlib>
#include <cstring>
#include <sstream>

namespace plutoradar {

namespace {

constexpr double kPi = 3.14159265358979323846;

Point polarToPoint(float angleDeg, float distMm, int rotateDeg, bool flipX, bool flipY) {
    PointF p = PolarToCartesian(angleDeg, distMm, rotateDeg, flipX, flipY);
    return Point(static_cast<int>(std::lround(p.x)), static_cast<int>(std::lround(p.y)));
}

Point cartesianTransform(float x, float y, int rotateDeg, bool flipX, bool flipY) {
    double rad = static_cast<double>(rotateDeg) * kPi / 180.0;
    double c = std::cos(rad);
    double s = std::sin(rad);
    float rx = static_cast<float>(x * c - y * s);
    float ry = static_cast<float>(x * s + y * c);
    if (flipX) rx = -rx;
    if (flipY) ry = -ry;
    return Point(static_cast<int>(std::lround(rx)), static_cast<int>(std::lround(ry)));
}

std::vector<Point> convertPolarSamples(const std::vector<PolarSample>& samples,
                                       int rotateDeg, bool flipX, bool flipY) {
    std::vector<Point> pts;
    pts.reserve(samples.size());
    for (const PolarSample& s : samples) {
        if (s.distanceMm <= 1.0f) continue;
        pts.push_back(polarToPoint(s.angleDeg, s.distanceMm, rotateDeg, flipX, flipY));
    }
    return pts;
}

uint32_t parseHexU32(const std::string& token, bool& ok) {
    ok = false;
    if (token.empty()) return 0;
    char* end = nullptr;
    unsigned long v = std::strtoul(token.c_str(), &end, 16);
    if (end == token.c_str() || *end != '\0') return 0;
    ok = true;
    return static_cast<uint32_t>(v);
}

float hexBitsToFloat(uint32_t bits) {
    float f = 0.0f;
    std::memcpy(&f, &bits, sizeof(float));
    return std::isfinite(f) ? f : 1.0f;
}

bool extractJsonNumberPairs(const std::string& text, size_t startPos,
                            std::vector<std::pair<float, float>>& pairs) {
    pairs.clear();
    size_t open = text.find('[', startPos);
    if (open == std::string::npos) return false;

    size_t i = open + 1;
    int depth = 1;
    while (i < text.size() && depth > 0) {
        char ch = text[i];
        if (ch == '[') {
            ++depth;
            if (depth == 2) {
                ++i;
                const char* p = text.c_str() + i;
                char* end1 = nullptr;
                float a = std::strtof(p, &end1);
                if (end1 == p) break;
                while (*end1 == ' ' || *end1 == '\t' || *end1 == ',') ++end1;
                char* end2 = nullptr;
                float b = std::strtof(end1, &end2);
                if (end2 == end1) break;
                pairs.emplace_back(a, b);
                i = static_cast<size_t>(end2 - text.c_str());
                continue;
            }
        } else if (ch == ']') {
            --depth;
        }
        ++i;
    }
    return !pairs.empty();
}

}  // namespace

const std::vector<ProtocolSpec>& AllProtocols() {
    static const std::vector<ProtocolSpec> kSpecs = {
        {RadarProtocol::Litra, "litra",
         L"1 - Litra 系 (TCP 二进制流)", L"Litra TCP",
         L"TCP JSON-RPC 流控 + 4 字节长度前缀帧，默认端口 2112",
         TransportKind::Tcp, 2112},
        {RadarProtocol::Sdkeli, "sdkeli",
         L"2 - SDKELI 系 (TCP 兼容/CoLa-A)", L"SDKELI TCP",
         L"TCP 兼容二进制流，并自动识别 STX/ETX LMDscandata 报文",
         TransportKind::Tcp, 2112},
        {RadarProtocol::SickColaA, "sick_cola_a",
         L"3 - SICK TiM / LMS (CoLa-A)", L"SICK CoLa-A",
         L"标准 SOPAS CoLa-A ASCII 协议（sEN LMDscandata），默认端口 2111",
         TransportKind::Tcp, 2111},
        {RadarProtocol::HokuyoScip2, "hokuyo_scip2",
         L"4 - Hokuyo UST / UTM (SCIP 2.0)", L"Hokuyo SCIP2",
         L"标准 SCIP 2.0（BM/MD 3字节编码，270°/1081点），默认端口 10940",
         TransportKind::Tcp, 10940},
        {RadarProtocol::SlamtecRplidar, "rplidar",
         L"5 - SLAMTEC RPLIDAR (TCP 桥接)", L"RPLIDAR",
         L"标准 5 字节扫描包（A2/A3/S1/S2/S3/T1），默认端口 8089",
         TransportKind::Tcp, 8089},
        {RadarProtocol::Ydlidar, "ydlidar",
         L"6 - YDLIDAR (0xAA55 测距流)", L"YDLIDAR",
         L"标准 0xAA55 三角测距帧（TG/G2/G4/X4），默认端口 8000",
         TransportKind::Tcp, 8000},
        {RadarProtocol::UdpGenericPavo, "udp_pavo",
         L"7 - Pavo / 通用 UDP 雷达", L"UDP Pavo/通用",
         L"UDP 监听模式，自动识别 Pavo、二进制极坐标与 JSON 数据报（端口 2368）",
         TransportKind::Udp, 2368},
        {RadarProtocol::JsonLines, "json_lines",
         L"8 - 通用 JSON-Lines (ROS/自定义)", L"JSON-Lines",
         L"TCP 换行 JSON：{\"polar\":[[角,距],...]} 或 {\"points\":[[x,y],...]}",
         TransportKind::Tcp, 2112},
        {RadarProtocol::BuiltinSim, "builtin_sim",
         L"9 - 内置模拟雷达 (免硬件演示)", L"内置模拟器",
         L"无需实体雷达，本地 30 FPS 生成 360° 空间轮廓与移动交互目标",
         TransportKind::Simulator, 2112},
    };
    return kSpecs;
}

const ProtocolSpec& GetProtocolSpec(int protocolId) {
    const auto& all = AllProtocols();
    for (const ProtocolSpec& spec : all) {
        if (spec.id == protocolId) return spec;
    }
    return all[1];  // 默认回退到 SDKELI
}

std::vector<uint8_t> BuildStartCommand(int protocolId) {
    auto fromStr = [](const char* s) {
        return std::vector<uint8_t>(s, s + std::strlen(s));
    };
    switch (protocolId) {
    case RadarProtocol::Litra:
    case RadarProtocol::Sdkeli:
        return fromStr("{\"jsonrpc\":\"2.0\",\"method\":\"scan/startStreaming\",\"id\":1}\r\n");
    case RadarProtocol::SickColaA:
        return fromStr("\x02sEN LMDscandata 1\x03");
    case RadarProtocol::HokuyoScip2:
        return fromStr("BM\nMD0000108000000\n");
    case RadarProtocol::SlamtecRplidar:
        return {0xA5, 0x20};
    case RadarProtocol::Ydlidar:
        return {0xA5, 0x60};
    case RadarProtocol::UdpGenericPavo:
    case RadarProtocol::JsonLines:
    case RadarProtocol::BuiltinSim:
    default:
        return {};
    }
}

std::vector<uint8_t> BuildStopCommand(int protocolId) {
    auto fromStr = [](const char* s) {
        return std::vector<uint8_t>(s, s + std::strlen(s));
    };
    switch (protocolId) {
    case RadarProtocol::Litra:
    case RadarProtocol::Sdkeli:
        return fromStr("{\"jsonrpc\":\"2.0\",\"method\":\"scan/stopStreaming\",\"id\":1}\r\n");
    case RadarProtocol::SickColaA:
        return fromStr("\x02sEN LMDscandata 0\x03");
    case RadarProtocol::HokuyoScip2:
        return fromStr("QT\n");
    case RadarProtocol::SlamtecRplidar:
        return {0xA5, 0x25};
    case RadarProtocol::Ydlidar:
        return {0xA5, 0x65};
    default:
        return {};
    }
}

ProtocolDecoder::ProtocolDecoder(int protocolId) : m_protocolId(protocolId) {}

void ProtocolDecoder::reset() {
    m_buf.clear();
    m_accumPolar.clear();
    m_lastAngle = -1.0f;
}

void ProtocolDecoder::setProtocol(int protocolId) {
    if (m_protocolId != protocolId) {
        m_protocolId = protocolId;
        reset();
    }
}

bool ProtocolDecoder::decodeLengthPrefixedFrame(const uint8_t* payload, size_t len,
                                                int rotateDeg, bool flipX, bool flipY,
                                                std::vector<Point>& outPoints) {
    if (len < 4) return false;
    std::vector<uint8_t> frame(payload, payload + len);
    outPoints = ParseFrame(m_protocolId, frame, rotateDeg, flipX, flipY);
    return true;
}

bool ProtocolDecoder::decodeSickColaA(const std::string& asciiFrame,
                                      int rotateDeg, bool flipX, bool flipY,
                                      std::vector<Point>& outPoints) {
    // 典型格式：sSN LMDscandata ... DIST1 <scaleHex> <offsetHex> <startAngleHex> <stepHex> <countHex> <d0> <d1> ...
    std::istringstream iss(asciiFrame);
    std::vector<std::string> tokens;
    std::string tok;
    while (iss >> tok) tokens.push_back(tok);

    size_t distIdx = tokens.size();
    for (size_t i = 0; i < tokens.size(); ++i) {
        if (tokens[i] == "DIST1") {
            distIdx = i;
            break;
        }
    }
    if (distIdx + 6 >= tokens.size()) return false;

    bool ok1 = false, ok2 = false, ok3 = false, ok4 = false, ok5 = false;
    float scale = hexBitsToFloat(parseHexU32(tokens[distIdx + 1], ok1));
    float offset = hexBitsToFloat(parseHexU32(tokens[distIdx + 2], ok2));
    int32_t startAngleRaw = static_cast<int32_t>(parseHexU32(tokens[distIdx + 3], ok3));
    uint32_t stepRaw = parseHexU32(tokens[distIdx + 4], ok4);
    uint32_t count = parseHexU32(tokens[distIdx + 5], ok5);
    if (!ok1 || !ok2 || !ok3 || !ok4 || !ok5 || count == 0 || count > 8192) return false;
    if (scale <= 0.0f) scale = 1.0f;

    float startDeg = static_cast<float>(startAngleRaw) / 10000.0f;
    float stepDeg = static_cast<float>(stepRaw) / 10000.0f;

    outPoints.clear();
    outPoints.reserve(count);
    size_t dataStart = distIdx + 6;
    for (uint32_t i = 0; i < count && dataStart + i < tokens.size(); ++i) {
        bool okD = false;
        uint32_t rawDist = parseHexU32(tokens[dataStart + i], okD);
        if (!okD || rawDist == 0) continue;
        float distMm = static_cast<float>(rawDist) * scale + offset;
        if (distMm <= 1.0f) continue;
        float angleDeg = startDeg + static_cast<float>(i) * stepDeg;
        outPoints.push_back(polarToPoint(angleDeg, distMm, rotateDeg, flipX, flipY));
    }
    return !outPoints.empty();
}

bool ProtocolDecoder::decodeHokuyoScip2(const std::string& scipBlock,
                                        int rotateDeg, bool flipX, bool flipY,
                                        std::vector<Point>& outPoints) {
    std::vector<std::string> lines;
    std::istringstream iss(scipBlock);
    std::string line;
    while (std::getline(iss, line)) {
        if (!line.empty() && line.back() == '\r') line.pop_back();
        if (!line.empty()) lines.push_back(line);
    }
    // 至少包含: 回显命令行、状态行(99b)、时间戳行、至少 1 行编码数据
    if (lines.size() < 4) return false;
    if (lines[0].rfind("MD", 0) != 0 && lines[0].rfind("GD", 0) != 0) return false;
    if (lines[1].rfind("99", 0) != 0 && lines[1].rfind("00", 0) != 0) return false;

    int startStep = 0;
    if (lines[0].size() >= 6) {
        startStep = ToInt(lines[0].substr(2, 4), 0);
    }

    // 拼接数据行（每行去掉最后 1 字节校验和）
    std::string encoded;
    encoded.reserve(4096);
    for (size_t i = 3; i < lines.size(); ++i) {
        if (lines[i].size() < 2) continue;
        encoded.append(lines[i].data(), lines[i].size() - 1);
    }
    if (encoded.size() < 3) return false;

    outPoints.clear();
    size_t sampleCount = encoded.size() / 3;
    outPoints.reserve(sampleCount);
    for (size_t i = 0; i < sampleCount; ++i) {
        int c0 = static_cast<unsigned char>(encoded[i * 3]) - 0x30;
        int c1 = static_cast<unsigned char>(encoded[i * 3 + 1]) - 0x30;
        int c2 = static_cast<unsigned char>(encoded[i * 3 + 2]) - 0x30;
        if (c0 < 0 || c1 < 0 || c2 < 0) continue;
        int distMm = ((c0 & 0x3F) << 12) | ((c1 & 0x3F) << 6) | (c2 & 0x3F);
        if (distMm < 20 || distMm > 60000) continue;
        // Hokuyo UST-10LX/20LX 标准步进：0.25°/step，中心步进 540 对应 0°（-135° ~ +135°）
        float angleDeg = -135.0f + static_cast<float>(startStep + static_cast<int>(i)) * 0.25f;
        outPoints.push_back(polarToPoint(angleDeg, static_cast<float>(distMm), rotateDeg, flipX, flipY));
    }
    return !outPoints.empty();
}

bool ProtocolDecoder::decodeJsonLine(const std::string& line,
                                     int rotateDeg, bool flipX, bool flipY,
                                     std::vector<Point>& outPoints) {
    std::vector<std::pair<float, float>> pairs;
    size_t polarPos = line.find("\"polar\"");
    if (polarPos != std::string::npos) {
        if (!extractJsonNumberPairs(line, polarPos, pairs)) return false;
        outPoints.clear();
        outPoints.reserve(pairs.size());
        for (const auto& pr : pairs) {
            if (pr.second <= 1.0f) continue;
            outPoints.push_back(polarToPoint(pr.first, pr.second, rotateDeg, flipX, flipY));
        }
        return !outPoints.empty();
    }

    size_t ptsPos = line.find("\"points\"");
    if (ptsPos != std::string::npos) {
        if (!extractJsonNumberPairs(line, ptsPos, pairs)) return false;
        outPoints.clear();
        outPoints.reserve(pairs.size());
        for (const auto& pr : pairs) {
            outPoints.push_back(cartesianTransform(pr.first, pr.second, rotateDeg, flipX, flipY));
        }
        return !outPoints.empty();
    }
    return false;
}

int ProtocolDecoder::feedRplidarStream(int rotateDeg, bool flipX, bool flipY,
                                       std::vector<Point>& latestPoints) {
    int frames = 0;
    // 跳过 7 字节响应描述符（0xA5 0x5A ...）
    if (m_buf.size() >= 7 && m_buf[0] == 0xA5 && m_buf[1] == 0x5A) {
        m_buf.erase(m_buf.begin(), m_buf.begin() + 7);
    }

    size_t pos = 0;
    while (pos + 5 <= m_buf.size()) {
        uint8_t b0 = m_buf[pos];
        uint8_t b1 = m_buf[pos + 1];
        bool sFlag = (b0 & 0x01) != 0;
        bool invSFlag = (b0 & 0x02) != 0;
        bool checkBit = (b1 & 0x01) != 0;
        if (sFlag == invSFlag || !checkBit) {
            ++pos;  // 重新对齐同步位
            continue;
        }

        uint8_t b2 = m_buf[pos + 2];
        uint8_t b3 = m_buf[pos + 3];
        uint8_t b4 = m_buf[pos + 4];
        uint16_t angleQ6 = static_cast<uint16_t>((b1 >> 1) | (static_cast<uint16_t>(b2) << 7));
        uint16_t distQ2 = static_cast<uint16_t>(b3 | (static_cast<uint16_t>(b4) << 8));
        float angleDeg = static_cast<float>(angleQ6) / 64.0f;
        float distMm = static_cast<float>(distQ2) / 4.0f;

        if ((sFlag || (m_lastAngle >= 0.0f && angleDeg + 180.0f < m_lastAngle)) &&
            !m_accumPolar.empty()) {
            latestPoints = convertPolarSamples(m_accumPolar, rotateDeg, flipX, flipY);
            m_accumPolar.clear();
            ++frames;
        }

        if (distMm > 1.0f && m_accumPolar.size() < 4096) {
            m_accumPolar.push_back({angleDeg, distMm});
        }
        m_lastAngle = angleDeg;
        pos += 5;
    }

    if (pos > 0) {
        m_buf.erase(m_buf.begin(), m_buf.begin() + static_cast<ptrdiff_t>(pos));
    }
    return frames;
}

int ProtocolDecoder::feedYdlidarStream(int rotateDeg, bool flipX, bool flipY,
                                       std::vector<Point>& latestPoints) {
    int frames = 0;
    size_t pos = 0;
    while (pos + 10 <= m_buf.size()) {
        if (!(m_buf[pos] == 0xAA && m_buf[pos + 1] == 0x55)) {
            ++pos;
            continue;
        }
        uint8_t ct = m_buf[pos + 2];
        uint8_t lsn = m_buf[pos + 3];
        size_t pktSize = 10 + static_cast<size_t>(lsn) * 2;
        if (pos + pktSize > m_buf.size()) break;  // 等待后续字节

        uint16_t fsa = static_cast<uint16_t>(m_buf[pos + 4] | (static_cast<uint16_t>(m_buf[pos + 5]) << 8));
        uint16_t lsa = static_cast<uint16_t>(m_buf[pos + 6] | (static_cast<uint16_t>(m_buf[pos + 7]) << 8));
        float startAngle = static_cast<float>(fsa >> 1) / 64.0f;
        float endAngle = static_cast<float>(lsa >> 1) / 64.0f;
        float diffAngle = endAngle - startAngle;
        if (diffAngle < 0.0f) diffAngle += 360.0f;

        bool isNewFrame = (ct & 0x01) != 0;
        if (isNewFrame && !m_accumPolar.empty()) {
            latestPoints = convertPolarSamples(m_accumPolar, rotateDeg, flipX, flipY);
            m_accumPolar.clear();
            ++frames;
        }

        for (uint8_t i = 0; i < lsn; ++i) {
            size_t off = pos + 10 + static_cast<size_t>(i) * 2;
            uint16_t rawDist = static_cast<uint16_t>(m_buf[off] | (static_cast<uint16_t>(m_buf[off + 1]) << 8));
            float distMm = static_cast<float>(rawDist) / 4.0f;
            float angleDeg = startAngle;
            if (lsn > 1) {
                angleDeg += diffAngle * static_cast<float>(i) / static_cast<float>(lsn - 1);
            }
            if (angleDeg >= 360.0f) angleDeg -= 360.0f;
            if (distMm > 1.0f && m_accumPolar.size() < 4096) {
                m_accumPolar.push_back({angleDeg, distMm});
            }
        }
        pos += pktSize;
    }

    if (pos > 0) {
        m_buf.erase(m_buf.begin(), m_buf.begin() + static_cast<ptrdiff_t>(pos));
    }
    return frames;
}

int ProtocolDecoder::feedStream(const uint8_t* data, size_t len,
                                int rotateDeg, bool flipX, bool flipY,
                                std::vector<Point>& latestPoints) {
    if (!data || len == 0) return 0;
    // 防止异常噪声导致缓冲无限膨胀
    if (m_buf.size() > 256 * 1024) m_buf.clear();
    m_buf.insert(m_buf.end(), data, data + len);

    int frames = 0;

    if (m_protocolId == RadarProtocol::SlamtecRplidar) {
        return feedRplidarStream(rotateDeg, flipX, flipY, latestPoints);
    }
    if (m_protocolId == RadarProtocol::Ydlidar) {
        return feedYdlidarStream(rotateDeg, flipX, flipY, latestPoints);
    }

    if (m_protocolId == RadarProtocol::SickColaA ||
        (m_protocolId == RadarProtocol::Sdkeli && !m_buf.empty() && m_buf[0] == 0x02)) {
        while (true) {
            auto stx = std::find(m_buf.begin(), m_buf.end(), static_cast<uint8_t>(0x02));
            if (stx == m_buf.end()) { m_buf.clear(); break; }
            if (stx != m_buf.begin()) m_buf.erase(m_buf.begin(), stx);
            auto etx = std::find(m_buf.begin() + 1, m_buf.end(), static_cast<uint8_t>(0x03));
            if (etx == m_buf.end()) break;
            std::string body(reinterpret_cast<const char*>(m_buf.data() + 1),
                             static_cast<size_t>(etx - (m_buf.begin() + 1)));
            m_buf.erase(m_buf.begin(), etx + 1);
            std::vector<Point> pts;
            if (decodeSickColaA(body, rotateDeg, flipX, flipY, pts)) {
                latestPoints = std::move(pts);
                ++frames;
            }
        }
        return frames;
    }

    if (m_protocolId == RadarProtocol::HokuyoScip2) {
        while (true) {
            std::string view(reinterpret_cast<const char*>(m_buf.data()), m_buf.size());
            size_t endPos = view.find("\n\n");
            size_t termLen = 2;
            if (endPos == std::string::npos) {
                endPos = view.find("\r\n\r\n");
                termLen = 4;
            }
            if (endPos == std::string::npos) break;
            std::string block = view.substr(0, endPos);
            m_buf.erase(m_buf.begin(), m_buf.begin() + static_cast<ptrdiff_t>(endPos + termLen));
            std::vector<Point> pts;
            if (decodeHokuyoScip2(block, rotateDeg, flipX, flipY, pts)) {
                latestPoints = std::move(pts);
                ++frames;
            }
        }
        return frames;
    }

    if (m_protocolId == RadarProtocol::JsonLines) {
        while (true) {
            auto nl = std::find(m_buf.begin(), m_buf.end(), static_cast<uint8_t>('\n'));
            if (nl == m_buf.end()) break;
            std::string line(reinterpret_cast<const char*>(m_buf.data()),
                             static_cast<size_t>(nl - m_buf.begin()));
            m_buf.erase(m_buf.begin(), nl + 1);
            std::vector<Point> pts;
            if (decodeJsonLine(line, rotateDeg, flipX, flipY, pts)) {
                latestPoints = std::move(pts);
                ++frames;
            }
        }
        return frames;
    }

    // 默认 Litra / SDKELI 4 字节小端长度前缀二进制帧
    while (m_buf.size() >= 4) {
        int32_t frameLen = 0;
        std::memcpy(&frameLen, m_buf.data(), 4);
        if (frameLen <= 0 || frameLen > 64 * 1024) {
            m_buf.clear();
            break;
        }
        if (m_buf.size() < 4 + static_cast<size_t>(frameLen)) break;

        std::vector<Point> pts;
        if (decodeLengthPrefixedFrame(m_buf.data() + 4, static_cast<size_t>(frameLen),
                                      rotateDeg, flipX, flipY, pts)) {
            latestPoints = std::move(pts);
            ++frames;
        }
        m_buf.erase(m_buf.begin(), m_buf.begin() + 4 + frameLen);
    }
    return frames;
}

bool ProtocolDecoder::decodeDatagram(const uint8_t* data, size_t len,
                                     int rotateDeg, bool flipX, bool flipY,
                                     std::vector<Point>& outPoints) {
    if (!data || len < 4) return false;

    // 1) JSON UDP 数据报
    if (data[0] == '{') {
        std::string line(reinterpret_cast<const char*>(data), len);
        return decodeJsonLine(line, rotateDeg, flipX, flipY, outPoints);
    }

    // 2) SICK CoLa-A UDP 数据报
    if (data[0] == 0x02) {
        size_t end = len;
        for (size_t i = 1; i < len; ++i) {
            if (data[i] == 0x03) { end = i; break; }
        }
        std::string ascii(reinterpret_cast<const char*>(data + 1), end - 1);
        return decodeSickColaA(ascii, rotateDeg, flipX, flipY, outPoints);
    }

    // 3) Pavo UDP 包（每块 0xFF 0xEE + uint16 azimuth*0.01° + N*(uint16 dist*2mm + uint8 intensity)）
    if (len >= 6 && data[0] == 0xFF && data[1] == 0xEE) {
        outPoints.clear();
        size_t pos = 0;
        while (pos + 4 <= len) {
            if (data[pos] != 0xFF || data[pos + 1] != 0xEE) break;
            uint16_t azRaw = static_cast<uint16_t>(data[pos + 2] | (static_cast<uint16_t>(data[pos + 3]) << 8));
            float baseAngle = static_cast<float>(azRaw) * 0.01f;
            pos += 4;
            // 每块读取到下一个 0xFFEE 或末尾（每点 3 字节: uint16 dist*2mm + uint8 refl）
            int idx = 0;
            while (pos + 3 <= len && !(data[pos] == 0xFF && data[pos + 1] == 0xEE)) {
                uint16_t dRaw = static_cast<uint16_t>(data[pos] | (static_cast<uint16_t>(data[pos + 1]) << 8));
                float distMm = static_cast<float>(dRaw) * 2.0f;
                float angleDeg = baseAngle + static_cast<float>(idx) * 0.16f;
                if (distMm > 1.0f) {
                    outPoints.push_back(polarToPoint(angleDeg, distMm, rotateDeg, flipX, flipY));
                }
                pos += 3;
                ++idx;
            }
        }
        return !outPoints.empty();
    }

    // 4) 通用二进制极坐标 UDP 包（4 字节点计数 + N*(uint16 角度*0.01° + uint16 距离 mm)）
    return decodeLengthPrefixedFrame(data, len, rotateDeg, flipX, flipY, outPoints);
}

std::vector<Point> GenerateSimulatedScan(double timeSec, int rotateDeg, bool flipX, bool flipY) {
    std::vector<Point> pts;
    pts.reserve(760);

    // 1) 模拟 360° 空间轮廓（带轻微建筑墙面几何特征）
    constexpr float kRoomRadius = 240.0f;
    for (int step = 0; step < 720; ++step) {
        float a = static_cast<float>(step) * 0.5f;
        double rad = static_cast<double>(a) * kPi / 180.0;
        float dist = kRoomRadius +
                     static_cast<float>(7.0 * std::sin(rad * 4.0)) +
                     static_cast<float>(2.5 * std::sin(rad * 11.0 + timeSec * 0.4));
        pts.push_back(polarToPoint(a, dist, rotateDeg, flipX, flipY));
    }

    // 2) 三个平滑移动的互动目标弧段
    for (int i = 0; i < 3; ++i) {
        double speed = 10.0 + i * 5.5;
        double center = std::fmod(45.0 + i * 115.0 + timeSec * speed, 360.0);
        double radius = 92.0 + i * 44.0 + 20.0 * std::sin(timeSec * 0.9 + i * 1.4);
        constexpr double span = 3.0;
        constexpr int count = 11;
        for (int k = 0; k < count; ++k) {
            double off = -span * 0.5 + span * static_cast<double>(k) / (count - 1);
            double ang = std::fmod(center + off + 360.0, 360.0);
            double d = radius + 2.5 * std::sin(k * 1.1 + timeSec);
            pts.push_back(polarToPoint(static_cast<float>(ang), static_cast<float>(d),
                                       rotateDeg, flipX, flipY));
        }
    }
    return pts;
}

}  // namespace plutoradar
