#pragma once

#include "plutoradar/common.h"
#include "plutoradar/config.h"

#include <array>

namespace plutoradar {

struct GeoLocation {
    double lat = 0.0;
    double lng = 0.0;
};

PointF PolarToCartesian(float angleDeg, float distance, int rotateDeg, bool flipX, bool flipY);

// 雷达私有帧解析（mode: 1=Litra, 2=SDKELI；拿到厂商协议后可按 mode 分流适配）
std::vector<Point> ParseFrame(int mode, const std::vector<uint8_t>& frame,
                              int rotateDeg, bool flipX, bool flipY);

// 由桌面交互区域生成 n×n 均匀网格
Grid RectGrid(const Rect& rect, int n = 5);

// 由四个角点（左上、右上、右下、左下）生成 n×n 双线性网格
Grid QuadGrid(const std::array<PointF, 4>& quad, int n = 2);

// 由点云包围盒生成 n×n 网格
Grid RadarGridFromPoints(const std::vector<Point>& points, int n = 5);

// 任意尺寸网格上的归一化双线性采样 (u, v in [0, 1])
void GridUVAt(const Grid& g, int rows, int cols, float u, float v, PointF& out);

// 将雷达坐标系下的点按精确逆双线性网格映射到桌面坐标系（支持雷达/桌面网格尺寸不同）
bool CorrectMatrix(const PointF& input, const Grid& radar, int radarRows, int radarCols,
                   const Grid& desktop, int desktopRows, int desktopCols, PointF& output);

// 四象限分三角形仿射标定映射
PointF CorrectPoint(const PointF& input,
                    const std::array<PointF, 4>& srcPolygon, const PointF& srcCenter,
                    const std::array<PointF, 4>& dstPolygon, const PointF& dstCenter);

// 求两条线段交点
bool GetIntersection(PointF& intersection,
                     const PointF& line1Start, const PointF& line1End,
                     const PointF& line2Start, const PointF& line2End);

// 射线法判断点是否在多边形内
bool IsInPolygon(const PointF& pt, const std::vector<PointF>& polygon);
bool IsPointInPolygonGeo(const GeoLocation& pt, const std::vector<GeoLocation>& polygon);

// 欧氏距离与线段比例映射
float CalcDistance(const PointF& a, const PointF& b);
PointF CalcIntersectionPosition(const PointF& srcPos,
                                const PointF& srcStart, const PointF& srcEnd,
                                const PointF& dstStart, const PointF& dstEnd);

// 判断点是否在排除半径内
bool IsExcluded(const Point& p, const std::vector<Point>& excludes, int radius = 30);

// UDP 广播坐标打包：2 字节点数 + N * (int32 X, int32 Y)，最多 64 点
std::vector<uint8_t> PackPoints(const std::vector<Point>& points);

}  // namespace plutoradar
