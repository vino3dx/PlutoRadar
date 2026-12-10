using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace TUIO;

public abstract class TuioContainer : TuioPoint
{
	protected long session_id;

	protected float x_speed;

	protected float y_speed;

	protected float motion_speed;

	protected float motion_accel;

	protected LinkedList<TuioPoint> path;

	public const int TUIO_ADDED = 0;

	public const int TUIO_ACCELERATING = 1;

	public const int TUIO_DECELERATING = 2;

	public const int TUIO_STOPPED = 3;

	public const int TUIO_REMOVED = 4;

	protected int state;

	public long SessionID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public float XSpeed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public float YSpeed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public TuioPoint Position
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public List<TuioPoint> Path
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public float MotionSpeed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public float MotionAccel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public int TuioState
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public virtual bool isMoving
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioContainer(TuioTime ttime, long si, float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioContainer(long si, float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioContainer(TuioContainer tcon)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public new void update(TuioTime ttime, float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void stop(TuioTime ttime)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void update(TuioTime ttime, float xp, float yp, float xs, float ys, float ma)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void update(float xp, float yp, float xs, float ys, float ma)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void update(TuioContainer tcon)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void remove(TuioTime ttime)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property SessionID instead is recommended.")]
	public long getSessionID()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property XSpeed instead is recommended.")]
	public float getXSpeed()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property YSpeed instead is recommended.")]
	public float getYSpeed()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property Position instead is recommended.")]
	public TuioPoint getPosition()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property Path instead is recommended.")]
	public List<TuioPoint> getPath()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property MotionSpeed instead is recommended.")]
	public float getMotionSpeed()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property MotionAccel instead is recommended.")]
	public float getMotionAccel()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property TuioState instead is recommended.")]
	public int getTuioState()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property isMoving instead is recommended.")]
	public virtual bool getIsMoving()
	{
		throw new Exception("Runtime exception");
	}
}
