using System;
using System.Runtime.CompilerServices;

namespace OSC.NET;

public class OscTimeTag
{
	public static readonly DateTime Epoch;

	public static readonly OscTimeTag MinValue;

	private DateTime mTimeStamp;

	public uint SecondsSinceEpoch
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public uint FractionalSecond
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public DateTime DateTime
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OscTimeTag()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OscTimeTag(DateTime timeStamp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OscTimeTag(byte[] data)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public byte[] ToByteArray()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool Equals(OscTimeTag lhs, OscTimeTag rhs)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator ==(OscTimeTag lhs, OscTimeTag rhs)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator !=(OscTimeTag lhs, OscTimeTag rhs)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator <(OscTimeTag lhs, OscTimeTag rhs)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator <=(OscTimeTag lhs, OscTimeTag rhs)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator >(OscTimeTag lhs, OscTimeTag rhs)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool operator >=(OscTimeTag lhs, OscTimeTag rhs)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool IsValidTime(DateTime timeStamp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Set(DateTime timeStamp)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool Equals(object value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public bool Equals(OscTimeTag value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override int GetHashCode()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static OscTimeTag()
	{
		throw new Exception("Runtime exception");
	}
}
