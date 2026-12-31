#include "plutoradar/matrix.h"

#include <cstring>
#include <fstream>
#include <iterator>

namespace plutoradar {

static std::vector<uint8_t> readAll(const std::string& path) {
    std::ifstream f(path, std::ios::binary);
    if (!f) return std::vector<uint8_t>();
    return std::vector<uint8_t>((std::istreambuf_iterator<char>(f)), std::istreambuf_iterator<char>());
}

static void put32(std::vector<uint8_t>& b, int32_t v) {
    uint8_t tmp[4];
    std::memcpy(tmp, &v, 4);
    b.insert(b.end(), tmp, tmp + 4);
}

static int32_t get32(const std::vector<uint8_t>& b, size_t& p) {
    int32_t v = 0;
    if (p + 4 <= b.size()) std::memcpy(&v, b.data() + p, 4);
    p += 4;
    return v;
}

static bool isLikelyCoord(float v) {
    if (!std::isfinite(v)) return false;
    if (!(std::fabs(v) > 1.0f && std::fabs(v) < 100000.0f)) return false;
    return std::fabs(v - std::round(v)) < 0.001f;
}

static std::string findIpKey(const std::vector<uint8_t>& b) {
    std::string s(reinterpret_cast<const char*>(b.data()), b.size());
    std::string best;
    size_t p = 0;
    while (p < s.size()) {
        size_t e = s.find_first_not_of("0123456789.", p);
        if (e == std::string::npos) e = s.size();
        if (e - p >= 7) {
            std::string candidate = s.substr(p, e - p);
            if (IsValidIp(candidate) && candidate.size() > best.size()) best = candidate;
        }
        p = e + 1;
    }
    return best;
}

static bool loadLegacy(const std::vector<uint8_t>& b, MatrixMap& matrices, std::string& err) {
    const char marker[] = "System.Drawing.PointF[,]";
    std::string s(reinterpret_cast<const char*>(b.data()), b.size());
    size_t start = s.find(marker);
    if (start == std::string::npos) { err = "未找到 PointF[,] 标定数据标记"; return false; }

    std::vector<float> values;
    for (size_t p = start + sizeof(marker) - 1; p + 4 <= b.size(); ++p) {
        float v = 0.0f;
        std::memcpy(&v, b.data() + p, 4);
        if (isLikelyCoord(v)) values.push_back(v);
    }
    if (values.size() < 8) { err = "未提取到有效标定点"; return false; }

    size_t pairs = values.size() / 2;
    int n = static_cast<int>(std::sqrt(static_cast<double>(pairs)));
    if (n < 2 || static_cast<size_t>(n) * static_cast<size_t>(n) != pairs) {
        pairs = 4;
        n = 2;
    }
    SaveData data;
    data.rows = data.cols = n;
    data.radar = MakeGrid(n, n);
    for (int i = 0; i < n * n; ++i) {
        At(data.radar, n, n, i / n, i % n) = PointF(values[static_cast<size_t>(i) * 2],
                                                    values[static_cast<size_t>(i) * 2 + 1]);
    }

    std::string key = findIpKey(b);
    if (key.empty()) { err = "未找到雷达 IP 键"; return false; }
    matrices[key] = std::move(data);
    return true;
}

bool LoadMatrices(const std::string& path, MatrixMap& matrices, std::string& err) {
    matrices.clear();
    std::vector<uint8_t> b = readAll(path);
    if (b.size() < 8) { err = "文件为空或不存在"; return false; }

    if (b.size() >= 4 && std::memcmp(b.data(), "MZMX", 4) == 0) {
        size_t p = 4;
        int32_t version = get32(b, p);
        if (version != 1) { err = "未知矩阵格式版本"; return false; }
        int32_t count = get32(b, p);
        if (count < 0 || count > 1024) { err = "矩阵条目数量异常"; return false; }
        for (int k = 0; k < count && p < b.size(); ++k) {
            int32_t keyLen = get32(b, p);
            if (keyLen < 0 || static_cast<size_t>(keyLen) > b.size() - p) break;
            std::string key(reinterpret_cast<const char*>(b.data() + p), static_cast<size_t>(keyLen));
            p += static_cast<size_t>(keyLen);

            SaveData data;
            data.rows = get32(b, p);
            data.cols = get32(b, p);
            if (data.rows < 2 || data.cols < 2 || data.rows > 256 || data.cols > 256) break;
            data.radar = MakeGrid(data.rows, data.cols);
            for (size_t i = 0; i < data.radar.size() && p + 8 <= b.size(); ++i) {
                float x = 0.0f, y = 0.0f;
                std::memcpy(&x, b.data() + p, 4);
                std::memcpy(&y, b.data() + p + 4, 4);
                p += 8;
                data.radar[i] = PointF(x, y);
            }
            int32_t exCount = get32(b, p);
            if (exCount < 0 || exCount > 100000) break;
            for (int i = 0; i < exCount && p + 8 <= b.size(); ++i) {
                int32_t x = get32(b, p);
                int32_t y = get32(b, p);
                data.exclude.emplace_back(x, y);
            }
            matrices[key] = std::move(data);
        }
        return true;
    }
    return loadLegacy(b, matrices, err);
}

bool SaveMatrices(const std::string& path, const MatrixMap& matrices) {
    std::vector<uint8_t> b;
    b.push_back('M'); b.push_back('Z'); b.push_back('M'); b.push_back('X');
    put32(b, 1);
    put32(b, static_cast<int32_t>(matrices.size()));
    for (const auto& kv : matrices) {
        const SaveData& d = kv.second;
        put32(b, static_cast<int32_t>(kv.first.size()));
        b.insert(b.end(), kv.first.begin(), kv.first.end());
        put32(b, d.rows);
        put32(b, d.cols);
        for (const PointF& p : d.radar) {
            uint8_t tmp[8];
            std::memcpy(tmp, &p.x, 4);
            std::memcpy(tmp + 4, &p.y, 4);
            b.insert(b.end(), tmp, tmp + 8);
        }
        put32(b, static_cast<int32_t>(d.exclude.size()));
        for (const Point& p : d.exclude) {
            put32(b, p.x);
            put32(b, p.y);
        }
    }
    std::ofstream f(path, std::ios::binary | std::ios::trunc);
    if (!f) return false;
    f.write(reinterpret_cast<const char*>(b.data()), static_cast<std::streamsize>(b.size()));
    return f.good();
}

}  // namespace plutoradar
