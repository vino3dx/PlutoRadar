using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace 雷达引擎;

public class Correction
{
	public class location
	{
		public double lat;

		public double lng;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public location()
		{
			throw new Exception("Runtime exception");
		}
	}

	private PointF[] SingleRadarPolygon;

	private PointF[] SingleDesktopPolygon;

	private PointF[] ColumnsMarginPolygon;

	private PointF[] Triangle;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool GetIntersection(out PointF Intersection, PointF lineFirstStar, PointF lineFirstEnd, PointF lineSecondStar, PointF lineSecondEnd)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool CorrectMatrix(PointF InputPonint, PointF[,] RadarMatrix, PointF[,] DesktopMatrix, out PointF OutPutPoint)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public PointF CorrectPoint(PointF InputPonint, PointF[] SrcPolygon, PointF SrcPolygonCentre, PointF[] DstPolygon, PointF DstPolygonCentre)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool InPolygonCsharp(PointF[] PolygonPoints, PointF InputPonint)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static float CalcDistance(PointF StarPoint, PointF EndPoint)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static PointF CalcIntersectionPosition(PointF SrcPosition, PointF SrcSartPoint, PointF SrcEndPoint, PointF DstSartPoint, PointF DstEndPoint)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsInPolygon(PointF CheckPoint, PointF[] PolygonPoints)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool isPointInPolygon(location point, List<location> pts)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool issddf(PointF InputPonint, PointF[] Points)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public Correction()
	{
		throw new Exception("Runtime exception");
	}
}
