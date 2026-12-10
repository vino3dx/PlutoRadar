using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace 雷达引擎.Core
{
    /// <summary>
    /// 触摸点 -> 系统鼠标的映射。
    /// 恢复依据：反编译出的 雷达引擎.MzMouse 成员
    /// （MouseEventFlag / POINT / DownPoint / Diff_Point / Mouse_Down / CheckPointNo
    ///  / MouseDown / MouseMove / MouseUpOrLeave / MinLinePoint / CalcDistance 及三个 P/Invoke）。
    /// 用途：妙展（MZ）内容里有大量"拖拽条"式的交互，触摸点落在某条折线上时
    /// 需要把触摸位移换算成鼠标位移。
    /// </summary>
    public class MzMouse
    {
        [Flags]
        public enum MouseEventFlag : uint
        {
            Move = 0x0001,
            LeftDown = 0x0002,
            LeftUp = 0x0004,
            RightDown = 0x0008,
            RightUp = 0x0010,
            MiddleDown = 0x0020,
            MiddleUp = 0x0040,
            XDown = 0x0080,
            XUp = 0x0100,
            Wheel = 0x0800,
            VirtualDesk = 0x4000,
            Absolute = 0x8000
        }

        public struct POINT
        {
            public int X;
            public int Y;

            public POINT(int x, int y)
            {
                X = x;
                Y = y;
            }

            public override string ToString()
            {
                return X + "," + Y;
            }
        }

        /// <summary>按下时的触摸点。</summary>
        public static Point DownPoint;

        /// <summary>当前触摸点与按下点的差值。</summary>
        public static Point Diff_Point;

        /// <summary>是否处于按下状态。</summary>
        public static bool Mouse_Down;

        private static Point Checked_Point;

        /// <summary>命中的折线段序号（-1 表示未命中）。</summary>
        public static int CheckPointNo = -1;

        [DllImport("user32.dll")]
        public static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        public static extern void mouse_event(MouseEventFlag flags, uint dx, uint dy, uint data, int extraInfo);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetCursorPos(out POINT pt);

        /// <summary>左键按下，以当前触摸点为基准。</summary>
        public static void MouseDown()
        {
            POINT pt;
            GetCursorPos(out pt);
            DownPoint = new Point(pt.X, pt.Y);
            Diff_Point = Point.Empty;
            Mouse_Down = true;
            mouse_event(MouseEventFlag.LeftDown, 0, 0, 0, 0);
        }

        /// <summary>
        /// 触摸移动：命中折线则按位移拖动鼠标。
        /// </summary>
        /// <param name="Points">界面上的折线（拖拽区域）。</param>
        /// <param name="Mouse_Point">当前触摸点（屏幕坐标）。</param>
        /// <param name="Moving_Point">上次触摸点，用于累积位移。</param>
        /// <param name="Move_Width">横向增益。</param>
        /// <param name="Move_Height">纵向增益。</param>
        /// <returns>命中的折线段序号，-1 表示未命中。</returns>
        public static int MouseMove(Point[] Points, Point Mouse_Point, ref Point Moving_Point,
                                    double Move_Width, double Move_Height)
        {
            Point onLine;
            int index;
            if (!MinLinePoint(Points, Mouse_Point, out onLine, out index))
            {
                if (!Mouse_Down)
                {
                    CheckPointNo = -1;
                    return -1;
                }
            }
            else
            {
                CheckPointNo = index;
                if (!Mouse_Down)
                {
                    Checked_Point = onLine;
                    MouseDown();
                }
            }

            if (!Mouse_Down)
            {
                return -1;
            }

            int dx = (int)Math.Round((Mouse_Point.X - Moving_Point.X) * Move_Width);
            int dy = (int)Math.Round((Mouse_Point.Y - Moving_Point.Y) * Move_Height);
            if (dx != 0 || dy != 0)
            {
                POINT pt;
                GetCursorPos(out pt);
                int nx = pt.X + dx;
                int ny = pt.Y + dy;
                SetCursorPos(nx, ny);
                Diff_Point = new Point(Mouse_Point.X - DownPoint.X, Mouse_Point.Y - DownPoint.Y);
            }

            Moving_Point = Mouse_Point;
            return CheckPointNo;
        }

        /// <summary>抬手或离开区域：释放左键。</summary>
        public static void MouseUpOrLeave()
        {
            if (Mouse_Down)
            {
                mouse_event(MouseEventFlag.LeftUp, 0, 0, 0, 0);
            }
            Mouse_Down = false;
            CheckPointNo = -1;
        }

        /// <summary>
        /// 求折线上距离输入点最近的点（限定 Distance 像素内）。
        /// </summary>
        public static bool MinLinePoint(Point[] Points, Point InPutPoint, out Point OutPutPoint,
                                        out int Point_I, int Distance = 10)
        {
            OutPutPoint = InPutPoint;
            Point_I = -1;
            if (Points == null || Points.Length < 2)
            {
                return false;
            }

            double best = double.MaxValue;
            for (int i = 0; i < Points.Length - 1; i++)
            {
                Point a = Points[i];
                Point b = Points[i + 1];
                double vx = b.X - a.X;
                double vy = b.Y - a.Y;
                double len2 = vx * vx + vy * vy;
                double t = 0.0;
                if (len2 > 1e-9)
                {
                    t = ((InPutPoint.X - a.X) * vx + (InPutPoint.Y - a.Y) * vy) / len2;
                    t = Math.Max(0.0, Math.Min(1.0, t));
                }

                Point p = new Point((int)Math.Round(a.X + vx * t), (int)Math.Round(a.Y + vy * t));
                double dist = CalcDistance(p, InPutPoint);
                if (dist < best)
                {
                    best = dist;
                    OutPutPoint = p;
                    Point_I = i;
                }
            }

            if (Point_I < 0 || best > Distance)
            {
                Point_I = -1;
                return false;
            }

            return true;
        }

        private static double CalcDistance(Point StarPoint, Point EndPoint)
        {
            double dx = EndPoint.X - StarPoint.X;
            double dy = EndPoint.Y - StarPoint.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
