using System;
using System.Collections.Generic;
using System.Drawing;

namespace 雷达引擎.Core
{
    /// <summary>
    /// 坐标标定与几何运算。
    /// 恢复依据：反编译得到的类 雷达引擎.Correction 的成员签名
    /// （CorrectMatrix / CorrectPoint / InPolygonCsharp / CalcDistance /
    ///  CalcIntersectionPosition / IsInPolygon / isPointInPolygon）。
    /// 说明：方法体已被加壳清除，这里按签名与雷达标定的通行算法重建。
    /// </summary>
    public class Correction
    {
        /// <summary>经纬度点（原实现中用于 isPointInPolygon 的重载）。</summary>
        public class location
        {
            public double lat;
            public double lng;
        }

        private PointF[] SingleRadarPolygon;
        private PointF[] SingleDesktopPolygon;
        private PointF[] ColumnsMarginPolygon;
        private PointF[] Triangle;

        public PointF[] RadarPolygon { get { return SingleRadarPolygon; } set { SingleRadarPolygon = value; } }
        public PointF[] DesktopPolygon { get { return SingleDesktopPolygon; } set { SingleDesktopPolygon = value; } }

        /// <summary>求两条线段交点。</summary>
        public static bool GetIntersection(out PointF Intersection, PointF lineFirstStar, PointF lineFirstEnd,
                                           PointF lineSecondStar, PointF lineSecondEnd)
        {
            Intersection = PointF.Empty;
            double x1 = lineFirstStar.X, y1 = lineFirstStar.Y;
            double x2 = lineFirstEnd.X, y2 = lineFirstEnd.Y;
            double x3 = lineSecondStar.X, y3 = lineSecondStar.Y;
            double x4 = lineSecondEnd.X, y4 = lineSecondEnd.Y;

            double denom = (x1 - x2) * (y3 - y4) - (y1 - y2) * (x3 - x4);
            if (Math.Abs(denom) < 1e-9)
            {
                return false;
            }

            double t = ((x1 - x3) * (y3 - y4) - (y1 - y3) * (x3 - x4)) / denom;
            double u = -((x1 - x2) * (y1 - y3) - (y1 - y2) * (x1 - x3)) / denom;
            if (t < 0 || t > 1 || u < 0 || u > 1)
            {
                return false;
            }

            Intersection = new PointF((float)(x1 + t * (x2 - x1)), (float)(y1 + t * (y2 - y1)));
            return true;
        }

