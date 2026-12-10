using System;
using System.Runtime.CompilerServices;

namespace OSC.NET;

public class OSCMessage : OSCPacket
{
	protected const char INTEGER = 'i';

	protected const char FLOAT = 'f';

	protected const char LONG = 'h';

	protected const char DOUBLE = 'd';

	protected const char STRING = 's';

	protected const char SYMBOL = 'S';

	protected const char BLOB = 'b';

	protected const char TIMETAG = 't';

	protected const char CHAR = 'c';

	protected const char COLOR = 'r';

	protected const char NIL = 'N';

	protected const char VECTOR2D = 'v';

	protected const char VECTOR3D = 'V';

	protected const char QUATERNION = 'q';

	protected const char MATRIX4 = 'M';

	protected string typeTag;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OSCMessage(string address, bool extendedMode = false)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OSCMessage(string address, object value, bool extendedMode = false)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected override void pack()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static OSCMessage Unpack(byte[] bytes, ref int start, bool extendedMode = false)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override void Append(object value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Fallback()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void AppendTag(char type)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override bool IsBundle()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public override string ToString()
	{
		throw new Exception("Runtime exception");
	}
}
