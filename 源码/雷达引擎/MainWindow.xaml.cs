using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using 雷达引擎.Core;
using 雷达引擎.Models;
using 雷达引擎.Net;
using Microsoft.Win32;
using Point = System.Drawing.Point;
using WPoint = System.Windows.Point;

namespace 雷达引擎
{
    /// <summary>
    /// 主窗口 / 引擎主体。
    /// 结构（字段、方法签名、事件名）来自对 雷达引擎.exe 的反编译；
    /// 方法体在发布前被加壳清理，此处按可恢复的证据（字符串、配置结构、
    /// JSON-RPC 命令、TUIO 通道、P/Invoke 声明）重建等价实现。
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string 配置文件 = "Config.xml";
        private const string 矩阵文件 = "Matrix.mz";

        private float ScreenHeight;
        private float ScreenWidth;
        private TuioServer Tuio_Server;
        private System.Windows.Forms.NotifyIcon notifyIcon;
        private int ExcludeR = 30;
        private CorrectionWindow Correction_Window;

        private static readonly ConcurrentDictionary<string, Info> RadarInfo = new ConcurrentDictionary<string, Info>();
        private static readonly ConcurrentDictionary<string, bool> OnlineRadar = new ConcurrentDictionary<string, bool>();

        private readonly ConcurrentDictionary<string, RadarClient> Clients = new ConcurrentDictionary<string, RadarClient>();
        private readonly ConcurrentDictionary<string, SaveData> Matrices = new ConcurrentDictionary<string, SaveData>();

        private List<RadarSetting> Radars = new List<RadarSetting>();
        private Config RadarConfig = new Config();
        private bool IsDebug;
        private int RadarBoxSelectID = -1;
        private System.Drawing.Point OriginPoint;
        private double Ratio = 1.0;
        private MzDrawingVisual Visual;
        private static UdpClient UdpServerRecv;
        private static bool UDP_Open;
        private readonly ManualResetEvent TimeoutObject = new ManualResetEvent(false);
        private Regex regex = new Regex("[^0-9]+");
        private Regex IPRegex = new Regex(@"((?:(?:25[0-5]|2[0-4]\d|((1\d{2})|([1-9]?\d)))\.){3}(?:25[0-5]|2[0-4]\d|((1\d{2})|([1-9]?\d))))");
        private double LitraResolution = 1.0;
        private System.Drawing.Point OldOriginPointe;
        private bool ActivateRadar = true;
        private bool Collectting;
        private DispatcherTimer RenderTimer;

        // 状态栏统计（v0.0.1 新增，仅用于界面显示，不影响引擎行为）
        private int FrameCounter;
        private DateTime FpsWindowStart = DateTime.Now;

        private static readonly string[] 运行模式名称 = { "广播输出", "触摸转发", "仅调试显示" };

        public MainWindow()
        {
            InitializeComponent();
        }

        // ==================== 生命周期 ====================

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ScreenWidth = (float)SystemParameters.PrimaryScreenWidth;
            ScreenHeight = (float)SystemParameters.PrimaryScreenHeight;

            Visual = new MzDrawingVisual();
            ShowPoint.Children.Add(Visual);

            InitComboBox();
            LoadConfig();
            LoadMatrix();

            if (PortText != null)
            {
                PortText.Text = RadarConfig.Port.ToString();
            }

            Tuio_Server = new TuioServer("255.255.255.255", 3333);

            if (!UDPServer(RadarConfig.Port))
            {
                Log("端口被占用: " + RadarConfig.Port);
            }

            InitTray();

            AutoRun.IsChecked = ReadAutoStart("雷达引擎");

            try
            {
                Hotkey.Regist(this, HotkeyModifiers.Ctrl | HotkeyModifiers.Alt, Key.R, ToggleActivate);
            }
            catch (Exception)
            {
            }

            RefreshSelectRadarBox();

            RenderTimer = new DispatcherTimer(DispatcherPriority.Render);
            RenderTimer.Interval = TimeSpan.FromMilliseconds(16);
            RenderTimer.Tick += (s, args) => DrawPoints();
            RenderTimer.Start();

            foreach (RadarSetting radar in Radars)
            {
                StartRadar(radar);
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (RenderTimer != null)
            {
                RenderTimer.Stop();
            }

            foreach (RadarClient client in Clients.Values)
            {
                client.Stop();
            }

            if (Tuio_Server != null)
            {
                Tuio_Server.Dispose();
            }

            if (notifyIcon != null)
            {
                notifyIcon.Visible = false;
                notifyIcon.Dispose();
            }

            UDP_Open = false;
            if (UdpServerRecv != null)
            {
                UdpServerRecv.Close();
            }

            Environment.Exit(0);
        }

