using System;
using System.CodeDom.Compiler;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using _0012_000B_0016_0018_0010_000F;

namespace 雷达引擎;

public class MainWindow : Window, IComponentConnector
{
	private class Info
	{
		public byte[] Data;

		public int Mode;

		public int Angle;

		public bool FlipX;

		public bool FlipY;

		public System.Drawing.Point[] Points;

		public int CorrectNo;

		public System.Drawing.Point[] CorrectPoints;

		public PointF[] DesktopRect;

		public PointF[] MarginPolygon;

		public PointF[,] RadarMatrix;

		public PointF[,] DesktopMatrix;

		public List<System.Drawing.Point> Exclude;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Info()
		{
			throw new Exception("Runtime exception");
		}
	}

	[DataContract(Name = "设置", Namespace = "技术支持：18080806780")]
	private class Radar
	{
		[DataMember(Name = "ID", Order = 0)]
		public int ID;

		[DataMember(Name = "模式", Order = 1)]
		public int Mode;

		[DataMember(Name = "IP", Order = 2)]
		public string IP;

		[DataMember(Name = "端口", Order = 3)]
		public string Port;

		[DataMember(Name = "名称", Order = 4)]
		public string Name;

		[DataMember(Name = "旋转角度", Order = 5)]
		public int Angle;

		[DataMember(Name = "水平翻转", Order = 6)]
		public int FlipX;

		[DataMember(Name = "上下翻转", Order = 7)]
		public int FlipY;

		[DataMember(Name = "交互区域", Order = 8)]
		public DesktopRect DesktopRect;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Radar()
		{
			throw new Exception("Runtime exception");
		}
	}

	[DataContract(Name = "设置", Namespace = "技术支持：18080806780")]
	private class DesktopRect
	{
		[DataMember(Name = "起点X", Order = 0)]
		public int X;

		[DataMember(Name = "起点Y", Order = 1)]
		public int Y;

		[DataMember(Name = "宽", Order = 2)]
		public int Width;

		[DataMember(Name = "高", Order = 3)]
		public int Height;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public DesktopRect()
		{
			throw new Exception("Runtime exception");
		}
	}

	[DataContract(Name = "设置", Namespace = "技术支持：18080806780")]
	private class RadarPolygon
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

