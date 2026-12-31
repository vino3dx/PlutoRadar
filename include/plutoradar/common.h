#pragma once

#ifndef WIN32_LEAN_AND_MEAN
#define WIN32_LEAN_AND_MEAN
#endif
#ifndef NOMINMAX
#define NOMINMAX
#endif

#include <winsock2.h>
#include <ws2tcpip.h>
#include <windows.h>

#include <algorithm>
#include <cmath>
#include <cstdint>
#include <cstdio>
#include <cstdlib>
#include <string>
#include <vector>

namespace plutoradar {

struct Point {
    int x = 0;
    int y = 0;

    Point() = default;
    Point(int x_, int y_) : x(x_), y(y_) {}

    bool empty() const { return x == 0 && y == 0; }
    bool operator==(const Point& o) const { return x == o.x && y == o.y; }
    bool operator!=(const Point& o) const { return !(*this == o); }
};

struct PointF {
    float x = 0.0f;
    float y = 0.0f;

    PointF() = default;
    PointF(float x_, float y_) : x(x_), y(y_) {}
};

using Grid = std::vector<PointF>;

inline Grid MakeGrid(int rows, int cols) {
    return Grid(static_cast<size_t>(rows) * static_cast<size_t>(cols));
}

inline PointF& At(Grid& g, int /*rows*/, int cols, int i, int j) {
    return g[static_cast<size_t>(i) * static_cast<size_t>(cols) + static_cast<size_t>(j)];
}

inline const PointF& At(const Grid& g, int /*rows*/, int cols, int i, int j) {
    return g[static_cast<size_t>(i) * static_cast<size_t>(cols) + static_cast<size_t>(j)];
}

inline std::wstring ToWide(const std::string& s) {
    if (s.empty()) return std::wstring();
    int n = MultiByteToWideChar(CP_UTF8, 0, s.data(), static_cast<int>(s.size()), nullptr, 0);
    if (n <= 0) return std::wstring();
    std::wstring out(static_cast<size_t>(n), L'\0');
    MultiByteToWideChar(CP_UTF8, 0, s.data(), static_cast<int>(s.size()), out.data(), n);
    return out;
}

inline std::string ToUtf8(const std::wstring& s) {
    if (s.empty()) return std::string();
    int n = WideCharToMultiByte(CP_UTF8, 0, s.data(), static_cast<int>(s.size()),
                                nullptr, 0, nullptr, nullptr);
    if (n <= 0) return std::string();
    std::string out(static_cast<size_t>(n), '\0');
    WideCharToMultiByte(CP_UTF8, 0, s.data(), static_cast<int>(s.size()),
                        out.data(), n, nullptr, nullptr);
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
    return (end == t.c_str() || *end != '\0') ? fallback : static_cast<int>(v);
}

inline bool TryParseInt(const std::string& s, int& out) {
    std::string t = Trim(s);
    if (t.empty()) return false;
    char* end = nullptr;
    long v = std::strtol(t.c_str(), &end, 10);
    if (end == t.c_str() || *end != '\0') return false;
    out = static_cast<int>(v);
    return true;
}

inline bool IsValidIp(const std::string& s) {
    std::string t = Trim(s);
    in_addr addr{};
    if (inet_pton(AF_INET, t.c_str(), &addr) != 1) return false;
    int dots = 0;
    for (char c : t) {
        if (c == '.') ++dots;
        else if (c < '0' || c > '9') return false;
    }
    return dots == 3;
}

inline std::wstring GetExeDir() {
    wchar_t path[MAX_PATH] = {};
    DWORD len = GetModuleFileNameW(nullptr, path, MAX_PATH);
    if (len == 0 || len >= MAX_PATH) return L".";
    std::wstring s(path, len);
    size_t pos = s.find_last_of(L"\\/");
    return pos == std::wstring::npos ? L"." : s.substr(0, pos);
}

}  // namespace plutoradar
