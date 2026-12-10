using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using _0001_0002_0003_0001_0003_0002_0002_0004_0002_0004_0002_0003_0003_0002;

namespace 雷达引擎;

internal static class Hotkey
{
	public delegate void HotKeyCallBackHanlder();

	private const int WM_HOTKEY = 786;

	private static int _001D_0013_000E_0019_001A_0006;

	private static Dictionary<int, HotKeyCallBackHanlder> keymap;

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool RegisterHotKey(IntPtr hWnd, int id, _0003_0003_0002_0002_0002_0003_0004_0002_0004_0002_0002_0003_0003_0002_0001_0002 fsModifiers, uint vk);

	[DllImport("user32.dll")]
	private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool Regist(Window window, _0003_0003_0002_0002_0002_0003_0004_0002_0004_0002_0002_0003_0003_0002_0001_0002 fsModifiers, Key key, HotKeyCallBackHanlder callBack)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static IntPtr _0002_000D_0003_0005_0006_0012(IntPtr _0010_0009_0003_0006_000F_0001, int _0013_000E_000E_0008_0012_001B, IntPtr _000D_0016_0011_0017_0009_0009, IntPtr _0017_0009_0008_0012_0001_0005, ref bool _0003_0001_0001_0001_0006_0002)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void UnRegist(IntPtr hWnd, HotKeyCallBackHanlder callBack)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static Hotkey()
	{
		throw new Exception("Runtime exception");
	}
}