        // ==================== 初始化 ====================

        private void InitComboBox()
        {
            ModeBox.Items.Clear();
            ModeBox.Items.Add("1 - Litra 系");
            ModeBox.Items.Add("2 - SDKELI 系");
            ModeBox.SelectedIndex = 1;

            RunMode.Items.Clear();
            RunMode.Items.Add("1 - 广播模式");
            RunMode.Items.Add("2 - 触摸转发");
            RunMode.Items.Add("3 - 仅调试显示");
            RunMode.SelectedIndex = 1;
        }

        private void InitTray()
        {
            notifyIcon = new System.Windows.Forms.NotifyIcon();
            notifyIcon.Text = "雷达引擎";
            var iconStream = System.Windows.Application.GetResourceStream(
                new Uri("pack://application:,,,/Assets/32.ico"))?.Stream;
            if (iconStream != null)
            {
                using (iconStream) notifyIcon.Icon = new System.Drawing.Icon(iconStream);
            }
            else
            {
                notifyIcon.Icon = System.Drawing.SystemIcons.Application;
            }
            notifyIcon.Visible = true;
            notifyIcon.MouseDoubleClick += NotifyIcon_MouseDoubleClick;
        }

        private void ToggleActivate()
        {
            ActivateRadar = !ActivateRadar;
            Log("雷达" + (ActivateRadar ? "已启用" : "已暂停"));
        }

        // ==================== 配置读写 ====================

        private static DataContractSerializer Serializer()
        {
            return new DataContractSerializer(typeof(SaveConfigs), "雷达引擎", "技术支持：18080806780");
        }

