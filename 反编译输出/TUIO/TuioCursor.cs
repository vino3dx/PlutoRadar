using System;
using System.Runtime.CompilerServices;

namespace TUIO;

public class TuioCursor : TuioContainer
{
	protected int cursor_id;

	public int CursorID
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioCursor(TuioTime ttime, long si, int ci, float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioCursor(long si, int ci, float xp, float yp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public TuioCursor(TuioCursor tcur)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[Obsolete("This method has been depracated and is provided only for compatability with legacy code. The CursorID property should be used instead.")]
	public int getCursorID()
	{
		throw new Exception("Runtime exception");
	}
}
