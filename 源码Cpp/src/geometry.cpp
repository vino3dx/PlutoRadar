#include "geometry.h"

#include <cstring>

PointF PolarToCartesian(float angleDeg, float distance, int rotateDeg, bool flipX, bool flipY) {
    double rad = (angleDeg + static_cast<float>(rotateDeg)) * 3.14159265358979323846 / 180.0;
    float x = static_cast<float>(distance * std::cos(rad));
    float y = static_cast<float>(distance * std::sin(rad));
    if (flipX) x = -x;
    if (flipY) y = -y;
    return PointF(x, y);
}

std::vector<Point> ParseFrame(const std::vector<uint8_t>& frame, int rotateDeg, bool flipX, bool flipY) {
    std::vector<Point> out;
    if (frame.size() < 4) return out;

    int32_t count = 0;
    std::memcpy(&count, frame.data(), 4);
    const size_t maxPoints = (frame.size() - 4) / 4;
    if (count <= 0 || static_cast<size_t>(count) > maxPoints) count = static_cast<int>(maxPoints);
    out.reserve(static_cast<size_t>(count));

    size_t off = 4;
    for (int i = 0; i < count; ++i) {
        uint16_t angleRaw = 0;
        uint16_t distance = 0;
        std::memcpy(&angleRaw, frame.data() + off, 2);
        std::memcpy(&distance, frame.data() + off + 2, 2);
        off += 4;
        PointF p = PolarToCartesian(static_cast<float>(angleRaw) * 0.01f,
                                    static_cast<float>(distance), rotateDeg, flipX, flipY);
        out.emplace_back(static_cast<int>(std::lround(p.x)), static_cast<int>(std::lround(p.y)));
    }
    return out;
}

Grid RectGrid(const Rect& rect, int n) {
    Grid g = MakeGrid(n, n);
    for (int i = 0; i < n; ++i) {
        float v = i / static_cast<float>(n - 1);
        for (int j = 0; j < n; ++j) {
            float u = j / static_cast<float>(n - 1);
            float topX = static_cast<float>(rect.x + rect.w) * u + static_cast<float>(rect.x) * (1 - u);
            float topY = static_cast<float>(rect.y) * (1 - u);
            float botX = static_cast<float>(rect.x + rect.w) * u + static_cast<float>(rect.x) * (1 - u);
            float botY = static_cast<float>(rect.y + rect.h);
            At(g, n, n, i, j) = PointF(topX + (botX - topX) * v, topY + (botY - topY) * v);
        }
    }
    return g;
}

Grid RadarGridFromPoints(const std::vector<Point>& points, int n) {
    float minX = 1e30f, minY = 1e30f, maxX = -1e30f, maxY = -1e30f;
    for (const Point& p : points) {
        minX = std::min(minX, static_cast<float>(p.x));
        minY = std::min(minY, static_cast<float>(p.y));
        maxX = std::max(maxX, static_cast<float>(p.x));
        maxY = std::max(maxY, static_cast<float>(p.y));
    }
    if (minX > maxX || minY > maxY) {
        minX = minY = -1000.0f;
        maxX = maxY = 1000.0f;
    }
    Grid g = MakeGrid(n, n);
    for (int i = 0; i < n; ++i) {
        for (int j = 0; j < n; ++j) {
            At(g, n, n, i, j) = PointF(
                minX + (maxX - minX) * j / static_cast<float>(n - 1),
                minY + (maxY - minY) * i / static_cast<float>(n - 1));
        }
    }
    return g;
}

void GridUVAt(const Grid& g, int rows, int cols, float u, float v, PointF& out) {
    u = std::max(0.0f, std::min(0.999999f, u));
    v = std::max(0.0f, std::min(0.999999f, v));
    float gx = u * (cols - 1);
    float gy = v * (rows - 1);
    int i = static_cast<int>(gy);
    int j = static_cast<int>(gx);
    float ty = gy - i;
    float tx = gx - j;
    if (i >= rows - 1) { i = rows - 2; ty = 1.0f; }
    if (j >= cols - 1) { j = cols - 2; tx = 1.0f; }

    const PointF& a = At(g, rows, cols, i, j);
    const PointF& b = At(g, rows, cols, i, j + 1);
    const PointF& c = At(g, rows, cols, i + 1, j + 1);
    const PointF& d = At(g, rows, cols, i + 1, j);
    out = PointF(
        (a.x * (1 - tx) + b.x * tx) * (1 - ty) + (d.x * (1 - tx) + c.x * tx) * ty,
        (a.y * (1 - tx) + b.y * tx) * (1 - ty) + (d.y * (1 - tx) + c.y * tx) * ty);
}