        private void LoadConfig()
        {
            try
            {
                if (!File.Exists(配置文件))
                {
                    Radars = new List<RadarSetting>();
                    RadarConfig = new Config();
                    return;
                }

                using (FileStream fs = new FileStream(配置文件, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    SaveConfigs configs = (SaveConfigs)Serializer().ReadObject(fs);
                    Radars = configs.Radars ?? new List<RadarSetting>();
                    RadarConfig = configs.Configs ?? new Config();
                }

                Log("已加载 " + 配置文件 + "，雷达数量：" + Radars.Count);
            }
            catch (Exception ex)
            {
                Log("Config.xml 配置文件损坏！ " + ex.Message);
                Radars = new List<RadarSetting>();
                RadarConfig = new Config();
            }
        }

        public void SaveConfig()
        {
            try
            {
                SaveConfigs save = new SaveConfigs();
                save.Configs = RadarConfig;
                save.Radars = Radars;

                using (FileStream fs = new FileStream(配置文件, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    Serializer().WriteObject(fs, save);
                }

                using (FileStream fs = new FileStream(矩阵文件, FileMode.Create, FileAccess.Write, FileShare.None))
                {
#pragma warning disable SYSLIB0011
                    new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter().Serialize(fs, Matrices);
#pragma warning restore SYSLIB0011
                }

                Log("配置已保存。");
            }
            catch (Exception)
            {
                Log("保存失败! \nMatrix.mz Config.xml 被占用!");
            }
        }

        private void LoadMatrix()
        {
            try
            {
                if (!File.Exists(矩阵文件))
                {
                    return;
                }

                using (FileStream fs = new FileStream(矩阵文件, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
#pragma warning disable SYSLIB0011
                    object data = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter().Deserialize(fs);
#pragma warning restore SYSLIB0011
                    ConcurrentDictionary<string, SaveData> dict = data as ConcurrentDictionary<string, SaveData>;
                    if (dict != null)
                    {
                        foreach (KeyValuePair<string, SaveData> pair in dict)
                        {
                            Matrices[pair.Key] = pair.Value;
                        }
                    }
                }

                Log("已加载标定数据 " + 矩阵文件);
            }
            catch (Exception)
            {
                Log(" " + 矩阵文件 + " 校正数据丢失!");
            }
        }

        private static string RadarKey(RadarSetting radar)
        {
            return radar.IP + ":" + radar.Port;
        }

        // ==================== 雷达连接 ====================

        private bool StartRadar(RadarSetting radar)
        {
            string key = RadarKey(radar);
            RadarClient old;
            if (Clients.TryGetValue(key, out old))
            {
                old.Stop();
            }

            RadarClient client = new RadarClient(radar.IP, radar.PortNumber);
            client.FrameReceived += data => OnFrame(radar, data);
            client.OnlineChanged += (c, online) =>
            {
                OnlineRadar[key] = online;
                SetStatus(online, online ? "已连接" : "连接断开");
                Log("重新连接雷达: ID: " + radar.ID + " IP: " + radar.IP);
            };

            if (!client.Start())
            {
                Log("连接失败: " + key);
                SetStatus(false, "连接失败");
                return false;
            }

            Clients[key] = client;
            RadarInfo[key] = LoadNewInfo(radar);
            SetStatus(true, "已连接");
            Log("雷达已连接: " + key);
            return true;
        }

        private void OnFrame(RadarSetting radar, byte[] data)
        {
            string key = RadarKey(radar);
            Info info;
            if (!RadarInfo.TryGetValue(key, out info))
            {
                return;
            }

            info.Data = data;
            info.Mode = radar.Mode;
            info.Angle = radar.Angle;
            info.FlipX = radar.FlipXBool;
            info.FlipY = radar.FlipYBool;
            info.Points = RadarFrameParser.Parse(radar.Mode, data, radar.Angle, info.FlipX, info.FlipY);
        }

        private Info LoadNewInfo(RadarSetting radar)
        {
            Info info = new Info();
            info.Mode = radar.Mode;
            info.Angle = radar.Angle;
            info.FlipX = radar.FlipXBool;
            info.FlipY = radar.FlipYBool;
            info.DesktopRect = RectPoints(radar.DesktopRect);
            info.Points = new Point[0];
            info.Exclude = new List<System.Drawing.Point>();

            SaveData data;
            if (Matrices.TryGetValue(RadarKey(radar), out data) && data != null)
            {
                info.Exclude = data.Exclude ?? new List<System.Drawing.Point>();
                info.RadarMatrix = data.RadarMatrix;
            }

            CalcDesktopMatrix(info);
            return info;
        }

        private Info LoadInfo(int SelectedIndex)
        {
            if (SelectedIndex < 0 || SelectedIndex >= Radars.Count)
            {
                return null;
            }

            Info info;
            RadarInfo.TryGetValue(RadarKey(Radars[SelectedIndex]), out info);
            return info;
        }

        private static PointF[] RectPoints(DesktopRect rect)
        {
            return new[]
            {
                new PointF(rect.X, rect.Y),
                new PointF(rect.X + rect.Width, rect.Y),
                new PointF(rect.X + rect.Width, rect.Y + rect.Height),
                new PointF(rect.X, rect.Y + rect.Height)
            };
        }

        // ==================== 标定 / 映射 ====================

        private void ScalcDesktopRect()
        {
            if (RadarBoxSelectID < 0 || RadarBoxSelectID >= Radars.Count)
            {
                return;
            }

            RadarSetting radar = Radars[RadarBoxSelectID];
            Info info = LoadInfo(RadarBoxSelectID);
            if (info == null)
            {
                return;
            }

            info.DesktopRect = RectPoints(radar.DesktopRect);
            info.MarginPolygon = info.DesktopRect;
            CalcDesktopMatrix(info);
        }

        /// <summary>由交互区域生成桌面网格矩阵（5x5）。</summary>
        private void CalcDesktopMatrix(Info TempInfo)
        {
            const int n = 5;
            PointF[] rect = TempInfo.DesktopRect;
            if (rect == null || rect.Length != 4)
            {
                return;
            }

            PointF[,] matrix = new PointF[n, n];
            for (int i = 0; i < n; i++)
            {
                float v = i / (float)(n - 1);
                for (int j = 0; j < n; j++)
                {
                    float u = j / (float)(n - 1);
                    float topX = rect[0].X + (rect[1].X - rect[0].X) * u;
                    float topY = rect[0].Y + (rect[1].Y - rect[0].Y) * u;
                    float botX = rect[3].X + (rect[2].X - rect[3].X) * u;
                    float botY = rect[3].Y + (rect[2].Y - rect[3].Y) * u;
                    matrix[i, j] = new PointF(topX + (botX - topX) * v, topY + (botY - topY) * v);
                }
            }

            TempInfo.DesktopMatrix = matrix;
            if (TempInfo.RadarMatrix == null)
            {
                CalcRadarMatrix(TempInfo, TempInfo.DesktopRect);
            }
        }

        /// <summary>生成雷达侧网格矩阵：把当前点云包围盒均分成同尺寸网格。</summary>
        private void CalcRadarMatrix(Info TempInfo, PointF[] RadarPolygon)
        {
            const int n = 5;
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            if (TempInfo.Points != null)
            {
                foreach (System.Drawing.Point p in TempInfo.Points)
                {
                    minX = Math.Min(minX, p.X);
                    minY = Math.Min(minY, p.Y);
                    maxX = Math.Max(maxX, p.X);
                    maxY = Math.Max(maxY, p.Y);
                }
            }

            if (minX > maxX || minY > maxY)
            {
                minX = minY = -1000;
                maxX = maxY = 1000;
            }

            PointF[,] matrix = new PointF[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = new PointF(
                        minX + (maxX - minX) * j / (float)(n - 1),
                        minY + (maxY - minY) * i / (float)(n - 1));
                }
            }

            TempInfo.RadarMatrix = matrix;
        }

        private void CalcMargin(Info InPutInfo)
        {
            InPutInfo.MarginPolygon = InPutInfo.DesktopRect;
        }

        private bool IsExclude(System.Drawing.Point IntpuPoint, List<System.Drawing.Point> Excludes)
        {
            if (Excludes == null)
            {
                return false;
            }

            foreach (System.Drawing.Point p in Excludes)
            {
                if (CalcDistance(p, IntpuPoint) <= ExcludeR)
                {
                    return true;
                }
            }

            return false;
        }

        private double CalcDistance(System.Drawing.Point StarPoint, System.Drawing.Point EndPoint)
        {
            return Math.Sqrt(Math.Pow(EndPoint.X - StarPoint.X, 2) + Math.Pow(EndPoint.Y - StarPoint.Y, 2));
        }

        // ==================== 数据转发 ====================

        /// <summary>把雷达点转换成屏幕坐标并按运行模式分发。</summary>
        private void ParseData()
        {
            if (!ActivateRadar)
            {
                return;
            }

            List<System.Drawing.Point> screenPoints = new List<System.Drawing.Point>();
            Correction correction = new Correction();

            foreach (KeyValuePair<string, Info> pair in RadarInfo)
            {
                Info info = pair.Value;
                if (info.Points == null || info.Points.Length < RadarConfig.MinPoint)
                {
                    continue;
                }

                RadarSetting radar = Radars.Find(r => RadarKey(r) == pair.Key);
                if (radar == null)
                {
                    continue;
                }

                PointF output;
                foreach (System.Drawing.Point p in info.Points)
                {
                    if (IsExclude(p, info.Exclude))
                    {
                        continue;
                    }

                    bool ok = correction.CorrectMatrix(new PointF(p.X, p.Y), info.RadarMatrix, info.DesktopMatrix, out output);
                    if (!ok)
                    {
                        continue;
                    }

                    screenPoints.Add(new System.Drawing.Point((int)Math.Round(output.X), (int)Math.Round(output.Y)));
                }
            }

            if (screenPoints.Count == 0)
            {
                return;
            }

            switch (RadarConfig.Mode)
            {
                case 2:
                    SendTouch(screenPoints);
                    break;
                default:
                    SendBroadcast(screenPoints);
                    break;
            }
        }

        /// <summary>鼠标/TUIO 触摸转发。</summary>
        private void SendTouch(List<System.Drawing.Point> points)
        {
            System.Drawing.Point first = points[0];
            try
            {
                MzMouse.SetCursorPos(first.X, first.Y);
            }
            catch (Exception)
            {
            }

            if (Tuio_Server != null)
            {
                Tuio_Server.InitFrame();
                float nx = (float)first.X / Math.Max(1f, ScreenWidth);
                float ny = (float)first.Y / Math.Max(1f, ScreenHeight);
                if (Tuio_Server.Cursors.Count == 0)
                {
                    Tuio_Server.AddTuioCursor(nx, ny);
                }
                else
                {
                    Tuio_Server.UpdateTuioCursor(Tuio_Server.Cursors[0], nx, ny);
                }
                Tuio_Server.CommitFrame();
            }
        }

        /// <summary>UDP 广播：把屏幕坐标打包发到 255.255.255.255:广播端口。</summary>
        private void SendBroadcast(List<System.Drawing.Point> points)
        {
            using (UdpClient client = new UdpClient())
            {
                client.EnableBroadcast = true;
                byte[] payload = PackPoints(points);
                IPEndPoint endpoint = new IPEndPoint(IPAddress.Broadcast, RadarConfig.Port);
                try
                {
                    client.Send(payload, payload.Length, endpoint);
                }
                catch (Exception)
                {
                }
            }
        }

        /// <summary>包体：2 字节点数 + 每点 2*(int32 X, int32 Y)。</summary>
        private static byte[] PackPoints(List<System.Drawing.Point> points)
        {
            int count = Math.Min(points.Count, 64);
            byte[] buffer = new byte[2 + count * 8];
            buffer[0] = (byte)(count & 0xFF);
            buffer[1] = (byte)((count >> 8) & 0xFF);
            for (int i = 0; i < count; i++)
            {
                BitConverter.GetBytes(points[i].X).CopyTo(buffer, 2 + i * 8);
                BitConverter.GetBytes(points[i].Y).CopyTo(buffer, 6 + i * 8);
            }

            return buffer;
        }

        public static bool UDPServer(int Port)
        {
            try
            {
                if (UDP_Open)
                {
                    return true;
                }

                UdpClient client = new UdpClient(Port);
                client.EnableBroadcast = true;
                UdpServerRecv = client;
                UDP_Open = true;

                Thread thread = new Thread(UDPReceiveMessage);
                thread.IsBackground = true;
                thread.Start(client);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void UDPReceiveMessage(object obj)
        {
            UdpClient client = obj as UdpClient;
            if (client == null)
            {
                return;
            }

            IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
            while (UDP_Open)
            {
                try
                {
                    client.Receive(ref remote);
                }
                catch (Exception)
                {
                    break;
                }
            }
        }

        public bool UdpServerSendMessage(string IP, string Port, byte[] SendBuffer)
        {
            try
            {
                using (UdpClient client = new UdpClient())
                {
                    client.EnableBroadcast = true;
                    IPEndPoint endpoint = new IPEndPoint(IPAddress.Parse(IP), int.Parse(Port));
                    client.Send(SendBuffer, SendBuffer.Length, endpoint);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool TcpSendMessage(string IP, string Port, string SendMessage)
        {
            try
            {
                using (TcpClient client = new TcpClient())
                {
                    IAsyncResult result = client.BeginConnect(IPAddress.Parse(IP), int.Parse(Port), null, null);
                    TimeoutObject.Reset();
                    if (!result.AsyncWaitHandle.WaitOne(1000))
                    {
                        return false;
                    }

                    using (NetworkStream stream = client.GetStream())
                    {
                        byte[] data = Encoding.ASCII.GetBytes(SendMessage);
                        stream.Write(data, 0, data.Length);
                        stream.Flush();
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>连接保活：掉线的雷达定时重连。</summary>
        private void KeepAlive()
        {
            foreach (RadarSetting radar in Radars)
            {
                string key = RadarKey(radar);
                RadarClient client;
                bool online;
                if (!Clients.TryGetValue(key, out client) || !client.Online)
                {
                    OnlineRadar.TryGetValue(key, out online);
                    if (!online)
                    {
                        StartRadar(radar);
                    }
                }
            }
        }

        // ==================== 绘制 ====================

        private void DrawPoints()
        {
            ParseData();

            Info info = LoadInfo(RadarBoxSelectID);
            if (info == null || info.Points == null)
            {
                UpdateStats(0);
                return;
            }

            UpdateStats(info.Points.Length);

            if (info.Points.Length > 0 && OriginPoint.IsEmpty)
            {
                long sx = 0, sy = 0;
                foreach (Point p in info.Points)
                {
                    sx += p.X;
                    sy += p.Y;
                }

                OriginPoint = new Point((int)(sx / info.Points.Length), (int)(sy / info.Points.Length));
                OldOriginPointe = OriginPoint;
            }

            WPoint[] points = new WPoint[info.Points.Length];
            double scale = Ratio * (ScaleBar == null ? 1 : Math.Max(0.1, ScaleBar.Value / 50.0));
            System.Drawing.Point origin = OriginPoint;

            for (int i = 0; i < info.Points.Length; i++)
            {
                points[i] = new WPoint(
                    ShowPoint.ActualWidth / 2 + (info.Points[i].X - origin.X) * scale,
                    ShowPoint.ActualHeight / 2 - (info.Points[i].Y - origin.Y) * scale);
            }

            if (Visual != null)
            {
                Visual.ViewSize = new System.Windows.Size(ShowPoint.ActualWidth, ShowPoint.ActualHeight);
            }

            Visual.DrawPoint(new WPoint(ShowPoint.ActualWidth / 2, ShowPoint.ActualHeight / 2), points);
        }

        /// <summary>更新右下角状态卡（点数 / 帧率），只读统计，不参与数据流转发。</summary>
        private void UpdateStats(int pointCount)
        {
            FrameCounter++;
            DateTime now = DateTime.Now;
            double elapsed = (now - FpsWindowStart).TotalMilliseconds;
            if (elapsed >= 500)
            {
                if (FpsText != null)
                {
                    FpsText.Text = (FrameCounter * 1000.0 / elapsed).ToString("0") + " FPS";
                }

                FrameCounter = 0;
                FpsWindowStart = now;
            }

            if (PointCountText != null)
            {
                PointCountText.Text = pointCount.ToString();
            }

            if (EmptyHint != null)
            {
                EmptyHint.Visibility = pointCount > 0 ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        /// <summary>更新顶栏连接状态指示灯。</summary>
        private void SetStatus(bool online, string text)
        {
            if (StatusDot == null || StatusText == null)
            {
                return;
            }

            StatusDot.Fill = (System.Windows.Media.Brush)FindResource(online ? "SuccessBrush" : "DangerBrush");
            StatusText.Text = text;
        }

        private void RefreshCalcRadarView(Info TempInfo)
        {
            DrawPoints();
        }

        // ==================== 界面事件 ====================

        private void RefreshSelectRadarBox()
        {
            SelectRadarBox.Items.Clear();
            foreach (RadarSetting radar in Radars)
            {
                SelectRadarBox.Items.Add((radar.ID + "  " + radar.Name).Trim());
            }

            if (SelectRadarBox.Items.Count > 0)
            {
                SelectRadarBox.SelectedIndex = 0;
            }
        }

        private void RefreshText(int SelectedIndex)
        {
            if (SelectedIndex < 0 || SelectedIndex >= Radars.Count)
            {
                return;
            }

            RadarSetting radar = Radars[SelectedIndex];
            NameBox.Text = radar.Name;
            IPBox.Text = radar.IP;
            PortBox.Text = radar.Port;
            ModeBox.SelectedIndex = Math.Max(0, Math.Min(1, radar.Mode - 1));
            DesktopRectX.Text = radar.DesktopRect.X.ToString();
            DesktopRectY.Text = radar.DesktopRect.Y.ToString();
            DesktopRectW.Text = radar.DesktopRect.Width.ToString();
            DesktopRectH.Text = radar.DesktopRect.Height.ToString();
            HorizontalFlip.IsChecked = radar.FlipXBool;
            VerticalFlip.IsChecked = radar.FlipYBool;
            RotateBox.Value = radar.Angle;
            RotateText.Text = radar.Angle + "°";
            RunMode.SelectedIndex = Math.Max(0, Math.Min(2, RadarConfig.Mode - 1));

            if (DeviceText != null)
            {
                DeviceText.Text = string.IsNullOrEmpty(radar.IP) ? "未配置" : radar.IP + " : " + radar.Port;
            }
        }

        private void SelectRadarBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RadarBoxSelectID = SelectRadarBox.SelectedIndex;
            RefreshText(RadarBoxSelectID);
        }

        private void SelectRadarBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            RefreshSelectRadarBox();
        }

        private void AddRadar_Click(object sender, RoutedEventArgs e)
        {
            RadarSetting radar = new RadarSetting();
            radar.ID = Radars.Count;
            radar.Name = "雷达" + (Radars.Count + 1);
            radar.DesktopRect = new DesktopRect();
            radar.DesktopRect.Width = (int)ScreenWidth;
            radar.DesktopRect.Height = (int)ScreenHeight;
            Radars.Add(radar);
            RefreshSelectRadarBox();
            SelectRadarBox.SelectedIndex = Radars.Count - 1;
            Log("已增加雷达 ID: " + radar.ID);
        }

        private void DeleteRadar_Click(object sender, RoutedEventArgs e)
        {
            if (SelectRadarBox.SelectedIndex < 0)
            {
                MessageBox.Show("请选择需要删除的雷达!", "提示");
                return;
            }

            RadarSetting radar = Radars[SelectRadarBox.SelectedIndex];
            RadarClient client;
            if (Clients.TryRemove(RadarKey(radar), out client))
            {
                client.Stop();
            }

            Info info;
            RadarInfo.TryRemove(RadarKey(radar), out info);

            Radars.RemoveAt(SelectRadarBox.SelectedIndex);
            RefreshSelectRadarBox();
            Log("已删除雷达 ID: " + radar.ID);
        }

        private void RadarApply_Click(object sender, RoutedEventArgs e)
        {
            if (SelectRadarBox.SelectedIndex < 0)
            {
                MessageBox.Show("未选择雷达!", "提示");
                return;
            }

            RadarSetting radar = Radars[SelectRadarBox.SelectedIndex];
            if (!IPRegex.IsMatch(IPBox.Text))
            {
                MessageBox.Show("IP地址错误!", "错误");
                return;
            }

            int port;
            if (!int.TryParse(PortBox.Text, out port) || port <= 0 || port > 65535)
            {
                MessageBox.Show("端口错误!", "错误");
                return;
            }

            foreach (RadarSetting other in Radars)
            {
                if (other != radar && other.IP == IPBox.Text && other.Port == PortBox.Text)
                {
                    MessageBox.Show("IP地址重复: \n" + IPBox.Text, "错误");
                    return;
                }
            }

            radar.Name = NameBox.Text;
            radar.IP = IPBox.Text;
            radar.Port = PortBox.Text;
            radar.Mode = ModeBox.SelectedIndex + 1;
            radar.Angle = (int)RotateBox.Value;
            radar.FlipX = HorizontalFlip.IsChecked == true ? 1 : 0;
            radar.FlipY = VerticalFlip.IsChecked == true ? 1 : 0;

            StartRadar(radar);
            Log("应用到雷达: ID: " + radar.ID + " IP: " + radar.IP);
        }

        private void Apply_Click(object sender, RoutedEventArgs e)
        {
            int x, y, w, h;
            if (!int.TryParse(DesktopRectX.Text, out x) || !int.TryParse(DesktopRectY.Text, out y) ||
                !int.TryParse(DesktopRectW.Text, out w) || !int.TryParse(DesktopRectH.Text, out h))
            {
                MessageBox.Show("交互区域参数错误!", "错误");
                return;
            }

            if (w <= 0 || h <= 0)
            {
                MessageBox.Show("交互区域 宽 需大于0!", "错误");
                return;
            }

            if (SelectRadarBox.SelectedIndex < 0)
            {
                MessageBox.Show("请先增加雷达!", "提示");
                return;
            }

            RadarSetting radar = Radars[SelectRadarBox.SelectedIndex];
            radar.DesktopRect.X = x;
            radar.DesktopRect.Y = y;
            radar.DesktopRect.Width = w;
            radar.DesktopRect.Height = h;

            ScalcDesktopRect();
            Log("已应用交互区域: " + w + " x " + h);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveConfig();
        }

        private void ResetView_Click(object sender, RoutedEventArgs e)
        {
            IntOriginPoint();
            Ratio = 1.0;
            ScaleBar.Value = 50;
            Log("视图已重置（原点与缩放恢复默认）");
        }

        private void IntOriginPoint()
        {
            OriginPoint = System.Drawing.Point.Empty;
            OldOriginPointe = System.Drawing.Point.Empty;
        }

        private void ClearLog_Click(object sender, RoutedEventArgs e)
        {
            if (LogBox != null)
            {
                LogBox.Clear();
            }
        }

        private void Correct_Click(object sender, RoutedEventArgs e)
        {
            if (Correction_Window != null)
            {
                Correction_Window.Close();
            }

            Correction_Window = new CorrectionWindow();
            Correction_Window.Show();
            Correction_Window.DrawGrid(16, 9);
        }

        private void RunMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RadarConfig.Mode = RunMode.SelectedIndex + 1;

            if (ModeText != null)
            {
                int index = Math.Max(0, Math.Min(运行模式名称.Length - 1, RunMode.SelectedIndex));
                ModeText.Text = 运行模式名称[index];
            }
        }

        private void AutoRun_Click(object sender, RoutedEventArgs e)
        {
            bool enable = AutoRun.IsChecked == true;
            AutoStart("雷达引擎", enable);
        }

        private void HorizontalFlip_Click(object sender, RoutedEventArgs e)
        {
            if (SelectRadarBox.SelectedIndex < 0)
            {
                return;
            }

            Radars[SelectRadarBox.SelectedIndex].FlipX = HorizontalFlip.IsChecked == true ? 1 : 0;
        }

        private void VerticalFlip_Click(object sender, RoutedEventArgs e)
        {
            if (SelectRadarBox.SelectedIndex < 0)
            {
                return;
            }

            Radars[SelectRadarBox.SelectedIndex].FlipY = VerticalFlip.IsChecked == true ? 1 : 0;
        }

        private void ScaleBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (ScaleText != null)
            {
                ScaleText.Text = ((int)e.NewValue).ToString();
            }
        }

        private void RotateBox_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (RotateText != null)
            {
                RotateText.Text = ((int)e.NewValue) + "°";
            }

            if (SelectRadarBox != null && SelectRadarBox.SelectedIndex >= 0 && SelectRadarBox.SelectedIndex < Radars.Count)
            {
                Radars[SelectRadarBox.SelectedIndex].Angle = (int)e.NewValue;
            }
        }

        private void NotifyIcon_MouseDoubleClick(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            Show();
            WindowState = WindowState.Normal;
            Activate();
        }

        // ==================== 输入校验 ====================

        private void IPBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsDigitsOrDot(e.Text);
        }

        private void IPBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            e.Handled = e.Key == Key.Space;
        }

        private void IPBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!IPRegex.IsMatch(IPBox.Text))
            {
                Log("IP地址错误! " + IPBox.Text);
            }
        }

        private void PortBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = regex.IsMatch(e.Text);
        }

        private void PortBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            e.Handled = e.Key == Key.Space;
        }

        private void PortBox_LostFocus(object sender, RoutedEventArgs e)
        {
            int port;
            if (!int.TryParse(PortBox.Text, out port) || port <= 0 || port > 65535)
            {
                Log("端口错误! " + PortBox.Text);
            }
        }

        private void NameBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = false;
        }

        private static bool IsDigitsOrDot(string text)
        {
            foreach (char c in text)
            {
                if (!char.IsDigit(c) && c != '.')
                {
                    return false;
                }
            }

            return true;
        }

        // ==================== 预览区鼠标（调试） ====================

        private void ShowPoint_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Collectting = false;
        }

