using System;
using System.Runtime.CompilerServices;

namespace TUIO;

public class TuioTime
{
	private long seconds;

	private long micro_seconds;

	private static long start_seconds;

	private static long start_micro_seconds;

	public long Seconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public long Microseconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public long TotalMilliseconds
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public static TuioTime SessionTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public static TuioTime StartTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public static TuioTime SystemTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioTime()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioTime(long msec)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioTime(long sec, long usec)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioTime(TuioTime ttime)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TuioTime operator +(TuioTime atime, long us)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TuioTime operator +(TuioTime btime, TuioTime ttime)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TuioTime operator -(TuioTime btime, long us)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static TuioTime operator -(TuioTime btime, TuioTime ttime)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(TuioTime ttime)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void reset()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void initSession()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property SessionTime instead is recommended.")]
	public static TuioTime getSessionTime()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property StartTime instead is recommended.")]
	public static TuioTime getStartTime()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method is provided only for compatability with legacy code. Use of the property SystemTime instead is recommended.")]
	public static TuioTime getSystemTime()
	{
		throw new Exception("Runtime exception");
	}
}
