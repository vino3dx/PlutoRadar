using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;

namespace 雷达引擎;

public class MzMouse
{
	[Flags]
	public enum MouseEventFlag : uint
	{
		Move = 1u,
		LeftDown = 2u,
		LeftUp = 4u,
		RightDown = 8u,
		RightUp = 0x10u,
		MiddleDown = 0x20u,
		MiddleUp = 0x40u,
		XDown = 0x80u,
		XUp = 0x100u,
		Wheel = 0x800u,
		VirtualDesk = 0x4000u,
		Absolute = 0x8000u
	}

	public struct POINT
	{
		public int X;

		public int Y;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public POINT(int x, int y)
		{
			throw new Exception("Runtime exception");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public override string ToString()
		{
			throw new Exception("Runtime exception");
		}
	}

	public static Point DownPoint;

	public static Point Diff_Point;

	public static bool Mouse_Down;

	private static Point Checked_Point;

	public static int CheckPointNo;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void MouseDown()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int MouseMove(Point[] Points, Point Mouse_Point, ref Point Moving_Point, double Move_Width, double Move_Height)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void MouseUpOrLeave()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool MinLinePoint(Point[] Points, Point InPutPoint, out Point OutPutPoint, out int Point_I, int Distance = 10)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static double CalcDistance(Point StarPoint, Point EndPoint)
	{
		throw new Exception("Runtime exception");
	}

	[DllImport("user32.dll")]
	public static extern bool SetCursorPos(int X, int Y);

	[DllImport("user32.dll")]
	public static extern void mouse_event(MouseEventFlag flags, uint dx, uint dy, uint data, int extraInfo);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetCursorPos(out POINT pt);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MzMouse()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MzMouse()
	{
		throw new Exception("Runtime exception");
	}
}
