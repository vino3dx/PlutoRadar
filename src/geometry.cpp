#include "plutoradar/geometry.h"

#include <cstring>

namespace plutoradar {

PointF PolarToCartesian(float angleDeg, float distance, int rotateDeg, bool flipX, bool flipY) {
    double rad = (static_cast<double>(angleDeg) + static_cast<double>(rotateDeg)) *
                 3.14159265358979323846 / 180.0;
    float x = static_cast<float>(distance * std::cos(rad));
    float y = static_cast<float>(distance * std::sin(rad));
    if (flipX) x = -x;
    if (flipY) y = -y;
    return PointF(x, y);
}

std::vector<Point> ParseFrame(int /*mode*/, const std::vector<uint8_t>& frame,
                              int rotateDeg, bool flipX, bool flipY) {
    std::vector<Point> out;
    if (frame.size() < 4) return out;

    int32_t count = 0;
    std::memcpy(&count, frame.data(), 4);
    const size_t maxPoints = (frame.size() - 4) / 4;
    if (count <= 0 || static_cast<size_t>(count) > maxPoints) {
        count = static_cast<int32_t>(maxPoints);
    }
    out.reserve(static_cast<size_t>(count));

    size_t off = 4;
    for (int32_t i = 0; i < count; ++i) {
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
    n = std::max(2, n);
    std::array<PointF, 4> quad = {
        PointF(static_cast<float>(rect.x), static_cast<float>(rect.y)),
        PointF(static_cast<float>(rect.x + rect.w), static_cast<float>(rect.y)),
        PointF(static_cast<float>(rect.x + rect.w), static_cast<float>(rect.y + rect.h)),
        PointF(static_cast<float>(rect.x), static_cast<float>(rect.y + rect.h)),
    };
    return QuadGrid(quad, n);
}

Grid QuadGrid(const std::array<PointF, 4>& quad, int n) {
    n = std::max(2, n);
    Grid g = MakeGrid(n, n);
    const PointF& tl = quad[0];
    const PointF& tr = quad[1];
    const PointF& br = quad[2];
    const PointF& bl = quad[3];
    for (int i = 0; i < n; ++i) {
        float v = static_cast<float>(i) / static_cast<float>(n - 1);
        for (int j = 0; j < n; ++j) {
            float u = static_cast<float>(j) / static_cast<float>(n - 1);
            float topX = tl.x + (tr.x - tl.x) * u;
            float topY = tl.y + (tr.y - tl.y) * u;
            float botX = bl.x + (br.x - bl.x) * u;
            float botY = bl.y + (br.y - bl.y) * u;
            At(g, n, n, i, j) = PointF(topX + (botX - topX) * v, topY + (botY - topY) * v);
        }
    }
    return g;
}

Grid RadarGridFromPoints(const std::vector<Point>& points, int n) {
    n = std::max(2, n);
    float minX = 1e30f, minY = 1e30f, maxX = -1e30f, maxY = -1e30f;
    for (const Point& p : points) {
        minX = std::min(minX, static_cast<float>(p.x));
        minY = std::min(minY, static_cast<float>(p.y));
        maxX = std::max(maxX, static_cast<float>(p.x));
        maxY = std::max(maxY, static_cast<float>(p.y));
    }
    if (minX >= maxX || minY >= maxY) {
        minX = minY = -1000.0f;
        maxX = maxY = 1000.0f;
    }
    std::array<PointF, 4> quad = {
        PointF(minX, minY),
        PointF(maxX, minY),
        PointF(maxX, maxY),
        PointF(minX, maxY),
    };
    return QuadGrid(quad, n);
}

void GridUVAt(const Grid& g, int rows, int cols, float u, float v, PointF& out) {
    u = std::max(0.0f, std::min(1.0f, u));
    v = std::max(0.0f, std::min(1.0f, v));
    float gx = u * static_cast<float>(cols - 1);
    float gy = v * static_cast<float>(rows - 1);
    int i = static_cast<int>(gy);
    int j = static_cast<int>(gx);
    float ty = gy - static_cast<float>(i);
    float tx = gx - static_cast<float>(j);
    if (i >= rows - 1) { i = rows - 2; ty = 1.0f; }
    if (j >= cols - 1) { j = cols - 2; tx = 1.0f; }

    const PointF& a = At(g, rows, cols, i, j);
    const PointF& b = At(g, rows, cols, i, j + 1);
    const PointF& c = At(g, rows, cols, i + 1, j + 1);
    const PointF& d = At(g, rows, cols, i + 1, j);
    out = PointF(
        (a.x * (1.0f - tx) + b.x * tx) * (1.0f - ty) + (d.x * (1.0f - tx) + c.x * tx) * ty,
        (a.y * (1.0f - tx) + b.y * tx) * (1.0f - ty) + (d.y * (1.0f - tx) + c.y * tx) * ty);
}

static bool Barycentric(const PointF& p1, const PointF& p2, const PointF& p3,
                        const PointF& p, float& w1, float& w2) {
    float denom = (p2.y - p3.y) * (p1.x - p3.x) + (p3.x - p2.x) * (p1.y - p3.y);
    if (std::fabs(denom) < 1e-6f) { w1 = w2 = 0.0f; return false; }
    w1 = ((p2.y - p3.y) * (p.x - p3.x) + (p3.x - p2.x) * (p.y - p3.y)) / denom;
    w2 = ((p3.y - p1.y) * (p.x - p3.x) + (p1.x - p3.x) * (p.y - p3.y)) / denom;
    float w3 = 1.0f - w1 - w2;
    constexpr float eps = -1e-4f;
    return w1 >= eps && w2 >= eps && w3 >= eps;
}

static bool CellUV(const PointF& a, const PointF& b, const PointF& c, const PointF& d,
                   const PointF& p, float& u, float& v) {
    // 1) 利用正确重心坐标初值定位点是否在四边形 (a=TL, b=TR, c=BR, d=BL) 内
    float w1 = 0.0f, w2 = 0.0f;
    float su = 0.0f, sv = 0.0f;
    int hit = 0;

    // 三角形 (a=(0,0), b=(1,0), c=(1,1)): u = w2 + w3 = 1 - w1, v = w3 = 1 - w1 - w2
    if (Barycentric(a, b, c, p, w1, w2)) {
        su += (1.0f - w1);
        sv += (1.0f - w1 - w2);
        ++hit;
    }
    // 三角形 (a=(0,0), d=(0,1), c=(1,1)): u = w3 = 1 - w1 - w2, v = w2 + w3 = 1 - w1
    if (Barycentric(a, d, c, p, w1, w2)) {
        su += (1.0f - w1 - w2);
        sv += (1.0f - w1);
        ++hit;
    }
    if (hit == 0) return false;

    u = su / static_cast<float>(hit);
    v = sv / static_cast<float>(hit);

    // 2) Newton-Raphson 精确逆双线性细化：解 P(u,v) = p
    float ru = u;
    float rv = v;
    for (int iter = 0; iter < 5; ++iter) {
        float px = (a.x * (1.0f - ru) + b.x * ru) * (1.0f - rv) +
                   (d.x * (1.0f - ru) + c.x * ru) * rv;
        float py = (a.y * (1.0f - ru) + b.y * ru) * (1.0f - rv) +
                   (d.y * (1.0f - ru) + c.y * ru) * rv;
        float ex = p.x - px;
        float ey = p.y - py;
        if (ex * ex + ey * ey < 1e-10f) break;

        float j11 = (b.x - a.x) * (1.0f - rv) + (c.x - d.x) * rv;
        float j12 = (d.x - a.x) * (1.0f - ru) + (c.x - b.x) * ru;
        float j21 = (b.y - a.y) * (1.0f - rv) + (c.y - d.y) * rv;
        float j22 = (d.y - a.y) * (1.0f - ru) + (c.y - b.y) * ru;
        float det = j11 * j22 - j12 * j21;
        if (std::fabs(det) < 1e-6f) break;

        float du = (ex * j22 - ey * j12) / det;
        float dv = (j11 * ey - j21 * ex) / det;
        ru += du;
        rv += dv;
    }

    if (ru >= -0.005f && ru <= 1.005f && rv >= -0.005f && rv <= 1.005f) {
        u = std::max(0.0f, std::min(1.0f, ru));
        v = std::max(0.0f, std::min(1.0f, rv));
        return true;
    }

    if (u >= -0.005f && u <= 1.005f && v >= -0.005f && v <= 1.005f) {
        u = std::max(0.0f, std::min(1.0f, u));
        v = std::max(0.0f, std::min(1.0f, v));
        return true;
    }
    return false;
}

bool CorrectMatrix(const PointF& input, const Grid& radar, int radarRows, int radarCols,
                   const Grid& desktop, int desktopRows, int desktopCols, PointF& output) {
    if (radarRows < 2 || radarCols < 2 || desktopRows < 2 || desktopCols < 2) return false;
    if (radar.size() < static_cast<size_t>(radarRows) * static_cast<size_t>(radarCols)) return false;
    if (desktop.size() < static_cast<size_t>(desktopRows) * static_cast<size_t>(desktopCols)) return false;

    for (int i = 0; i < radarRows - 1; ++i) {
        for (int j = 0; j < radarCols - 1; ++j) {
            const PointF& a = At(radar, radarRows, radarCols, i, j);
            const PointF& b = At(radar, radarRows, radarCols, i, j + 1);
            const PointF& c = At(radar, radarRows, radarCols, i + 1, j + 1);
            const PointF& d = At(radar, radarRows, radarCols, i + 1, j);

            float u = 0.0f, v = 0.0f;
            if (!CellUV(a, b, c, d, input, u, v)) continue;

            float gu = (static_cast<float>(j) + u) / static_cast<float>(radarCols - 1);
            float gv = (static_cast<float>(i) + v) / static_cast<float>(radarRows - 1);
            GridUVAt(desktop, desktopRows, desktopCols, gu, gv, output);
            return true;
        }
    }
    return false;
}

PointF CorrectPoint(const PointF& input,
                    const std::array<PointF, 4>& srcPolygon, const PointF& srcCenter,
                    const std::array<PointF, 4>& dstPolygon, const PointF& dstCenter) {
    for (int i = 0; i < 4; ++i) {
        const PointF& rs1 = srcPolygon[static_cast<size_t>(i)];
        const PointF& rs2 = srcPolygon[static_cast<size_t>((i + 1) % 4)];
        float w1 = 0.0f, w2 = 0.0f;
        if (!Barycentric(rs1, rs2, srcCenter, input, w1, w2)) continue;
        float w3 = 1.0f - w1 - w2;
        const PointF& ds1 = dstPolygon[static_cast<size_t>(i)];
        const PointF& ds2 = dstPolygon[static_cast<size_t>((i + 1) % 4)];
        return PointF(w1 * ds1.x + w2 * ds2.x + w3 * dstCenter.x,
                      w1 * ds1.y + w2 * ds2.y + w3 * dstCenter.y);
    }
    return input;
}

bool GetIntersection(PointF& intersection,
                     const PointF& line1Start, const PointF& line1End,
                     const PointF& line2Start, const PointF& line2End) {
    double x1 = line1Start.x, y1 = line1Start.y;
    double x2 = line1End.x, y2 = line1End.y;
    double x3 = line2Start.x, y3 = line2Start.y;
    double x4 = line2End.x, y4 = line2End.y;

    double denom = (x1 - x2) * (y3 - y4) - (y1 - y2) * (x3 - x4);
    if (std::fabs(denom) < 1e-9) return false;

    double t = ((x1 - x3) * (y3 - y4) - (y1 - y3) * (x3 - x4)) / denom;
    double u = -((x1 - x2) * (y1 - y3) - (y1 - y2) * (x1 - x3)) / denom;
    if (t < 0.0 || t > 1.0 || u < 0.0 || u > 1.0) return false;

    intersection = PointF(static_cast<float>(x1 + t * (x2 - x1)),
                          static_cast<float>(y1 + t * (y2 - y1)));
    return true;
}

bool IsInPolygon(const PointF& pt, const std::vector<PointF>& polygon) {
    if (polygon.size() < 3) return false;
    bool inside = false;
    size_t count = polygon.size();
    for (size_t i = 0, j = count - 1; i < count; j = i++) {
        const PointF& pi = polygon[i];
        const PointF& pj = polygon[j];
        if (((pi.y > pt.y) != (pj.y > pt.y)) &&
            (pt.x < (pj.x - pi.x) * (pt.y - pi.y) / (pj.y - pi.y) + pi.x)) {
            inside = !inside;
        }
    }
    return inside;
}

bool IsPointInPolygonGeo(const GeoLocation& pt, const std::vector<GeoLocation>& polygon) {
    if (polygon.size() < 3) return false;
    bool inside = false;
    size_t count = polygon.size();
    for (size_t i = 0, j = count - 1; i < count; j = i++) {
        const GeoLocation& pi = polygon[i];
        const GeoLocation& pj = polygon[j];
        if (((pi.lat > pt.lat) != (pj.lat > pt.lat)) &&
            (pt.lng < (pj.lng - pi.lng) * (pt.lat - pi.lat) / (pj.lat - pi.lat) + pi.lng)) {
            inside = !inside;
        }
    }
    return inside;
}

float CalcDistance(const PointF& a, const PointF& b) {
    float dx = b.x - a.x;
    float dy = b.y - a.y;
    return std::sqrt(dx * dx + dy * dy);
}

PointF CalcIntersectionPosition(const PointF& srcPos,
                                const PointF& srcStart, const PointF& srcEnd,
                                const PointF& dstStart, const PointF& dstEnd) {
    float srcLen = CalcDistance(srcStart, srcEnd);
    if (srcLen < 1e-6f) return dstStart;
    float t = CalcDistance(srcStart, srcPos) / srcLen;
    return PointF(dstStart.x + (dstEnd.x - dstStart.x) * t,
                  dstStart.y + (dstEnd.y - dstStart.y) * t);
}

bool IsExcluded(const Point& p, const std::vector<Point>& excludes, int radius) {
    float r2 = static_cast<float>(radius) * static_cast<float>(radius);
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

}  // namespace plutoradar
