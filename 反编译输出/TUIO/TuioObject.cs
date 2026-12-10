using System;
using System.Runtime.CompilerServices;

namespace TUIO;

public class TuioObject : TuioContainer
{
	protected int symbol_id;

	protected float angle;

	protected float rotation_speed;

	protected float rotation_accel;

	public static readonly int TUIO_ROTATING;

	public int SymbolID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public float Angle
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public float AngleDegrees
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public float RotationSpeed
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public float RotationAccel
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public override bool isMoving
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioObject(TuioTime ttime, long si, int sym, float xp, float yp, float a)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioObject(long si, int sym, float xp, float yp, float a)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioObject(TuioObject tobj)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void update(TuioTime ttime, float xp, float yp, float a, float xs, float ys, float rs, float ma, float ra)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void update(float xp, float yp, float a, float xs, float ys, float rs, float ma, float ra)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void update(TuioTime ttime, float xp, float yp, float a)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void update(TuioObject tobj)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public new void stop(TuioTime ttime)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property instead is recommended.")]
	public int getSymbolID()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property instead is recommended.")]
	public float getAngle()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property instead is recommended.")]
	public float getAngleDegrees()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property instead is recommended.")]
	public float getRotationSpeed()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property instead is recommended.")]
	public float getRotationAccel()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static TuioObject()
	{
		throw new Exception("Runtime exception");
	}
}
