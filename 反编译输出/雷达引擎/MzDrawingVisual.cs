using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

namespace 雷达引擎;

public class MzDrawingVisual : FrameworkElement
{
	private readonly List<Visual> Visuals;

	private DrawingVisual Layer;

	private Pen Point_Pen;

	private Pen Origin_Pen;

	private Brush Transparent_Brush;

	private int?[] ecg_points;

	private int currentStart;

	private double y_offset;

	private int ecg_max;

	private int ecg_min;

	protected override int VisualChildrenCount
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MzDrawingVisual()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MzDrawingVisual()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void DrawPoint(Point Origin, Point[] Points)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override Visual GetVisualChild(int index)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void OnRender(DrawingContext drawingContext)
	{
		throw new Exception("Runtime exception");
	}
}
