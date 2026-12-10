#pragma once

#include <windows.h>

#include <algorithm>
#include <cmath>
#include <cstdint>
#include <cstdio>
#include <cstdlib>
#include <string>
#include <vector>

struct Point {
    int x = 0;
    int y = 0;
    Point() = default;
    Point(int x_, int y_) : x(x_), y(y_) {}
    bool empty() const { return x == 0 && y == 0; }
};

struct PointF {
    float x = 0.0f;
    float y = 0.0f;
    PointF() = default;
    PointF(float x_, float y_) : x(x_), y(y_) {}
};

using Grid = std::vector<PointF>;

inline Grid MakeGrid(int rows, int cols) { return Grid(static_cast<size_t>(rows) * cols); }
inline PointF& At(Grid& g, int rows, int cols, int i, int j) { return g[static_cast<size_t>(i) * cols + j]; }
inline const PointF& At(const Grid& g, int rows, int cols, int i, int j) { return g[static_cast<size_t>(i) * cols + j]; }

inline std::wstring ToWide(const std::string& s) {
    if (s.empty()) return std::wstring();
    int n = MultiByteToWideChar(CP_UTF8, 0, s.data(), static_cast<int>(s.size()), nullptr, 0);
    std::wstring out(static_cast<size_t>(n), L'\0');
    MultiByteToWideChar(CP_UTF8, 0, s.data(), static_cast<int>(s.size()), out.data(), n);
    return out;
}

inline std::string ToUtf8(const std::wstring& s) {
    if (s.empty()) return std::string();
    int n = WideCharToMultiByte(CP_UTF8, 0, s.data(), static_cast<int>(s.size()), nullptr, 0, nullptr, nullptr);
    std::string out(static_cast<size_t>(n), '\0');
    WideCharToMultiByte(CP_UTF8, 0, s.data(), static_cast<int>(s.size()), out.data(), n, nullptr, nullptr);
    return out;
}

inline std::string Trim(const std::string& s) {
    size_t a = s.find_first_not_of(" \t\r\n");
    if (a == std::string::npos) return std::string();
    size_t b = s.find_last_not_of(" \t\r\n");
    return s.substr(a, b - a + 1);
}

inline int ToInt(const std::string& s, int fallback = 0) {
    std::string t = Trim(s);
    if (t.empty()) return fallback;
    char* end = nullptr;
    long v = std::strtol(t.c_str(), &end, 10);
    return end == t.c_str() ? fallback : static_cast<int>(v);
}

inline bool IsValidIp(const std::string& s) {
    int a, b, c, d;
    char extra = 0;
    if (std::sscanf(s.c_str(), "%d.%d.%d.%d%c", &a, &b, &c, &d, &extra) != 4) return false;
    if (extra) return false;
    auto ok = [](int v) { return v >= 0 && v <= 255; };
    return ok(a) && ok(b) && ok(c) && ok(d);
}