static bool Barycentric(const PointF& p1, const PointF& p2, const PointF& p3,
                        const PointF& p, float& u, float& v) {
    float denom = (p2.y - p3.y) * (p1.x - p3.x) + (p3.x - p2.x) * (p1.y - p3.y);
    if (std::fabs(denom) < 1e-6f) { u = v = 0.0f; return false; }
    u = ((p2.y - p3.y) * (p.x - p3.x) + (p3.x - p2.x) * (p.y - p3.y)) / denom;
    v = ((p3.y - p1.y) * (p.x - p3.x) + (p1.x - p3.x) * (p.y - p3.y)) / denom;
    return u >= 0.0f && v >= 0.0f && u + v <= 1.0f;
}

static bool CellUV(const PointF& a, const PointF& b, const PointF& c, const PointF& d,
                   const PointF& p, float& u, float& v) {
    float tu = 0.0f, tv = 0.0f;
    float su = 0.0f, sv = 0.0f;
    int hit = 0;
    if (Barycentric(a, b, c, p, tu, tv)) { su += tu; sv += tv + tu; ++hit; }
    if (Barycentric(a, d, c, p, tu, tv)) { su += 1.0f - tu; sv += tv; ++hit; }
    if (hit == 0) return false;
    u = su / hit;
    v = sv / hit;
    return u >= -0.001f && u <= 1.001f && v >= -0.001f && v <= 1.001f;
}

bool CorrectMatrix(const PointF& input, const Grid& radar, int radarRows, int radarCols,
                   const Grid& desktop, int desktopRows, int desktopCols, PointF& output) {
    if (radar.size() < 4 || desktop.size() < 4) return false;

    for (int i = 0; i < radarRows - 1; ++i) {
        for (int j = 0; j < radarCols - 1; ++j) {
            const PointF& a = At(radar, radarRows, radarCols, i, j);
            const PointF& b = At(radar, radarRows, radarCols, i, j + 1);
            const PointF& c = At(radar, radarRows, radarCols, i + 1, j + 1);
            const PointF& d = At(radar, radarRows, radarCols, i + 1, j);

            float u = 0.0f, v = 0.0f;
            if (!CellUV(a, b, c, d, input, u, v)) continue;

            float gu = (j + u) / static_cast<float>(radarCols - 1);
            float gv = (i + v) / static_cast<float>(radarRows - 1);
            GridUVAt(desktop, desktopRows, desktopCols, gu, gv, output);
            return true;
        }
    }
    return false;
}

bool IsExcluded(const Point& p, const std::vector<Point>& excludes, int radius) {
    float r2 = static_cast<float>(radius) * radius;
    for (const Point& e : excludes) {
        float dx = static_cast<float>(e.x - p.x);
        float dy = static_cast<float>(e.y - p.y);
        if (dx * dx + dy * dy <= r2) return true;
    }
    return false;
}

std::vector<uint8_t> PackPoints(const std::vector<Point>& points) {
    size_t count = std::min<size_t>(points.size(), 64);
    std::vector<uint8_t> buf(2 + count * 8, 0);
    buf[0] = static_cast<uint8_t>(count & 0xFF);
    buf[1] = static_cast<uint8_t>((count >> 8) & 0xFF);
    for (size_t i = 0; i < count; ++i) {
        int32_t x = points[i].x;
        int32_t y = points[i].y;
        std::memcpy(buf.data() + 2 + i * 8, &x, 4);
        std::memcpy(buf.data() + 6 + i * 8, &y, 4);
    }
    return buf;
}