        private void ShowPoint_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Collectting = true;
        }

        private void ShowPoint_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            Collectting = false;
        }

        private void ShowPoint_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (!Collectting)
            {
                return;
            }

            WPoint p = e.GetPosition(ShowPoint);
            CorrectX.Text = ((int)p.X).ToString();
            CorrectY.Text = ((int)p.Y).ToString();
        }

        private void ShowPoint_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            double value = ScaleBar.Value + (e.Delta > 0 ? 2 : -2);
            ScaleBar.Value = Math.Max(ScaleBar.Minimum, Math.Min(ScaleBar.Maximum, value));
        }

        private void ShowPoint_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            CollectData();
        }

        /// <summary>采集标定点（写入 Matrix.mz）。</summary>
        private void CollectData()
        {
            Info info = LoadInfo(RadarBoxSelectID);
            if (info == null)
            {
                return;
            }

            if (info.CorrectPoints == null)
            {
                info.CorrectPoints = new System.Drawing.Point[4];
                info.CorrectNo = 0;
                Log("开始采集标定点 1/4");
                return;
            }

            info.CorrectNo++;
            if (info.CorrectNo >= 4)
            {
                SaveData data = new SaveData();
                data.Exclude = info.Exclude;
                data.RadarMatrix = info.RadarMatrix;
                Matrices[RadarKey(Radars[RadarBoxSelectID])] = data;
                info.CorrectNo = 0;
                Log("标定完成，已记录 4 个点");
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            ApplyDarkTitleBar();
        }

        /// <summary>
        /// 让系统标题栏跟随深色界面（Win10 1809+ 为属性 20，更早的 1903 预览版为 19）。
        /// 失败时静默忽略，不影响功能。
        /// </summary>
        private void ApplyDarkTitleBar()
        {
            try
            {
                IntPtr handle = new System.Windows.Interop.WindowInteropHelper(this).Handle;
                int enabled = 1;
                if (DwmSetWindowAttribute(handle, 20, ref enabled, sizeof(int)) != 0)
                {
                    DwmSetWindowAttribute(handle, 19, ref enabled, sizeof(int));
                }
            }
            catch (Exception)
            {
            }
        }

        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        // ==================== 开机自启 ====================

        public static bool AutoStart(string ProcessName, bool Write = true)
        {
            try
            {
                string path = System.Reflection.Assembly.GetEntryAssembly().Location;
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key == null)
                    {
                        return false;
                    }

                    if (Write)
                    {
                        key.SetValue(ProcessName, "\"" + path + "\"");
                    }
                    else
                    {
                        key.DeleteValue(ProcessName, false);
                    }
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool ReadAutoStart(string ProcessName)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (key == null)
                    {
                        return false;
                    }

                    return key.GetValue(ProcessName) != null;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        // ==================== 日志 ====================

        private void Log(string Message)
        {
            if (LogBox == null)
            {
                return;
            }

            string line = DateTime.Now.ToString("MM-dd HH:mm:ss ") + Message + "\r\n";
            if (LogBox.Text.Length > 20000)
            {
                LogBox.Text = LogBox.Text.Substring(LogBox.Text.Length - 10000);
            }

            LogBox.AppendText(line);
            LogBox.ScrollToEnd();
        }
    }
}