        /// <summary>
        /// 网格映射：把 RadarMatrix 网格内的点按双线性插值映射到 DesktopMatrix 网格。
        /// RadarMatrix[i, j] 为雷达坐标系中的控制点，DesktopMatrix[i, j] 为对应的桌面坐标。
        /// </summary>
        public bool CorrectMatrix(PointF InputPonint, PointF[,] RadarMatrix, PointF[,] DesktopMatrix, out PointF OutPutPoint)
        {
            OutPutPoint = InputPonint;
            if (RadarMatrix == null || DesktopMatrix == null)
            {
                return false;
            }

            int rows = RadarMatrix.GetLength(0);
            int cols = RadarMatrix.GetLength(1);
            if (rows < 2 || cols < 2 || DesktopMatrix.GetLength(0) != rows || DesktopMatrix.GetLength(1) != cols)
            {
                return false;
            }

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < cols - 1; j++)
                {
                    PointF a = RadarMatrix[i, j];
                    PointF b = RadarMatrix[i, j + 1];
                    PointF c = RadarMatrix[i + 1, j + 1];
                    PointF d = RadarMatrix[i + 1, j];

                    float u, v;
                    if (!CellBilinear(a, b, c, d, InputPonint, out u, out v))
                    {
                        continue;
                    }

                    PointF da = DesktopMatrix[i, j];
                    PointF db = DesktopMatrix[i, j + 1];
                    PointF dc = DesktopMatrix[i + 1, j + 1];
                    PointF dd = DesktopMatrix[i + 1, j];

                    float top_x = da.X + (db.X - da.X) * u;
                    float top_y = da.Y + (db.Y - da.Y) * u;
                    float bot_x = dd.X + (dc.X - dd.X) * u;
                    float bot_y = dd.Y + (dc.Y - dd.Y) * u;

                    OutPutPoint = new PointF(top_x + (bot_x - top_x) * v, top_y + (bot_y - top_y) * v);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 在一个四边形（a=左上, b=右上, c=右下, d=左下）内求点的双线性参数。
        /// </summary>
        private static bool CellBilinear(PointF a, PointF b, PointF c, PointF d, PointF p, out float u, out float v)
        {
            // 用四边形两条对角三角形的重心坐标近似求解，足够用于标定网格。
            u = v = 0f;
            float su = 0f, sv = 0f;
            int hit = 0;

            float tu, tv;
            if (Barycentric(a, b, c, p, out tu, out tv))
            {
                su += tu; sv += tv + tu; hit++;
            }
            if (Barycentric(a, d, c, p, out tu, out tv))
            {
                su += 1f - tu; sv += tv; hit++;
            }
            if (hit == 0)
            {
                return false;
            }

            u = su / hit;
            v = sv / hit;
            return u >= -0.001f && u <= 1.001f && v >= -0.001f && v <= 1.001f;
        }

        private static bool Barycentric(PointF p1, PointF p2, PointF p3, PointF p, out float u, out float v)
        {
            float denom = (p2.Y - p3.Y) * (p1.X - p3.X) + (p3.X - p2.X) * (p1.Y - p3.Y);
            if (Math.Abs(denom) < 1e-6f)
            {
                u = v = 0f;
                return false;
            }

            u = ((p2.Y - p3.Y) * (p.X - p3.X) + (p3.X - p2.X) * (p.Y - p3.Y)) / denom;
            v = ((p3.Y - p1.Y) * (p.X - p3.X) + (p1.X - p3.X) * (p.Y - p3.Y)) / denom;
            float w = 1f - u - v;
            return u >= 0f && v >= 0f && w >= 0f;
        }

        /// <summary>
        /// 由 SrcPolygon（雷达四点）到 DstPolygon（屏幕四点）做分象限映射。
        /// 以各自中心点把四边形拆成 4 个三角形，逐三角形做仿射映射。
        /// </summary>
        public PointF CorrectPoint(PointF InputPonint, PointF[] SrcPolygon, PointF SrcPolygonCentre,
                                   PointF[] DstPolygon, PointF DstPolygonCentre)
        {
            if (SrcPolygon == null || DstPolygon == null || SrcPolygon.Length != 4 || DstPolygon.Length != 4)
            {
                return InputPonint;
            }

            int quadrant = -1;
            for (int i = 0; i < 4; i++)
            {
                PointF s1 = SrcPolygon[i];
                PointF s2 = SrcPolygon[(i + 1) % 4];
                if (Barycentric(s1, s2, SrcPolygonCentre, InputPonint, out _, out _))
                {
                    quadrant = i;
                    break;
                }
            }

            if (quadrant < 0)
            {
                return InputPonint;
            }

            PointF rs1 = SrcPolygon[quadrant];
            PointF rs2 = SrcPolygon[(quadrant + 1) % 4];
            PointF ds1 = DstPolygon[quadrant];
            PointF ds2 = DstPolygon[(quadrant + 1) % 4];

            float denom = (rs2.X - rs1.X) * (SrcPolygonCentre.Y - rs1.Y) - (SrcPolygonCentre.X - rs1.X) * (rs2.Y - rs1.Y);
            if (Math.Abs(denom) < 1e-6f)
            {
                return InputPonint;
            }

            float a = ((InputPonint.X - rs1.X) * (SrcPolygonCentre.Y - rs1.Y) - (SrcPolygonCentre.X - rs1.X) * (InputPonint.Y - rs1.Y)) / denom;
            float b = ((rs2.X - rs1.X) * (InputPonint.Y - rs1.Y) - (InputPonint.X - rs1.X) * (rs2.Y - rs1.Y)) / denom;
            float c = 1f - a - b;

            return new PointF(
                a * ds1.X + b * ds2.X + c * DstPolygonCentre.X,
                a * ds1.Y + b * ds2.Y + c * DstPolygonCentre.Y);
        }

        /// <summary>射线法判断点是否在多边形内。</summary>
        public bool InPolygonCsharp(PointF[] PolygonPoints, PointF InputPonint)
        {
            return IsInPolygon(InputPonint, PolygonPoints);
        }

        public static float CalcDistance(PointF StarPoint, PointF EndPoint)
        {
            float dx = EndPoint.X - StarPoint.X;
            float dy = EndPoint.Y - StarPoint.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>把线段上的一点按比例映射到目标线段上的对应位置。</summary>
        public static PointF CalcIntersectionPosition(PointF SrcPosition, PointF SrcSartPoint, PointF SrcEndPoint,
                                                     PointF DstSartPoint, PointF DstEndPoint)
        {
            float srcLen = CalcDistance(SrcSartPoint, SrcEndPoint);
            if (srcLen < 1e-6f)
            {
                return DstSartPoint;
            }

            float t = CalcDistance(SrcSartPoint, SrcPosition) / srcLen;
            return new PointF(
                DstSartPoint.X + (DstEndPoint.X - DstSartPoint.X) * t,
                DstSartPoint.Y + (DstEndPoint.Y - DstSartPoint.Y) * t);
        }

        public static bool IsInPolygon(PointF CheckPoint, PointF[] PolygonPoints)
        {
            if (PolygonPoints == null || PolygonPoints.Length < 3)
            {
                return false;
            }

            bool inside = false;
            int count = PolygonPoints.Length;
            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                PointF pi = PolygonPoints[i];
                PointF pj = PolygonPoints[j];
                if (((pi.Y > CheckPoint.Y) != (pj.Y > CheckPoint.Y)) &&
                    (CheckPoint.X < (pj.X - pi.X) * (CheckPoint.Y - pi.Y) / (pj.Y - pi.Y) + pi.X))
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        public static bool isPointInPolygon(location point, List<location> pts)
        {
            if (pts == null || pts.Count < 3)
            {
                return false;
            }

            bool inside = false;
            int count = pts.Count;
            for (int i = 0, j = count - 1; i < count; j = i++)
            {
                location pi = pts[i];
                location pj = pts[j];
                if (((pi.lat > point.lat) != (pj.lat > point.lat)) &&
                    (point.lng < (pj.lng - pi.lng) * (point.lat - pi.lat) / (pj.lat - pi.lat) + pi.lng))
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private bool issddf(PointF InputPonint, PointF[] Points)
        {
            return IsInPolygon(InputPonint, Points);
        }

        /// <summary>把雷达极坐标点（角度/距离）按安装角度与翻转换算成雷达平面坐标。</summary>
        public static PointF PolarToCartesian(float angleDeg, float distance, int rotateDeg, bool flipX, bool flipY)
        {
            double rad = (angleDeg + rotateDeg) * Math.PI / 180.0;
            float x = (float)(distance * Math.Cos(rad));
            float y = (float)(distance * Math.Sin(rad));
            if (flipX)
            {
                x = -x;
            }
            if (flipY)
            {
                y = -y;
            }
            return new PointF(x, y);
        }
    }
}
