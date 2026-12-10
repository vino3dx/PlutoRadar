using System;
using System.Windows;
using System.Windows.Media;

namespace 雷达引擎.Core
{
    /// <summary>
    /// 触摸点可视化层。
    /// 恢复依据：反编译出的 雷达引擎.MzDrawingVisual（DrawPoint(Point Origin, Point[] Points)、
    /// OnRender、OnRenderSizeChanged 及 Point_Pen / Origin_Pen / Visuals / Layer 字段）。
    ///
    /// v0.0.1 修正：
    ///   原实现每帧 new 一个 DrawingVisual 并 add 进 Visuals，但从未调用 RemoveVisualChild，
    ///   旧帧的可视对象依旧挂在视觉树上继续绘制，表现为点云拖尾，同时每帧泄漏一个 DrawingVisual。
    ///   这里改为复用唯一的 Layer，每帧 RenderOpen 覆盖内容，点集不会叠加。
    /// </summary>
    public class MzDrawingVisual : FrameworkElement
    {
        private readonly DrawingVisual Layer;
        private readonly Pen Origin_Pen;
        private readonly Pen Ring_Pen;
        private readonly Pen Axis_Pen;
        private readonly Brush Point_Brush;

        /// <summary>画布可视尺寸，由主窗口每帧写入，用于绘制距离环与十字轴。</summary>
        public Size ViewSize { get; set; }

        public MzDrawingVisual()
        {
            Point_Brush = new SolidColorBrush(Color.FromRgb(0xFF, 0x5A, 0x5A));
            Point_Brush.Freeze();
            Origin_Pen = new Pen(new SolidColorBrush(Color.FromArgb(0x99, 0x7F, 0x8D, 0xA6)), 1);
            Ring_Pen = new Pen(new SolidColorBrush(Color.FromArgb(0x1E, 0x9A, 0xAB, 0xC8)), 1);
            Axis_Pen = new Pen(new SolidColorBrush(Color.FromArgb(0x2E, 0x9A, 0xAB, 0xC8)), 1);
            ViewSize = new Size(900, 600);

            Layer = new DrawingVisual();
            AddVisualChild(Layer);
            AddLogicalChild(Layer);
        }

        protected override int VisualChildrenCount
        {
            get { return 1; }
        }

        protected override Visual GetVisualChild(int index)
        {
            if (index != 0)
            {
                return null;
            }

            return Layer;
        }

        /// <summary>绘制一帧触摸点（覆盖，不累积）。</summary>
        public void DrawPoint(Point Origin, Point[] Points)
        {
            double width = Math.Max(1, ViewSize.Width);
            double height = Math.Max(1, ViewSize.Height);
            double radius = Math.Max(1, Math.Max(width, height) * 0.5);

            using (DrawingContext dc = Layer.RenderOpen())
            {
                for (int i = 1; i <= 4; i++)
                {
                    double r = radius * i / 5.0;
                    dc.DrawEllipse(null, Ring_Pen, Origin, r, r);
                }

                dc.DrawLine(Axis_Pen, new Point(Origin.X - width, Origin.Y), new Point(Origin.X + width, Origin.Y));
                dc.DrawLine(Axis_Pen, new Point(Origin.X, Origin.Y - height), new Point(Origin.X, Origin.Y + height));

                if (Points != null && Points.Length > 0)
                {
                    // 用同一支冻结的画刷批量绘制，避免每点分配对象
                    foreach (Point p in Points)
                    {
                        dc.DrawEllipse(Point_Brush, null, p, 2.2, 2.2);
                    }
                }

                dc.DrawEllipse(null, Origin_Pen, Origin, 5, 5);
            }
        }
    }
}
