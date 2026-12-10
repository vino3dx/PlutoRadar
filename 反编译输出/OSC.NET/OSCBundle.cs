using System;
using System.Runtime.CompilerServices;

namespace OSC.NET;

public class OSCBundle : OSCPacket
{
	protected const string BUNDLE = "#bundle";

	private DateTime timestamp;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OSCBundle(DateTime ts, bool extendedMode = false)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OSCBundle(long ts, bool extendedMode = false)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OSCBundle(bool extendedMode = false)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void pack()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public new static OSCBundle Unpack(byte[] bytes, ref int start, int end, bool extendedMode = false)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public DateTime getTimeStamp()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Append(object value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool IsBundle()
	{
		throw new Exception("Runtime exception");
	}
}
