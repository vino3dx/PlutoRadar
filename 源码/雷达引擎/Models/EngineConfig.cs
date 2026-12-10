using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;

namespace 雷达引擎.Models
{
    /// <summary>
    /// 运行模式。取值来自 Config.xml / Matrix.mz 的实际数据（"模式" 字段）。
    /// 说明：原始实现中该字段为 int，这里保留 int 语义，仅提供具名常量便于阅读。
    /// </summary>
    public static class 运行模式
    {
        /// <summary>触摸转发模式（默认，Config.xml 中实际取值）。</summary>
        public const int 触摸转发 = 2;
    }

    /// <summary>运行参数，对应 Config.xml 的 &lt;运行参数&gt; 节点。</summary>
    [DataContract(Name = "设置", Namespace = "技术支持：18080806780")]
    public class Config
    {
        [DataMember(Name = "模式", Order = 0)]
        public int Mode = 运行模式.触摸转发;

        /// <summary>有效触摸点的最小点数，少于该点数视为噪声。</summary>
        [DataMember(Name = "最小点", Order = 1)]
        public int MinPoint = 3;

        /// <summary>转发广播端口（默认 8088）。</summary>
        [DataMember(Name = "广播端口", Order = 2)]
        public int Port = 8088;
    }

    /// <summary>交互区域（映射到桌面/投影画面的矩形）。</summary>
    [DataContract(Name = "设置", Namespace = "技术支持：18080806780")]
    public class DesktopRect
    {
        [DataMember(Name = "起点X", Order = 0)]
        public int X;

        [DataMember(Name = "起点Y", Order = 1)]
        public int Y;

        [DataMember(Name = "宽", Order = 2)]
        public int Width;

        [DataMember(Name = "高", Order = 3)]
        public int Height;

        public Rectangle ToRectangle()
        {
            return new Rectangle(X, Y, Width, Height);
        }
    }

    /// <summary>单个雷达的配置，对应 Config.xml 的 &lt;雷达列表&gt;/&lt;设置&gt; 节点。</summary>
    [DataContract(Name = "设置", Namespace = "技术支持：18080806780")]
    public class RadarSetting
    {
        [DataMember(Name = "ID", Order = 0)]
        public int ID;

        /// <summary>雷达型号/协议模式（1=Litra 系, 2=SDKELI 系，见 RadarClient）。</summary>
        [DataMember(Name = "模式", Order = 1)]
        public int Mode = 2;

        [DataMember(Name = "IP", Order = 2)]
        public string IP = "192.168.1.100";

        [DataMember(Name = "端口", Order = 3)]
        public string Port = "2112";

        [DataMember(Name = "名称", Order = 4)]
        public string Name = string.Empty;

        /// <summary>安装旋转角度（度，0~359）。</summary>
        [DataMember(Name = "旋转角度", Order = 5)]
        public int Angle;

        [DataMember(Name = "水平翻转", Order = 6)]
        public int FlipX;

        [DataMember(Name = "上下翻转", Order = 7)]
        public int FlipY;

        [DataMember(Name = "交互区域", Order = 8)]
        public DesktopRect DesktopRect = new DesktopRect();

        public bool FlipXBool { get { return FlipX != 0; } }
        public bool FlipYBool { get { return FlipY != 0; } }
        public int PortNumber
        {
            get
            {
                int p;
                return int.TryParse(Port, out p) ? p : 2112;
            }
        }
    }

    /// <summary>四点标定多边形（雷达坐标系中的四个角）。</summary>
    [DataContract(Name = "设置", Namespace = "技术支持：18080806780")]
    public class RadarPolygon
    {
        [DataMember(Name = "左上X", Order = 0)]
        public int 左上X;
        [DataMember(Name = "左上Y", Order = 1)]
        public int 左上Y;
        [DataMember(Name = "左下X", Order = 2)]
        public int 左下X;
        [DataMember(Name = "左下Y", Order = 4)]
        public int 左下Y;
        [DataMember(Name = "右下X", Order = 5)]
        public int 右下X;
        [DataMember(Name = "右下Y", Order = 6)]
        public int 右下Y;
        [DataMember(Name = "右上X", Order = 7)]
        public int 右上X;
        [DataMember(Name = "右上Y", Order = 8)]
        public int 右上Y;
    }

    /// <summary>Config.xml 根节点。</summary>
    [DataContract(Name = "雷达引擎", Namespace = "技术支持：18080806780")]
    public class SaveConfigs
    {
        [DataMember(Name = "运行参数", Order = 0)]
        public Config Configs = new Config();

        [DataMember(Name = "雷达列表", Order = 1)]
        public List<RadarSetting> Radars = new List<RadarSetting>();
    }

    /// <summary>Matrix.mz 的内容：标定产生的映射矩阵 + 排除点。</summary>
    [Serializable]
    public class SaveData
    {
        public List<Point> Exclude = new List<Point>();

        /// <summary>雷达坐标网格矩阵（标定得到的控制点网格）。</summary>
        public PointF[,] RadarMatrix;
    }

    /// <summary>某个雷达的运行时状态与映射缓存。</summary>
    public class Info
    {
        public byte[] Data;
        public int Mode;
        public int Angle;
        public bool FlipX;
        public bool FlipY;

        /// <summary>当前帧雷达坐标点。</summary>
        public Point[] Points;

        /// <summary>标定点序号（0 表示未标定）。</summary>
        public int CorrectNo;

        public Point[] CorrectPoints;

        /// <summary>交互区域四角（屏幕坐标）。</summary>
        public PointF[] DesktopRect;

        /// <summary>标定边界多边形。</summary>
        public PointF[] MarginPolygon;

        /// <summary>雷达网格矩阵 -> 桌面网格矩阵 的映射。</summary>
        public PointF[,] RadarMatrix;
        public PointF[,] DesktopMatrix;

        public List<Point> Exclude = new List<Point>();
    }
}
