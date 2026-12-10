using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace 雷达引擎
{
    /// <summary>
    /// 标定辅助窗口：全屏透明覆盖层，用于核对投影画面与实际触摸区域的偏差。
    /// 恢复依据：反编译出的 雷达引擎.CorrectionWindow（ImageCanvas / 关闭 菜单项 / DrawGrid(DivideX, DivideY)）。
    /// </summary>
    public partial class CorrectionWindow : Window
    {
        public CorrectionWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>在覆盖层上画平分网格。</summary>
        public void DrawGrid(int DivideX, int DivideY)
        {
            if (DivideX <= 0 || DivideY <= 0)
            {
                return;
            }

            ImageCanvas.Children.Clear();

            double width = SystemParameters.PrimaryScreenWidth;
            double height = SystemParameters.PrimaryScreenHeight;

            Brush lineBrush = new SolidColorBrush(Color.FromArgb(0x80, 0x00, 0xFF, 0x00));
            for (int i = 0; i <= DivideX; i++)
            {
                double x = width * i / DivideX;
                Line line = new Line();
                line.X1 = x;
                line.Y1 = 0;
                line.X2 = x;
                line.Y2 = height;
                line.Stroke = lineBrush;
                line.StrokeThickness = 1;
                ImageCanvas.Children.Add(line);
            }

            for (int j = 0; j <= DivideY; j++)
            {
                double y = height * j / DivideY;
                Line line = new Line();
                line.X1 = 0;
                line.Y1 = y;
                line.X2 = width;
                line.Y2 = y;
                line.Stroke = lineBrush;
                line.StrokeThickness = 1;
                ImageCanvas.Children.Add(line);
            }
        }
    }
}
