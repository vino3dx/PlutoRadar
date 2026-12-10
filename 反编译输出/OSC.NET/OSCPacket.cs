using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace OSC.NET;

public abstract class OSCPacket
{
	public static readonly Encoding ASCIIEncoding8Bit;

	protected byte[] binaryData;

	protected string address;

	protected ArrayList values;

	public bool ExtendedVVVVMode
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			throw new Exception("Runtime exception");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
			throw new Exception("Runtime exception");
		}
	}

	public byte[] BinaryData
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	public string Address
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		set
		{
			throw new Exception("Runtime exception");
		}
	}

	public ArrayList Values
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			throw new Exception("Runtime exception");
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static OSCPacket()
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public OSCPacket(bool extendedMode = false)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void addBytes(ArrayList data, byte[] bytes)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static void padNull(ArrayList data)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] swapEndian(byte[] data)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static byte[] packInt(int value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static byte[] packLong(long value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static byte[] packFloat(float value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static byte[] packDouble(double value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static byte[] packString(string value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static byte[] packChar(char value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static byte[] packBlob(Stream value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static byte[] packTimeTag(DateTime value)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static byte[] packColor(Color col)
	{
		throw new Exception("Runtime exception");
	}

	protected abstract void pack();

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static int unpackInt(byte[] bytes, ref int start)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static long unpackLong(byte[] bytes, ref int start)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static float unpackFloat(byte[] bytes, ref int start)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static double unpackDouble(byte[] bytes, ref int start)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static string unpackString(byte[] bytes, ref int start)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static char unpackChar(byte[] bytes, ref int start)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static Stream unpackBlob(byte[] bytes, ref int start)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static Color unpackColor(byte[] bytes, ref int start)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected static DateTime unpackTimeTag(byte[] bytes, ref int start)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static OSCPacket Unpack(byte[] bytes, bool extendedMode = false)
	{
		throw new Exception("Runtime exception");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static OSCPacket Unpack(byte[] bytes, ref int start, int end, bool extendedMode = false)
	{
		throw new Exception("Runtime exception");
	}

	public abstract void Append(object value);

	public abstract bool IsBundle();
}
