using System;
using System.Runtime.CompilerServices;

namespace TUIO;

public class TuioPoint
{
	protected float xpos;

	protected float ypos;

	protected TuioTime currentTime;

	protected TuioTime startTime;

	public float X
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public float Y
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public TuioTime TuioTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public TuioTime StartTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioPoint()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioPoint(float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioPoint(TuioPoint tpoint)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioPoint(TuioTime ttime, float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void update(TuioPoint tpoint)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void update(float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void update(TuioTime ttime, float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property instead is recommended.")]
	public float getX()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property instead is recommended.")]
	public float getY()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public float getDistance(float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public float getDistance(TuioPoint tpoint)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public float getAngle(float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public float getAngle(TuioPoint tpoint)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public float getAngleDegrees(float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public float getAngleDegrees(TuioPoint tpoint)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int getScreenX(int width)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public int getScreenY(int height)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property instead is recommended.")]
	public TuioTime getTuioTime()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property instead is recommended.")]
	public TuioTime getStartTime()
	{
		throw new Exception("Runtime exception");
	}
}