		[MethodImpl(MethodImplOptions.NoInlining)]
		public RadarPolygon()
		{
			throw new Exception("Runtime exception");
		}
	}

	[DataContract(Name = "设置", Namespace = "技术支持：18080806780")]
	private class Config
	{
		[DataMember(Name = "模式", Order = 0)]
		public int Mode;

		[DataMember(Name = "最小点", Order = 1)]
		public int MinPoint;

		[DataMember(Name = "广播端口", Order = 2)]
		public int Port;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public Config()
		{
			throw new Exception("Runtime exception");
		}
	}

	[DataContract(Name = "雷达引擎", Namespace = "技术支持：18080806780")]
	private class SaveConfigs
	{
		[DataMember(Name = "运行参数", Order = 0)]
		public Config Configs;

		[DataMember(Name = "雷达列表", Order = 1)]
		public List<Radar> Radars;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public SaveConfigs()
		{
			throw new Exception("Runtime exception");
		}
	}

	[Serializable]
	private class SaveData
	{
		public List<System.Drawing.Point> Exclude;

		public PointF[,] RadarMatrix;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public SaveData()
		{
			throw new Exception("Runtime exception");
		}
	}

	private delegate void LogoDelegate(string Message);

	private float ScreenHeight;

	private float ScreenWidth;

	private _001C_001D_000A_0019_001D_0002 Tuio_Server;

	private NotifyIcon notifyIcon;

	private int ExcludeR;

	private CorrectionWindow Correction_Window;

	private static ConcurrentDictionary<string, Info> RadarInfo;

	private static ConcurrentDictionary<string, bool> OnlineRadar;

	private List<Radar> Radars;

	private Config RadarConfig;

	private bool IsDebug;

	private int RadarBoxSelectID;

	private System.Drawing.Point OriginPoint;

	private double Ratio;

	private WriteableBitmap WBitmap;

	private IntPtr BitmapBuffer;

	private int Stride;

	private static UdpClient UdpServerRecv;

	private static bool UDP_Open;

	private readonly ManualResetEvent TimeoutObject;

	private Regex regex;

	private Regex IPRegex;

	private double LitraResolution;

	private System.Drawing.Point OldOriginPointe;

	private bool ActivateRadar;

	private bool Collectting;

	internal System.Windows.Controls.TextBox LogBox;

	internal System.Windows.Controls.ComboBox SelectRadarBox;

	internal System.Windows.Controls.TextBox IPBox;

	internal System.Windows.Controls.TextBox PortBox;

	internal System.Windows.Controls.TextBox DesktopRectX;

	internal System.Windows.Controls.TextBox DesktopRectY;

	internal System.Windows.Controls.TextBox DesktopRectW;

	internal System.Windows.Controls.TextBox DesktopRectH;

	internal System.Windows.Controls.TextBox CorrectX;

	internal System.Windows.Controls.TextBox CorrectY;

	internal System.Windows.Controls.Button Correct;

	internal System.Windows.Controls.Button Apply;

	internal System.Windows.Controls.ComboBox ModeBox;

	internal System.Windows.Controls.Button AddRadar;

	internal System.Windows.Controls.Button DeleteRadar;

	internal System.Windows.Controls.Button Save;

	internal System.Windows.Controls.Button RadarApply;

	internal System.Windows.Controls.CheckBox AutoRun;

	internal Canvas ShowPoint;

	internal System.Windows.Controls.TextBox NameBox;

	internal System.Windows.Controls.Primitives.ScrollBar ScaleBar;

	internal System.Windows.Controls.Primitives.ScrollBar RotateBox;

	internal System.Windows.Controls.CheckBox HorizontalFlip;

	internal System.Windows.Controls.CheckBox VerticalFlip;

	internal System.Windows.Controls.ComboBox RunMode;

	private bool _contentLoaded;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MainWindow()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RunMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AutoRun_Click(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void VerticalFlip_Click(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void HorizontalFlip_Click(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ScaleBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RotateBox_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Apply_Click(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Correct_Click(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void AddRadar_Click(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DeleteRadar_Click(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void SelectRadarBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Save_Click(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RadarApply_Click(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void NotifyIcon_MouseDoubleClick(object sender, System.Windows.Forms.MouseEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void SelectRadarBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ScalcDesktopRect()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Info LoadInfo(int SelectedIndex)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private Info LoadNewInfo(int SelectedIndex)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool IsExclude(System.Drawing.Point IntpuPoint, List<System.Drawing.Point> Excludes)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private double CalcDistance(System.Drawing.Point StarPoint, System.Drawing.Point EndPoint)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void SaveConfig()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RefreshSelectRadarBox()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RefreshText(int SelectedIndex)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KeepAlive()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void RefreshCalcRadarView(Info TempInfo)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool StartRadar(Radar _Radar)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CalcDesktopMatrix(Info TempInfo)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CalcRadarMatrix(Info TempInfo, PointF[] RadarPolygon)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CalcMargin(Info InPutInfo)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool UDPServer(int Port)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void UDPReceiveMessage(object obj)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool UdpServerSendMessage(string IP, string Port, byte[] SendBuffer)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool TcpSendMessage(string IP, string Port, string SendMessage)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Log(string Message)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Window_Closed(object sender, EventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void IPBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void IPBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void IPBox_LostFocus(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PortBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PortBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void PortBox_LostFocus(object sender, RoutedEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void NameBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ParseData()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Litra(string IP, Info InPutInfo, Correction SingleCorrection)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void SDKELI(string IP, Info InPutInfo, Correction SingleCorrection)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void DrawPoints()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ShowPoint_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ShowPoint_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ShowPoint_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ShowPoint_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ShowPoint_MouseWheel(object sender, MouseWheelEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ShowPoint_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnSourceInitialized(EventArgs e)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool AutoStart(string ProcessName, bool Write = true)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool ReadAutoStart(string ProcessName)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CollectData()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MainWindow()
	{
		throw new Exception("Runtime exception");
	}
}
