#pragma once

#include "common.h"
#include "config.h"

PointF PolarToCartesian(float angleDeg, float distance, int rotateDeg, bool flipX, bool flipY);

std::vector<Point> ParseFrame(const std::vector<uint8_t>& frame, int rotateDeg, bool flipX, bool flipY);

Grid RectGrid(const Rect& rect, int n = 5);

Grid RadarGridFromPoints(const std::vector<Point>& points, int n);

void GridUVAt(const Grid& g, int rows, int cols, float u, float v, PointF& out);

bool CorrectMatrix(const PointF& input, const Grid& radar, int radarRows, int radarCols,
                   const Grid& desktop, int desktopRows, int desktopCols, PointF& output);

bool IsExcluded(const Point& p, const std::vector<Point>& excludes, int radius);

std::vector<uint8_t> PackPoints(const std::vector<Point>& points);
