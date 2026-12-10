using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace _0008_0006_0006_0001_000A_000B_0005_0004;

internal class _0017_0011_000A_0016_0004_0007
{
	public struct _0001_0008_001A_0015_0015_0009
	{
		public _0009_0001_0011_000F_0011_000C_000B_0002 _0017_0011_000A_0016_0004_0007;

		public IntPtr image;

		public ulong _0012_000B_0007_000F_000E_0011;

		public List<KeyValuePair<string, IntPtr>> symList;
	}

	public static List<KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009>> mod_list;

	public static IntPtr _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(IntPtr _0015_0004_0009_0015_000E_0016, int _0008_0009_0003_0004_000E_0012)
	{
		return (nint)new IntPtr(((IntPtr)(nint)_0015_0004_0009_0015_000E_0016).ToInt64() + _0008_0009_0003_0004_000E_0012);
	}

	private static void _001A_0001_0017_0018_000F_0008(byte[] _0003_0003_0003_0002_0004_0003_0002_0002_0002_0001_0004_0002_0004_0003_0003_0002, IntPtr _0003_0011_0010_0012_0004_000A, IntPtr _000C_0018_0014_000B_0011_0012, int _000D_000C_0006_000F_0004_000A_0002_000A)
	{
		_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004 obj = default(_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004);
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 1;
		}
		_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0007_0004_0004_0004_0005_0006_0001_0007_0001_0007(ref obj, _0003_0003_0003_0002_0004_0003_0002_0002_0002_0001_0004_0002_0004_0003_0003_0002, 16);
		byte[] _000C_000D_0014_0005_0012_000F = (byte[])(object)new byte[_000D_000C_0006_000F_0004_000A_0002_000A];
		byte[] destination = _000C_000D_0014_0005_0012_000F;
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		Marshal.Copy(_000C_0018_0014_000B_0011_0012, destination, 0, _000D_000C_0006_000F_0004_000A_0002_000A);
		_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0005_0003_0003_0005_0003_0003_0005_0007_0007_0001(ref obj, _000C_000D_0014_0005_0012_000F, ref _000C_000D_0014_0005_0012_000F, _000D_000C_0006_000F_0004_000A_0002_000A);
		byte[] source = _000C_000D_0014_0005_0012_000F;
		if (1 == 0)
		{
			_ = 3;
		}
		Marshal.Copy(source, 0, _0003_0011_0010_0012_0004_000A, _000D_000C_0006_000F_0004_000A_0002_000A);
	}

	public unsafe static IntPtr _001C_0015_0004_0005_0013_0005(_0010_000D_000C_0017_0009_0013 _0006_000B_0007_0003_000E_0009_0004_0003, IntPtr _0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004)
	{
		IntPtr zero = IntPtr.Zero;
		int num = Marshal.ReadInt32(_0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004, 0);
		byte[] array = (byte[])(object)new byte[16];
		IntPtr source = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004, 8);
		if (false)
		{
			_ = 8;
		}
		Marshal.Copy(source, array, 0, 16);
		IntPtr intPtr = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004, 24);
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 1;
		}
		IntPtr intPtr2 = intPtr;
		zero = Marshal.AllocHGlobal(num);
		_001A_0001_0017_0018_000F_0008(array, zero, intPtr2, num);
		int num2 = Marshal.ReadInt32(zero, 0);
		IntPtr intPtr3 = zero;
		if (false)
		{
			_ = 8;
		}
		IntPtr intPtr4 = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(intPtr3, num2);
		if (false)
		{
			_ = 7;
		}
		IntPtr intPtr5 = intPtr4;
		_0009_0001_0011_000F_0011_000C_000B_0002 obj = new _0009_0001_0011_000F_0011_000C_000B_0002((byte*)((IntPtr)(nint)intPtr5).ToPointer());
		obj._0005_0004_0001_0005_0005_0005_0003_0004_0001_0004();
		obj._0019_0008_0011_0010_000B_0003();
		obj._0009_0013_0018_0014_001A_000F();
		obj._000D_0007_0016_000A_0004_0001();
		_0001_0008_001A_0015_0015_0009 value = default(_0001_0008_001A_0015_0015_0009);
		value._0017_0011_000A_0016_0004_0007 = obj;
		value.image = obj._0005_0001_0003_0005_0003_0004_0007_0007_0007_0001_0001_0002();
		value._0012_000B_0007_000F_000E_0011 = obj._0007_0009_0008_0008_0003_0006_000A_0005();
		IntPtr image = value.image;
		List<KeyValuePair<string, IntPtr>> symList = new List<KeyValuePair<string, IntPtr>>();
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		value.symList = symList;
		obj._0005_0005_0002_0002_0003_0005_0006_0004_0001_0002_0001_0003(value.symList);
		obj._000E_0004_0004_000C_0005_0002_0001_0006();
		Marshal.FreeHGlobal(zero);
		List<KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009>> list = mod_list;
		KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009> item = new KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009>(image, value);
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		list.Add(item);
		return image;
	}

	public static void _0003_000B_0002_000B_0005_0003_0001_0006(IntPtr _000C_001C_0015_0010_001D_001F)
	{
		List<KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009>> list = mod_list;
		if (1 == 0)
		{
			_ = 4;
		}
		List<KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009>>.Enumerator enumerator = list.GetEnumerator();
		try
		{
			if (false)
			{
				_ = -1;
			}
			while (enumerator.MoveNext())
			{
				KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009> current = enumerator.Current;
				if (current.Key == _000C_001C_0015_0010_001D_001F)
				{
					_0009_0001_0011_000F_0011_000C_000B_0002 obj = current.Value._0017_0011_000A_0016_0004_0007;
					if (1 == 0)
					{
						_ = 2;
					}
					obj._0006_000D_0007_0014_0019_0006();
				}
			}
		}
		finally
		{
			if (1 == 0)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			if (false)
			{
				_ = 1;
			}
			((IDisposable)enumerator).Dispose();
		}
	}

	public static IntPtr _0001_0009_0011_0004_0005_0002(IntPtr _000C_001C_0015_0010_001D_001F, string _000A_0016_000D_0013_0004_000E)
	{
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = -1;
		}
		List<KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009>>.Enumerator enumerator = mod_list.GetEnumerator();
		try
		{
			while (true)
			{
				if (1 == 0)
				{
					_ = 2;
				}
				if (!enumerator.MoveNext())
				{
					break;
				}
				KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009> current = enumerator.Current;
				if (!(current.Key == _000C_001C_0015_0010_001D_001F))
				{
					continue;
				}
				List<KeyValuePair<string, IntPtr>>.Enumerator enumerator2 = current.Value.symList.GetEnumerator();
				try
				{
					while (true)
					{
						if (1 == 0)
						{
							_ = -1;
						}
						if (enumerator2.MoveNext())
						{
							KeyValuePair<string, IntPtr> current2 = enumerator2.Current;
							if (((string)(object)current2.Key).Equals(_000A_0016_000D_0013_0004_000E))
							{
								return current2.Value;
							}
							continue;
						}
						break;
					}
				}
				finally
				{
					((IDisposable)enumerator2).Dispose();
				}
			}
		}
		finally
		{
			if (false)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			((IDisposable)enumerator).Dispose();
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 5;
		}
		return IntPtr.Zero;
	}

	static _0017_0011_000A_0016_0004_0007()
	{
		List<KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009>> list = new List<KeyValuePair<IntPtr, _0001_0008_001A_0015_0015_0009>>();
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		mod_list = list;
	}
}
public class _000A_000A_000F_0006_0002_000C_000A_0008 : _0008_0006_0006_0001_000A_000B_0005_0004._0006_000A_0003_0006_0003_0004_0004_0005<_0016_0010_0007_0004_0013_000F, _0006_0008_0009_0009_0009_0009_0006_0004_0007_0003>
{
	public unsafe _000A_000A_000F_0006_0002_000C_000A_0008(byte* data, ulong offset)
	{
		if (1 == 0)
		{
			_ = 7;
		}
		base._002Ector(data, offset, 0uL);
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 0;
		}
		_count = 0uL;
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		while (base[_count].Tag != 0)
		{
			if (1 == 0)
			{
				_ = 4;
			}
			ulong count = _count + 1;
			if (false)
			{
				_ = 4;
			}
			_count = count;
		}
		_count++;
	}

	protected unsafe override _0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 Construct(void* ptr)
	{
		_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 result = new _0006_0008_0009_0009_0009_0009_0006_0004_0007_0003(_memory, (_0016_0010_0007_0004_0013_000F*)ptr);
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		return result;
	}
}
public class _0014_000F_0015_000F_0009_000C : _0008_0006_0006_0001_000A_000B_0005_0004._0006_000A_0003_0006_0003_0004_0004_0005<_0010_0007_0005_000F_0016_0010, _000D_0010_0005_0011_000D_000A>
{
	public unsafe _0014_000F_0015_000F_0009_000C(byte* data, ulong offset, ulong count)
	{
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 5;
		}
		base._002Ector(data, offset, count);
	}

	protected unsafe override _000D_0010_0005_0011_000D_000A Construct(void* ptr)
	{
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		return new _000D_0010_0005_0011_000D_000A(_memory, (_0010_0007_0005_000F_0016_0010*)ptr);
	}
}
public class _0006_000A_0004_000A_0009_0010
{
	private unsafe byte* _0011_0013_000B_0004_0005_000C_000D_0002;

	private unsafe _0006_0001_0014_0007_0001_0007_000E_0002* _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005;

	private string _000A_0016_000D_0013_0004_000E;

	public readonly _000A_000A_000F_0006_0002_000C_000A_0008 _0001_0008_0002_0002_0001_0001_0005_0008_0007_0003;

	public unsafe _0010_000C_0003_0009_000F_0010 Type
	{
		get
		{
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			_0006_0001_0014_0007_0001_0007_000E_0002* intPtr = _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005;
			if (1 == 0)
			{
				_ = 5;
			}
			return intPtr->_0004_0008_0008_0003_000A_0004_0006_0005;
		}
	}

	public unsafe ulong Offset
	{
		get
		{
			if (1 == 0)
			{
				_ = 2;
			}
			if (false)
			{
				_ = -1;
			}
			_0006_0001_0014_0007_0001_0007_000E_0002* intPtr = _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005;
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			UIntPtr offset = intPtr->Offset;
			if (false)
			{
				_ = 1;
			}
			ulong result = (ulong)offset;
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 4;
			}
			return result;
		}
	}

	public unsafe UIntPtr Pointer
	{
		get
		{
			if (1 == 0)
			{
				_ = 2;
			}
			if (false)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			_0006_0001_0014_0007_0001_0007_000E_0002* intPtr = _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005;
			if (1 == 0)
			{
				_ = 5;
			}
			return (UIntPtr)(void*)intPtr;
		}
	}

	public unsafe ulong Size
	{
		get
		{
			if (false)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			_0006_0001_0014_0007_0001_0007_000E_0002* intPtr = _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005;
			if (1 == 0)
			{
				_ = 7;
			}
			ulong result = (ulong)intPtr->Size;
			if (false)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 8;
			}
			return result;
		}
	}

	public unsafe ulong EntrySize
	{
		get
		{
			if (1 == 0)
			{
				_ = -1;
			}
			_0006_0001_0014_0007_0001_0007_000E_0002* intPtr = _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005;
			if (false)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			return (ulong)intPtr->EntrySize;
		}
	}

	public unsafe _0006_000A_0004_000A_0009_0010(byte* memory, _0006_0001_0014_0007_0001_0007_000E_0002* obj, byte* namePtr = null)
	{
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		base._002Ector();
		_0011_0013_000B_0004_0005_000C_000D_0002 = memory;
		_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005 = obj;
		if (namePtr != null)
		{
			_000A_0016_000D_0013_0004_000E = Marshal.PtrToStringAnsi((IntPtr)(void*)namePtr);
		}
		if (obj->_0004_0008_0008_0003_000A_0004_0006_0005 == _0010_000C_0003_0009_000F_0010._0008_0005_000F_0003_0007_0005)
		{
			if (1 == 0)
			{
				_ = 7;
			}
			_000A_000A_000F_0006_0002_000C_000A_0008 obj2 = new _000A_000A_000F_0006_0002_000C_000A_0008(memory, (ulong)obj->Offset);
			if (1 == 0)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 0;
			}
			_0001_0008_0002_0002_0001_0001_0005_0008_0007_0003 = obj2;
		}
	}

	public unsafe byte* _0001_0002_0001_0004_0003_0005_0003_0005_0003_0007()
	{
		if (1 == 0)
		{
			_ = 1;
		}
		byte* num = _0011_0013_000B_0004_0005_000C_000D_0002;
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 8;
		}
		byte* result = num + (ulong)_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->Offset;
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		return result;
	}
}
public class _0013_0012_0007_0002_0013_0013 : _0008_0006_0006_0001_000A_000B_0005_0004._0003_0005_0006_0006_0001_0001_0006_0004_0001_0007<_0006_000A_0004_000A_0009_0010>, IEnumerable<_0006_000A_0004_000A_0009_0010>, IEnumerable, _0008_0006_0006_0001_000A_000B_0005_0004._0002_0002_0009_0005_0002_0003_0007_0009<_0006_000A_0004_000A_0009_0010>
{
	[CompilerGenerated]
	private sealed class _0003_000E_0003_0001_0007_0008_0005_0003 : IEnumerator<_0006_000A_0004_000A_0009_0010>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private _0006_000A_0004_000A_0009_0010 _003C_003E2__current;

		public _0013_0012_0007_0002_0013_0013 _003C_003E4__this;

		private int _003Ci_003E5__2;

		_0006_000A_0004_000A_0009_0010 IEnumerator<_0006_000A_0004_000A_0009_0010>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _0003_000E_0003_0001_0007_0008_0005_0003(int _003C_003E1__state)
		{
			if (false)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 5;
			}
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			if (1 == 0)
			{
				_ = 7;
			}
			int num = _003C_003E1__state;
			if (false)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 6;
			}
			_0013_0012_0007_0002_0013_0013 obj = _003C_003E4__this;
			if (num != 0)
			{
				if (1 == 0)
				{
					_ = 5;
				}
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				int num2 = _003Ci_003E5__2;
				if (false)
				{
					_ = 2;
				}
				int num3 = num2 + 1;
				_003Ci_003E5__2 = num3;
			}
			else
			{
				_003C_003E1__state = -1;
				if (1 == 0)
				{
					_ = 5;
				}
				if (1 == 0)
				{
					_ = 7;
				}
				_003Ci_003E5__2 = 0;
			}
			if (_003Ci_003E5__2 < obj._0003_0004_0003_0002_0007_0008_0002_0008_0005_0005)
			{
				_003C_003E2__current = obj[_003Ci_003E5__2];
				_003C_003E1__state = 1;
				if (1 == 0)
				{
					_ = 8;
				}
				if (1 == 0)
				{
					_ = 2;
				}
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _0014_000F_0014_0003_0016_0010 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public _0013_0012_0007_0002_0013_0013 _003C_003E4__this;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _0014_000F_0014_0003_0016_0010(int _003C_003E1__state)
		{
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			if (false)
			{
				_ = -1;
			}
			_0013_0012_0007_0002_0013_0013 obj = _003C_003E4__this;
			if (false)
			{
				_ = 7;
			}
			_0013_0012_0007_0002_0013_0013 obj2 = obj;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				if (1 == 0)
				{
					_ = 2;
				}
				_003C_003E1__state = -1;
				if (false)
				{
					_ = 6;
				}
				if (false)
				{
					_ = 3;
				}
				if (false)
				{
					_ = 6;
				}
				if (1 == 0)
				{
					_ = 2;
				}
				if (false)
				{
					_ = 4;
				}
				int num2 = _003Ci_003E5__2 + 1;
				_003Ci_003E5__2 = num2;
			}
			else
			{
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
			}
			if (_003Ci_003E5__2 < obj2._0003_0004_0003_0002_0007_0008_0002_0008_0005_0005)
			{
				if (1 == 0)
				{
					_ = 3;
				}
				_003C_003E2__current = obj2[_003Ci_003E5__2];
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private unsafe byte* _0011_0013_000B_0004_0005_000C_000D_0002;

	private unsafe _0006_0001_0014_0007_0001_0007_000E_0002* _0010_0011_000A_000C_0003_0003_0002_0004;

	private int _0003_0004_0003_0002_0007_0008_0002_0008_0005_0005;

	private unsafe byte* _0001_0002_0001_0001_0005_0005_0005_0004_0002_0001_0002_0003;

	public unsafe _0006_000A_0004_000A_0009_0010 this[int index]
	{
		get
		{
			if (index >= _0003_0004_0003_0002_0007_0008_0002_0008_0005_0005)
			{
				IndexOutOfRangeException ex = new IndexOutOfRangeException($"Index {(int)index} out of range {(int)_0003_0004_0003_0002_0007_0008_0002_0008_0005_0005}");
				if (false)
				{
					_ = 3;
				}
				if (1 == 0)
				{
					_ = 4;
				}
				throw ex;
			}
			byte* memory = _0011_0013_000B_0004_0005_000C_000D_0002;
			_0006_0001_0014_0007_0001_0007_000E_0002* obj = _0010_0011_000A_000C_0003_0003_0002_0004 + index;
			byte* num = _0001_0002_0001_0001_0005_0005_0005_0004_0002_0001_0002_0003;
			if (1 == 0)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			_0006_0001_0014_0007_0001_0007_000E_0002* num2 = _0010_0011_000A_000C_0003_0003_0002_0004;
			nint num3 = index;
			if (false)
			{
				_ = 2;
			}
			nint num4 = num3 * sizeof(_0006_0001_0014_0007_0001_0007_000E_0002);
			if (1 == 0)
			{
				_ = 8;
			}
			_0006_000A_0004_000A_0009_0010 result = new _0006_000A_0004_000A_0009_0010(memory, obj, num + ((_0006_0001_0014_0007_0001_0007_000E_0002*)((byte*)num2 + num4))->_0003_0005_0006_0006_0004_0004_0003_0008_0003_0004);
			if (false)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 6;
			}
			return result;
		}
	}

	public int Count
	{
		get
		{
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			return _0003_0004_0003_0002_0007_0008_0002_0008_0005_0005;
		}
	}

	public unsafe _0013_0012_0007_0002_0013_0013(byte* data, ulong offset, int count, int nameIndex = -1)
	{
		_0011_0013_000B_0004_0005_000C_000D_0002 = data;
		if (false)
		{
			_ = 7;
		}
		_0010_0011_000A_000C_0003_0003_0002_0004 = (_0006_0001_0014_0007_0001_0007_000E_0002*)(data + offset);
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 8;
		}
		_0003_0004_0003_0002_0007_0008_0002_0008_0005_0005 = count;
		if (nameIndex != 0)
		{
			if (false)
			{
				_ = 0;
			}
			_0006_000A_0004_000A_0009_0010 obj = new _0006_000A_0004_000A_0009_0010(_0011_0013_000B_0004_0005_000C_000D_0002, _0010_0011_000A_000C_0003_0003_0002_0004 + nameIndex, null);
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			_0001_0002_0001_0001_0005_0005_0005_0004_0002_0001_0002_0003 = obj._0001_0002_0001_0004_0003_0005_0003_0005_0003_0007();
		}
	}

	public IEnumerator<_0006_000A_0004_000A_0009_0010> GetEnumerator()
	{
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		_0003_000E_0003_0001_0007_0008_0005_0003 result = new _0003_000E_0003_0001_0007_0008_0005_0003(0)
		{
			_003C_003E4__this = this
		};
		if (1 == 0)
		{
			_ = 3;
		}
		return result;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		_0014_000F_0014_0003_0016_0010 obj = new _0014_000F_0014_0003_0016_0010(0);
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 0;
		}
		obj._003C_003E4__this = this;
		return obj;
	}
}
public class _0004_000B_000D_0004_0006_0014 : _0008_0006_0006_0001_000A_000B_0005_0004._0006_000A_0003_0006_0003_0004_0004_0005<_0007_0001_0008_0007_0005_0004_0002_0003, _0006_0006_0003_0004_0006_0006_0003_0003_0001_0002>
{
	public unsafe _0004_000B_000D_0004_0006_0014(byte* data, ulong offset, ulong count)
	{
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 1;
		}
		base._002Ector(data, offset, count);
	}

	protected unsafe override _0006_0006_0003_0004_0006_0006_0003_0003_0001_0002 Construct(void* ptr)
	{
		_0006_0006_0003_0004_0006_0006_0003_0003_0001_0002 result = new _0006_0006_0003_0004_0006_0006_0003_0003_0001_0002(_memory, (_0007_0001_0008_0007_0005_0004_0002_0003*)ptr);
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		return result;
	}
}
public enum _000A_0009_0012_0007_0009_0005_0007_0003 : byte
{
	_0007_0007_0004_0001_0002_0001_0001_0001_0006_0003 = 0,
	_0002_0014_000A_000C_0010_0012 = 3
}
public enum _0019_0003_0010_0013_0014_000F : ushort
{
	_0007_0001_0015_000C_000B_000D = 0,
	_0008_0010_0002_0017_0004_000F = 3,
	_0012_0019_0008_0006_000D_0003 = 40,
	_0007_0006_0011_0011_000D_0002_0008_0003 = 50,
	_0002_0005_0006_0006_0002_0007_0005_0006_0007_0007 = 62,
	_000B_0001_0007_0008_0003_0003 = 183
}
public struct _0016_0010_0007_0004_0013_000F
{
	[StructLayout(LayoutKind.Explicit)]
	public struct _0001_0003_0006_0004_0005_0002_0004_0005_0005_0006_0003_0002
	{
		[FieldOffset(0)]
		public UIntPtr Value;

		[FieldOffset(0)]
		public UIntPtr Ptr;
	}

	public UIntPtr Tag;

	public _0001_0003_0006_0004_0005_0002_0004_0005_0005_0006_0003_0002 _0013_0005_0010_0008_0001_0007;
}
[Flags]
public enum _000F_0014_001D_0003_0019_000B
{
	_0006_000C_0009_000C_0005_0016 = 1,
	_0017_000A_000F_000D_0013_0018 = 2,
	_0003_0007_000D_0006_0002_0001_000A_0008 = 4
}
public enum _0013_0004_0005_0008_0018_0013 : uint
{
	_0016_0003_0015_0015_000D_0010 = 0u,
	_000E_0005_0001_000E_000E_0005_0007_0003 = 1u,
	_0008_0005_000F_0003_0007_0005 = 2u,
	_0006_0007_000B_0013_0016_0003 = 3u,
	_0015_0013_001A_0012_000C_0017 = 4u,
	_0003_0003_0001_000E_0009_0005 = 5u,
	_0005_0009_0003_0002_0006_000A_000B_0008 = 6u,
	_0008_0005_0007_000B_000D_000E_0001_000A = 7u,
	_0006_0008_0005_0006_0001_0001_0007_0007_0003_0003 = 1610612736u,
	_000B_0006_000E_0011_000A_0004 = 1879048191u,
	_0007_0007_0006_0008_0002_0001_0004_0007_0003_0004 = 1879048192u,
	_0003_0003_0001_0002_0004_0002_0002_0003_0003_0002_0005_0004 = 2147483647u
}
public struct _0010_0007_0005_000F_0016_0010
{
	public UIntPtr Offset;

	public UIntPtr Info;

	public IntPtr Addend;
}
public struct _0007_0014_0013_000D_000C_0009
{
	private enum _0008_0010_0002_0017_0004_000F : uint
	{
		_0007_0001_0015_000C_000B_000D = 0u,
		_0010_000D_0010_000F_000D_0001_000B_0002 = 1u,
		_0003_000E_0008_0003_0008_000B = 2u,
		_0003_0001_0001_0001_0001_0002_0002_0004_0004_0001_0001_0003_0002_0002_0003_0002 = 3u,
		_0004_0004_0001_0006_0004_0006_0001_0003_0001_0005 = 4u,
		_0004_0003_0007_0005_0002_0008_0007_0001 = 5u,
		_000D_0018_0018_0004_0019_0018 = 6u,
		_0002_000D_0007_0001_0002_0008_0005_0006 = 7u,
		_000C_0004_0008_0002_0006_000C_0008_0003 = 8u,
		_0006_0005_000B_0007_0006_0004_0001_0005 = 9u,
		_000A_0013_000B_000D_000A_0014 = 10u,
		_0007_0002_0003_000E_0009_0002 = 11u,
		_0001_0006_0005_0006_0001_0009_0005_0004_0003_0006 = 20u,
		_0004_0001_0002_0002_0001_0007_0007_0004_0006_0005 = 21u,
		_0006_0004_0005_0004_0002_0002_0007_0004_0001_0007 = 22u,
		_0004_0005_0005_0005_0001_000A_0003_000A = 23u,
		_000D_0001_0012_0008_000E_0007 = 35u,
		_0006_0005_0005_0003_0001_0003_0006_0004_0006_0003_0005_0002 = 36u,
		_0002_0002_0009_0007_0003_000C_000B_0004 = 38u
	}

	private enum _0002_0005_0006_0006_0002_0007_0005_0006_0007_0007 : uint
	{
		_0007_0001_0015_000C_000B_000D = 0u,
		_000E_0012_0016_0005_0015_0013 = 1u,
		_0003_000E_0008_0003_0008_000B = 2u,
		_0003_0001_0001_0001_0001_0002_0002_0004_0004_0001_0001_0003_0002_0002_0003_0002 = 3u,
		_0004_0004_0001_0006_0004_0006_0001_0003_0001_0005 = 4u,
		_0004_0003_0007_0005_0002_0008_0007_0001 = 5u,
		_000D_0018_0018_0004_0019_0018 = 6u,
		_0002_000D_0007_0001_0002_0008_0005_0006 = 7u,
		_000C_0004_0008_0002_0006_000C_0008_0003 = 8u,
		_000F_000A_0004_000B_0001_0013 = 9u,
		_0010_000D_0010_000F_000D_0001_000B_0002 = 10u,
		_0006_0005_000D_000B_0009_0011_0010_0002 = 11u,
		_0001_0006_0005_0006_0001_0009_0005_0004_0003_0006 = 12u,
		_0004_0001_0002_0002_0001_0007_0007_0004_0006_0005 = 13u,
		_0006_0004_0005_0004_0002_0002_0007_0004_0001_0007 = 14u,
		_0004_0005_0005_0005_0001_000A_0003_000A = 15u,
		_000A_0006_000D_000D_000B_0003_000B_0005 = 16u,
		_0007_0009_000C_000D_0002_0009_0001_0001 = 17u,
		_000F_0003_0003_0009_0013_0009 = 24u,
		_0007_0006_0001_0004_0001_0004_0002_0005_0007_0007 = 25u,
		_0004_0005_0005_0002_0005_0002_0005_0004_0005_0004_0001_0004_0001_0002 = 26u,
		_0002_0002_0009_0007_0003_000C_000B_0004 = 32u,
		_0008_0006_0005_0008_0008_0003_0007_0004 = 33u
	}

	private uint _0008_0009_0004_0009_0002_0009_0007_0003_0004_0006;

	public static readonly uint _0007_0001_0015_000C_000B_000D = ((IntPtr.Size == 8) ? 0u : 0u);

	public static readonly uint _000C_0004_0008_0002_0006_000C_0008_0003;

	public static readonly uint _000D_0018_0018_0004_0019_0018;

	public static readonly uint _0002_000D_0007_0001_0002_0008_0005_0006;

	public static readonly uint _000E_0012_0016_0005_0015_0013;

	public static readonly uint _0001_0006_0005_0006_0001_0009_0005_0004_0003_0006;

	public static readonly uint _0007_0007_0004_0005_0007_0002_0002_0006_0002_0006;

	public static readonly uint _0005_0006_0004_0003_0003_0002_0003_0004_0006_0002;

	public _0007_0014_0013_000D_000C_0009(ulong value)
	{
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		int num = (int)value;
		if (1 == 0)
		{
			_ = 7;
		}
		_0008_0009_0004_0009_0002_0009_0007_0003_0004_0006 = (uint)num;
	}

	public bool _0004_000B_0008_000A_000B_000D_000E_0004()
	{
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		bool result = _0008_0009_0004_0009_0002_0009_0007_0003_0004_0006 == _0007_0001_0015_000C_000B_000D;
		if (false)
		{
			_ = 3;
		}
		return result;
	}

	public bool _0004_0003_0004_0002_0001_0003_0003_0001_0004_0002_0004_0003_0002_0002()
	{
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 8;
		}
		uint num = _0008_0009_0004_0009_0002_0009_0007_0003_0004_0006;
		uint num2 = _000C_0004_0008_0002_0006_000C_0008_0003;
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 7;
		}
		return num == num2;
	}

	public bool _0010_0002_0007_000A_000D_0011_0005_0003()
	{
		uint num = _0008_0009_0004_0009_0002_0009_0007_0003_0004_0006;
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		return num == _000D_0018_0018_0004_0019_0018;
	}

	public bool _0009_0007_0001_0002_0014_0007()
	{
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		uint num = _0008_0009_0004_0009_0002_0009_0007_0003_0004_0006;
		if (false)
		{
			_ = 3;
		}
		return num == _0002_000D_0007_0001_0002_0008_0005_0006;
	}

	public bool _0002_0009_0009_0008_000E_000A_0011_0003()
	{
		if (IntPtr.Size != 8)
		{
			return false;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		uint num = _0008_0009_0004_0009_0002_0009_0007_0003_0004_0006;
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 3;
		}
		return num == _000E_0012_0016_0005_0015_0013;
	}

	public bool _0001_000C_0009_000E_000D_0003_0009_0003()
	{
		if (false)
		{
			_ = 2;
		}
		uint num = _0008_0009_0004_0009_0002_0009_0007_0003_0004_0006;
		if (1 == 0)
		{
			_ = 5;
		}
		uint num2 = _0001_0006_0005_0006_0001_0009_0005_0004_0003_0006;
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 2;
		}
		return num == num2;
	}

	public bool _0008_0018_000D_0001_0016_0005()
	{
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 1;
		}
		uint num = _0008_0009_0004_0009_0002_0009_0007_0003_0004_0006;
		uint num2 = _0007_0007_0004_0005_0007_0002_0002_0006_0002_0006;
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		return num == num2;
	}

	public bool _0004_000D_000C_000E_0007_0006_0003_0003()
	{
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		uint num = _0008_0009_0004_0009_0002_0009_0007_0003_0004_0006;
		uint num2 = _0005_0006_0004_0003_0003_0002_0003_0004_0006_0002;
		if (false)
		{
			_ = 5;
		}
		bool result = num == num2;
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		return result;
	}

	[SpecialName]
	public static _0007_0014_0013_000D_000C_0009 _0007_0006_0004_0015_0005_0016(ulong _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002)
	{
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		return new _0007_0014_0013_000D_000C_0009(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002);
	}

	[SpecialName]
	public static uint _0007_0006_0004_0015_0005_0016(_0007_0014_0013_000D_000C_0009 _000E_000D_0008_0007_0008_0005_000B_0006)
	{
		_0007_0014_0013_000D_000C_0009 obj = _000E_000D_0008_0007_0008_0005_000B_0006;
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 1;
		}
		uint result = obj._0008_0009_0004_0009_0002_0009_0007_0003_0004_0006;
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		return result;
	}

	[SpecialName]
	public static ulong _0007_0006_0004_0015_0005_0016(_0007_0014_0013_000D_000C_0009 _000E_000D_0008_0007_0008_0005_000B_0006)
	{
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 7;
		}
		return _000E_000D_0008_0007_0008_0005_000B_0006._0008_0009_0004_0009_0002_0009_0007_0003_0004_0006;
	}

	static _0007_0014_0013_000D_000C_0009()
	{
		int num;
		if (IntPtr.Size == 8)
		{
			num = 8;
		}
		else
		{
			if (false)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 0;
			}
			num = 8;
		}
		_000C_0004_0008_0002_0006_000C_0008_0003 = (uint)num;
		int num2;
		if (IntPtr.Size == 8)
		{
			num2 = 6;
		}
		else
		{
			if (false)
			{
				_ = 3;
			}
			num2 = 6;
		}
		_000D_0018_0018_0004_0019_0018 = (uint)num2;
		_0002_000D_0007_0001_0002_0008_0005_0006 = ((IntPtr.Size == 8) ? 7u : 7u);
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 8;
		}
		_000E_0012_0016_0005_0015_0013 = 1u;
		_0001_0006_0005_0006_0001_0009_0005_0004_0003_0006 = ((IntPtr.Size == 8) ? 12u : 20u);
		_0007_0007_0004_0005_0007_0002_0002_0006_0002_0006 = ((IntPtr.Size == 8) ? 16u : 35u);
		_0005_0006_0004_0003_0003_0002_0003_0004_0006_0002 = ((IntPtr.Size == 8) ? 17u : 36u);
	}
}
[Flags]
public enum _0008_0010_000A_000E_000B_0010 : ulong
{
	_001C_0013_0018_0010_0001_001A = 1uL,
	_0004_0002_0006_0005_0006_0002_0004_0001_0002_0006_0001_0003 = 2uL,
	_0004_0002_0004_0003_0001_0001_0003_0003_0002_0003_0001_0002_0001_0002 = 4uL,
	_0005_0005_0008_0009_0007_0005_0008_0009_0004_0002 = 0x10uL,
	_0001_0004_0002_0008_0008_0005_0001_0008 = 0x20uL,
	_000F_0016_0011_000B_000D_0011 = 0x40uL,
	_0013_001A_0005_0012_0018_001F = 0x80uL,
	_000F_000F_0018_0007_0012_0005 = 0x100uL,
	_0006_0004_0004_0003_0001_0005_0001_0003_0005_0005 = 0x200uL,
	_0008_0005_0007_000B_000D_000E_0001_000A = 0x400uL,
	_000E_0002_0008_0004_0008_0009_000A_0009 = 0xFF00000uL,
	_0001_0010_0001_0019_0003_000A = 0xF0000000uL
}
public enum _0010_000C_0003_0009_000F_0010 : uint
{
	_0016_0003_0015_0015_000D_0010 = 0u,
	_0007_0002_0001_000E_0007_000A = 1u,
	_0004_0006_0009_0006_0008_0001_000B_0005 = 2u,
	_0007_0005_0001_0001_0003_0001_0001_0007_0006_0001 = 3u,
	_0009_0001_0008_0009_0004_0006_0006_0005 = 4u,
	_000E_0010_0003_0001_0009_0015 = 5u,
	_0008_0005_000F_0003_0007_0005 = 6u,
	_0015_0013_001A_0012_000C_0017 = 7u,
	_0012_0012_0006_000F_0012_000F = 8u,
	_0002_0008_0017_000E_0014_000D = 9u,
	_0003_0003_0001_000E_0009_0005 = 10u,
	_000E_0014_0015_0006_0007_0001 = 11u,
	_0001_0009_0003_0003_0008_000B_000B_0001 = 14u,
	_000C_000F_0013_0009_000F_0004 = 15u,
	_0014_0016_001B_0011_0018_0011 = 16u,
	_0006_0004_0004_0003_0001_0005_0001_0003_0005_0005 = 17u,
	_0008_0003_0007_0002_000A_0004_0004_0007 = 18u,
	_0006_000F_0003_0012_0012_0013 = 19u,
	_0006_0008_0005_0006_0001_0001_0007_0007_0003_0003 = 1610612736u
}
[Flags]
public enum _0005_0003_0003_001E_0011_0003
{
	_0003_0007_000D_0006_0002_0001_000A_0008 = 1,
	_0017_000A_000F_000D_0013_0018 = 2,
	_0006_000C_0009_000C_0005_0016 = 4,
	_0003_0006_0010_0016_000B_0018 = 7,
	_0007_0001_0015_000C_000B_000D = 0
}
public interface _0004_0010_0011_0001_000A_0017
{
	string Int32ToHex(int int32);

	string Int16ToHex(int int16);

	string Int8ToHex(int int8);

	string Argument(int ordinal);

	string EscapedString(string str);

	string Label(int offset);

	string MultipleLabels(int[] offsets);

	string SigByteArrayToString(byte[] sig);
}
public class _0019_0011_0006_0009_0014_0018 : _0004_0010_0011_0001_000A_0017
{
	public static _0019_0011_0006_0009_0014_0018 _000C_000E_0007_0009_0003_0006_0006_000C;

	public unsafe virtual string Int32ToHex(int int32)
	{
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = -1;
		}
		string result = ((int*)(&int32))->ToString("X8");
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 4;
		}
		return result;
	}

	public unsafe virtual string Int16ToHex(int int16)
	{
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		return ((int*)(&int16))->ToString("X4");
	}

	public unsafe virtual string Int8ToHex(int int8)
	{
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 6;
		}
		return ((int*)(&int8))->ToString("X2");
	}

	public virtual string Argument(int ordinal)
	{
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		object arg = (int)ordinal;
		if (1 == 0)
		{
			_ = 7;
		}
		return $"V_{arg}";
	}

	public virtual string Label(int offset)
	{
		if (false)
		{
			_ = 6;
		}
		object arg = (int)offset;
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 6;
		}
		return $"IL_{arg:x4}";
	}

	public virtual string MultipleLabels(int[] offsets)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = offsets.Length;
		int num2 = 0;
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 6;
		}
		while (true)
		{
			if (false)
			{
				_ = 4;
			}
			if (num2 >= num)
			{
				break;
			}
			if (false)
			{
				_ = 2;
			}
			if (num2 == 0)
			{
				if (false)
				{
					_ = -1;
				}
				object[] args = new object[0];
				if (1 == 0)
				{
					_ = 0;
				}
				stringBuilder.AppendFormat("(", args);
			}
			else
			{
				stringBuilder.AppendFormat(", ");
			}
			int offset = offsets[num2];
			if (1 == 0)
			{
				_ = 6;
			}
			stringBuilder.Append(Label(offset));
			num2++;
		}
		stringBuilder.AppendFormat(")");
		return stringBuilder.ToString();
	}

	public virtual string EscapedString(string str)
	{
		int length = ((string)(object)str).Length;
		StringBuilder stringBuilder = new StringBuilder(length * 2);
		if (false)
		{
			_ = 7;
		}
		int i = 0;
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		for (; i < length; i++)
		{
			char c = ((string)(object)str)[i];
			if (c == '\t')
			{
				if (1 == 0)
				{
					_ = -1;
				}
				if (false)
				{
					_ = 0;
				}
				if (1 == 0)
				{
					_ = 7;
				}
				stringBuilder.Append("\\t");
				continue;
			}
			if (false)
			{
				_ = -1;
			}
			if (c == '\n')
			{
				stringBuilder.Append("\\n");
				if (1 == 0)
				{
					_ = 6;
				}
				continue;
			}
			if (c == '\r')
			{
				stringBuilder.Append("\\r");
				if (1 == 0)
				{
					_ = 4;
				}
				continue;
			}
			if (c == '"')
			{
				stringBuilder.Append("\\\"");
				continue;
			}
			switch (c)
			{
			case '\\':
				stringBuilder.Append("\\");
				break;
			default:
				stringBuilder.AppendFormat("\\u{0:x4}", (int)c);
				break;
			case ' ':
			case '!':
			case '"':
			case '#':
			case '$':
			case '%':
			case '&':
			case '\'':
			case '(':
			case ')':
			case '*':
			case '+':
			case ',':
			case '-':
			case '.':
			case '/':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
			case ':':
			case ';':
			case '<':
			case '=':
			case '>':
			case '?':
			case '@':
			case 'A':
			case 'B':
			case 'C':
			case 'D':
			case 'E':
			case 'F':
			case 'G':
			case 'H':
			case 'I':
			case 'J':
			case 'K':
			case 'L':
			case 'M':
			case 'N':
			case 'O':
			case 'P':
			case 'Q':
			case 'R':
			case 'S':
			case 'T':
			case 'U':
			case 'V':
			case 'W':
			case 'X':
			case 'Y':
			case 'Z':
			case '[':
			case ']':
			case '^':
			case '_':
			case '`':
			case 'a':
			case 'b':
			case 'c':
			case 'd':
			case 'e':
			case 'f':
			case 'g':
			case 'h':
			case 'i':
			case 'j':
			case 'k':
			case 'l':
			case 'm':
			case 'n':
			case 'o':
			case 'p':
			case 'q':
			case 'r':
			case 's':
			case 't':
			case 'u':
			case 'v':
			case 'w':
			case 'x':
			case 'y':
			case 'z':
			case '{':
			case '|':
			case '}':
			case '~':
				stringBuilder.Append(c);
				break;
			}
		}
		return "\"" + stringBuilder.ToString() + "\"";
	}

	public virtual string SigByteArrayToString(byte[] sig)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (false)
		{
			_ = 4;
		}
		int num = sig.Length;
		if (false)
		{
			_ = 4;
		}
		int num2 = 0;
		while (num2 < num)
		{
			if (num2 == 0)
			{
				if (1 == 0)
				{
					_ = 6;
				}
				if (false)
				{
					_ = -1;
				}
				stringBuilder.AppendFormat("SIG [");
			}
			else
			{
				if (1 == 0)
				{
					_ = 1;
				}
				stringBuilder.AppendFormat(" ");
			}
			stringBuilder.Append(Int8ToHex(sig[num2]));
			int num3 = num2 + 1;
			if (false)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 8;
			}
			num2 = num3;
		}
		stringBuilder.AppendFormat("]");
		string result = stringBuilder.ToString();
		if (1 == 0)
		{
			_ = 1;
		}
		return result;
	}

	static _0019_0011_0006_0009_0014_0018()
	{
		_0019_0011_0006_0009_0014_0018 obj = new _0019_0011_0006_0009_0014_0018();
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		_000C_000E_0007_0009_0003_0006_0006_000C = obj;
	}
}
public abstract class _001A_0011_0010_0007_0009_0012
{
	protected int _0001_0006_0002_0005_0005_0005_0004_0002_0004_0002_0002_0006;

	protected OpCode _0009_0018_0017_0019_0016_0009;

	public int Offset
	{
		get
		{
			if (1 == 0)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 6;
			}
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 6;
			}
			if (false)
			{
				_ = 7;
			}
			return _0001_0006_0002_0005_0005_0005_0004_0002_0004_0002_0002_0006;
		}
	}

	public OpCode OpCode
	{
		get
		{
			if (false)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 1;
			}
			if (false)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 8;
			}
			return _0009_0018_0017_0019_0016_0009;
		}
	}

	public _001A_0011_0010_0007_0009_0012(int offset, OpCode opCode)
	{
		if (1 == 0)
		{
			_ = 5;
		}
		base._002Ector();
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		_0001_0006_0002_0005_0005_0005_0004_0002_0004_0002_0002_0006 = offset;
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 7;
		}
		_0009_0018_0017_0019_0016_0009 = opCode;
	}

	public abstract void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor);
}
public class _0006_000D_0015_0016_0003_0003 : _001A_0011_0010_0007_0009_0012
{
	public _0006_000D_0015_0016_0003_0003(int offset, OpCode opCode)
	{
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		base._002Ector(offset, opCode);
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 4;
		}
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		vistor.VisitInlineNoneInstruction(this);
	}
}
public class _0014_0009_000E_0003_0013_0010 : _001A_0011_0010_0007_0009_0012
{
	private long _0008_000C_000C_0005_000B_0001_000A_0008;

	public long Int64
	{
		get
		{
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 3;
			}
			return _0008_000C_000C_0005_000B_0001_000A_0008;
		}
	}

	public _0014_0009_000E_0003_0013_0010(int offset, OpCode opCode, long value)
	{
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		base._002Ector(offset, opCode);
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		_0008_000C_000C_0005_000B_0001_000A_0008 = value;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 5;
		}
		vistor.VisitInlineI8Instruction(this);
		if (1 == 0)
		{
			_ = 0;
		}
	}
}
public class _0003_0011_000D_0003_0011_000D : _001A_0011_0010_0007_0009_0012
{
	private double _0002_0008_0002_0007_0008_0002_0007_0004_0006_0008;

	public double Double
	{
		get
		{
			if (false)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 8;
			}
			double result = _0002_0008_0002_0007_0008_0002_0007_0004_0006_0008;
			if (1 == 0)
			{
				_ = 4;
			}
			return result;
		}
	}

	public _0003_0011_000D_0003_0011_000D(int offset, OpCode opCode, double value)
	{
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		base._002Ector(offset, opCode);
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 3;
		}
		_0002_0008_0002_0007_0008_0002_0007_0004_0006_0008 = value;
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 2;
		}
		vistor.VisitInlineRInstruction(this);
	}
}
public class _0002_0009_000B_000E_000D_0014 : _001A_0011_0010_0007_0009_0012
{
	private float _0002_0008_0002_0007_0008_0002_0007_0004_0006_0008;

	public float Single
	{
		get
		{
			if (false)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 8;
			}
			return _0002_0008_0002_0007_0008_0002_0007_0004_0006_0008;
		}
	}

	public _0002_0009_000B_000E_000D_0014(int offset, OpCode opCode, float value)
	{
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		base._002Ector(offset, opCode);
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 5;
		}
		_0002_0008_0002_0007_0008_0002_0007_0004_0006_0008 = value;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 4;
		}
		vistor.VisitShortInlineRInstruction(this);
	}
}
public class _000E_0009_0016_0008_001D_001B : _001A_0011_0010_0007_0009_0012
{
	private _0010_0011_0001_000A_000C_001A _0011_0008_0012_0012_0007_000F;

	private int _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;

	private FieldInfo _000D_000A_0002_0004_0001_0005_000C_0008;

	public FieldInfo Field
	{
		get
		{
			if (false)
			{
				_ = 3;
			}
			FieldInfo fieldInfo = _000D_000A_0002_0004_0001_0005_000C_0008;
			if (false)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (fieldInfo == null)
			{
				if (false)
				{
					_ = 2;
				}
				_0010_0011_0001_000A_000C_001A obj = _0011_0008_0012_0012_0007_000F;
				int token = _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;
				if (false)
				{
					_ = 0;
				}
				if (1 == 0)
				{
					_ = 6;
				}
				FieldInfo fieldInfo2 = obj.AsField(token);
				if (1 == 0)
				{
					_ = 0;
				}
				if (1 == 0)
				{
					_ = 3;
				}
				if (1 == 0)
				{
					_ = 3;
				}
				_000D_000A_0002_0004_0001_0005_000C_0008 = fieldInfo2;
			}
			return _000D_000A_0002_0004_0001_0005_000C_0008;
		}
	}

	public int Token
	{
		get
		{
			if (false)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			int result = _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;
			if (1 == 0)
			{
				_ = 5;
			}
			return result;
		}
	}

	public _000E_0009_0016_0008_001D_001B(_0010_0011_0001_000A_000C_001A resolver, int offset, OpCode opCode, int token)
	{
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		base._002Ector(offset, opCode);
		_0011_0008_0012_0012_0007_000F = resolver;
		_0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004 = token;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		vistor.VisitInlineFieldInstruction(this);
	}
}
public class _0008_000C_0011_000E_0006_0003 : _001A_0011_0010_0007_0009_0012
{
	private _0010_0011_0001_000A_000C_001A _0011_0008_0012_0012_0007_000F;

	private int _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;

	private MethodBase _0006_0008_0005_0003_0007_0008_0009_0009;

	public MethodBase Method
	{
		get
		{
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (_0006_0008_0005_0003_0007_0008_0009_0009 == null)
			{
				_0006_0008_0005_0003_0007_0008_0009_0009 = _0011_0008_0012_0012_0007_000F.AsMethod(_0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004);
			}
			if (false)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			MethodBase result = _0006_0008_0005_0003_0007_0008_0009_0009;
			if (false)
			{
				_ = -1;
			}
			return result;
		}
	}

	public int Token
	{
		get
		{
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			if (false)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			return _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;
		}
	}

	public _0008_000C_0011_000E_0006_0003(int offset, OpCode opCode, int token, _0010_0011_0001_000A_000C_001A resolver)
	{
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 4;
		}
		base._002Ector(offset, opCode);
		_0011_0008_0012_0012_0007_000F = resolver;
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		_0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004 = token;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 4;
		}
		vistor.VisitInlineMethodInstruction(this);
	}
}
public class _0012_0004_0017_0012_0003_0007 : _001A_0011_0010_0007_0009_0012
{
	private _0010_0011_0001_000A_000C_001A _0011_0008_0012_0012_0007_000F;

	private int _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;

	private Type _0008_0017_0007_000A_000F_0015;

	public Type Type
	{
		get
		{
			if (_0008_0017_0007_000A_000F_0015 == null)
			{
				if (1 == 0)
				{
					_ = 2;
				}
				if (1 == 0)
				{
					_ = 5;
				}
				_0010_0011_0001_000A_000C_001A obj = _0011_0008_0012_0012_0007_000F;
				int token = _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;
				if (1 == 0)
				{
					_ = 6;
				}
				if (1 == 0)
				{
					_ = 5;
				}
				Type type = obj.AsType(token);
				if (false)
				{
					_ = 5;
				}
				if (1 == 0)
				{
					_ = 2;
				}
				if (false)
				{
					_ = 3;
				}
				_0008_0017_0007_000A_000F_0015 = type;
				if (false)
				{
					_ = 8;
				}
			}
			return _0008_0017_0007_000A_000F_0015;
		}
	}

	public int Token
	{
		get
		{
			if (1 == 0)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 6;
			}
			return _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;
		}
	}

	public _0012_0004_0017_0012_0003_0007(int offset, OpCode opCode, int token, _0010_0011_0001_000A_000C_001A resolver)
	{
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		base._002Ector(offset, opCode);
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 2;
		}
		_0011_0008_0012_0012_0007_000F = resolver;
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		_0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004 = token;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 7;
		}
		vistor.VisitInlineTypeInstruction(this);
	}
}
public class _000F_0012_0015_0003_000A_000C : _001A_0011_0010_0007_0009_0012
{
	private _0010_0011_0001_000A_000C_001A _0011_0008_0012_0012_0007_000F;

	private int _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;

	private string _0009_0002_0005_0001_0006_0007_0001_0003_0005_0002;

	public string String
	{
		get
		{
			if (1 == 0)
			{
				_ = -1;
			}
			string text = _0009_0002_0005_0001_0006_0007_0001_0003_0005_0002;
			if (1 == 0)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (text == null)
			{
				if (1 == 0)
				{
					_ = 8;
				}
				if (false)
				{
					_ = 8;
				}
				_0010_0011_0001_000A_000C_001A obj = _0011_0008_0012_0012_0007_000F;
				if (1 == 0)
				{
					_ = -1;
				}
				int token = Token;
				if (1 == 0)
				{
					_ = 2;
				}
				_0009_0002_0005_0001_0006_0007_0001_0003_0005_0002 = obj.AsString(token);
			}
			return _0009_0002_0005_0001_0006_0007_0001_0003_0005_0002;
		}
	}

	public int Token
	{
		get
		{
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			if (false)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			int result = _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;
			if (false)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			if (false)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			return result;
		}
	}

	public _000F_0012_0015_0003_000A_000C(int offset, OpCode opCode, int token, _0010_0011_0001_000A_000C_001A resolver)
	{
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		base._002Ector(offset, opCode);
		if (1 == 0)
		{
			_ = 0;
		}
		_0011_0008_0012_0012_0007_000F = resolver;
		_0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004 = token;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = -1;
		}
		vistor.VisitInlineStringInstruction(this);
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = -1;
		}
	}
}
public class _0015_0009_000D_001C_0013_0018 : _001A_0011_0010_0007_0009_0012
{
	private byte _0003_0003_0001_0003_0003_0004_0002_0002_0003_0001_0004_0002_0003_0004;

	public byte Ordinal
	{
		get
		{
			if (false)
			{
				_ = 6;
			}
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 2;
			}
			return _0003_0003_0001_0003_0003_0004_0002_0002_0003_0001_0004_0002_0003_0004;
		}
	}

	public _0015_0009_000D_001C_0013_0018(int offset, OpCode opCode, byte ordinal)
	{
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		base._002Ector(offset, opCode);
		_0003_0003_0001_0003_0003_0004_0002_0002_0003_0001_0004_0002_0003_0004 = ordinal;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		vistor.VisitShortInlineVarInstruction(this);
	}
}
public sealed class _0019_000C_000E_0010_0018_000D : IEnumerable<_001A_0011_0010_0007_0009_0012>, IEnumerable
{
	[CompilerGenerated]
	private sealed class _000B_000D_000B_000A_0011_0008_0006_0002 : IEnumerator<_001A_0011_0010_0007_0009_0012>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private _001A_0011_0010_0007_0009_0012 _003C_003E2__current;

		public _0019_000C_000E_0010_0018_000D _003C_003E4__this;

		_001A_0011_0010_0007_0009_0012 IEnumerator<_001A_0011_0010_0007_0009_0012>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _000B_000D_000B_000A_0011_0008_0006_0002(int _003C_003E1__state)
		{
			if (false)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			this._003C_003E1__state = _003C_003E1__state;
			if (1 == 0)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 5;
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			_0019_000C_000E_0010_0018_000D obj = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				if (1 == 0)
				{
					_ = 8;
				}
				_003C_003E1__state = -1;
			}
			else
			{
				if (1 == 0)
				{
					_ = 2;
				}
				if (1 == 0)
				{
					_ = 0;
				}
				if (1 == 0)
				{
					_ = -1;
				}
				if (false)
				{
					_ = 3;
				}
				if (false)
				{
					_ = 5;
				}
				if (1 == 0)
				{
					_ = 0;
				}
				_003C_003E1__state = -1;
			}
			int num2 = obj._0005_0008_0002_0002_0003_000A_0001_0004;
			byte[] byteArray = obj.m_byteArray;
			if (1 == 0)
			{
				_ = 0;
			}
			if (num2 < byteArray.Length)
			{
				if (false)
				{
					_ = 8;
				}
				_003C_003E2__current = obj._0008_000B_001B_000D_0009_000A();
				_003C_003E1__state = 1;
				return true;
			}
			obj._0005_0008_0002_0002_0003_000A_0001_0004 = 0;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static Type _000D_0007_000D_000A_000F_001B;

	private static Type _0004_000D_0008_000C_000C_0005_0001_0002;

	private static OpCode[] s_OneByteOpCodes;

	private static OpCode[] s_TwoByteOpCodes;

	private int _0005_0008_0002_0002_0003_000A_0001_0004;

	private _0010_0011_0001_000A_000C_001A _0011_0008_0012_0012_0007_000F;

	private _0004_0004_0001_0004_0004_0001_0004_0003_0001_0002_0001_0004_0004_0001 _0002_0006_0008_0005_0008_0004_0008_0002_0006_0005;

	private byte[] m_byteArray;

	static _0019_000C_000E_0010_0018_000D()
	{
		_000D_0007_000D_000A_000F_001B = Type.GetType("System.Reflection.RuntimeMethodInfo");
		_0004_000D_0008_000C_000C_0005_0001_0002 = Type.GetType("System.Reflection.RuntimeConstructorInfo");
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 7;
		}
		s_OneByteOpCodes = new OpCode[256];
		s_TwoByteOpCodes = new OpCode[256];
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(OpCodes).TypeHandle);
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Static | BindingFlags.Public);
		int num = 0;
		while (num < fields.Length)
		{
			FieldInfo obj = fields[num];
			if (1 == 0)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			OpCode opCode = (OpCode)obj.GetValue(null);
			ushort num2 = (ushort)opCode.Value;
			if (num2 < 256)
			{
				s_OneByteOpCodes[num2] = opCode;
			}
			else if ((num2 & 0xFF00) == 65024)
			{
				s_TwoByteOpCodes[num2 & 0xFF] = opCode;
			}
			int num3 = num;
			if (false)
			{
				_ = 4;
			}
			num = num3 + 1;
		}
	}

	public _0019_000C_000E_0010_0018_000D(MethodBase method, byte[] code)
	{
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		Type type = method.GetType();
		if (1 == 0)
		{
			_ = 3;
		}
		Type type2 = _000D_0007_000D_000A_000F_001B;
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (type != type2)
		{
			if (1 == 0)
			{
				_ = 6;
			}
			if (type != _0004_000D_0008_000C_000C_0005_0001_0002)
			{
				ArgumentException ex = new ArgumentException("method must be RuntimeMethodInfo or RuntimeConstructorInfo for this constructor.");
				if (false)
				{
					_ = 7;
				}
				if (1 == 0)
				{
					_ = 4;
				}
				throw ex;
			}
		}
		_000E_000D_0007_0009_0007_0009_0008_000B obj = new _000E_000D_0007_0009_0007_0009_0008_000B(method);
		if (false)
		{
			_ = 0;
		}
		_0002_0006_0008_0005_0008_0004_0008_0002_0006_0005 = obj;
		_0011_0008_0012_0012_0007_000F = new _000B_0001_0004_000E_0009_0006_0003_0008(method);
		m_byteArray = (byte[])(object)new byte[code.Length];
		byte[] byteArray = m_byteArray;
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 3;
		}
		Array.Copy((Array)(object)code, (Array)(object)byteArray, code.Length);
		_0005_0008_0002_0002_0003_000A_0001_0004 = 0;
	}

	public _0019_000C_000E_0010_0018_000D(_0004_0004_0001_0004_0004_0001_0004_0003_0001_0002_0001_0004_0004_0001 ilProvider, _0010_0011_0001_000A_000C_001A tokenResolver)
	{
		if (ilProvider == null)
		{
			ArgumentNullException ex = new ArgumentNullException("ilProvider");
			if (1 == 0)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (false)
			{
				_ = -1;
			}
			throw ex;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		_0011_0008_0012_0012_0007_000F = tokenResolver;
		_0002_0006_0008_0005_0008_0004_0008_0002_0006_0005 = ilProvider;
		_0005_0008_0002_0002_0003_000A_0001_0004 = 0;
	}

	public IEnumerator<_001A_0011_0010_0007_0009_0012> GetEnumerator()
	{
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 8;
		}
		return new _000B_000D_000B_000A_0011_0008_0006_0002(0)
		{
			_003C_003E4__this = this
		};
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		return GetEnumerator();
	}

	private _001A_0011_0010_0007_0009_0012 _0008_000B_001B_000D_0009_000A()
	{
		int offset = _0005_0008_0002_0002_0003_000A_0001_0004;
		OpCode nop = OpCodes.Nop;
		int num = 0;
		byte b = _0009_0009_0001_0005_0002_0006_0006_0005_0007_0003();
		if (1 == 0)
		{
			_ = 0;
		}
		if (b != 254)
		{
			OpCode[] array = s_OneByteOpCodes;
			byte num2 = b;
			if (1 == 0)
			{
				_ = 4;
			}
			nop = array[num2];
		}
		else
		{
			b = _0009_0009_0001_0005_0002_0006_0006_0005_0007_0003();
			OpCode opCode = s_TwoByteOpCodes[b];
			if (false)
			{
				_ = 6;
			}
			nop = opCode;
		}
		switch (nop.OperandType)
		{
		case OperandType.InlineNone:
			return new _0006_000D_0015_0016_0003_0003(offset, nop);
		case OperandType.ShortInlineBrTarget:
		{
			sbyte delta = _0002_0002_0003_000A_0002_000B_0009_0008();
			return new _000C_0004_0002_0003_000A_000A_0006_0007(offset, nop, delta);
		}
		case OperandType.InlineBrTarget:
		{
			int delta2 = _0007_0012_0008_0002_000E_0012();
			return new _0003_0004_0004_0003_0003_0002_0002_0002_0003_0002_0001_0001_0001_0003(offset, nop, delta2);
		}
		case OperandType.ShortInlineI:
		{
			byte value5 = _0009_0009_0001_0005_0002_0006_0006_0005_0007_0003();
			return new _0005_0005_0005_0004_0004_0005_0009_0009(offset, nop, value5);
		}
		case OperandType.InlineI:
		{
			if (1 == 0)
			{
				_ = 2;
			}
			int value3 = _0007_0012_0008_0002_000E_0012();
			return new _0009_0003_0006_0003_0002_0005_0006_0003(offset, nop, value3);
		}
		case OperandType.InlineI8:
		{
			long value4 = _0010_0006_0002_000F_0002_000E_0004_0005();
			return new _0014_0009_000E_0003_0013_0010(offset, nop, value4);
		}
		case OperandType.ShortInlineR:
		{
			float value = _0004_000A_0012_0001_0011_0006_0004_0002();
			return new _0002_0009_000B_000E_000D_0014(offset, nop, value);
		}
		case OperandType.InlineR:
		{
			double value2 = _0009_0013_0010_0015_0010_0007();
			return new _0003_0011_000D_0003_0011_000D(offset, nop, value2);
		}
		case OperandType.ShortInlineVar:
		{
			byte ordinal2 = _0009_0009_0001_0005_0002_0006_0006_0005_0007_0003();
			return new _0015_0009_000D_001C_0013_0018(offset, nop, ordinal2);
		}
		case OperandType.InlineString:
			num = _0007_0012_0008_0002_000E_0012();
			return new _000F_0012_0015_0003_000A_000C(offset, nop, num, _0011_0008_0012_0012_0007_000F);
		case OperandType.InlineSig:
			num = _0007_0012_0008_0002_000E_0012();
			return new _0004_0002_0005_0001_0003_0001_0005_0002_0002_0003_0001_0004_0003_0002(offset, nop, num, _0011_0008_0012_0012_0007_000F);
		case OperandType.InlineMethod:
			num = _0007_0012_0008_0002_000E_0012();
			return new _0008_000C_0011_000E_0006_0003(offset, nop, num, _0011_0008_0012_0012_0007_000F);
		case OperandType.InlineField:
		{
			int num4 = _0007_0012_0008_0002_000E_0012();
			if (1 == 0)
			{
				_ = 5;
			}
			num = num4;
			return new _000E_0009_0016_0008_001D_001B(_0011_0008_0012_0012_0007_000F, offset, nop, num);
		}
		case OperandType.InlineType:
			num = _0007_0012_0008_0002_000E_0012();
			return new _0012_0004_0017_0012_0003_0007(offset, nop, num, _0011_0008_0012_0012_0007_000F);
		case OperandType.InlineTok:
			num = _0007_0012_0008_0002_000E_0012();
			return new _000B_0008_0008_0007_0002_0004_0008_0004(offset, nop, num, _0011_0008_0012_0012_0007_000F);
		case OperandType.InlineSwitch:
		{
			int num3 = _0007_0012_0008_0002_000E_0012();
			int[] array2 = (int[])(object)new int[num3];
			for (int i = 0; i < num3; i++)
			{
				array2[i] = _0007_0012_0008_0002_000E_0012();
			}
			return new _0002_0002_0008_000C_0007_0003_0002_0002(offset, nop, array2);
		}
		default:
		{
			if (false)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			BadImageFormatException ex = new BadImageFormatException("unexpected OperandType " + nop.OperandType);
			if (false)
			{
				_ = 7;
			}
			throw ex;
		}
		case OperandType.InlineVar:
		{
			if (false)
			{
				_ = 3;
			}
			ushort ordinal = _000F_000A_000B_000A_0001_0007();
			return new _0006_0001_0006_0006_0008_000D_0001_000D(offset, nop, ordinal);
		}
		}
	}

	public void _0004_0001_0002_0004_0003_0002_0001_0005_0001_0003_0002_0003(_0010_000A_000F_0001_000D_0004_0005_0002 _0008_000E_0014_000F_0004_0004)
	{
		if (_0008_000E_0014_000F_0004_0004 == null)
		{
			ArgumentNullException ex = new ArgumentNullException("argument 'visitor' can not be null");
			if (1 == 0)
			{
				_ = -1;
			}
			throw ex;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		IEnumerator<_001A_0011_0010_0007_0009_0012> enumerator = GetEnumerator();
		try
		{
			if (1 == 0)
			{
				_ = 2;
			}
			while (true)
			{
				if (false)
				{
					_ = -1;
				}
				if (enumerator.MoveNext())
				{
					_001A_0011_0010_0007_0009_0012 current = enumerator.Current;
					if (1 == 0)
					{
						_ = 7;
					}
					current.Accept(_0008_000E_0014_000F_0004_0004);
					continue;
				}
				break;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				if (1 == 0)
				{
					_ = 6;
				}
				if (false)
				{
					_ = 1;
				}
				enumerator.Dispose();
			}
		}
	}

	private byte _0009_0009_0001_0005_0002_0006_0006_0005_0007_0003()
	{
		byte[] byteArray = m_byteArray;
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 3;
		}
		int num = _0005_0008_0002_0002_0003_000A_0001_0004;
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 6;
		}
		_0005_0008_0002_0002_0003_000A_0001_0004 = num + 1;
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 1;
		}
		byte result = byteArray[num];
		if (1 == 0)
		{
			_ = 2;
		}
		return result;
	}

	private sbyte _0002_0002_0003_000A_0002_000B_0009_0008()
	{
		if (1 == 0)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		return (sbyte)_0009_0009_0001_0005_0002_0006_0006_0005_0007_0003();
	}

	private ushort _000F_000A_000B_000A_0001_0007()
	{
		if (1 == 0)
		{
			_ = 5;
		}
		int startIndex = _0005_0008_0002_0002_0003_000A_0001_0004;
		int num = _0005_0008_0002_0002_0003_000A_0001_0004;
		if (false)
		{
			_ = 6;
		}
		int num2 = num + 2;
		if (false)
		{
			_ = 7;
		}
		_0005_0008_0002_0002_0003_000A_0001_0004 = num2;
		byte[] byteArray = m_byteArray;
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		return BitConverter.ToUInt16(byteArray, startIndex);
	}

	private uint _0008_0006_0006_0013_000F_0007()
	{
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		int num = _0005_0008_0002_0002_0003_000A_0001_0004;
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 7;
		}
		int startIndex = num;
		if (1 == 0)
		{
			_ = 4;
		}
		int num2 = _0005_0008_0002_0002_0003_000A_0001_0004;
		if (false)
		{
			_ = 4;
		}
		_0005_0008_0002_0002_0003_000A_0001_0004 = num2 + 4;
		if (1 == 0)
		{
			_ = 0;
		}
		uint result = BitConverter.ToUInt32(m_byteArray, startIndex);
		if (1 == 0)
		{
			_ = 1;
		}
		return result;
	}

	private ulong _000C_000C_0003_0008_0007_000B_0002_0008()
	{
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 3;
		}
		int startIndex = _0005_0008_0002_0002_0003_000A_0001_0004;
		int num = _0005_0008_0002_0002_0003_000A_0001_0004;
		if (1 == 0)
		{
			_ = -1;
		}
		_0005_0008_0002_0002_0003_000A_0001_0004 = num + 8;
		byte[] byteArray = m_byteArray;
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		return BitConverter.ToUInt64(byteArray, startIndex);
	}

	private int _0007_0012_0008_0002_000E_0012()
	{
		int startIndex = _0005_0008_0002_0002_0003_000A_0001_0004;
		if (1 == 0)
		{
			_ = 6;
		}
		_0005_0008_0002_0002_0003_000A_0001_0004 += 4;
		byte[] byteArray = m_byteArray;
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		int result = BitConverter.ToInt32(byteArray, startIndex);
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		return result;
	}

	private long _0010_0006_0002_000F_0002_000E_0004_0005()
	{
		int startIndex = _0005_0008_0002_0002_0003_000A_0001_0004;
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		_0005_0008_0002_0002_0003_000A_0001_0004 += 8;
		byte[] byteArray = m_byteArray;
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 5;
		}
		return BitConverter.ToInt64(byteArray, startIndex);
	}

	private float _0004_000A_0012_0001_0011_0006_0004_0002()
	{
		int num = _0005_0008_0002_0002_0003_000A_0001_0004;
		if (false)
		{
			_ = 4;
		}
		int startIndex = num;
		_0005_0008_0002_0002_0003_000A_0001_0004 += 4;
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		byte[] byteArray = m_byteArray;
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		float result = BitConverter.ToSingle(byteArray, startIndex);
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		return result;
	}

	private double _0009_0013_0010_0015_0010_0007()
	{
		if (false)
		{
			_ = 8;
		}
		int startIndex = _0005_0008_0002_0002_0003_000A_0001_0004;
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		int num = _0005_0008_0002_0002_0003_000A_0001_0004;
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		int num2 = num + 8;
		if (1 == 0)
		{
			_ = 4;
		}
		_0005_0008_0002_0002_0003_000A_0001_0004 = num2;
		byte[] byteArray = m_byteArray;
		if (1 == 0)
		{
			_ = -1;
		}
		double result = BitConverter.ToDouble(byteArray, startIndex);
		if (1 == 0)
		{
			_ = 2;
		}
		return result;
	}
}
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct _0010_000D_000C_0017_0009_0013
{
	public int _000D_000C_0006_000F_0004_000A_0002_000A;

	public uint _0001_0003_0004_0004_0003_0002_0005_0001_0004_0004;

	public uint _0001_0002_0004_0002_0003_0002_0001_0004_0004_0003_0001_0002_0002_0003_0002_0002;

	public uint _0003_0005_0003_0006_0007_0008_0003_0003;

	public ulong _000C_001C_0015_0010_001D_001F;

	public uint _0007_0002_0003_0008_0002_0007_0006_0007_0006_0007;

	public uint _0004_000D_0009_0015_000D_000D;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
	public byte[] key;
}
public class _0001_0011_0004_0002_0001_0010
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate uint _0001_0008_0007_0003_0007_0004_0008_0008(IntPtr handle, uint reaseon, IntPtr reserved);

	[DllImport("kernel32.dll", EntryPoint = "VirtualProtect")]
	private static extern bool _001A_000F_0018_0006_001D_0018(IntPtr _0006_0008_0011_0010_000C_0004, uint _000A_0002_0012_000A_000E_0010_0013_0002, uint _0009_000A_0004_0002_0009_000A_000A_000A, out uint _0003_000A_0008_000A_0002_0008_0008_0006_0003_0002);

	[DllImport("kernel32.dll", EntryPoint = "VirtualAlloc")]
	private static extern IntPtr _0014_0017_000D_0003_001B_0011(IntPtr _0006_0008_0011_0010_000C_0004, uint _000A_0002_0012_000A_000E_0010_0013_0002, uint _0013_000A_000D_0003_0009_0012, uint _0009_000A_0004_0002_0009_000A_000A_000A);

	[DllImport("kernel32.dll", EntryPoint = "VirtualFree")]
	private static extern bool _0014_000F_000B_0019_0004_0002(IntPtr _0006_0008_0011_0010_000C_0004, uint _000A_0002_0012_000A_000E_0010_0013_0002, uint _0004_0009_0005_0004_0001_0009_0003_0001_0009_0002);

	[DllImport("kernel32.dll", EntryPoint = "GetModuleHandle")]
	private static extern IntPtr _0006_0006_0002_0001_0005_0004_0002_0004_0001_0002_0002_0003(string _000A_0016_000D_0013_0004_000E);

	[DllImport("kernel32.dll", EntryPoint = "LoadLibrary")]
	private static extern IntPtr _0009_000E_0011_000F_0007_0010(string _0003_0005_0002_0002_0001_0001_0001_0001_0003_0001_0004_0001_0003_0002);

	[DllImport("kernel32.dll", EntryPoint = "GetProcAddress")]
	private static extern IntPtr _0011_000D_000D_0004_0006_0004_000C_0004(IntPtr _0003_0005_0002_0002_0001_0001_0001_0001_0003_0001_0004_0001_0003_0002, IntPtr _0014_0011_0018_0019_000C_0014);

	[DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")]
	private static extern IntPtr _0001_0006_0009_0004_0001_0002(IntPtr _0004_0007_0002_0001_0009_0005_0001_000A, IntPtr _0011_000E_0006_0009_0013_0009, uint _0014_0003_001C_000F_000C_000A);

	public static IntPtr _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(IntPtr _0015_0004_0009_0015_000E_0016, int _0008_0009_0003_0004_000E_0012)
	{
		return (nint)new IntPtr(((IntPtr)(nint)_0015_0004_0009_0015_000E_0016).ToInt64() + _0008_0009_0003_0004_000E_0012);
	}

	private static void _0012_0002_000C_000C_0007_0015(byte[] _0003_0003_0003_0002_0004_0003_0002_0002_0002_0001_0004_0002_0004_0003_0003_0002, IntPtr _0003_0011_0010_0012_0004_000A, IntPtr _000C_0018_0014_000B_0011_0012, int _000D_000C_0006_000F_0004_000A_0002_000A)
	{
		if (1 == 0)
		{
			_ = -1;
		}
		_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004 obj = default(_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004);
		_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0007_0004_0004_0004_0005_0006_0001_0007_0001_0007(ref obj, _0003_0003_0003_0002_0004_0003_0002_0002_0002_0001_0004_0002_0004_0003_0003_0002, 16);
		byte[] array = new byte[_000D_000C_0006_000F_0004_000A_0002_000A];
		if (false)
		{
			_ = 6;
		}
		byte[] _000C_000D_0014_0005_0012_000F = (byte[])(object)array;
		byte[] destination = _000C_000D_0014_0005_0012_000F;
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		Marshal.Copy(_000C_0018_0014_000B_0011_0012, destination, 0, _000D_000C_0006_000F_0004_000A_0002_000A);
		_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0005_0003_0003_0005_0003_0003_0005_0007_0007_0001(ref obj, _000C_000D_0014_0005_0012_000F, ref _000C_000D_0014_0005_0012_000F, _000D_000C_0006_000F_0004_000A_0002_000A);
		Marshal.Copy(_000C_000D_0014_0005_0012_000F, 0, _0003_0011_0010_0012_0004_000A, _000D_000C_0006_000F_0004_000A_0002_000A);
	}

	private static void _0003_0002_0002_0003_0004_0002_0001_0007_0006_0007(IntPtr _000C_001C_0015_0010_001D_001F)
	{
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		uint num = 32768u;
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 8;
		}
		_0014_000F_000B_0019_0004_0002(_000C_001C_0015_0010_001D_001F, 0u, num);
	}

	public static IntPtr _000A_0011_0006_001B_001B_0011(IntPtr _0001_0011_0004_0002_0001_0010)
	{
		int num = Marshal.ReadInt32(_0001_0011_0004_0002_0001_0010, 60);
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		int num2 = num;
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		IntPtr result = _0001_001B_0008_0010_0011_0007._0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0001_0011_0004_0002_0001_0010, (uint)num2);
		if (1 == 0)
		{
			_ = 7;
		}
		return result;
	}

	public static IntPtr _000B_000E_0001_0005_0005_000E_0008_0003(IntPtr _0001_0011_0004_0002_0001_0010)
	{
		int num = Marshal.ReadInt32(_0001_0011_0004_0002_0001_0010, 60);
		if (1 == 0)
		{
			_ = -1;
		}
		int num2 = 20;
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		int num3 = num + num2;
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		int num4 = num3 + 4;
		if (false)
		{
			_ = 0;
		}
		IntPtr result = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0001_0011_0004_0002_0001_0010, num4);
		if (1 == 0)
		{
			_ = 6;
		}
		return result;
	}

	public static IntPtr _0009_0005_0009_0003_0002_0003_000A_0005(IntPtr _0001_0011_0004_0002_0001_0010)
	{
		IntPtr intPtr = _000B_000E_0001_0005_0005_000E_0008_0003(_0001_0011_0004_0002_0001_0010);
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 8;
		}
		short num = Marshal.ReadInt16(intPtr);
		int num2 = 96;
		if (false)
		{
			_ = 4;
		}
		if (num != 267)
		{
			num2 = 112;
		}
		return _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(intPtr, num2);
	}

	public static IntPtr _0013_001D_0015_0004_001C_0012(IntPtr _0001_0011_0004_0002_0001_0010)
	{
		IntPtr intPtr = _000B_000E_0001_0005_0005_000E_0008_0003(_0001_0011_0004_0002_0001_0010);
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 2;
		}
		short num = Marshal.ReadInt16(intPtr);
		if (1 == 0)
		{
			_ = -1;
		}
		int num2 = 96;
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (num != 267)
		{
			num2 = 112;
		}
		return _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(intPtr, num2 + 128);
	}

	private static bool _0009_0004_000A_0005_000E_0006_000B_000E(IntPtr _0001_0011_0004_0002_0001_0010)
	{
		short num = Marshal.ReadInt16(_000B_000E_0001_0005_0005_000E_0008_0003(_0001_0011_0004_0002_0001_0010));
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (num != 267)
		{
			return true;
		}
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		return false;
	}

	private static uint _0004_0008_000C_000C_0003_0001_000D_0004(IntPtr _0001_0011_0004_0002_0001_0010)
	{
		IntPtr ptr = _000B_000E_0001_0005_0005_000E_0008_0003(_0001_0011_0004_0002_0001_0010);
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 2;
		}
		int result = Marshal.ReadInt32(ptr, 56);
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 2;
		}
		return (uint)result;
	}

	private static uint _0004_000C_0007_0009_0008_0001(IntPtr _0001_0011_0004_0002_0001_0010)
	{
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		IntPtr ptr = _000B_000E_0001_0005_0005_000E_0008_0003(_0001_0011_0004_0002_0001_0010);
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		return (uint)Marshal.ReadInt32(ptr, 60);
	}

	public static IntPtr _0006_000C_0007_0008_0002_0002_0002_000C(IntPtr _000C_001C_0015_0010_001D_001F)
	{
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		IntPtr ptr = _000B_000E_0001_0005_0005_000E_0008_0003(_000C_001C_0015_0010_001D_001F);
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		int num = Marshal.ReadInt32(ptr, 16);
		if (num == 0)
		{
			if (1 == 0)
			{
				_ = 7;
			}
			IntPtr zero = IntPtr.Zero;
			if (false)
			{
				_ = 5;
			}
			return zero;
		}
		if (false)
		{
			_ = 2;
		}
		return _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, num);
	}

	private static void _0005_0007_0007_0008_0001_0005_0008_0001_0007_0001(IntPtr _000C_001C_0015_0010_001D_001F, IntPtr _0006_0008_0003_0003_0003_0007_0001_0008)
	{
		Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, 0, 23117);
		Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, 60, 64);
		Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, 64, 17744);
		short num = Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 4);
		if (1 == 0)
		{
			_ = 3;
		}
		ushort num2 = (ushort)num;
		Marshal.WriteInt16(_000C_001C_0015_0010_001D_001F, 68, (short)num2);
		if (false)
		{
			_ = 8;
		}
		ushort num3 = (ushort)Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 8);
		Marshal.WriteInt16(_000C_001C_0015_0010_001D_001F, 84, (short)num3);
		num3 = (ushort)Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 10);
		Marshal.WriteInt16(_000C_001C_0015_0010_001D_001F, 86, (short)num3);
		IntPtr zero = IntPtr.Zero;
		if (num2 == 332)
		{
			num3 = (ushort)Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 12);
			Marshal.WriteInt16(_000C_001C_0015_0010_001D_001F, 88, (short)num3);
			uint val = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 18);
			Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, 116, (int)val);
			val = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 34);
			Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, 144, (int)val);
			num3 = (ushort)Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 42);
			Marshal.WriteInt16(_000C_001C_0015_0010_001D_001F, 156, (short)num3);
			num3 = (ushort)Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 44);
			Marshal.WriteInt16(_000C_001C_0015_0010_001D_001F, 158, (short)num3);
			Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, 180, 16);
			zero = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, 184);
		}
		else
		{
			num3 = (ushort)Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 12);
			Marshal.WriteInt16(_000C_001C_0015_0010_001D_001F, 88, (short)num3);
			long val2 = Marshal.ReadInt64(_0006_0008_0003_0003_0003_0007_0001_0008, 18);
			Marshal.WriteInt64(_000C_001C_0015_0010_001D_001F, 112, val2);
			uint val3 = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 34);
			Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, 144, (int)val3);
			num3 = (ushort)Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 42);
			Marshal.WriteInt16(_000C_001C_0015_0010_001D_001F, 156, (short)num3);
			if (1 == 0)
			{
				_ = 5;
			}
			num3 = (ushort)Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 44);
			Marshal.WriteInt16(_000C_001C_0015_0010_001D_001F, 158, (short)num3);
			Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, 196, 16);
			if (false)
			{
				_ = 1;
			}
			zero = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, 200);
		}
		int num4 = Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 14);
		if (false)
		{
			_ = 2;
		}
		uint val4 = (uint)num4;
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, 104, (int)val4);
		for (int i = 0; i <= 2; i++)
		{
			uint val5 = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 46 + i * 8);
			Marshal.WriteInt32(zero, i * 8, (int)val5);
			val5 = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 46 + i * 8 + 4);
			Marshal.WriteInt32(zero, i * 8 + 4, (int)val5);
			if (false)
			{
				_ = 1;
			}
		}
	}

	private static void _0010_0005_0004_000C_000D_0009_0002_0004(IntPtr _000C_001C_0015_0010_001D_001F, IntPtr _0006_0008_0003_0003_0003_0007_0001_0008)
	{
		ushort num = (ushort)Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 6);
		ushort num2 = 0;
		while (true)
		{
			ushort num3 = num2;
			if (1 == 0)
			{
				_ = 0;
			}
			if (num3 >= num)
			{
				break;
			}
			uint num4 = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 94 + 36 * num2);
			int num5 = 94 + 36 * num2;
			if (false)
			{
				_ = 2;
			}
			int ofs = num5 + 12;
			if (1 == 0)
			{
				_ = -1;
			}
			uint num6 = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, ofs);
			uint num7 = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 94 + 36 * num2 + 8);
			if (num7 != 0)
			{
				int num8 = 94 + 36 * num2;
				if (false)
				{
					_ = 3;
				}
				int num9 = num8 + 20;
				if (1 == 0)
				{
					_ = 8;
				}
				if (1 == 0)
				{
					_ = 4;
				}
				IntPtr source = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0006_0008_0003_0003_0003_0007_0001_0008, num9);
				byte[] array = (byte[])(object)new byte[16];
				Marshal.Copy(source, array, 0, 16);
				_0012_0002_000C_000C_0007_0015(array, _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, (int)num4), _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0006_0008_0003_0003_0003_0007_0001_0008, (int)num6), (int)num7);
			}
			num2++;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		Marshal.WriteInt16(_000A_0011_0006_001B_001B_0011(_000C_001C_0015_0010_001D_001F), 6, 1);
		if (false)
		{
			_ = 5;
		}
		IntPtr ptr = _0013_001D_0015_0004_001C_0012(_000C_001C_0015_0010_001D_001F);
		int val = Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 34);
		Marshal.WriteInt32(ptr, 8, val);
		Marshal.WriteInt32(ptr, 12, 0);
		if (1 == 0)
		{
			_ = 2;
		}
		Marshal.WriteInt32(ptr, 36, 1610612800);
	}

	public static IntPtr _0001_0002_0002_000D_000A_0007_0004_0008(IntPtr _0006_0008_0003_0003_0003_0007_0001_0008, IntPtr _0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004)
	{
		IntPtr zero = IntPtr.Zero;
		uint num = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 0);
		if (num > 8)
		{
			if (false)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			int num2 = Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 34);
			if (1 == 0)
			{
				_ = 4;
			}
			num = (uint)num2;
			if (num == 0)
			{
				return IntPtr.Zero;
			}
			uint num3 = 4096u;
			uint num4 = 64u;
			IntPtr intPtr = _0014_0017_000D_0003_001B_0011(IntPtr.Zero, num, num3, num4);
			if (1 == 0)
			{
				_ = 7;
			}
			zero = intPtr;
			bool num5 = zero == IntPtr.Zero;
			if (false)
			{
				_ = 6;
			}
			if (num5)
			{
				return IntPtr.Zero;
			}
			_0005_0007_0007_0008_0001_0005_0008_0001_0007_0001(zero, _0006_0008_0003_0003_0003_0007_0001_0008);
			IntPtr intPtr2 = zero;
			if (1 == 0)
			{
				_ = 7;
			}
			_0010_0005_0004_000C_000D_0009_0002_0004(intPtr2, _0006_0008_0003_0003_0003_0007_0001_0008);
		}
		else
		{
			num = _0004_0008_000C_000C_0003_0001_000D_0004(_0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004);
			if (num == 0)
			{
				return IntPtr.Zero;
			}
			uint num6 = 4096u;
			uint num7 = 64u;
			uint num8 = 32768u;
			zero = _0014_0017_000D_0003_001B_0011(IntPtr.Zero, num, num6, num7);
			if (zero == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			num = _0004_000C_0007_0009_0008_0001(_0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004);
			if (num == 0)
			{
				_0014_000F_000B_0019_0004_0002(zero, 0u, num8);
				return IntPtr.Zero;
			}
			_0001_0006_0009_0004_0001_0002(zero, _0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004, num);
			int num9 = Marshal.ReadInt16(_000A_0011_0006_001B_001B_0011(_0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004), 6);
			IntPtr intPtr3 = _0013_001D_0015_0004_001C_0012(zero);
			if (false)
			{
				_ = 0;
			}
			IntPtr intPtr4 = intPtr3;
			for (int i = 0; i < num9; i++)
			{
				IntPtr ptr = intPtr4;
				if (false)
				{
					_ = 7;
				}
				uint num10 = (uint)Marshal.ReadInt32(ptr, 8);
				uint num11 = (uint)Marshal.ReadInt32(intPtr4, 12);
				uint num12 = (uint)Marshal.ReadInt32(intPtr4, 16);
				uint num13 = (uint)Marshal.ReadInt32(intPtr4, 20);
				if (num12 != 0 && num10 != 0)
				{
					if (false)
					{
						_ = 1;
					}
					IntPtr intPtr5 = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004, (int)num13);
					_0001_0006_0009_0004_0001_0002(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(zero, (int)num11), intPtr5, num12);
				}
				intPtr4 = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(intPtr4, 40);
			}
		}
		return zero;
	}

	private static int _000B_0004_000B_0003_0003_0002_0007_0003(IntPtr _0006_0008_0003_0003_0003_0007_0001_0008, IntPtr _000C_001C_0015_0010_001D_001F)
	{
		int num = 0;
		long num2 = 0L;
		bool flag = _0009_0004_000A_0005_000E_0006_000B_000E(_000C_001C_0015_0010_001D_001F);
		int num3 = 0;
		uint num4 = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 0);
		if (num4 > 8)
		{
			num3 = Marshal.ReadInt32(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0006_0008_0003_0003_0003_0007_0001_0008, 86));
			if (flag)
			{
				long num5 = Marshal.ReadInt64(_0006_0008_0003_0003_0003_0007_0001_0008, 18);
				num2 = (long)_000C_001C_0015_0010_001D_001F - num5;
			}
			else
			{
				uint num6 = (uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 18);
				if (false)
				{
					_ = 1;
				}
				num = (int)_000C_001C_0015_0010_001D_001F - (int)num6;
			}
		}
		else
		{
			int num7 = Marshal.ReadInt32(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0009_0005_0009_0003_0002_0003_000A_0005(_000C_001C_0015_0010_001D_001F), 40));
			if (1 == 0)
			{
				_ = 1;
			}
			num3 = num7;
			IntPtr ptr = _000B_000E_0001_0005_0005_000E_0008_0003(_000C_001C_0015_0010_001D_001F);
			if (flag)
			{
				long num8 = Marshal.ReadInt64(ptr, 24);
				num2 = (long)_000C_001C_0015_0010_001D_001F - num8;
			}
			else
			{
				int num9 = Marshal.ReadInt32(ptr, 28);
				num = (int)_000C_001C_0015_0010_001D_001F - num9;
			}
		}
		for (int num10 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num3 + 4); num10 != 0; num10 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num3 + 4))
		{
			int num11 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num3);
			int num12 = num3 + 8;
			if (1 == 0)
			{
				_ = 5;
			}
			int num13 = num12;
			if (false)
			{
				_ = 2;
			}
			num4 = (uint)(num10 - 8) / 2u;
			for (int i = 0; i < num4; i++)
			{
				short num14 = Marshal.ReadInt16(_000C_001C_0015_0010_001D_001F, num13 + i * 2);
				if (flag)
				{
					if ((num14 & 0xF000) == 40960)
					{
						if (false)
						{
							_ = 4;
						}
						long num15 = Marshal.ReadInt64(_000C_001C_0015_0010_001D_001F, num11 + (num14 & 0xFFF));
						long num16 = num2;
						if (1 == 0)
						{
							_ = 2;
						}
						long val = num15 + num16;
						int num17 = num14 & 0xFFF;
						if (false)
						{
							_ = 6;
						}
						Marshal.WriteInt64(_000C_001C_0015_0010_001D_001F, num11 + num17, val);
					}
				}
				else if ((num14 & 0xF000) == 12288)
				{
					int num18 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num11 + (num14 & 0xFFF));
					num18 += num;
					Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, num11 + (num14 & 0xFFF), num18);
				}
				if (false)
				{
					_ = -1;
				}
				if (1 == 0)
				{
					_ = 5;
				}
			}
			num3 += num10;
		}
		return 0;
	}

	private static int _0017_000E_000D_000B_000E_0015(IntPtr _0006_0008_0003_0003_0003_0007_0001_0008, IntPtr _000C_001C_0015_0010_001D_001F)
	{
		if (false)
		{
			_ = 0;
		}
		int num = 0;
		if ((uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 0) > 8u)
		{
			num = Marshal.ReadInt32(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0006_0008_0003_0003_0003_0007_0001_0008, 54));
		}
		else
		{
			IntPtr ptr = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0009_0005_0009_0003_0002_0003_000A_0005(_000C_001C_0015_0010_001D_001F), 8);
			if (false)
			{
				_ = 3;
			}
			num = Marshal.ReadInt32(ptr);
		}
		int num2 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num);
		int num3 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 16);
		int num4 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 12);
		if (1 == 0)
		{
			_ = -1;
		}
		while (num2 != 0)
		{
			int num5 = 0;
			if (false)
			{
				_ = 8;
			}
			string text = Marshal.PtrToStringAnsi(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, num4));
			IntPtr intPtr = _0006_0006_0002_0001_0005_0004_0002_0004_0001_0002_0002_0003(text);
			if (IntPtr.Zero == intPtr)
			{
				intPtr = _0009_000E_0011_000F_0007_0010(text);
				if (IntPtr.Zero == intPtr)
				{
					return -1;
				}
			}
			num5 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num2);
			Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num3);
			while (num5 != 0)
			{
				IntPtr zero = IntPtr.Zero;
				int num6 = num5;
				if ((uint)num6 > 2147483648u)
				{
					int num7 = num6 & 0xFFFF;
					if (1 == 0)
					{
						_ = 4;
					}
					int value = num7;
					IntPtr intPtr2 = intPtr;
					IntPtr intPtr3 = new IntPtr(value);
					if (false)
					{
						_ = 6;
					}
					zero = _0011_000D_000D_0004_0006_0004_000C_0004(intPtr2, (nint)intPtr3);
				}
				else
				{
					Marshal.PtrToStringAnsi(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, num6 + 2));
					zero = _0011_000D_000D_0004_0006_0004_000C_0004(intPtr, _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, num6 + 2));
				}
				if (IntPtr.Zero == zero)
				{
					return -1;
				}
				Marshal.WriteInt32(_000C_001C_0015_0010_001D_001F, num3, (int)zero);
				int num8 = num2;
				if (false)
				{
					_ = 5;
				}
				num2 = num8 + 4;
				num3 += 4;
				num5 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num2);
				Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num3);
			}
			if (false)
			{
				_ = 6;
			}
			num += 20;
			num2 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num);
			int ofs = num + 16;
			if (1 == 0)
			{
				_ = 1;
			}
			num3 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, ofs);
			num4 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 12);
		}
		return 0;
	}

	private static int _0005_0002_0002_0005_0004_0002_0004_0001_0002_0004_0003_0003_0002_0002(IntPtr _0006_0008_0003_0003_0003_0007_0001_0008, IntPtr _000C_001C_0015_0010_001D_001F)
	{
		int num = 0;
		if ((uint)Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 0) > 8u)
		{
			if (1 == 0)
			{
				_ = 7;
			}
			num = Marshal.ReadInt32(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0006_0008_0003_0003_0003_0007_0001_0008, 54));
			if (1 == 0)
			{
				_ = 4;
			}
		}
		else
		{
			num = Marshal.ReadInt32(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0009_0005_0009_0003_0002_0003_000A_0005(_000C_001C_0015_0010_001D_001F), 8));
		}
		if (1 == 0)
		{
			_ = 5;
		}
		int num2 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num);
		int num3 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 16);
		int num4 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 12);
		while (num2 != 0)
		{
			long num5 = 0L;
			int num6 = num4;
			if (1 == 0)
			{
				_ = 1;
			}
			string text = Marshal.PtrToStringAnsi(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, num6));
			IntPtr intPtr = _0006_0006_0002_0001_0005_0004_0002_0004_0001_0002_0002_0003(text);
			if (IntPtr.Zero == intPtr)
			{
				intPtr = _0009_000E_0011_000F_0007_0010(text);
				if (IntPtr.Zero == intPtr)
				{
					return -1;
				}
			}
			num5 = Marshal.ReadInt64(_000C_001C_0015_0010_001D_001F, num2);
			Marshal.ReadInt64(_000C_001C_0015_0010_001D_001F, num3);
			while (num5 != 0)
			{
				IntPtr zero = IntPtr.Zero;
				long num7 = num5;
				if ((ulong)num7 > 9223372036854775808uL)
				{
					ulong value = (ulong)(num7 & 0xFFFF);
					IntPtr intPtr2 = intPtr;
					IntPtr intPtr3 = new IntPtr((long)value);
					if (false)
					{
						_ = 0;
					}
					zero = _0011_000D_000D_0004_0006_0004_000C_0004(intPtr2, (nint)intPtr3);
				}
				else
				{
					Marshal.PtrToStringAnsi(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, (int)num7 + 2));
					IntPtr intPtr4 = _0011_000D_000D_0004_0006_0004_000C_0004(intPtr, _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, (int)num7 + 2));
					if (1 == 0)
					{
						_ = 3;
					}
					zero = intPtr4;
				}
				if (1 == 0)
				{
					_ = 0;
				}
				if (IntPtr.Zero == zero)
				{
					return -1;
				}
				Marshal.WriteInt64(_000C_001C_0015_0010_001D_001F, num3, (long)zero);
				num2 += 8;
				num3 += 8;
				num5 = Marshal.ReadInt64(_000C_001C_0015_0010_001D_001F, num2);
				if (1 == 0)
				{
					_ = 3;
				}
				Marshal.ReadInt64(_000C_001C_0015_0010_001D_001F, num3);
			}
			num += 20;
			if (false)
			{
				_ = 1;
			}
			num2 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num);
			num3 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 16);
			num4 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 12);
		}
		return 0;
	}

	private static uint _000F_000B_000E_000E_000A_0007_000B_0007(uint _000C_0014_0002_0013_0018_0001)
	{
		uint num = 536870912u;
		uint num2 = 1073741824u;
		uint num3 = 2147483648u;
		if (1 == 0)
		{
			_ = 3;
		}
		uint num4 = 16u;
		uint num5 = 32u;
		uint num6 = 64u;
		uint num7 = 4u;
		uint num8 = 2u;
		if (false)
		{
			_ = 4;
		}
		uint num9 = 0u;
		if (false)
		{
			_ = 1;
		}
		if ((_000C_0014_0002_0013_0018_0001 & (num | num2 | num3)) != 0)
		{
			return num9 | num6;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if ((_000C_0014_0002_0013_0018_0001 & (num2 | num3)) != 0)
		{
			uint num10 = num9;
			if (false)
			{
				_ = 3;
			}
			return num10 | num7;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		uint num11 = num | num2;
		if (1 == 0)
		{
			_ = 8;
		}
		if ((_000C_0014_0002_0013_0018_0001 & num11) != 0)
		{
			return num9 | num5;
		}
		if ((_000C_0014_0002_0013_0018_0001 & num) != 0)
		{
			return num9 | num4;
		}
		return num9 | num8;
	}

	private static int _000C_000B_0002_0005_000E_000D(IntPtr _0006_0008_0003_0003_0003_0007_0001_0008, IntPtr _000C_001C_0015_0010_001D_001F)
	{
		uint num = 2u;
		int num2 = Marshal.ReadInt32(_0006_0008_0003_0003_0003_0007_0001_0008, 0);
		if (false)
		{
			_ = 4;
		}
		uint num3 = (uint)num2;
		if (num3 > 8)
		{
			ushort num4 = (ushort)Marshal.ReadInt16(_0006_0008_0003_0003_0003_0007_0001_0008, 6);
			if (false)
			{
				_ = 8;
			}
			IntPtr ptr = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0006_0008_0003_0003_0003_0007_0001_0008, 94);
			ushort num5 = 0;
			while (num5 < num4)
			{
				ushort num6 = num5;
				if (1 == 0)
				{
					_ = -1;
				}
				uint num7 = (uint)Marshal.ReadInt32(ptr, 36 * num6 + 4);
				uint num8 = (uint)Marshal.ReadInt32(ptr, 36 * num5);
				uint num9 = _000F_000B_000E_000E_000A_0007_000B_0007((uint)Marshal.ReadInt32(ptr, 36 * num5 + 16));
				uint _0003_000A_0008_000A_0002_0008_0008_0006_0003_0002 = 0u;
				_001A_000F_0018_0006_001D_0018(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, (int)num8), num7, num9, out _0003_000A_0008_000A_0002_0008_0008_0006_0003_0002);
				int num10 = num5 + 1;
				if (false)
				{
					_ = 5;
				}
				num5 = (ushort)num10;
			}
			num3 = (uint)Marshal.ReadInt32(ptr, 0);
			uint _0003_000A_0008_000A_0002_0008_0008_0006_0003_00022 = 0u;
			uint num11 = num3;
			if (1 == 0)
			{
				_ = 3;
			}
			_001A_000F_0018_0006_001D_0018(_000C_001C_0015_0010_001D_001F, num11, num, out _0003_000A_0008_000A_0002_0008_0008_0006_0003_00022);
			if (1 == 0)
			{
				_ = -1;
			}
		}
		else
		{
			int num12 = Marshal.ReadInt16(_000A_0011_0006_001B_001B_0011(_000C_001C_0015_0010_001D_001F), 6);
			IntPtr intPtr = _0013_001D_0015_0004_001C_0012(_000C_001C_0015_0010_001D_001F);
			int i = 0;
			if (1 == 0)
			{
				_ = 1;
			}
			for (; i < num12; i++)
			{
				uint num13 = (uint)Marshal.ReadInt32(intPtr, 8);
				uint num14 = (uint)Marshal.ReadInt32(intPtr, 12);
				Marshal.ReadInt32(intPtr, 16);
				Marshal.ReadInt32(intPtr, 20);
				uint num15 = _000F_000B_000E_000E_000A_0007_000B_0007((uint)Marshal.ReadInt32(intPtr, 36));
				uint _0003_000A_0008_000A_0002_0008_0008_0006_0003_00023 = 0u;
				_001A_000F_0018_0006_001D_0018(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, (int)num14), num13, num15, out _0003_000A_0008_000A_0002_0008_0008_0006_0003_00023);
				if (false)
				{
					_ = 0;
				}
				IntPtr intPtr2 = intPtr;
				if (1 == 0)
				{
					_ = 1;
				}
				intPtr = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(intPtr2, 40);
			}
		}
		return 0;
	}

	public static IntPtr _001C_0015_0004_0005_0013_0005(_0010_000D_000C_0017_0009_0013 _0006_000B_0007_0003_000E_0009_0004_0003, IntPtr _0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004)
	{
		_ = IntPtr.Zero;
		IntPtr zero = IntPtr.Zero;
		IntPtr zero2 = IntPtr.Zero;
		int num = Marshal.ReadInt32(_0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004, 0);
		byte[] array = (byte[])(object)new byte[16];
		Marshal.Copy(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004, 8), array, 0, 16);
		IntPtr intPtr = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0005_0005_0002_0001_0004_0001_0005_0004_0006_0001_0004_0004, 24);
		zero2 = Marshal.AllocHGlobal(num);
		_0012_0002_000C_000C_0007_0015(array, zero2, intPtr, num);
		int num2 = Marshal.ReadInt32(zero2, 0);
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		IntPtr intPtr2 = _0001_0002_0002_000D_000A_0007_0004_0008(zero2, _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(zero2, num2));
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		zero = intPtr2;
		IntPtr intPtr3 = zero;
		IntPtr zero3 = IntPtr.Zero;
		if (1 == 0)
		{
			_ = 3;
		}
		bool num3 = intPtr3 == zero3;
		if (false)
		{
			_ = 2;
		}
		if (!num3)
		{
			if (_000B_0004_000B_0003_0003_0002_0007_0003(zero2, zero) != 0)
			{
				_0003_0002_0002_0003_0004_0002_0001_0007_0006_0007(zero);
				return IntPtr.Zero;
			}
			if (!_0009_0004_000A_0005_000E_0006_000B_000E(zero))
			{
				if (_0017_000E_000D_000B_000E_0015(zero2, zero) != 0)
				{
					_0003_0002_0002_0003_0004_0002_0001_0007_0006_0007(zero);
					return IntPtr.Zero;
				}
			}
			else if (_0005_0002_0002_0005_0004_0002_0004_0001_0002_0004_0003_0003_0002_0002(zero2, zero) != 0)
			{
				_0003_0002_0002_0003_0004_0002_0001_0007_0006_0007(zero);
				IntPtr zero4 = IntPtr.Zero;
				if (false)
				{
					_ = 7;
				}
				return zero4;
			}
			if (_000C_000B_0002_0005_000E_000D(zero2, zero) != 0)
			{
				_0003_0002_0002_0003_0004_0002_0001_0007_0006_0007(zero);
				if (1 == 0)
				{
					_ = 7;
				}
				return IntPtr.Zero;
			}
			if (((_0001_0008_0007_0003_0007_0004_0008_0008)Marshal.GetDelegateForFunctionPointer(_0006_000C_0007_0008_0002_0002_0002_000C(zero), Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0001_0008_0007_0003_0007_0004_0008_0008).TypeHandle)))(zero, 1u, IntPtr.Zero) == 0)
			{
				_0003_0002_0002_0003_0004_0002_0001_0007_0006_0007(zero);
				return IntPtr.Zero;
			}
			Marshal.FreeHGlobal(zero2);
			return zero;
		}
		if (false)
		{
			_ = 8;
		}
		return IntPtr.Zero;
	}

	public static void _0003_000B_0002_000B_0005_0003_0001_0006(IntPtr _000C_001C_0015_0010_001D_001F)
	{
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 3;
		}
		IntPtr ptr = _0006_000C_0007_0008_0002_0002_0002_000C(_000C_001C_0015_0010_001D_001F);
		if (false)
		{
			_ = 0;
		}
		_0001_0008_0007_0003_0007_0004_0008_0008 obj = (_0001_0008_0007_0003_0007_0004_0008_0008)Marshal.GetDelegateForFunctionPointer(ptr, Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0001_0008_0007_0003_0007_0004_0008_0008).TypeHandle));
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 4;
		}
		IntPtr zero = IntPtr.Zero;
		if (1 == 0)
		{
			_ = 2;
		}
		obj(_000C_001C_0015_0010_001D_001F, 0u, zero);
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		_0003_0002_0002_0003_0004_0002_0001_0007_0006_0007(_000C_001C_0015_0010_001D_001F);
	}

	public static IntPtr _0001_0009_0011_0004_0005_0002(IntPtr _000C_001C_0015_0010_001D_001F, string _000A_0016_000D_0013_0004_000E)
	{
		int num = Marshal.ReadInt32(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0009_0005_0009_0003_0002_0003_000A_0005(_000C_001C_0015_0010_001D_001F), 0));
		Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num);
		int num2 = -1;
		int num3 = 0;
		num3 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 20);
		int num4 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 36);
		int num5 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 16);
		if (1 == 0)
		{
			_ = 8;
		}
		int num6 = num5;
		char num7 = ((string)(object)_000A_0016_000D_0013_0004_000E)[0];
		if (1 == 0)
		{
			_ = 0;
		}
		if (num7 == '#')
		{
			num2 = Convert.ToInt32(((string)(object)_000A_0016_000D_0013_0004_000E).Substring(1));
			num2 -= num6;
		}
		else
		{
			if (1 == 0)
			{
				_ = 6;
			}
			int num8 = -1;
			int num9 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 24);
			if (false)
			{
				_ = 8;
			}
			int num10 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 32);
			int num11 = 0;
			while (true)
			{
				if (1 == 0)
				{
					_ = 3;
				}
				if (num11 >= num9)
				{
					break;
				}
				if (false)
				{
					_ = 7;
				}
				int num12 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num10);
				string strA = Marshal.PtrToStringAnsi(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, num12));
				int num13 = string.Compare(strA, _000A_0016_000D_0013_0004_000E);
				if (false)
				{
					_ = 5;
				}
				if (num13 == 0)
				{
					num8 = num11;
					break;
				}
				num10 += 4;
				num11++;
			}
			if (num8 >= 0)
			{
				num2 = Marshal.ReadInt16(_000C_001C_0015_0010_001D_001F, num4 + num8 * 2);
			}
		}
		if (num2 != -1)
		{
			int num14 = num2;
			if (false)
			{
				_ = 7;
			}
			if (num14 <= num3)
			{
				if (false)
				{
					_ = 6;
				}
				int num15 = Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num + 28);
				return _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, Marshal.ReadInt32(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, num15), num2 * 4));
			}
		}
		return IntPtr.Zero;
	}

	public static IntPtr _0001_0009_0011_0004_0005_0002(IntPtr _000C_001C_0015_0010_001D_001F, IntPtr _000A_0016_000D_0013_0004_000E)
	{
		long num = ((IntPtr)(nint)_000A_0016_000D_0013_0004_000E).ToInt64();
		if (false)
		{
			_ = 5;
		}
		string text2;
		if (num < 65535)
		{
			if (1 == 0)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			string text = ((long)((IntPtr)(nint)_000A_0016_000D_0013_0004_000E).ToInt64()).ToString();
			if (false)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 4;
			}
			text2 = "#" + text;
			if (1 == 0)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 4;
			}
		}
		else
		{
			text2 = Marshal.PtrToStringAnsi(_000A_0016_000D_0013_0004_000E);
		}
		if (1 == 0)
		{
			_ = 0;
		}
		return _0001_0009_0011_0004_0005_0002(_000C_001C_0015_0010_001D_001F, text2);
	}

	public static int _000A_0011_0006_001B_001B_0011(byte[] _0001_0011_0004_0002_0001_0010)
	{
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		int result = BitConverter.ToInt32(_0001_0011_0004_0002_0001_0010, 60);
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 3;
		}
		return result;
	}

	public static int _000B_000E_0001_0005_0005_000E_0008_0003(byte[] _0001_0011_0004_0002_0001_0010)
	{
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 8;
		}
		int num = _000A_0011_0006_001B_001B_0011(_0001_0011_0004_0002_0001_0010);
		int num2 = 20;
		int num3 = num + num2;
		if (false)
		{
			_ = 4;
		}
		return num3 + 4;
	}

	public static int _0013_001D_0015_0004_001C_0012(byte[] _0001_0011_0004_0002_0001_0010)
	{
		int num = _000B_000E_0001_0005_0005_000E_0008_0003(_0001_0011_0004_0002_0001_0010);
		short num2 = BitConverter.ToInt16(_0001_0011_0004_0002_0001_0010, num);
		int num3 = 96;
		if (num2 != 267)
		{
			num3 = 112;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 6;
		}
		int num4 = num + num3;
		if (1 == 0)
		{
			_ = 8;
		}
		return num4 + 128;
	}
}
public interface _0010_0011_0001_000A_000C_001A
{
	MethodBase AsMethod(int token);

	FieldInfo AsField(int token);

	Type AsType(int token);

	string AsString(int token);

	MemberInfo AsMember(int token);

	byte[] AsSignature(int token);
}
public class _0001_001B_0008_0010_0011_0007
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct _000C_0018_0008_000E_000D_0003
	{
		public IntPtr BaseAddress;

		public IntPtr AllocationBase;

		public int _0008_0008_0003_0009_0003_0005_0001_0005_0005_0002;

		public int _0002_0002_0005_0007_0001_0009_0001_0003;

		public int _0019_0018_0004_0006_0012_0003;

		public int _0005_0007_0001_0004_0001_0019;

		public int _0004_0008_0008_0003_000A_0004_0006_0005;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct _0006_0008_000C_0007_0008_000B_0003_0004
	{
		public IntPtr BaseAddress;

		public IntPtr AllocationBase;

		public int _0008_0008_0003_0009_0003_0005_0001_0005_0005_0002;

		public int _0005_0001_0001_0005_0002_0005_0004_0003_0004_0001_0005_0001_0001_0002;

		public ulong _0002_0002_0005_0007_0001_0009_0001_0003;

		public int _0019_0018_0004_0006_0012_0003;

		public int _0005_0007_0001_0004_0001_0019;

		public int _0004_0008_0008_0003_000A_0004_0006_0005;

		public int _000F_0004_001D_0009_000A_0010;
	}

	public enum _0014_001B_0011_0017_0019_0011
	{
		_0010_0009_0009_0003_000C_0006 = 0,
		_0006_0005_0002_0007_0001_0004_0008_0002 = 1,
		_0014_0002_001D_000D_0013_0007 = 2,
		_0003_0007_0003_0004_0001_0001_000A_0009_000A_0002 = 3,
		_0002_000A_0014_000C_0014_0011 = 4,
		_0001_0004_0001_0003_0003_0001_0003_0003_0004_0004_0004_0001_0003_0001 = 5,
		_0002_0006_0005_0005_0005_0001_0002_0004_0003_0004 = 6,
		_0002_000E_0004_000D_000B_000B = 7,
		_000A_0005_0008_0009_0004_0009_000A_0001_0008_0002 = 8,
		_0004_0003_0004_0003_0006_0002_0007_0003_0003_0003 = 16,
		_0006_0007_0005_0002_0004_0005_0009_0007_0002_0003 = 17,
		_0001_0002_0004_000A_000B_0007_0003_0004 = 18,
		_0004_0007_0005_0003_0006_0006_0004_0007 = 33
	}

	public struct _0005_0019_000F_0011_0015_0011
	{
		public uint _0013_000A_000D_0003_0009_0012;

		public uint _0003_0002_000A_0003_0007_000E_0003_0004;

		public ulong _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
	}

	public const int _000B_000A_0003_0003_0008_0009_0004_0008 = 4;

	public const int _001B_0004_0006_000E_0014_000A = 2;

	private static int _0006_0002_000A_0004_0010_0004_000D_0002;

	public static bool _0004_0004_0004_0001_0002_0002_0007_0004_0007_0007;

	public static byte[] image_bytes;

	[DllImport("kernel32.dll", EntryPoint = "VirtualProtect")]
	private static extern bool _001A_000F_0018_0006_001D_0018(IntPtr _0006_0008_0011_0010_000C_0004, int _000A_0002_0012_000A_000E_0010_0013_0002, int _0009_000A_0004_0002_0009_000A_000A_000A, out int _0003_000A_0008_000A_0002_0008_0008_0006_0003_0002);

	[DllImport("kernel32.dll", EntryPoint = "VirtualQuery")]
	private static extern int _000C_0003_000B_0001_0004_0005_0001_0003(IntPtr _0006_0008_0011_0010_000C_0004, out _000C_0018_0008_000E_000D_0003 _000F_0005_000B_0010_0011_0005_0012_0002, int _0012_0007_0014_0013_000E_0007);

	[DllImport("kernel32.dll", EntryPoint = "VirtualQuery")]
	private static extern int _0010_0007_0010_0007_0011_0010_0003_0004(IntPtr _0006_0008_0011_0010_000C_0004, out _0006_0008_000C_0007_0008_000B_0003_0004 _000F_0005_000B_0010_0011_0005_0012_0002, int _0012_0007_0014_0013_000E_0007);

	public static void _0013_000C_000A_0010_001D_0007(IntPtr _0015_0004_0009_0015_000E_0016, int _0002_0006_000B_0008_0007_000B_0007_000D, IntPtr _0017_0009_000E_0008_000F_0001)
	{
		if (Marshal.SizeOf((nint)_0015_0004_0009_0015_000E_0016) == 4)
		{
			_000C_0018_0008_000E_000D_0003 _000F_0005_000B_0010_0011_0005_0012_0002 = default(_000C_0018_0008_000E_000D_0003);
			_000C_0003_000B_0001_0004_0005_0001_0003(_0015_0004_0009_0015_000E_0016, out _000F_0005_000B_0010_0011_0005_0012_0002, Marshal.SizeOf(_000F_0005_000B_0010_0011_0005_0012_0002));
			if (1 == 0)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 6;
			}
			if (((uint)_000F_0005_000B_0010_0011_0005_0012_0002._0005_0007_0001_0004_0001_0019 & 2u) != 0)
			{
				int _0003_000A_0008_000A_0002_0008_0008_0006_0003_0002 = 0;
				int num = _0002_0006_000B_0008_0007_000B_0007_000D + 8;
				if (1 == 0)
				{
					_ = 5;
				}
				if (false)
				{
					_ = 7;
				}
				_001A_000F_0018_0006_001D_0018(_0015_0004_0009_0015_000E_0016, num, 4, out _0003_000A_0008_000A_0002_0008_0008_0006_0003_0002);
				if (1 == 0)
				{
					_ = 4;
				}
				Marshal.WriteIntPtr(_0015_0004_0009_0015_000E_0016, _0002_0006_000B_0008_0007_000B_0007_000D, _0017_0009_000E_0008_000F_0001);
				_001A_000F_0018_0006_001D_0018(_0015_0004_0009_0015_000E_0016, _0002_0006_000B_0008_0007_000B_0007_000D + 8, _0003_000A_0008_000A_0002_0008_0008_0006_0003_0002, out _0003_000A_0008_000A_0002_0008_0008_0006_0003_0002);
			}
			else
			{
				if (1 == 0)
				{
					_ = 1;
				}
				Marshal.WriteIntPtr(_0015_0004_0009_0015_000E_0016, _0002_0006_000B_0008_0007_000B_0007_000D, _0017_0009_000E_0008_000F_0001);
			}
			return;
		}
		_0006_0008_000C_0007_0008_000B_0003_0004 _000F_0005_000B_0010_0011_0005_0012_00022 = default(_0006_0008_000C_0007_0008_000B_0003_0004);
		_0010_0007_0010_0007_0011_0010_0003_0004(_0015_0004_0009_0015_000E_0016, out _000F_0005_000B_0010_0011_0005_0012_00022, Marshal.SizeOf(_000F_0005_000B_0010_0011_0005_0012_00022));
		_0006_0008_000C_0007_0008_000B_0003_0004 obj = _000F_0005_000B_0010_0011_0005_0012_00022;
		if (1 == 0)
		{
			_ = 6;
		}
		if (((uint)obj._0005_0007_0001_0004_0001_0019 & 2u) != 0)
		{
			int _0003_000A_0008_000A_0002_0008_0008_0006_0003_00022 = 0;
			if (1 == 0)
			{
				_ = 1;
			}
			_001A_000F_0018_0006_001D_0018(_0015_0004_0009_0015_000E_0016, _0002_0006_000B_0008_0007_000B_0007_000D + 8, 4, out _0003_000A_0008_000A_0002_0008_0008_0006_0003_00022);
			Marshal.WriteIntPtr(_0015_0004_0009_0015_000E_0016, _0002_0006_000B_0008_0007_000B_0007_000D, _0017_0009_000E_0008_000F_0001);
			if (1 == 0)
			{
				_ = 7;
			}
			_001A_000F_0018_0006_001D_0018(_0015_0004_0009_0015_000E_0016, _0002_0006_000B_0008_0007_000B_0007_000D + 8, _0003_000A_0008_000A_0002_0008_0008_0006_0003_00022, out _0003_000A_0008_000A_0002_0008_0008_0006_0003_00022);
		}
		else
		{
			Marshal.WriteIntPtr(_0015_0004_0009_0015_000E_0016, _0002_0006_000B_0008_0007_000B_0007_000D, _0017_0009_000E_0008_000F_0001);
		}
	}

	public static IntPtr _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(IntPtr _0015_0004_0009_0015_000E_0016, uint _0008_0009_0003_0004_000E_0012)
	{
		IntPtr result = new IntPtr(((IntPtr)(nint)_0015_0004_0009_0015_000E_0016).ToInt64() + _0008_0009_0003_0004_000E_0012);
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 4;
		}
		return (nint)result;
	}

	public static IntPtr _0001_0008_0003_0006_0007_0005_0001_0001_0004_0005()
	{
		Module[] modules = Assembly.GetExecutingAssembly().GetModules();
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		IntPtr hINSTANCE = Marshal.GetHINSTANCE(modules[0]);
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 1;
		}
		return hINSTANCE;
	}

	public static int _0009_0011_000C_000A_0003_0005_0003_0004(IntPtr _0015_0004_0009_0015_000E_0016, int _0002_0006_000B_0008_0007_000B_0007_000D)
	{
		if (_000B_0006_000D_0006_0009_0001_0004_0003._0002_0005_0004_000A_0007_000D_0003_000A)
		{
			int result;
			if (Marshal.SizeOf((nint)_0015_0004_0009_0015_000E_0016) == 4)
			{
				_000C_0018_0008_000E_000D_0003 _000F_0005_000B_0010_0011_0005_0012_0002 = default(_000C_0018_0008_000E_000D_0003);
				_000C_0003_000B_0001_0004_0005_0001_0003(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0015_0004_0009_0015_000E_0016, (uint)_0002_0006_000B_0008_0007_000B_0007_000D), out _000F_0005_000B_0010_0011_0005_0012_0002, Marshal.SizeOf(_000F_0005_000B_0010_0011_0005_0012_0002));
				if (_000F_0005_000B_0010_0011_0005_0012_0002._0005_0007_0001_0004_0001_0019 <= 1 || _000F_0005_000B_0010_0011_0005_0012_0002._0004_0008_0008_0003_000A_0004_0006_0005 == 0)
				{
					return -1;
				}
				try
				{
					int num = Marshal.ReadInt32(_0015_0004_0009_0015_000E_0016, _0002_0006_000B_0008_0007_000B_0007_000D);
					if (false)
					{
						_ = 8;
					}
					result = num;
				}
				catch (Exception)
				{
					if (false)
					{
						_ = 2;
					}
					if (1 == 0)
					{
						_ = 6;
					}
					result = -1;
				}
			}
			else
			{
				_0006_0008_000C_0007_0008_000B_0003_0004 _000F_0005_000B_0010_0011_0005_0012_00022 = default(_0006_0008_000C_0007_0008_000B_0003_0004);
				if (1 == 0)
				{
					_ = 8;
				}
				_0010_0007_0010_0007_0011_0010_0003_0004(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0015_0004_0009_0015_000E_0016, (uint)_0002_0006_000B_0008_0007_000B_0007_000D), out _000F_0005_000B_0010_0011_0005_0012_00022, Marshal.SizeOf(_000F_0005_000B_0010_0011_0005_0012_00022));
				if (_000F_0005_000B_0010_0011_0005_0012_00022._0005_0007_0001_0004_0001_0019 <= 1 || _000F_0005_000B_0010_0011_0005_0012_00022._0004_0008_0008_0003_000A_0004_0006_0005 == 0)
				{
					return -1;
				}
				try
				{
					if (false)
					{
						_ = 3;
					}
					result = Marshal.ReadInt32(_0015_0004_0009_0015_000E_0016, _0002_0006_000B_0008_0007_000B_0007_000D);
					if (false)
					{
						_ = 0;
					}
					if (1 == 0)
					{
						_ = 2;
					}
				}
				catch (Exception)
				{
					result = -1;
				}
			}
			return result;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		return -1;
	}

	public static bool _0013_000B_000B_000C_0002_000D(IntPtr _000C_001C_0015_0010_001D_001F)
	{
		int num = Marshal.ReadInt32(_0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0001_0011_0004_0002_0001_0010._0009_0005_0009_0003_0002_0003_000A_0005(_000C_001C_0015_0010_001D_001F), 112u));
		if (1 == 0)
		{
			_ = 3;
		}
		int num2 = num;
		if (num2 == 0)
		{
			return false;
		}
		try
		{
			if (_0009_0011_000C_000A_0003_0005_0003_0004(_000C_001C_0015_0010_001D_001F, num2) == 72)
			{
				return false;
			}
		}
		catch (Exception)
		{
			try
			{
				if (false)
				{
					_ = 7;
				}
				if (Marshal.ReadInt32(_000C_001C_0015_0010_001D_001F, num2) == 72)
				{
					return false;
				}
			}
			catch (Exception)
			{
				return true;
			}
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		return true;
	}

	private static uint _0013_0004_000A_0007_0012_000B(IntPtr _000C_001C_0015_0010_001D_001F, uint _000D_0001_0007_0003_0003_0005)
	{
		uint result = 0u;
		IntPtr ptr = _0001_0011_0004_0002_0001_0010._000A_0011_0006_001B_001B_0011(_000C_001C_0015_0010_001D_001F);
		if (1 == 0)
		{
			_ = 7;
		}
		int num = Marshal.ReadInt16(ptr, 6);
		IntPtr intPtr = _0001_0011_0004_0002_0001_0010._0013_001D_0015_0004_001C_0012(_000C_001C_0015_0010_001D_001F);
		for (int i = 0; i < num; i++)
		{
			IntPtr ptr2 = intPtr;
			if (false)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			uint num2 = (uint)Marshal.ReadInt32(ptr2, 8);
			uint num3 = (uint)Marshal.ReadInt32(intPtr, 12);
			if (1 == 0)
			{
				_ = 8;
			}
			Marshal.ReadInt32(intPtr, 16);
			int num4 = Marshal.ReadInt32(intPtr, 20);
			if (1 == 0)
			{
				_ = 8;
			}
			uint num5 = (uint)num4;
			if (_000D_0001_0007_0003_0003_0005 >= num3 && _000D_0001_0007_0003_0003_0005 < num3 + num2)
			{
				result = num5 + (_000D_0001_0007_0003_0003_0005 - num3);
				break;
			}
			IntPtr intPtr2 = intPtr;
			if (1 == 0)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			intPtr = _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(intPtr2, 40u);
		}
		return result;
	}

	public static IntPtr _0001_0007_0007_0001_0006_0002_0005_0006_0005_0004(IntPtr _000C_001C_0015_0010_001D_001F, uint _000D_0001_0007_0003_0003_0005)
	{
		if (1 == 0)
		{
			_ = 2;
		}
		uint num = _000D_0001_0007_0003_0003_0005;
		if (false)
		{
			_ = 7;
		}
		if (_0004_0004_0004_0001_0002_0002_0007_0004_0007_0007)
		{
			if (false)
			{
				_ = 1;
			}
			uint num2 = _0013_0004_000A_0007_0012_000B(_000C_001C_0015_0010_001D_001F, _000D_0001_0007_0003_0003_0005);
			if (1 == 0)
			{
				_ = 6;
			}
			num = num2;
			if (false)
			{
				_ = 4;
			}
		}
		else if (_0013_000B_000B_000C_0002_000D(_000C_001C_0015_0010_001D_001F))
		{
			if (false)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			uint num3 = _0013_0004_000A_0007_0012_000B(_000C_001C_0015_0010_001D_001F, _000D_0001_0007_0003_0003_0005);
			if (false)
			{
				_ = 7;
			}
			num = num3;
		}
		return _0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_000C_001C_0015_0010_001D_001F, num);
	}

	public static object _0006_000A_0006_0003_0006_0004_0003_0001(byte[] _0001_0004_0006_0003_0001_0002_0004_0003_0004_0006, Type _0013_000A_000D_0003_0009_0012)
	{
		int num = Marshal.SizeOf(_0013_000A_000D_0003_0009_0012);
		if (false)
		{
			_ = 8;
		}
		if (num > _0001_0004_0006_0003_0001_0002_0004_0003_0004_0006.Length)
		{
			return null;
		}
		if (false)
		{
			_ = 6;
		}
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 8;
		}
		IntPtr intPtr2 = intPtr;
		Marshal.Copy(_0001_0004_0006_0003_0001_0002_0004_0003_0004_0006, 0, intPtr2, num);
		object result = Marshal.PtrToStructure(intPtr2, _0013_000A_000D_0003_0009_0012);
		if (false)
		{
			_ = 5;
		}
		Marshal.FreeHGlobal(intPtr2);
		return result;
	}

	public static byte[] _000D_000F_000D_000C_0009_000C_0011_0005(object[] _0001_0006_0008_0006_0008_0006_000A_0008)
	{
		_0005_0019_000F_0011_0015_0011[] array = new _0005_0019_000F_0011_0015_0011[_0001_0006_0008_0006_0008_0006_000A_0008.Length];
		int num = 0;
		foreach (object obj in _0001_0006_0008_0006_0008_0006_000A_0008)
		{
			if (obj is bool)
			{
				array[num]._0013_000A_000D_0003_0009_0012 = 1u;
				if (1 == 0)
				{
					_ = 5;
				}
				array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = (ulong)(int)(((bool)obj) ? 1u : 0u);
			}
			else if (obj is char)
			{
				array[num]._0013_000A_000D_0003_0009_0012 = 2u;
				array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = (char)obj;
			}
			else if (obj is byte)
			{
				array[num]._0013_000A_000D_0003_0009_0012 = 4u;
				array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = (byte)obj;
			}
			else
			{
				if (false)
				{
					_ = 4;
				}
				if (obj is sbyte)
				{
					array[num]._0013_000A_000D_0003_0009_0012 = 3u;
					ref _0005_0019_000F_0011_0015_0011 reference = ref array[num];
					long num2 = (sbyte)obj;
					if (1 == 0)
					{
						_ = 2;
					}
					reference._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = (ulong)num2;
				}
				else if (obj is short)
				{
					array[num]._0013_000A_000D_0003_0009_0012 = 5u;
					array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = (ulong)(short)obj;
				}
				else
				{
					object obj2 = ((obj is ushort) ? obj : null);
					if (false)
					{
						_ = 6;
					}
					if (obj2 != null)
					{
						array[num]._0013_000A_000D_0003_0009_0012 = 6u;
						ref _0005_0019_000F_0011_0015_0011 reference2 = ref array[num];
						ushort num3 = (ushort)obj;
						if (1 == 0)
						{
							_ = 0;
						}
						reference2._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = num3;
					}
					else if (obj is int)
					{
						array[num]._0013_000A_000D_0003_0009_0012 = 7u;
						array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = (ulong)(int)obj;
					}
					else if (obj is uint)
					{
						array[num]._0013_000A_000D_0003_0009_0012 = 8u;
						array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = (uint)obj;
					}
					else
					{
						if (false)
						{
							_ = -1;
						}
						if (1 == 0)
						{
							_ = 6;
						}
						if (obj is long)
						{
							array[num]._0013_000A_000D_0003_0009_0012 = 17u;
							array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = (ulong)(long)obj;
						}
						else
						{
							if (!(obj is ulong))
							{
								throw new Exception("unexpected runtime type");
							}
							if (1 == 0)
							{
								_ = 7;
							}
							if (false)
							{
								_ = 7;
							}
							array[num]._0013_000A_000D_0003_0009_0012 = 18u;
							array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = (ulong)obj;
						}
					}
				}
			}
			num++;
		}
		return _0009_0009_0006_0006_0002_0003_0005_0001(array);
	}

	public static void _0002_0004_0004_0005_0002_0004_0005_0003_0004_0004_0006_0002(byte[] _0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, int _0008_0009_0003_0004_000E_0012, uint _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002)
	{
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 3;
		}
		_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007[_0008_0009_0003_0004_000E_0012] = (byte)(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 & 0xFFu);
		int num = _0008_0009_0003_0004_000E_0012 + 1;
		if (1 == 0)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		byte num2 = (byte)((_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 8) & 0xFF);
		if (false)
		{
			_ = 4;
		}
		_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007[num] = num2;
		if (1 == 0)
		{
			_ = 6;
		}
		_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007[_0008_0009_0003_0004_000E_0012 + 2] = (byte)((_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 16) & 0xFFu);
		int num3 = _0008_0009_0003_0004_000E_0012 + 3;
		uint num4 = _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 24;
		if (1 == 0)
		{
			_ = 5;
		}
		byte num5 = (byte)(num4 & 0xFF);
		if (false)
		{
			_ = 1;
		}
		_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007[num3] = num5;
		if (1 == 0)
		{
			_ = 7;
		}
	}

	public static void _0011_000B_0006_000C_000A_000D(byte[] _0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, int _0008_0009_0003_0004_000E_0012, ulong _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002)
	{
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		_0002_0004_0004_0005_0002_0004_0005_0003_0004_0004_0006_0002(_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, _0008_0009_0003_0004_000E_0012, (uint)(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 & 0xFFFFFFFFu));
		int num = _0008_0009_0003_0004_000E_0012 + 4;
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		_0002_0004_0004_0005_0002_0004_0005_0003_0004_0004_0006_0002(_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, num, (uint)((_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 32) & 0xFFFFFFFFu));
	}

	public static byte[] _0009_0009_0006_0006_0002_0003_0005_0001(_0005_0019_000F_0011_0015_0011[] _0004_0005_0002_0004_0004_0003_0001_0007_0005_0006)
	{
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 2;
		}
		byte[] array = (byte[])(object)new byte[_0004_0005_0002_0004_0004_0003_0001_0007_0005_0006.Length * _0006_0002_000A_0004_0010_0004_000D_0002];
		int num = 0;
		for (int i = 0; i < _0004_0005_0002_0004_0004_0003_0001_0007_0005_0006.Length; i++)
		{
			int num2 = i;
			if (false)
			{
				_ = 5;
			}
			_0005_0019_000F_0011_0015_0011 obj = _0004_0005_0002_0004_0004_0003_0001_0007_0005_0006[num2];
			int num3 = num;
			if (1 == 0)
			{
				_ = 1;
			}
			_0002_0004_0004_0005_0002_0004_0005_0003_0004_0004_0006_0002(array, num3 * _0006_0002_000A_0004_0010_0004_000D_0002, obj._0013_000A_000D_0003_0009_0012);
			int num4 = num;
			if (1 == 0)
			{
				_ = 8;
			}
			int num5 = num4 * _0006_0002_000A_0004_0010_0004_000D_0002;
			if (1 == 0)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 1;
			}
			_0002_0004_0004_0005_0002_0004_0005_0003_0004_0004_0006_0002(array, num5 + 4, obj._0003_0002_000A_0003_0007_000E_0003_0004);
			int num6 = num * _0006_0002_000A_0004_0010_0004_000D_0002;
			if (false)
			{
				_ = 5;
			}
			_0011_000B_0006_000C_000A_000D(array, num6 + 8, obj._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002);
			num++;
		}
		return array;
	}

	public static uint _0001_0011_0003_0015_0013_0014(byte[] _0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, int _0001_0002_0001_0003_0002_0007_0002_0002)
	{
		if (1 == 0)
		{
			_ = 7;
		}
		int num = 0 | _0005_0008_0007_0005_0008_0001_0001_0008_0002_0007[_0001_0002_0001_0003_0002_0007_0002_0002];
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 2;
		}
		int num2 = _0005_0008_0007_0005_0008_0001_0001_0008_0002_0007[_0001_0002_0001_0003_0002_0007_0002_0002 + 1] << 8;
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 8;
		}
		int num3 = num | num2;
		if (1 == 0)
		{
			_ = 6;
		}
		int num4 = _0001_0002_0001_0003_0002_0007_0002_0002 + 2;
		if (1 == 0)
		{
			_ = 6;
		}
		byte num5 = _0005_0008_0007_0005_0008_0001_0001_0008_0002_0007[num4];
		if (1 == 0)
		{
			_ = 0;
		}
		return (uint)(num3 | (num5 << 16) | (_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007[_0001_0002_0001_0003_0002_0007_0002_0002 + 3] << 24));
	}

	public static ulong _000E_0003_000A_000F_0008_0008_0008_0002(byte[] _0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, int _0001_0002_0001_0003_0002_0007_0002_0002)
	{
		long num = 0L;
		if (1 == 0)
		{
			_ = 8;
		}
		uint num2 = _0001_0011_0003_0015_0013_0014(_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, _0001_0002_0001_0003_0002_0007_0002_0002);
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		long num3 = num | num2;
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 7;
		}
		long num4 = _0001_0011_0003_0015_0013_0014(_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, _0001_0002_0001_0003_0002_0007_0002_0002 + 4);
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 1;
		}
		return (ulong)(num3 | (num4 << 32));
	}

	private static _0005_0019_000F_0011_0015_0011[] _000B_0009_000C_0001_0012_0009_0006_0002(byte[] _0005_0008_0007_0005_0008_0001_0001_0008_0002_0007)
	{
		_0005_0019_000F_0011_0015_0011[] array = new _0005_0019_000F_0011_0015_0011[_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007.Length / _0006_0002_000A_0004_0010_0004_000D_0002];
		int num = 0;
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		while (num < array.Length)
		{
			array[num]._0013_000A_000D_0003_0009_0012 = _0001_0011_0003_0015_0013_0014(_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, num * _0006_0002_000A_0004_0010_0004_000D_0002);
			if (false)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			ref _0005_0019_000F_0011_0015_0011 reference = ref array[num];
			if (1 == 0)
			{
				_ = 0;
			}
			reference._0003_0002_000A_0003_0007_000E_0003_0004 = _0001_0011_0003_0015_0013_0014(_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, num * _0006_0002_000A_0004_0010_0004_000D_0002 + 4);
			ref _0005_0019_000F_0011_0015_0011 reference2 = ref array[num];
			if (1 == 0)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 3;
			}
			reference2._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 = _000E_0003_000A_000F_0008_0008_0008_0002(_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007, num * _0006_0002_000A_0004_0010_0004_000D_0002 + 8);
			int num2 = num + 1;
			if (false)
			{
				_ = 8;
			}
			num = num2;
		}
		return array;
	}

	public static object[] _0008_0009_0009_0009_0002_0001_0001_0008_0002_0002(byte[] _0005_0008_0007_0005_0008_0001_0001_0008_0002_0007)
	{
		_0005_0019_000F_0011_0015_0011[] array = _000B_0009_000C_0001_0012_0009_0006_0002(_0005_0008_0007_0005_0008_0001_0001_0008_0002_0007);
		object[] array2 = new object[array.Length];
		int num = 0;
		while (true)
		{
			if (false)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			int num2 = num;
			int num3 = array.Length;
			if (1 == 0)
			{
				_ = 4;
			}
			if (num2 >= num3)
			{
				break;
			}
			switch (array[num]._0013_000A_000D_0003_0009_0012)
			{
			case 1u:
			{
				int num6 = num;
				if (1 == 0)
				{
					_ = 7;
				}
				array2[num6] = (((array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 & 0xFFFFFFFFu) != 0) ? ((byte)1) : ((byte)0)) != 0;
				break;
			}
			case 2u:
				array2[num] = (char)array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
				break;
			case 3u:
			{
				int num4 = num;
				if (false)
				{
					_ = 6;
				}
				int num5 = num;
				if (1 == 0)
				{
					_ = 1;
				}
				if (1 == 0)
				{
					_ = 1;
				}
				array2[num4] = (sbyte)array[num5]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
				break;
			}
			case 4u:
				array2[num] = (byte)array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
				break;
			case 6u:
				array2[num] = (ushort)array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
				break;
			case 7u:
				array2[num] = (int)array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
				break;
			case 8u:
				array2[num] = (uint)array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
				break;
			case 17u:
				array2[num] = (long)array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
				break;
			case 18u:
				array2[num] = (ulong)array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
				break;
			default:
				throw new Exception("unexpected returned type");
			case 5u:
				if (1 == 0)
				{
					_ = 8;
				}
				if (1 == 0)
				{
					_ = 7;
				}
				array2[num] = (short)array[num]._0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
				break;
			}
			num++;
		}
		return array2;
	}

	public static void _0006_000F_000D_0007_000A_0009_0008_0007()
	{
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (false)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			Module obj = executingAssembly.GetModules()[0];
			Marshal.GetHINSTANCE(obj);
			string fullyQualifiedName = obj.FullyQualifiedName;
			int num = (int)new FileInfo(fullyQualifiedName).Length;
			byte[] buffer = (byte[])(object)new byte[num];
			new FileStream(fullyQualifiedName, FileMode.Open, FileAccess.Read).Read(buffer, 0, num);
			image_bytes = buffer;
		}
		catch (Exception ex)
		{
			Exception ex2 = new Exception("sense exception: fail to open maps file, with exception message: " + ex.Message);
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (false)
			{
				_ = -1;
			}
			throw ex2;
		}
	}

	private static uint _0013_0004_000A_0007_0012_000B(byte[] _000C_001C_0015_0010_001D_001F, uint _000D_0001_0007_0003_0003_0005)
	{
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		uint result = 0u;
		if (false)
		{
			_ = 8;
		}
		int num = _0001_0011_0004_0002_0001_0010._000A_0011_0006_001B_001B_0011(_000C_001C_0015_0010_001D_001F);
		int num2 = BitConverter.ToInt16(_000C_001C_0015_0010_001D_001F, num + 4 + 2);
		int num3 = _0001_0011_0004_0002_0001_0010._0013_001D_0015_0004_001C_0012(_000C_001C_0015_0010_001D_001F);
		if (1 == 0)
		{
			_ = -1;
		}
		int i = 0;
		if (1 == 0)
		{
			_ = 0;
		}
		for (; i < num2; i++)
		{
			int num4 = num3;
			if (1 == 0)
			{
				_ = 1;
			}
			uint num5 = BitConverter.ToUInt32(_000C_001C_0015_0010_001D_001F, num4 + 8);
			uint num6 = BitConverter.ToUInt32(_000C_001C_0015_0010_001D_001F, num3 + 8 + 4);
			int startIndex = num3 + 8 + 4 + 4;
			if (false)
			{
				_ = 2;
			}
			BitConverter.ToUInt32(_000C_001C_0015_0010_001D_001F, startIndex);
			if (false)
			{
				_ = 8;
			}
			uint num7 = BitConverter.ToUInt32(_000C_001C_0015_0010_001D_001F, num3 + 8 + 4 + 4 + 4);
			if (_000D_0001_0007_0003_0003_0005 >= num6 && _000D_0001_0007_0003_0003_0005 < num6 + num5)
			{
				result = num7 + (_000D_0001_0007_0003_0003_0005 - num6);
				break;
			}
			num3 += 40;
		}
		return result;
	}

	public static byte[] _0006_0005_0001_0002_0002_0006_0001_0003_0001_0003_0002_0004(uint _000D_0001_0007_0003_0003_0005, int _0012_000B_0007_000F_000E_0011)
	{
		byte[] array = (byte[])(object)new byte[_0012_000B_0007_000F_000E_0011];
		if (_0004_0004_0004_0001_0002_0002_0007_0004_0007_0007)
		{
			if (false)
			{
				_ = 3;
			}
			byte[] array2 = image_bytes;
			if (1 == 0)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 7;
			}
			uint sourceIndex = _0013_0004_000A_0007_0012_000B(array2, _000D_0001_0007_0003_0003_0005);
			byte[] sourceArray = image_bytes;
			if (1 == 0)
			{
				_ = 3;
			}
			Array.Copy((Array)(object)sourceArray, (int)sourceIndex, (Array)(object)array, 0, _0012_000B_0007_000F_000E_0011);
		}
		else
		{
			IntPtr imagebase = _000B_0006_000D_0006_0009_0001_0004_0003.imagebase;
			if (1 == 0)
			{
				_ = -1;
			}
			IntPtr source = _0001_0007_0007_0001_0006_0002_0005_0006_0005_0004(imagebase, _000D_0001_0007_0003_0003_0005);
			if (false)
			{
				_ = -1;
			}
			Marshal.Copy(source, array, 0, _0012_000B_0007_000F_000E_0011);
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		return array;
	}

	static _0001_001B_0008_0010_0011_0007()
	{
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		_0006_0002_000A_0004_0010_0004_000D_0002 = 16;
		if (false)
		{
			_ = 6;
		}
		_0004_0004_0004_0001_0002_0002_0007_0004_0007_0007 = false;
		if (1 == 0)
		{
			_ = 3;
		}
	}
}
public enum _0017_001A_0008_0015_0015_0012
{
	_0008_000B_001B_000D_0009_000A,
	_0016_0017_0003_0014_0011_0002,
	_0004_0006_0003_0003_0001_0006,
	_000D_000B_000E_0005_000A_0012
}
public class _001E_0015_0001_001C_000A_0008
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct _0015_000E_0009_0005_0015_0001
	{
		public uint _000B_0002_000D_000F_0009_0006_0005_0008;

		public uint _000A_000F_0010_0008_000E_0011;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct _0001_0007_0016_0001_0007_0002
	{
		public uint _0006_000C_0003_0008_0004_000B_0003_000D;

		public uint _0003_0003_0003_0002_0004_0003_0002_0002_0002_0001_0004_0002_0004_0003_0003_0002;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 86)]
		public _0015_000E_0009_0005_0015_0001[] opcs;
	}

	private List<_0018_0011_0015_000A_0004_000F> _jhwgx2kleju13;

	private List<_0017_0001_0017_0008_000D_0001> _fgoelpio23hp;

	private Dictionary<uint, uint> _iou1uit1;

	public _0005_001B_000D_000B_000B_0002 _0008_0004_0008_0008_0009_0004_0009_0005;

	public _001B_0003_000B_0009_001F_001B _0002_000B_0009_0006_0008_0006_000D_000B;

	public _0003_0003_0003_0004_000A_0009_0006_0006_0006_0002 _0006_0013_0004_0013_0017_0008;

	private Exception _0012_0004_000E_0018_000E_000C;

	private object _thalszxjcvkl;

	private MethodBase _0003_0006_0009_0004_0008_0003;

	public int _0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;

	public int _0005_0006_0004_0003_0003_0002_0003_0004_0006_0002;

	public int _0002_0007_0006_0004_0003_0005_0001_0006_0004_0004;

	public int _000B_0004_000A_0002_0013_0018;

	public bool _0004_0012_0002_000A_0006_000C_0004_0002;

	public int _0003_0005_0002_0005_0001_0003_0005_0005_0002_0004_0003_0003;

	public int _000B_0006_0004_0005_0007_0005_0001_0006;

	public bool _0002_0001_0009_0014_0002_001B;

	public bool _000B_0015_000D_0016_0010_0008;

	public int _0006_0004_0002_0001_0004_0007_0003_0001_0002_0002;

	public bool _000B_0009_0009_000B_0005_0003_0004_0004;

	public bool _000B_0003_0013_0014_001E_0010;

	public int _0006_000C_000D_000B_0008_0009_000A_0005;

	public bool _0004_0005_0002_0002_0007_0008_0001_0001_0002_0002;

	public static byte[] g_vm_context;

	public _001E_0015_0001_001C_000A_0008(List<_0018_0011_0015_000A_0004_000F> instrs, List<_0017_0001_0017_0008_000D_0001> exceptions, object vthis, MethodBase method, object[] args)
	{
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 8;
		}
		_0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = 0;
		if (1 == 0)
		{
			_ = 0;
		}
		_0005_0006_0004_0003_0003_0002_0003_0004_0006_0002 = 0;
		_0002_0007_0006_0004_0003_0005_0001_0006_0004_0004 = 0;
		_000B_0004_000A_0002_0013_0018 = 0;
		_jhwgx2kleju13 = instrs;
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 7;
		}
		_fgoelpio23hp = exceptions;
		_0008_0004_0008_0008_0009_0004_0009_0005 = new _0005_001B_000D_000B_000B_0002();
		_0002_000B_0009_0006_0008_0006_000D_000B = new _001B_0003_000B_0009_001F_001B();
		_thalszxjcvkl = vthis;
		_0003_0006_0009_0004_0008_0003 = method;
		_0006_0013_0004_0013_0017_0008 = new _0003_0003_0003_0004_000A_0009_0006_0006_0006_0002(args);
		_0001_0004_000D_0002_0006_000A_0005_0004();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void _0001_0004_000D_0002_0006_000A_0005_0004()
	{
		throw new Exception("Runtime exception");
	}

	private void _0005_0003_000E_0003_0005_000C_0005_000D(_0007_0006_0004_0001_0007_0003_0006_0007_0006_0002 _000B_0002_000D_000F_0009_0006_0005_0008, _001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		uint value = 0u;
		bool num = _iou1uit1.TryGetValue((uint)_000B_0002_000D_000F_0009_0006_0005_0008, out value);
		if (1 == 0)
		{
			_ = 7;
		}
		if (num)
		{
			MethodBase methodBase = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0008_000B_0010_0004_000E_0016((int)value);
			object[] array = new object[3];
			if (false)
			{
				_ = 6;
			}
			array[0] = _0010_000B_0014_001F_0012_000B;
			if (false)
			{
				_ = 1;
			}
			array[1] = _000F_000B_0008_0006_0011_0010;
			object[] array2 = array;
			if (false)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			methodBase.Invoke(null, array2);
			if (1 == 0)
			{
				_ = 7;
			}
			_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = (_0017_001A_0008_0015_0015_0012)array2[2];
		}
		else
		{
			_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0016_0017_0003_0014_0011_0002;
			if (1 == 0)
			{
				_ = 4;
			}
		}
	}

	public int _0012_0014_001D_0018_000C_0019(int _0008_0009_0003_0004_000E_0012)
	{
		int num = 0;
		while (true)
		{
			int num2 = num;
			if (1 == 0)
			{
				_ = 8;
			}
			if (num2 >= _jhwgx2kleju13.Count)
			{
				break;
			}
			_0018_0011_0015_000A_0004_000F obj = _jhwgx2kleju13[num];
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (obj._0005_0006_0004_0003_0003_0002_0003_0004_0006_0002 == _0008_0009_0003_0004_000E_0012)
			{
				return num;
			}
			int num3 = num;
			if (1 == 0)
			{
				_ = 2;
			}
			num = num3 + 1;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		return 0;
	}

	public _0001_0018_000E_0012_0004_0014 _0001_0006_0011_0011_0002_0007_0008_0003()
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Exception obj6);
		Exception ex = default(Exception);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out int result);
		int count;
		do
		{
			_0004_0012_0002_000A_0006_000C_0004_0002 = false;
			_0002_0001_0009_0014_0002_001B = false;
			_000B_0003_0013_0014_001E_0010 = false;
			_0004_0005_0002_0002_0007_0008_0001_0001_0002_0002 = false;
			_0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
			_0018_0011_0015_000A_0004_000F obj = _jhwgx2kleju13[_0006_0003_0004_0004_0001_0006_0006_0003_0006_0002];
			int num = (_0005_0006_0004_0003_0003_0002_0003_0004_0006_0002 = obj._0005_0006_0004_0003_0003_0002_0003_0004_0006_0002);
			if (_fgoelpio23hp.Count == 0)
			{
				_0005_0003_000E_0003_0005_000C_0005_000D(obj._0011_0003_0010_0011_0013_0006, this, obj, out _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002);
			}
			else
			{
				int num2 = 0;
				int num3 = 0;
				for (int i = 0; i < _fgoelpio23hp.Count; i++)
				{
					_0017_0001_0017_0008_000D_0001 obj2 = _fgoelpio23hp[i];
					int num4 = obj2._0004_0008_0008_0003_000A_0004_0006_0005;
					int num5 = 0;
					int num6 = -1;
					int num7 = 0;
					switch (num4)
					{
					case 1:
						num5 = obj2._0006_0005_0005_0002_0001_0001_0004_0003;
						break;
					case 2:
						num6 = obj2._0006_0005_0005_0002_0001_0001_0004_0003;
						break;
					case 3:
						num7 = 1;
						break;
					}
					if (num >= obj2._001C_0001_000E_001A_000B_001A && num <= obj2._001C_0001_000E_001A_000B_001A + obj2._000F_0003_0004_0005_0004_0009_0009_0008)
					{
						_0002_0001_0009_0014_0002_001B = true;
					}
					if (num == num6)
					{
						_000B_0009_0009_000B_0005_0003_0004_0004 = true;
					}
					if (num >= obj2._0003_0002_0001_0005_0001_0004_0005_0001_0003_0002_0003_0001 && num <= obj2._0003_0002_0001_0005_0001_0004_0005_0001_0003_0002_0003_0001 + obj2._0008_0006_0004_0004_0009_0002_0004_0007_0002_0003)
					{
						_0004_0012_0002_000A_0006_000C_0004_0002 = true;
						_000B_0003_0013_0014_001E_0010 = num7 == 1;
						_0003_0005_0002_0005_0001_0003_0005_0005_0002_0004_0003_0003 = num5;
						_0006_0004_0002_0001_0004_0007_0003_0001_0002_0002 = num6;
						if (!_000B_0003_0013_0014_001E_0010)
						{
							_000B_0006_0004_0005_0007_0005_0001_0006 = obj2._001C_0001_000E_001A_000B_001A;
							num2 = _0012_0014_001D_0018_000C_0019(obj2._001C_0001_000E_001A_000B_001A);
						}
						else
						{
							_0006_000C_000D_000B_0008_0009_000A_0005 = obj2._001C_0001_000E_001A_000B_001A;
							_0012_0014_001D_0018_000C_0019(obj2._001C_0001_000E_001A_000B_001A);
						}
						if (_0006_0004_0002_0001_0004_0007_0003_0001_0002_0002 != 0)
						{
							num3 = _0012_0014_001D_0018_000C_0019(_0006_0004_0002_0001_0004_0007_0003_0001_0002_0002);
						}
						break;
					}
				}
				if (_0004_0012_0002_000A_0006_000C_0004_0002)
				{
					try
					{
						_0005_0003_000E_0003_0005_000C_0005_000D(obj._0011_0003_0010_0011_0013_0006, this, obj, out _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002);
						if (_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 == _0017_001A_0008_0015_0015_0012._0004_0006_0003_0003_0001_0006)
						{
							object obj3 = _0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
							if (obj3 != null)
							{
								Type type = ((object)obj3).GetType();
								Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(Exception).TypeHandle);
								if (false)
								{
									_ = 7;
								}
								if (type.IsSubclassOf(typeFromHandle))
								{
									throw new _000F_0007_0010_0005_0005_0004_0006_0002((Exception)obj3);
								}
							}
						}
						if (_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 == _0017_001A_0008_0015_0015_0012._000D_000B_000E_0005_000A_0012 && _0012_0004_000E_0018_000E_000C != null)
						{
							throw new _000F_0007_0010_0005_0005_0004_0006_0002(_0012_0004_000E_0018_000E_000C);
						}
					}
					catch (_000F_0007_0010_0005_0005_0004_0006_0002 obj4)
					{
						if (false)
						{
							_ = 7;
						}
						throw obj4._000A_0006_000C_0012_000C_000E();
					}
					catch (object obj5) when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						obj6 = obj5 as Exception;
						if (obj6 != null)
						{
							ex = obj6;
							result = ((!ex.GetType().IsSubclassOf(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_000F_0007_0010_0005_0005_0004_0006_0002).TypeHandle))) ? 1 : 0);
						}
						else
						{
							if (1 == 0)
							{
								_ = 5;
							}
							result = 0;
						}
						return (byte)result != 0;
					}).Invoke())
					{
						if (ex is TargetInvocationException)
						{
							_0012_0004_000E_0018_000E_000C = ((ex.InnerException != null) ? ex.InnerException : ex);
							_0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(_0012_0004_000E_0018_000E_000C);
						}
						else
						{
							Exception ex2 = ex;
							if (false)
							{
								_ = -1;
							}
							_0012_0004_000E_0018_000E_000C = ex2;
							_0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(ex);
						}
						if (num3 != 0)
						{
							if (false)
							{
								_ = 6;
							}
							_0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num3;
						}
						else if (num2 != 0)
						{
							_0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num2;
						}
					}
				}
				else
				{
					try
					{
						_0005_0003_000E_0003_0005_000C_0005_000D(obj._0011_0003_0010_0011_0013_0006, this, obj, out _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002);
						if (_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 == _0017_001A_0008_0015_0015_0012._0004_0006_0003_0003_0001_0006)
						{
							_0001_0018_000E_0012_0004_0014 obj7 = _0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
							if (1 == 0)
							{
								_ = -1;
							}
							object obj8 = obj7._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
							if (obj8 != null && ((object)obj8).GetType().IsSubclassOf(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(Exception).TypeHandle)))
							{
								throw new _000F_0007_0010_0005_0005_0004_0006_0002((Exception)obj8);
							}
						}
						if (_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 == _0017_001A_0008_0015_0015_0012._000D_000B_000E_0005_000A_0012 && _0012_0004_000E_0018_000E_000C != null)
						{
							throw new _000F_0007_0010_0005_0005_0004_0006_0002(_0012_0004_000E_0018_000E_000C);
						}
					}
					catch (_000F_0007_0010_0005_0005_0004_0006_0002 obj9)
					{
						if (1 == 0)
						{
							_ = 5;
						}
						throw obj9._000A_0006_000C_0012_000C_000E();
					}
				}
			}
			_000B_0004_000A_0002_0013_0018++;
			if (_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 == _0017_001A_0008_0015_0015_0012._0016_0017_0003_0014_0011_0002)
			{
				break;
			}
			count = _jhwgx2kleju13.Count;
			if (1 == 0)
			{
				_ = 5;
			}
		}
		while (count > _0006_0003_0004_0004_0001_0006_0006_0003_0006_0002);
		return _0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
	}

	static _001E_0015_0001_001C_000A_0008()
	{
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 8;
		}
		byte[] array = new byte[704];
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		RuntimeHelpers.InitializeArray((Array)(object)array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		g_vm_context = (byte[])(object)array;
	}
}
public class _0019_0009_0005_0008_001B_0006
{
	public static void _000E_0006_0013_0001_0011_0012(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 8u) != 0)
		{
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0017_0002_0010_0012_0012_000F())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else
				{
					if (false)
					{
						_ = 1;
					}
					if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
					{
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
					}
					else if (obj2._0003_0009_001C_001A_0007_0006())
					{
						_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
						ulong num = (ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
						if (1 == 0)
						{
							_ = 2;
						}
						obj3._0002_0001_0004_0011_0009_000F((ulong)checked(num + Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
					}
					else if (obj2._001E_0004_001B_0017_000A_0006())
					{
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
					}
					else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
					{
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
					}
					else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
					{
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
					}
					else if (obj2._000A_0010_0014_0002_0001_0007())
					{
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
					}
					else if (obj2._0006_0006_001C_001D_0005_0006())
					{
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
					}
					else
					{
						if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
						{
							throw new InvalidOperationException("unsupport operation!");
						}
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)checked((ushort)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
					}
				}
			}
			else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
			{
				if (1 == 0)
				{
					_ = 8;
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)checked((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0017_0002_0010_0012_0012_000F())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)checked((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
			{
				_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				ushort num2 = (ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (false)
				{
					_ = 1;
				}
				obj4._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)(num2 + Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_001C_001A_0007_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else
			{
				bool num3 = obj2._001E_0004_001B_0017_000A_0006();
				if (false)
				{
					_ = 7;
				}
				if (1 == 0)
				{
					_ = 4;
				}
				if (num3)
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				}
				else if (obj2._000A_0010_0014_0002_0001_0007())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0006_0006_001C_001D_0005_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else
				{
					if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
					{
						throw new InvalidOperationException("unsupport operation!");
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)checked((ushort)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
			}
		}
		else if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
		{
			if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0017_0002_0010_0012_0012_000F())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_001C_001A_0007_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._001E_0004_001B_0017_000A_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj2._000A_0010_0014_0002_0001_0007())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0006_0006_001C_001D_0005_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else
			{
				if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
				{
					throw new InvalidOperationException("unsupport operation!");
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
		}
		else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0017_0002_0010_0012_0012_000F())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			_0005_001B_000D_000B_000B_0002 obj5 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (false)
			{
				_ = 7;
			}
			obj5._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0009_001C_001A_0007_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			if (false)
			{
				_ = -1;
			}
		}
		else if (obj2._001E_0004_001B_0017_000A_0006())
		{
			_0005_001B_000D_000B_000B_0002 obj6 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			object obj7 = (double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			if (1 == 0)
			{
				_ = 3;
			}
			obj6._0002_0001_0004_0011_0009_000F(obj7);
		}
		else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else if (obj2._000A_0010_0014_0002_0001_0007())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0006_0006_001C_001D_0005_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else
		{
			if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
			{
				throw new InvalidOperationException("unsupport operation!");
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() + Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0007_000D_0009_0014_0017_000A
{
	public static void _0007_000D_0007_000C_0010_0008_0011_0003(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 8u) != 0)
		{
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)unchecked((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)unchecked((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0017_0002_0010_0012_0012_000F())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)unchecked((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)unchecked((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0003_0009_001C_001A_0007_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._001E_0004_001B_0017_000A_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)unchecked((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
				{
					_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					object obj4 = (decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
					if (false)
					{
						_ = 1;
					}
					obj3._0002_0001_0004_0011_0009_000F(obj4);
					if (false)
					{
						_ = 4;
					}
				}
				else if (obj2._000A_0010_0014_0002_0001_0007())
				{
					_0005_001B_000D_000B_000B_0002 obj5 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					sbyte num = (sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
					if (false)
					{
						_ = 2;
					}
					obj5._0002_0001_0004_0011_0009_000F((byte)checked((byte)unchecked(num / Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0006_0006_001C_001D_0005_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else
				{
					if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
					{
						throw new InvalidOperationException("unsupport operation!");
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)checked((ushort)unchecked((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
			}
			else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)unchecked((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0017_0002_0010_0012_0012_000F())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)unchecked((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_001C_001A_0007_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._001E_0004_001B_0017_000A_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)unchecked((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj2._000A_0010_0014_0002_0001_0007())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)unchecked((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._0006_0006_001C_001D_0005_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else
			{
				if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
				{
					throw new InvalidOperationException("unsupport operation!");
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)checked((ushort)unchecked((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
		}
		else if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
		{
			if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0017_0002_0010_0012_0012_000F())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_001C_001A_0007_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._001E_0004_001B_0017_000A_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj2._000A_0010_0014_0002_0001_0007())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0006_0006_001C_001D_0005_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else
			{
				if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
				{
					throw new InvalidOperationException("unsupport operation!");
				}
				if (1 == 0)
				{
					_ = 1;
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
		}
		else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0017_0002_0010_0012_0012_000F())
		{
			_0005_001B_000D_000B_000B_0002 obj6 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			long num2 = (long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			long num3 = Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			if (1 == 0)
			{
				_ = 6;
			}
			obj6._0002_0001_0004_0011_0009_000F((long)(num2 / num3));
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			_0005_001B_000D_000B_000B_0002 obj7 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			uint num4 = (uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			uint num5 = Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			if (1 == 0)
			{
				_ = 4;
			}
			obj7._0002_0001_0004_0011_0009_000F((uint)(num4 / num5));
		}
		else if (obj2._0003_0009_001C_001A_0007_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._001E_0004_001B_0017_000A_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else
		{
			bool num6 = obj2._000A_0010_0014_0002_0001_0007();
			if (false)
			{
				_ = 2;
			}
			if (num6)
			{
				_0005_001B_000D_000B_000B_0002 obj8 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				int num7 = (sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				if (1 == 0)
				{
					_ = 0;
				}
				obj8._0002_0001_0004_0011_0009_000F((sbyte)num7);
			}
			else if (obj2._0006_0006_001C_001D_0005_0006())
			{
				_0005_001B_000D_000B_000B_0002 obj9 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				float num8 = (float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				if (1 == 0)
				{
					_ = 3;
				}
				obj9._0002_0001_0004_0011_0009_000F((float)num8);
			}
			else
			{
				if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
				{
					throw new InvalidOperationException("unsupport operation!");
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() / Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0002_0018_0013_0001_0001_0016
{
	public static void _0007_000F_000D_0007_0008_0003_0002_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 8u) != 0)
		{
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0017_0002_0010_0012_0012_000F())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
				{
					_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					if (false)
					{
						_ = 0;
					}
					obj3._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
				{
					_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					if (false)
					{
						_ = 8;
					}
					obj4._0002_0001_0004_0011_0009_000F((uint)checked((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0003_0009_001C_001A_0007_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._001E_0004_001B_0017_000A_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				}
				else if (obj2._000A_0010_0014_0002_0001_0007())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0006_0006_001C_001D_0005_0006())
				{
					_0005_001B_000D_000B_000B_0002 obj5 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					object obj6 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
					if (false)
					{
						_ = 1;
					}
					obj5._0002_0001_0004_0011_0009_000F((float)((float)obj6 * Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else
				{
					if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
					{
						throw new InvalidOperationException("unsupport operation!");
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)checked((ushort)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
			}
			else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)checked((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else
			{
				bool num = obj2._0017_0002_0010_0012_0012_000F();
				if (false)
				{
					_ = 0;
				}
				if (num)
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)checked((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
				{
					if (1 == 0)
					{
						_ = 2;
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0003_0009_001C_001A_0007_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._001E_0004_001B_0017_000A_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				}
				else if (obj2._000A_0010_0014_0002_0001_0007())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0006_0006_001C_001D_0005_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else
				{
					if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
					{
						throw new InvalidOperationException("unsupport operation!");
					}
					_0005_001B_000D_000B_000B_0002 obj7 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					ushort num2 = checked((ushort)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
					if (1 == 0)
					{
						_ = 7;
					}
					obj7._0002_0001_0004_0011_0009_000F((char)num2);
				}
			}
		}
		else if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
		{
			if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0017_0002_0010_0012_0012_000F())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				if (false)
				{
					_ = 4;
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_001C_001A_0007_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._001E_0004_001B_0017_000A_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj2._000A_0010_0014_0002_0001_0007())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0006_0006_001C_001D_0005_0006())
			{
				_0005_001B_000D_000B_000B_0002 obj8 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				float num3 = (float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (1 == 0)
				{
					_ = 4;
				}
				obj8._0002_0001_0004_0011_0009_000F((float)(num3 * Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else
			{
				if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
				{
					throw new InvalidOperationException("unsupport operation!");
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
		}
		else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0017_0002_0010_0012_0012_000F())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0009_001C_001A_0007_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._001E_0004_001B_0017_000A_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else if (obj2._000A_0010_0014_0002_0001_0007())
		{
			_0005_001B_000D_000B_000B_0002 obj9 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (false)
			{
				_ = 2;
			}
			obj9._0002_0001_0004_0011_0009_000F((sbyte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0006_0006_001C_001D_0005_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else
		{
			if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
			{
				throw new InvalidOperationException("unsupport operation!");
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() * Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0003_000C_000C_0013_0018_0014
{
	public static void _0008_0016_000A_0009_0014_0019(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 8u) != 0)
		{
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)unchecked((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)unchecked((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0017_0002_0010_0012_0012_000F())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)unchecked((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
				{
					_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					int num = (ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
					if (1 == 0)
					{
						_ = -1;
					}
					obj3._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num));
				}
				else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0003_0009_001C_001A_0007_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._001E_0004_001B_0017_000A_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
				{
					_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					byte num2 = (byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
					if (1 == 0)
					{
						_ = 4;
					}
					obj4._0002_0001_0004_0011_0009_000F((byte)checked((byte)unchecked(num2 % Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				}
				else if (obj2._000A_0010_0014_0002_0001_0007())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)unchecked((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0006_0006_001C_001D_0005_0006())
				{
					_0005_001B_000D_000B_000B_0002 obj5 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					object obj6 = (float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
					if (1 == 0)
					{
						_ = 1;
					}
					obj5._0002_0001_0004_0011_0009_000F(obj6);
				}
				else
				{
					if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
					{
						throw new InvalidOperationException("unsupport operation!");
					}
					_0005_001B_000D_000B_000B_0002 obj7 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					char num3 = (char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
					if (false)
					{
						_ = 4;
					}
					obj7._0002_0001_0004_0011_0009_000F((char)checked((ushort)unchecked(num3 % Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
			}
			else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)unchecked((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0017_0002_0010_0012_0012_000F())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)unchecked((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_001C_001A_0007_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else
			{
				if (1 == 0)
				{
					_ = 5;
				}
				if (obj2._001E_0004_001B_0017_000A_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)unchecked((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				}
				else if (obj2._000A_0010_0014_0002_0001_0007())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)unchecked((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0006_0006_001C_001D_0005_0006())
				{
					_0005_001B_000D_000B_000B_0002 obj8 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					float num4 = (float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
					if (false)
					{
						_ = 7;
					}
					obj8._0002_0001_0004_0011_0009_000F((float)(num4 % Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else
				{
					if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
					{
						throw new InvalidOperationException("unsupport operation!");
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)checked((ushort)unchecked((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
			}
		}
		else if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
		{
			if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0017_0002_0010_0012_0012_000F())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_001C_001A_0007_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._001E_0004_001B_0017_000A_0006())
			{
				_0005_001B_000D_000B_000B_0002 obj9 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				double num5 = (double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				if (false)
				{
					_ = 3;
				}
				if (false)
				{
					_ = 4;
				}
				obj9._0002_0001_0004_0011_0009_000F((double)num5);
			}
			else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj2._000A_0010_0014_0002_0001_0007())
			{
				_0005_001B_000D_000B_000B_0002 obj10 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				object obj11 = (byte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				if (false)
				{
					_ = 6;
				}
				obj10._0002_0001_0004_0011_0009_000F(obj11);
			}
			else if (obj2._0006_0006_001C_001D_0005_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else
			{
				if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
				{
					throw new InvalidOperationException("unsupport operation!");
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
		}
		else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0017_0002_0010_0012_0012_000F())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0009_001C_001A_0007_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._001E_0004_001B_0017_000A_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else if (obj2._000A_0010_0014_0002_0001_0007())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0006_0006_001C_001D_0005_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else
		{
			if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
			{
				throw new InvalidOperationException("unsupport operation!");
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() % Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0012_0013_0014_0004_0005_0017
{
	public static void _0004_0018_0013_001B_0012_0006(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		uint num = _000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002;
		if (false)
		{
			_ = 7;
		}
		if ((num & 8u) != 0)
		{
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0017_0002_0010_0012_0012_000F())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0003_0009_001C_001A_0007_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._001E_0004_001B_0017_000A_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				}
				else if (obj2._000A_0010_0014_0002_0001_0007())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
				else if (obj2._0006_0006_001C_001D_0005_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else
				{
					if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
					{
						throw new InvalidOperationException("unsupport operation!");
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)checked((ushort)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
				}
			}
			else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)checked((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0017_0002_0010_0012_0012_000F())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)checked((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_001C_001A_0007_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._001E_0004_001B_0017_000A_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj2._000A_0010_0014_0002_0001_0007())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
			else if (obj2._0006_0006_001C_001D_0005_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else
			{
				if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
				{
					throw new InvalidOperationException("unsupport operation!");
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)checked((ushort)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))));
			}
		}
		else if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
		{
			if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else
			{
				if (false)
				{
					_ = 4;
				}
				if (false)
				{
					_ = 0;
				}
				if (obj2._0017_0002_0010_0012_0012_000F())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
				{
					_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					object obj4 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
					if (false)
					{
						_ = 2;
					}
					obj3._0002_0001_0004_0011_0009_000F((uint)((uint)obj4 - Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0003_0009_001C_001A_0007_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._001E_0004_001B_0017_000A_0006())
				{
					_0005_001B_000D_000B_000B_0002 obj5 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					object obj6 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
					if (false)
					{
						_ = 6;
					}
					double num2 = (double)obj6 - Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
					if (1 == 0)
					{
						_ = -1;
					}
					obj5._0002_0001_0004_0011_0009_000F((double)num2);
				}
				else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
				{
					_0005_001B_000D_000B_000B_0002 obj7 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					object obj8 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
					if (1 == 0)
					{
						_ = 0;
					}
					decimal obj9 = (decimal)obj8;
					if (false)
					{
						_ = 6;
					}
					obj7._0002_0001_0004_0011_0009_000F(obj9 - Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				}
				else if (obj2._000A_0010_0014_0002_0001_0007())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj2._0006_0006_001C_001D_0005_0006())
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else
				{
					if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
					{
						throw new InvalidOperationException("unsupport operation!");
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
			}
		}
		else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0017_0002_0010_0012_0012_000F())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0009_001C_001A_0007_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._001E_0004_001B_0017_000A_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else if (obj2._000A_0010_0014_0002_0001_0007())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0006_0006_001C_001D_0005_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else
		{
			if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
			{
				InvalidOperationException ex = new InvalidOperationException("unsupport operation!");
				if (false)
				{
					_ = 6;
				}
				throw ex;
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() - Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _000F_0014_000D_0005_0016_0011
{
	public static void _0012_0017_0008_0005_0004_0014(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		MethodBase methodBase = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0008_000B_0010_0004_000E_0016((int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		if (false)
		{
			_ = 4;
		}
		_0009_000F_0001_000F_000C_0001_0006_000C obj = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0006_0009_0004_0001_0006_0005_0009_0009_0004_0006(_0010_000B_0014_001F_0012_000B, methodBase.GetParameters());
		object[] array = obj._0003_0001_0001_0003_0003_0001_0001_0004_0003_0004_0006_0002(methodBase.GetParameters());
		Type type = null;
		if (methodBase.IsConstructor || methodBase.Name == ".cctor")
		{
			type = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle);
			if (false)
			{
				_ = 8;
			}
		}
		else
		{
			type = ((MethodInfo)methodBase).ReturnType;
		}
		_0001_0018_000E_0012_0004_0014 obj2 = null;
		object obj3 = null;
		if (!methodBase.IsStatic)
		{
			_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (false)
			{
				_ = 6;
			}
			obj2 = obj4._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
			object obj5 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (1 == 0)
			{
				_ = 5;
			}
			obj3 = obj5;
		}
		object obj6 = methodBase.Invoke(obj3, array);
		if (type != Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle))
		{
			if (obj6 != null)
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj6);
			}
			else
			{
				if (false)
				{
					_ = 4;
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(new _0001_0018_000E_0012_0004_0014(null));
			}
		}
		if (!methodBase.IsStatic && obj2._0015_0002_0006_000C_0006_0015() == 1)
		{
			if (1 == 0)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			_0010_000B_0014_001F_0012_000B._0002_000B_0009_0006_0008_0006_000D_000B._000D_0014_0008_000D_0019_001A(obj2._0011_000A_0006_0013_0010_0010(), new _0001_0018_000E_0012_0004_0014(obj3));
		}
		obj._0002_0004_0003_0002_0002_0003_0004_0003_0003_0004_0001_0004_0003_0001_0004_0002(_0010_000B_0014_001F_0012_000B, array);
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 4;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0007_000E_0007_0014_0012_0001
{
	public static void _0005_0007_0003_0005_0005_0005_0003_0002_0003_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		Type type = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0011_0005_0008_0005_0003_0007_000A_0005((int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		object obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (1 == 0)
		{
			_ = 2;
		}
		if (obj == null)
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(new _0001_0018_000E_0012_0004_0014(null));
		}
		else if (type.GetType().IsAssignableFrom(((object)obj).GetType()))
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj);
		}
		else
		{
			try
			{
				if (1 == 0)
				{
					_ = 1;
				}
				if (false)
				{
					_ = -1;
				}
				if (1 == 0)
				{
					_ = 0;
				}
				if (1 == 0)
				{
					_ = 6;
				}
				if (1 == 0)
				{
					_ = 0;
				}
				if (1 == 0)
				{
					_ = 7;
				}
				_0005_001B_000D_000B_000B_0002 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				if (1 == 0)
				{
					_ = 0;
				}
				obj2._0002_0001_0004_0011_0009_000F(obj);
			}
			catch (InvalidCastException)
			{
				throw new InvalidCastException($"Invalid casting {obj} to {type}");
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 + 1;
		if (1 == 0)
		{
			_ = 3;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num;
	}
}
public class _0011_0019_000C_0011_000A_001C
{
	public static void _0006_0004_0003_0005_0001_0006_0004_0008_0006_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		bool flag = false;
		if (false)
		{
			_ = 7;
		}
		if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			if (1 == 0)
			{
				_ = 8;
			}
			flag = (short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			flag = (int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0017_0002_0010_0012_0012_000F())
		{
			object obj3 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (1 == 0)
			{
				_ = 7;
			}
			flag = (long)obj3 == Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			flag = (ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			flag = ((!obj._000A_000D_0002_000A_0007_000C_0001_0009()) ? ((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == (uint)(int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) : ((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else
		{
			bool num = obj2._0003_0009_001C_001A_0007_0006();
			if (1 == 0)
			{
				_ = -1;
			}
			if (num)
			{
				if (1 == 0)
				{
					_ = 4;
				}
				flag = ((!obj._0003_0009_001C_001A_0007_0006()) ? ((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == (ulong)(long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) : ((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._001E_0004_001B_0017_000A_0006())
			{
				flag = !double.IsNaN((double)(double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) && !double.IsNaN(Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) && (double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				if (false)
				{
					_ = -1;
				}
				flag = (byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
			{
				bool num2 = (decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				if (1 == 0)
				{
					_ = 1;
				}
				flag = num2;
			}
			else if (obj2._000A_0010_0014_0002_0001_0007())
			{
				flag = (sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else if (obj2._0006_0006_001C_001D_0005_0006())
			{
				flag = !float.IsNaN((float)(float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) && !float.IsNaN(Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) && (float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else if (obj2._0010_000B_0009_0005_0008_000D_0006_0008())
			{
				flag = (char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else
			{
				object obj4 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (1 == 0)
				{
					_ = 5;
				}
				flag = obj4 == obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			}
		}
		object obj5 = obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		object obj6 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (flag || (obj5 == null && obj6 == null))
		{
			if (1 == 0)
			{
				_ = 6;
			}
			int num3 = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			int num4 = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(num3);
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num4;
		}
		else
		{
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _001E_000B_0011_001D_0001_0007
{
	public static void _0002_0005_0013_000B_0012_0013(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		bool flag = false;
		if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			flag = (short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			flag = (int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0017_0002_0010_0012_0012_000F())
		{
			flag = (long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			flag = (ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			if (obj._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				uint num = (uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				object value = obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (1 == 0)
				{
					_ = 6;
				}
				flag = num == Convert.ToUInt32(value);
			}
			else
			{
				flag = (uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == (uint)(int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			}
		}
		else if (obj2._0003_0009_001C_001A_0007_0006())
		{
			if (obj._0003_0009_001C_001A_0007_0006())
			{
				object obj3 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (1 == 0)
				{
					_ = 0;
				}
				flag = (ulong)obj3 == Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else
			{
				flag = (ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == (ulong)(long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			}
		}
		else if (obj2._001E_0004_001B_0017_000A_0006())
		{
			if (!double.IsNaN((double)(double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()))
			{
				bool num2 = double.IsNaN(Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				if (false)
				{
					_ = 7;
				}
				if (!num2)
				{
					flag = (double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
					goto IL_0297;
				}
			}
			flag = false;
		}
		else
		{
			bool num3 = obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005();
			if (1 == 0)
			{
				_ = 8;
			}
			if (num3)
			{
				flag = (byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
			{
				flag = (decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else if (obj2._000A_0010_0014_0002_0001_0007())
			{
				object obj4 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (1 == 0)
				{
					_ = 1;
				}
				flag = (sbyte)obj4 == Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else if (obj2._0006_0006_001C_001D_0005_0006())
			{
				flag = !float.IsNaN((float)(float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) && !float.IsNaN(Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) && (float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else if (obj2._0010_000B_0009_0005_0008_000D_0006_0008())
			{
				flag = (char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				if (false)
				{
					_ = 7;
				}
			}
			else
			{
				flag = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			}
		}
		goto IL_0297;
		IL_0297:
		if (!flag)
		{
			int num4 = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (1 == 0)
			{
				_ = 5;
			}
			int num5 = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(num4);
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num5;
		}
		else
		{
			if (1 == 0)
			{
				_ = 0;
			}
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
		}
		if (false)
		{
			_ = 5;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _0005_0012_001E_0019_0013_0018
{
	public static void _0001_0001_0006_0005_000A_000A_0004_0008(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if (false)
		{
			_ = 7;
		}
		_0001_0018_000E_0012_0004_0014 obj2 = obj;
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		object obj3 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (false)
		{
			_ = 3;
		}
		bool flag = false;
		if (obj2._0017_0002_0016_001D_0013_000A())
		{
			int num;
			if (!Convert.ToBoolean(obj3))
			{
				num = 0;
			}
			else
			{
				if (false)
				{
					_ = 2;
				}
				num = 1;
			}
			flag = (byte)num != 0;
		}
		else
		{
			bool num2 = obj2._000A_000C_0005_000C_0003_0002_000F_0004();
			if (false)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			if (num2)
			{
				flag = Convert.ToInt32(obj3) != 0;
			}
			else if (obj3 != null)
			{
				flag = true;
			}
		}
		if (flag)
		{
			int num3 = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			int num4 = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(num3);
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num4;
		}
		else
		{
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (false)
		{
			_ = 1;
		}
	}
}
public class _0008_000C_0006_0014_000F_0013
{
	public static void _0004_0008_0001_0004_0008_0007_0003_0005(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if ((!obj2._000A_000C_0005_000C_0003_0002_000F_0004() && !obj2._0017_0002_0016_001D_0013_000A()) || (!obj._000A_000C_0005_000C_0003_0002_000F_0004() && !obj._0017_0002_0016_001D_0013_000A()))
		{
			if (obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == null && obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() != null)
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(0);
			}
			else if (obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() != null && obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == null)
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(1);
			}
			else
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(0);
			}
		}
		else if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002() && obj._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > (int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1 : 0));
		}
		else if (obj2._0017_0002_0010_0012_0012_000F() && obj._0017_0002_0010_0012_0012_000F())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > (long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1 : 0));
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			if (obj._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				object obj4 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (1 == 0)
				{
					_ = 8;
				}
				uint num = (uint)obj4;
				if (1 == 0)
				{
					_ = 4;
				}
				if (false)
				{
					_ = 3;
				}
				obj3._0002_0001_0004_0011_0009_000F((int)((num > Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
			}
			else
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((uint)(uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > (uint)(int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1 : 0));
			}
		}
		else if (obj2._0003_0009_001C_001A_0007_0006())
		{
			if (obj._0003_0009_001C_001A_0007_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
			}
			else
			{
				_0005_001B_000D_000B_000B_0002 obj5 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				ulong num2 = (ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				object obj6 = obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (1 == 0)
				{
					_ = 6;
				}
				obj5._0002_0001_0004_0011_0009_000F((int)(((ulong)num2 > (ulong)(long)obj6) ? 1 : 0));
			}
		}
		else if (obj2._001E_0004_001B_0017_000A_0006())
		{
			if (double.IsNaN((double)(double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) || double.IsNaN(Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())))
			{
				if (1 == 0)
				{
					_ = 4;
				}
				if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(1);
				}
				else
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(0);
				}
			}
			else
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
			}
		}
		else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			_0005_001B_000D_000B_000B_0002 obj7 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (1 == 0)
			{
				_ = 4;
			}
			obj7._0002_0001_0004_0011_0009_000F((int)(((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
		}
		else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
		}
		else if (obj2._000A_0010_0014_0002_0001_0007())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
		}
		else if (obj2._0006_0006_001C_001D_0005_0006())
		{
			if (float.IsNaN((float)(float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) || float.IsNaN(Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())))
			{
				if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(1);
				}
				else
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(0);
				}
			}
			else
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
			}
		}
		else if (obj2._0010_000B_0009_0005_0008_000D_0006_0008())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() > Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
		}
		else if (obj2._0017_0002_0016_001D_0013_000A())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)((Convert.ToByte(obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) > Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
		}
		else
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(0);
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0001_0012_0002_000C_000B_0009
{
	public static void _0002_0008_0004_0003_000A_0007_0002_0004(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		object obj = _000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (false)
		{
			_ = 1;
		}
		int num = (int)obj;
		object obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (obj2 != null)
		{
			Type type = ((object)obj2).GetType();
			if (1 == 0)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 3;
			}
			Type type2 = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0011_0005_0008_0005_0003_0007_000A_0005(num);
			if (1 == 0)
			{
				_ = 0;
			}
			if (type2.IsAssignableFrom(type))
			{
				if (!type2.IsByRef)
				{
					_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					if (1 == 0)
					{
						_ = 5;
					}
					if (1 == 0)
					{
						_ = 3;
					}
					if (false)
					{
						_ = 3;
					}
					if (false)
					{
						_ = 0;
					}
					obj3._0002_0001_0004_0011_0009_000F(obj2);
				}
				else
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj2);
				}
			}
			else
			{
				_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				_0001_0018_000E_0012_0004_0014 obj5 = new _0001_0018_000E_0012_0004_0014(null);
				if (1 == 0)
				{
					_ = 4;
				}
				obj4._0002_0001_0004_0011_0009_000F(obj5);
			}
		}
		else
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(new _0001_0018_000E_0012_0004_0014(null));
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0007_0005_0017_0016_0007_0015
{
	public static void _0004_0004_0003_0004_0002_0003_0003_0003_0005_0001_0006_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		Dictionary<int, _0001_0018_000E_0012_0004_0014> dictionary = (Dictionary<int, _0001_0018_000E_0012_0004_0014>)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		_0005_001B_000D_000B_000B_0002 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 6;
		}
		int num = Convert.ToInt32(obj._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		if (num < 0 || num >= dictionary.Count)
		{
			_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
			return;
		}
		object obj2 = dictionary[num]._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (false)
		{
			_ = -1;
		}
		int num2 = (int)obj2;
		if (1 == 0)
		{
			_ = 7;
		}
		int num3 = num2;
		if (false)
		{
			_ = -1;
		}
		int num4 = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(num3);
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num4;
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _0017_0007_0003_000B_0014_0002
{
	public static void _0010_0005_0002_0005_000C_000E(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		int num = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if (obj._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			object obj2 = obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (1 == 0)
			{
				_ = 1;
			}
			short num2 = (short)obj2;
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num2);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num2);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num2);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num2);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num2);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num2);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num2);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num2);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num2);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num2);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)num2);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)num2);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num2);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num2);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num2);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num2);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num2);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num2);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num2);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num2);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			int num3 = (int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num3);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num3);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num3);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num3);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num3);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num3);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num3);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num3);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num3);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				case 5:
					if (1 == 0)
					{
						_ = -1;
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num3);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)num3);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)num3);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num3);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num3);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num3);
					break;
				case 6:
				{
					_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					ushort num4 = (ushort)num3;
					if (false)
					{
						_ = 8;
					}
					obj3._0002_0001_0004_0011_0009_000F((ushort)num4);
					break;
				}
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num3);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num3);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num3);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num3);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0017_0002_0010_0012_0012_000F())
		{
			long num5 = (long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num5);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num5);
					break;
				case 3:
				{
					_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					int num6 = (int)num5;
					if (1 == 0)
					{
						_ = -1;
					}
					obj4._0002_0001_0004_0011_0009_000F((uint)num6);
					break;
				}
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num5);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num5);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num5);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num5);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num5);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num5);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num5);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)num5);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)num5);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num5);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num5);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num5);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num5);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num5);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num5);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num5);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num5);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			ushort num7 = (ushort)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num7);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num7);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num7);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num7);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num7);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num7);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num7);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num7);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)num7);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)num7);
					break;
				case 11:
					if (false)
					{
						_ = 2;
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)num7);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num7);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num7);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num7);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num7);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num7);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num7);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)num7);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)num7);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				case 1:
					if (1 == 0)
					{
						_ = 5;
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)num7);
					break;
				}
			}
		}
		else if (obj._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			uint num8 = (uint)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num8);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num8);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num8);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num8);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num8);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num8);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num8);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num8);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)Convert.ToDouble(num8));
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)Convert.ToSingle(num8));
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)num8);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)num8);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num8);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num8);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num8);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num8);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num8);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num8);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)Convert.ToDouble(num8));
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)Convert.ToSingle(num8));
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0003_0009_001C_001A_0007_0006())
		{
			ulong num9 = (ulong)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num9);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num9);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num9);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num9);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num9);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num9);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num9);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num9);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num9);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num9);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)num9);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)num9);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num9);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num9);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num9);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num9);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num9);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num9);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num9);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num9);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._001E_0004_001B_0017_000A_0006())
		{
			double num10 = (double)(double)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num10);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num10);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num10);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num10);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num10);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num10);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num10);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)num10);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)num10);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				case 5:
					if (false)
					{
						_ = 5;
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num10);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)num10);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)num10);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num10);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num10);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num10);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num10);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num10);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num10);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)num10);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)num10);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			byte b = (byte)(byte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)b);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)b);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)b);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)b);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)b);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)b);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)b);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)b);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)b);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)b);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)b);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)b);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)b);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)b);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)b);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)b);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)b);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)b);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)b);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)b);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._000B_0004_0002_0004_0006_0001_0003_000E())
		{
			decimal num11 = (decimal)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)(byte)num11);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)(ushort)num11);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)(uint)num11);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)(ulong)num11);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)(byte)num11);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)(ushort)num11);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)(uint)num11);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)(ulong)num11);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num11);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num11);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)(sbyte)num11);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)(short)num11);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(int)num11);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)(long)num11);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)(byte)num11);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)(ushort)num11);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)(uint)num11);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)(ulong)num11);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num11);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num11);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._000A_0010_0014_0002_0001_0007())
		{
			sbyte b2 = (sbyte)(sbyte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)b2);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)b2);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)b2);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)b2);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)b2);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)b2);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)b2);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)b2);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)b2);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)b2);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)b2);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)b2);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)b2);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)b2);
					break;
				case 5:
				{
					_0005_001B_000D_000B_000B_0002 obj5 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					byte num12 = (byte)b2;
					if (false)
					{
						_ = 8;
					}
					obj5._0002_0001_0004_0011_0009_000F((byte)num12);
					break;
				}
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)b2);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)b2);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)b2);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)b2);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)b2);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0006_0006_001C_001D_0005_0006())
		{
			float num13 = (float)(float)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num13);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num13);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num13);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num13);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num13);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num13);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num13);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num13);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)Convert.ToDouble(num13));
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)Convert.ToSingle(num13));
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)num13);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)num13);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num13);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num13);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)num13);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num13);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num13);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num13);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)Convert.ToDouble(num13));
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)Convert.ToSingle(num13));
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0010_000B_0009_0005_0008_000D_0006_0008())
		{
			char c = (char)(char)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)c);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)c);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)c);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)c);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)c);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)c);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)c);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)c);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)c);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)c);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
				{
					_0005_001B_000D_000B_000B_0002 obj6 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					if (1 == 0)
					{
						_ = 8;
					}
					obj6._0002_0001_0004_0011_0009_000F((sbyte)c);
					break;
				}
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)c);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)c);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)c);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)c);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)c);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)c);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)c);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)c);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)c);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0001_0002_0008_001D_001B_0002
{
	public static void _0017_000A_0015_0009_0006_000B(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		int num = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if (obj._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			short num2 = (short)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num2));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num2));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num2));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num2));
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num2));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num2));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num2));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num2));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num2);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num2);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)num2));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)num2);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num2);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num2);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num2));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num2));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num2));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num2));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num2);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num2);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			int num3 = (int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num3));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num3));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num3));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num3));
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num3));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num3));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num3));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num3));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num3);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num3);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)num3));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)num3));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num3);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num3);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num3));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num3));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num3));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num3));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num3);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num3);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0017_0002_0010_0012_0012_000F())
		{
			long num4 = (long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num4));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num4));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num4));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num4));
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num4));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num4));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num4));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num4);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num4);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				case 6:
					if (1 == 0)
					{
						_ = 6;
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num4));
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)num4));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)num4));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)checked((int)num4));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num4);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num4));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num4));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num4));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num4));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num4);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num4);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			ushort num5 = (ushort)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			uint num6 = _000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002;
			if (false)
			{
				_ = 0;
			}
			if ((num6 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num5));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num5);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num5);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num5);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num5));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num5);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num5);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num5);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)num5);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)num5);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)num5));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)num5));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)num5);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num5);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num5));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)num5);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num5);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num5);
					if (1 == 0)
					{
						_ = 2;
					}
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)num5);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)num5);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			uint num7 = (uint)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num7));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num7));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num7);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num7);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num7));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num7));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num7);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num7);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num7);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num7);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else if (num != 0)
			{
				if (1 == 0)
				{
					_ = 8;
				}
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)num7));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)num7));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)checked((int)num7));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)num7);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num7));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num7));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)num7);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num7);
					break;
				case 9:
				{
					_0005_001B_000D_000B_000B_0002 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					if (false)
					{
						_ = 2;
					}
					obj2._0002_0001_0004_0011_0009_000F((double)(double)num7);
					break;
				}
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num7);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0003_0009_001C_001A_0007_0006())
		{
			ulong num8 = (ulong)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num8));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num8));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num8));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num8);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num8));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num8));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num8));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num8);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num8);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num8);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)num8));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)num8));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)checked((int)num8));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)checked((long)num8));
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num8));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num8));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num8));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)num8);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num8);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num8);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._001E_0004_001B_0017_000A_0006())
		{
			double num9 = (double)(double)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num9));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num9));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num9));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num9));
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num9));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num9));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num9));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num9));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)num9);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)num9);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)num9));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)num9));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)checked((int)num9));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)checked((long)num9));
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num9));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num9));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num9));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num9));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)num9);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)num9);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			byte b = (byte)(byte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)b);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)b);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)b);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)b);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)b);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)b);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)b);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)b);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)b);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)b);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)b));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)b);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)b);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)b);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)b);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)b);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)b);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)b);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)b);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)b);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					if (1 == 0)
					{
						_ = 2;
					}
					break;
				}
			}
		}
		else if (obj._000B_0004_0002_0004_0006_0001_0003_000E())
		{
			decimal num10 = (decimal)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)(byte)num10);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)(ushort)num10);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)(uint)num10);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)(ulong)num10);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)(byte)num10);
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)(ushort)num10);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)(uint)num10);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)(ulong)num10);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num10);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num10);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)(sbyte)num10);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)(short)num10);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(int)num10);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)(long)num10);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)(byte)num10);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)(uint)num10);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)(ulong)num10);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num10);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)num10);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				case 6:
					if (1 == 0)
					{
						_ = 0;
					}
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)(ushort)num10);
					break;
				}
			}
		}
		else if (obj._000A_0010_0014_0002_0001_0007())
		{
			sbyte b2 = (sbyte)(sbyte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				if (num != 0)
				{
					if (1 == 0)
					{
						_ = 5;
					}
					switch (num - 1)
					{
					case 0:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)b2));
						break;
					case 1:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)b2));
						break;
					case 2:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)b2));
						break;
					case 3:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)b2));
						break;
					case 4:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)b2));
						break;
					case 5:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)b2));
						break;
					case 6:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)b2));
						break;
					case 7:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)b2));
						break;
					case 8:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)b2);
						break;
					case 9:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)b2);
						break;
					case 10:
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
						break;
					}
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)b2);
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)b2);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)b2);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)b2);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)b2));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)b2));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)b2));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)b2));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)b2);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)b2);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0006_0006_001C_001D_0005_0006())
		{
			float num11 = (float)(float)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num11));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num11));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num11));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num11));
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num11));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num11));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num11));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num11));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)num11);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)num11);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)num11));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)num11));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)checked((int)num11));
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)checked((long)num11));
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)num11));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)checked((ushort)num11));
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)checked((uint)num11));
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)checked((ulong)num11));
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)num11);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)num11);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		else if (obj._0010_000B_0009_0005_0008_000D_0006_0008())
		{
			char c = (char)(char)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 4u) != 0)
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)c));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)c);
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)c);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)c);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)c));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)c);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)c);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)c);
					break;
				case 9:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)c);
					break;
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)c);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
			else
			{
				switch (num)
				{
				case 1:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)checked((sbyte)c));
					break;
				case 2:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((short)checked((short)c));
					break;
				case 3:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)c);
					break;
				case 4:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)c);
					break;
				case 5:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)checked((byte)c));
					break;
				case 6:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)c);
					break;
				case 7:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)c);
					break;
				case 8:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)c);
					break;
				case 9:
				{
					_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					double num12 = (int)c;
					if (false)
					{
						_ = 1;
					}
					obj3._0002_0001_0004_0011_0009_000F((double)num12);
					break;
				}
				case 10:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(float)(int)c);
					break;
				case 11:
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
					break;
				}
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0016_000E_001D_0008_001E_001E
{
	public static void _0006_0006_000A_0007_000F_0015(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 2;
		}
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0001_0002_0005_0005_0004_0002_0003_0002_0003_0001_0001_0002_0002();
		if (false)
		{
			_ = 5;
		}
		if (Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) == 1)
		{
			if (1 == 0)
			{
				_ = 6;
			}
			if (_0010_000B_0014_001F_0012_000B._000B_0006_0004_0005_0007_0005_0001_0006 != 0)
			{
				int num = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(_0010_000B_0014_001F_0012_000B._000B_0006_0004_0005_0007_0005_0001_0006);
				if (1 == 0)
				{
					_ = 7;
				}
				if (false)
				{
					_ = 4;
				}
				_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num;
				if (1 == 0)
				{
					_ = 1;
				}
			}
			else
			{
				_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
			}
		}
		else
		{
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
		}
		_0010_000B_0014_001F_0012_000B._000B_0009_0009_000B_0005_0003_0004_0004 = false;
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _0011_000E_0007_0011_000D_0004
{
	public static void _0019_0018_000F_000B_0018_001B(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (_0010_000B_0014_001F_0012_000B._0002_0007_0006_0004_0003_0005_0001_0006_0004_0004 != 0)
		{
			int num = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(_0010_000B_0014_001F_0012_000B._0002_0007_0006_0004_0003_0005_0001_0006_0004_0004);
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num;
		}
		else
		{
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 0;
			}
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		_0010_000B_0014_001F_0012_000B._0004_0005_0002_0002_0007_0008_0001_0001_0002_0002 = false;
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _0004_0006_0003_0003_0001_0006
{
	public static void _0009_000F_0013_0001_000E_000B(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0004_0006_0003_0003_0001_0006;
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 + 1;
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 7;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num;
		if (false)
		{
			_ = 4;
		}
	}
}
public class _0014_000B_0009_000A_000C_000C
{
	public static void _001B_0002_000C_0015_000D_0016(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006;
		if (false)
		{
			_ = 4;
		}
		object obj2 = obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		int metadataToken = (int)obj2;
		if (false)
		{
			_ = 7;
		}
		Type elementType = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0008_0009_000E_0003_000E_0007_0003_0009).TypeHandle).Module.ResolveType(metadataToken);
		int num = (int)_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		int length = num;
		Array array = Array.CreateInstance(elementType, length);
		if (false)
		{
			_ = 8;
		}
		_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(array);
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (false)
		{
			_ = 8;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0003_0004_000C_000F_0011_0013
{
	public static void _0007_0004_0005_0006_0005_0001_0007_0004_0007_0006(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if (obj._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0005_001B_000D_000B_000B_0002 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (1 == 0)
			{
				_ = -1;
			}
			obj2._0002_0001_0004_0011_0009_000F((int)(-(short)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else if (obj._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(-(int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else if (obj._0017_0002_0010_0012_0012_000F())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)(-(long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else if (obj._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)(-(ushort)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else
		{
			if (false)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			if (obj._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				if (false)
				{
					_ = 4;
				}
				obj3._0002_0001_0004_0011_0009_000F((uint)(0uL - (ulong)(uint)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj._001E_0004_001B_0017_000A_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(0.0 - (double)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)(-(byte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj._000B_0004_0002_0004_0006_0001_0003_000E())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(-(decimal)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else if (obj._000A_0010_0014_0002_0001_0007())
			{
				if (false)
				{
					_ = -1;
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(-(sbyte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj._0006_0006_001C_001D_0005_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((float)(0f - (float)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else
			{
				bool num = obj._0010_000B_0009_0005_0008_000D_0006_0008();
				if (1 == 0)
				{
					_ = 1;
				}
				if (1 == 0)
				{
					_ = -1;
				}
				if (!num)
				{
					throw new InvalidOperationException("unsupport operation!");
				}
				if (false)
				{
					_ = 8;
				}
				_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				if (1 == 0)
				{
					_ = 7;
				}
				obj4._0002_0001_0004_0011_0009_000F((int)(0 - (char)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _000F_0007_000A_000F_000C_0014
{
	public static void _0004_0001_0009_0008_0006_0005_0002_0007_0006_0005(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (false)
		{
			_ = 2;
		}
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if (obj._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(~(short)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else if (obj._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(~(int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else if (obj._0017_0002_0010_0012_0012_000F())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)(~(long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
		}
		else
		{
			if (false)
			{
				_ = 0;
			}
			if (obj._0003_0009_0005_0006_0004_0005_0009_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(~(ushort)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				if (false)
				{
					_ = 4;
				}
				_0005_001B_000D_000B_000B_0002 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				if (1 == 0)
				{
					_ = 3;
				}
				obj2._0002_0001_0004_0011_0009_000F((uint)(~(uint)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj._0003_0009_001C_001A_0007_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ulong)(~(ulong)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(~(byte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else if (obj._000A_0010_0014_0002_0001_0007())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(~(sbyte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			}
			else
			{
				if (false)
				{
					_ = 3;
				}
				if (1 == 0)
				{
					_ = 8;
				}
				if (obj._0017_0002_0016_001D_0013_000A())
				{
					_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					byte num = (byte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
					if (false)
					{
						_ = 2;
					}
					if (1 == 0)
					{
						_ = 1;
					}
					obj3._0002_0001_0004_0011_0009_000F((int)(~num));
				}
				else
				{
					if (!obj._0010_000B_0009_0005_0008_000D_0006_0008())
					{
						throw new InvalidOperationException("unsupport operation!");
					}
					_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
					if (false)
					{
						_ = 6;
					}
					obj4._0002_0001_0004_0011_0009_000F((int)(~(int)(char)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				}
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _000D_000B_0003_000D_0003_0001_0005_0005
{
	public static void _0010_0016_0012_0006_0017_0016(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			short num = (short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (false)
			{
				_ = 1;
			}
			obj3._0002_0001_0004_0011_0009_000F((short)(num | Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			if (1 == 0)
			{
				_ = 0;
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() | Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else
		{
			if (1 == 0)
			{
				_ = 4;
			}
			if (obj2._0017_0002_0010_0012_0012_000F())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((long)((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() | Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() | Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() | Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0003_0009_001C_001A_0007_0006())
			{
				_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				object obj5 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (false)
				{
					_ = 8;
				}
				ulong num2 = (ulong)obj5;
				if (1 == 0)
				{
					_ = 8;
				}
				if (1 == 0)
				{
					_ = 0;
				}
				obj4._0002_0001_0004_0011_0009_000F((ulong)(num2 | Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				_0005_001B_000D_000B_000B_0002 obj6 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				byte num3 = (byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				object value = obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (1 == 0)
				{
					_ = 7;
				}
				object obj7 = (byte)(num3 | Convert.ToByte(value));
				if (false)
				{
					_ = -1;
				}
				obj6._0002_0001_0004_0011_0009_000F(obj7);
			}
			else if (obj2._000A_0010_0014_0002_0001_0007())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() | Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
			else if (obj2._0017_0002_0016_001D_0013_000A())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((((bool)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1u : 0u) | (Convert.ToBoolean(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1u : 0u)) != 0);
			}
			else
			{
				if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
				{
					throw new InvalidOperationException("unsupport operation!");
				}
				_0005_001B_000D_000B_000B_0002 obj8 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				if (false)
				{
					_ = 0;
				}
				obj8._0002_0001_0004_0011_0009_000F((char)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() | Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0013_001B_0015_0002_0003_0015
{
	public static void _000D_0008_0011_0012_0011_000D_0007_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			short num = (short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (1 == 0)
			{
				_ = 1;
			}
			obj3._0002_0001_0004_0011_0009_000F((short)(num ^ Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			object obj5 = (int)((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() ^ Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			if (1 == 0)
			{
				_ = 6;
			}
			obj4._0002_0001_0004_0011_0009_000F(obj5);
		}
		else if (obj2._0017_0002_0010_0012_0012_000F())
		{
			_0005_001B_000D_000B_000B_0002 obj6 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			long num2 = (long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			object value = obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (false)
			{
				_ = 3;
			}
			obj6._0002_0001_0004_0011_0009_000F((long)(num2 ^ Convert.ToInt64(value)));
			if (1 == 0)
			{
				_ = 8;
			}
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((ushort)((ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() ^ Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((uint)((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() ^ Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0009_001C_001A_0007_0006())
		{
			_0005_001B_000D_000B_000B_0002 obj7 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (1 == 0)
			{
				_ = 3;
			}
			obj7._0002_0001_0004_0011_0009_000F((ulong)((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() ^ Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((byte)((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() ^ Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._000A_0010_0014_0002_0001_0007())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((sbyte)((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() ^ Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0017_0002_0016_001D_0013_000A())
		{
			_0005_001B_000D_000B_000B_0002 obj8 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (1 == 0)
			{
				_ = 2;
			}
			obj8._0002_0001_0004_0011_0009_000F((byte)((((bool)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1u : 0u) ^ (Convert.ToBoolean(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1u : 0u)) != 0);
		}
		else
		{
			if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
			{
				throw new InvalidOperationException("unsupport operation!");
			}
			_0005_001B_000D_000B_000B_0002 obj9 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			ushort num3 = (ushort)((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() ^ Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
			if (1 == 0)
			{
				_ = 2;
			}
			obj9._0002_0001_0004_0011_0009_000F((char)num3);
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (false)
		{
			_ = 7;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0003_0008_000F_0005_0005_0003
{
	public static void _000A_000A_0005_000B_0001_000A_0007_000D(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if (1 == 0)
		{
			_ = 0;
		}
		if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			int num = (short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() << (int)Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			if (1 == 0)
			{
				_ = -1;
			}
			obj3._0002_0001_0004_0011_0009_000F((short)num);
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (false)
			{
				_ = 2;
			}
			obj4._0002_0001_0004_0011_0009_000F((int)((int)(int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() << Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			_0005_001B_000D_000B_000B_0002 obj5 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			ushort num2 = (ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (false)
			{
				_ = 5;
			}
			obj5._0002_0001_0004_0011_0009_000F((ushort)(num2 << (int)Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			_0005_001B_000D_000B_000B_0002 obj6 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			byte num3 = (byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (1 == 0)
			{
				_ = 7;
			}
			int num4 = num3 << (int)Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			if (false)
			{
				_ = 0;
			}
			obj6._0002_0001_0004_0011_0009_000F((byte)num4);
		}
		else if (obj2._000A_0010_0014_0002_0001_0007())
		{
			_0005_001B_000D_000B_000B_0002 obj7 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			sbyte num5 = (sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (false)
			{
				_ = 5;
			}
			obj7._0002_0001_0004_0011_0009_000F((sbyte)(num5 << (int)Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
		}
		if (1 == 0)
		{
			_ = 8;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0002_0013_000F_0014_0005_0005
{
	public static void _0006_0007_0011_000D_000F_0016(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
		if (1 == 0)
		{
			_ = 2;
		}
		int num2 = num + 1;
		if (false)
		{
			_ = 2;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num2;
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 6;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _0010_000D_0017_0006_0001_0008
{
	public static void _0008_0012_0017_0018_0010_0016(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (1 == 0)
		{
			_ = 3;
		}
		_0001_0018_000E_0012_0004_0014 obj = _000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006;
		if (false)
		{
			_ = 7;
		}
		IntPtr functionPointer = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0008_000B_0010_0004_000E_0016((int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()).MethodHandle.GetFunctionPointer();
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 4;
		}
		_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((nint)functionPointer);
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 5;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0011_0003_0004_000B_000F_0009
{
	public static void _0005_0005_001A_0019_000F_0010(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		Array array = (Array)_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		_0005_001B_000D_000B_000B_0002 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		obj._0002_0001_0004_0011_0009_000F((int)array.Length);
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
		if (false)
		{
			_ = 3;
		}
		int num2 = num + 1;
		if (false)
		{
			_ = 7;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num2;
	}
}
public class _001A_0008_0010_001B_0005_0014
{
	public static void _000A_0010_000E_0007_0010_0006_000C_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		int metadataToken = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		_0005_001B_000D_000B_000B_0002 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_001A_0008_0010_001B_0005_0014).TypeHandle);
		if (1 == 0)
		{
			_ = 5;
		}
		obj._0002_0001_0004_0011_0009_000F(typeFromHandle.Module.ResolveField(metadataToken).GetValue(null));
		if (1 == 0)
		{
			_ = 4;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (false)
		{
			_ = 1;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _000A_000C_0001_0008_0002_0006_0004_0003
{
	public static void _0004_0006_0003_000C_000C_0004_0006_0006(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		object obj = _000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 7;
		}
		MethodBase methodBase = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0008_000B_0010_0004_000E_0016((int)obj);
		((object)_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()).GetType();
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		RuntimeMethodHandle methodHandle = methodBase.MethodHandle;
		if (1 == 0)
		{
			_ = -1;
		}
		IntPtr functionPointer = methodHandle.GetFunctionPointer();
		_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((nint)functionPointer);
		if (false)
		{
			_ = 1;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0008_0007_0006_000F_001B_000D
{
	public static void _000C_0014_000F_000A_000E_000E(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		int metadataToken = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		FieldInfo fieldInfo = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0008_0007_0006_000F_001B_000D).TypeHandle).Module.ResolveField(metadataToken);
		if (1 == 0)
		{
			_ = -1;
		}
		object obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (false)
		{
			_ = 3;
		}
		_0005_001B_000D_000B_000B_0002 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
		if (1 == 0)
		{
			_ = 6;
		}
		object obj3 = obj2._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (obj != null)
		{
			Type fieldType = fieldInfo.FieldType;
			if (1 == 0)
			{
				_ = 7;
			}
			TypeCode typeCode = Type.GetTypeCode(fieldType);
			if (Type.GetTypeCode(((object)obj).GetType()) != typeCode)
			{
				switch (typeCode)
				{
				case TypeCode.Char:
				case TypeCode.SByte:
				case TypeCode.Byte:
				case TypeCode.Int16:
				case TypeCode.UInt16:
				case TypeCode.Int32:
				case TypeCode.UInt32:
				case TypeCode.Int64:
				case TypeCode.UInt64:
				case TypeCode.Single:
				case TypeCode.Double:
				case TypeCode.Decimal:
				case TypeCode.DateTime:
				case TypeCode.String:
					obj = Convert.ChangeType(obj, fieldInfo.FieldType);
					break;
				case TypeCode.Boolean:
					if (false)
					{
						_ = 6;
					}
					if (false)
					{
						_ = 0;
					}
					if ((int)obj != 0)
					{
						object obj4 = true;
						if (1 == 0)
						{
							_ = 1;
						}
						if (1 == 0)
						{
							_ = 3;
						}
						obj = obj4;
					}
					else
					{
						obj = false;
					}
					break;
				}
			}
		}
		fieldInfo.SetValue(obj3, obj);
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0015_0010_0015_0016_0012_0010
{
	public static void _0014_0003_0013_0013_000C_0005(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		object obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		object obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		Type type = ((object)obj).GetType();
		if (1 == 0)
		{
			_ = 6;
		}
		if (type == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0016_0012_000F_000E_0015_0015).TypeHandle))
		{
			if (false)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 2;
			}
			((_0016_0012_000F_000E_0015_0015)obj)._0001_0003_0001_0005_0005_0005_0001_0003_0003_0003_0001_0004_0004_0002(_0010_000B_0014_001F_0012_000B, obj2);
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
internal class _0016_0012_000F_000E_0015_0015
{
	public int _0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;

	public int _0004_0008_0008_0003_000A_0004_0006_0005;

	public _0001_0018_000E_0012_0004_0014 _000A_0006_000C_0012_000C_000E(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B)
	{
		if (_0004_0008_0008_0003_000A_0004_0006_0005 == 1)
		{
			return _0010_000B_0014_001F_0012_000B._0006_0013_0004_0013_0017_0008._000A_0006_000C_0012_000C_000E(_0006_0003_0004_0004_0001_0006_0006_0003_0006_0002);
		}
		if (1 == 0)
		{
			_ = 5;
		}
		int num = _0004_0008_0008_0003_000A_0004_0006_0005;
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (num != 2)
		{
			return null;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 4;
		}
		_001B_0003_000B_0009_001F_001B obj = _0010_000B_0014_001F_0012_000B._0002_000B_0009_0006_0008_0006_000D_000B;
		int num2 = _0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 4;
		}
		return obj._000A_0006_000C_0012_000C_000E(num2);
	}

	public void _0001_0003_0001_0005_0005_0005_0001_0003_0003_0003_0001_0004_0004_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, object _0017_0009_000E_0008_000F_0001)
	{
		if (_0004_0008_0008_0003_000A_0004_0006_0005 == 1)
		{
			if (1 == 0)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 1;
			}
			_0003_0003_0003_0004_000A_0009_0006_0006_0006_0002 obj = _0010_000B_0014_001F_0012_000B._0006_0013_0004_0013_0017_0008;
			if (1 == 0)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			int num = _0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
			_0001_0018_000E_0012_0004_0014 obj2 = new _0001_0018_000E_0012_0004_0014(_0017_0009_000E_0008_000F_0001);
			if (false)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			obj._000D_0014_0008_000D_0019_001A(num, obj2);
			return;
		}
		if (false)
		{
			_ = 2;
		}
		if (_0004_0008_0008_0003_000A_0004_0006_0005 == 2)
		{
			if (false)
			{
				_ = -1;
			}
			if (false)
			{
				_ = -1;
			}
			_0010_000B_0014_001F_0012_000B._0002_000B_0009_0006_0008_0006_000D_000B._000D_0014_0008_000D_0019_001A(_0006_0003_0004_0004_0001_0006_0006_0003_0006_0002, new _0001_0018_000E_0012_0004_0014(_0017_0009_000E_0008_000F_0001));
		}
	}
}
public class _0017_0001_0017_0008_000D_0001
{
	public int _0003_0002_0001_0005_0001_0004_0005_0001_0003_0002_0003_0001;

	public int _0008_0006_0004_0004_0009_0002_0004_0007_0002_0003;

	public int _001C_0001_000E_001A_000B_001A;

	public int _000F_0003_0004_0005_0004_0009_0009_0008;

	public int _0004_0008_0008_0003_000A_0004_0006_0005;

	public int _0006_0005_0005_0002_0001_0001_0004_0003;

	public _0017_0001_0017_0008_000D_0001(int try_ofs, int try_len, int handler_ofs, int handler_len, int type, int data)
	{
		_0003_0002_0001_0005_0001_0004_0005_0001_0003_0002_0003_0001 = try_ofs;
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		_0008_0006_0004_0004_0009_0002_0004_0007_0002_0003 = try_len;
		_001C_0001_000E_001A_000B_001A = handler_ofs;
		_000F_0003_0004_0005_0004_0009_0009_0008 = handler_len;
		_0004_0008_0008_0003_000A_0004_0006_0005 = type;
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		_0006_0005_0005_0002_0001_0001_0004_0003 = data;
	}
}
public class _0018_0011_0015_000A_0004_000F
{
	public _0007_0006_0004_0001_0007_0003_0006_0007_0006_0002 _0011_0003_0010_0011_0013_0006;

	public _0001_0018_000E_0012_0004_0014 _0005_0009_0009_0005_0006_0003_0005_0006;

	public int _0005_0006_0004_0003_0003_0002_0003_0004_0006_0002;

	public uint _0001_0016_0015_0019_000C_0002;

	public _0018_0011_0015_000A_0004_000F(_0007_0006_0004_0001_0007_0003_0006_0007_0006_0002 opcode, _0001_0018_000E_0012_0004_0014 value, int offset, uint flags)
	{
		_0005_0006_0004_0003_0003_0002_0003_0004_0006_0002 = offset;
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		_0001_0016_0015_0019_000C_0002 = flags;
		_0011_0003_0010_0011_0013_0006 = opcode;
		if (value == null)
		{
			if (false)
			{
				_ = 0;
			}
			_0005_0009_0009_0005_0006_0003_0005_0006 = null;
			return;
		}
		_0005_0009_0009_0005_0006_0003_0005_0006 = value;
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 5;
		}
	}

	public _0018_0011_0015_000A_0004_000F(_0007_0006_0004_0001_0007_0003_0006_0007_0006_0002 opcode, int offset, uint flags)
	{
		_0005_0006_0004_0003_0003_0002_0003_0004_0006_0002 = offset;
		if (1 == 0)
		{
			_ = 8;
		}
		_0001_0016_0015_0019_000C_0002 = flags;
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		_0011_0003_0010_0011_0013_0006 = opcode;
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 6;
		}
		_0005_0009_0009_0005_0006_0003_0005_0006 = null;
	}
}
public class _001B_0003_000B_0009_001F_001B
{
	public Dictionary<int, _0001_0018_000E_0012_0004_0014> Vars;

	public _001B_0003_000B_0009_001F_001B()
	{
		Dictionary<int, _0001_0018_000E_0012_0004_0014> vars = new Dictionary<int, _0001_0018_000E_0012_0004_0014>();
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		Vars = vars;
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 4;
		}
	}

	public void _000D_0014_0008_000D_0019_001A(int _0014_0005_0001_0009_0003_0006, _0001_0018_000E_0012_0004_0014 _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002)
	{
		if (Vars.ContainsKey(_0014_0005_0001_0009_0003_0006))
		{
			if (_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 != null)
			{
				Dictionary<int, _0001_0018_000E_0012_0004_0014> vars = Vars;
				if (false)
				{
					_ = 5;
				}
				_0001_0018_000E_0012_0004_0014 value = new _0001_0018_000E_0012_0004_0014(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002(), _0014_0005_0001_0009_0003_0006, 1);
				if (1 == 0)
				{
					_ = 5;
				}
				vars[_0014_0005_0001_0009_0003_0006] = value;
			}
			else
			{
				Vars[_0014_0005_0001_0009_0003_0006] = new _0001_0018_000E_0012_0004_0014(null, _0014_0005_0001_0009_0003_0006, 1);
			}
			return;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 != null)
		{
			Dictionary<int, _0001_0018_000E_0012_0004_0014> vars2 = Vars;
			if (false)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 2;
			}
			vars2.Add(_0014_0005_0001_0009_0003_0006, new _0001_0018_000E_0012_0004_0014(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002(), _0014_0005_0001_0009_0003_0006, 1));
		}
		else
		{
			Dictionary<int, _0001_0018_000E_0012_0004_0014> vars3 = Vars;
			_0001_0018_000E_0012_0004_0014 value2 = new _0001_0018_000E_0012_0004_0014(null, _0014_0005_0001_0009_0003_0006, 1);
			if (false)
			{
				_ = 6;
			}
			vars3.Add(_0014_0005_0001_0009_0003_0006, value2);
		}
	}

	public _0001_0018_000E_0012_0004_0014 _000A_0006_000C_0012_000C_000E(int _0014_0005_0001_0009_0003_0006)
	{
		if (Vars.ContainsKey(_0014_0005_0001_0009_0003_0006))
		{
			if (1 == 0)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			if (false)
			{
				_ = 4;
			}
			if (false)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 8;
			}
			if (false)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			_0001_0018_000E_0012_0004_0014 result = Vars[_0014_0005_0001_0009_0003_0006];
			if (false)
			{
				_ = 8;
			}
			return result;
		}
		if (false)
		{
			_ = 4;
		}
		return null;
	}
}
public class _0005_001B_000D_000B_000B_0002
{
	public Stack<_0001_0018_000E_0012_0004_0014> Stack;

	public int Count
	{
		get
		{
			if (1 == 0)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 1;
			}
			int count = Stack.Count;
			if (1 == 0)
			{
				_ = 4;
			}
			return count;
		}
	}

	public _0005_001B_000D_000B_000B_0002()
	{
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 3;
		}
		base._002Ector();
		Stack<_0001_0018_000E_0012_0004_0014> stack = new Stack<_0001_0018_000E_0012_0004_0014>();
		if (1 == 0)
		{
			_ = 3;
		}
		Stack = stack;
		if (false)
		{
			_ = 7;
		}
	}

	public void _0002_0001_0004_0011_0009_000F(object _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005)
	{
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		Stack.Push(new _0001_0018_000E_0012_0004_0014(_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005));
	}

	public void _0002_0001_0004_0011_0009_000F(_0001_0018_000E_0012_0004_0014 _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002)
	{
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 6;
		}
		Stack<_0001_0018_000E_0012_0004_0014> stack = Stack;
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 4;
		}
		stack.Push(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002);
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 5;
		}
	}

	public _0001_0018_000E_0012_0004_0014 _000A_0006_000C_0012_000C_000E(int _0004_0002_0001_0004_0005_0003_0005_0004_0002_0002_0005_0004_0003_0002)
	{
		Stack<_0001_0018_000E_0012_0004_0014> stack = Stack;
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 1;
		}
		_0001_0018_000E_0012_0004_0014[] array = stack.ToArray();
		if (1 == 0)
		{
			_ = 0;
		}
		return array[_0004_0002_0001_0004_0005_0003_0005_0004_0002_0002_0005_0004_0003_0002];
	}

	public _0001_0018_000E_0012_0004_0014 _0003_0001_0002_0005_0005_0004_0002_0003_0002_0003_0001_0001_0002_0002()
	{
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 3;
		}
		return Stack.Peek();
	}

	public _0001_0018_000E_0012_0004_0014 _0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()
	{
		Stack<_0001_0018_000E_0012_0004_0014> stack = Stack;
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 8;
		}
		_0001_0018_000E_0012_0004_0014 result = stack.Pop();
		if (1 == 0)
		{
			_ = 3;
		}
		return result;
	}
}
public class _0001_0018_000E_0012_0004_0014
{
	private int _0006_0008_000D_0007_000A_0006_000A_000D;

	private int _000F_0009_0005_0006_000A_0008;

	private object _obj;

	public object _0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()
	{
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 4;
		}
		object obj = _obj;
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		return obj;
	}

	public void _000E_0006_0013_000E_0017_0015(object _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005)
	{
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 6;
		}
		_obj = _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005;
		if (false)
		{
			_ = 2;
		}
	}

	public int _0011_000A_0006_0013_0010_0010()
	{
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 4;
		}
		return _0006_0008_000D_0007_000A_0006_000A_000D;
	}

	public int _0015_0002_0006_000C_0006_0015()
	{
		if (false)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 5;
		}
		return _000F_0009_0005_0006_000A_0008;
	}

	public _0001_0018_000E_0012_0004_0014(object obj)
	{
		if (false)
		{
			_ = 8;
		}
		base._002Ector();
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		_obj = obj;
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		_0006_0008_000D_0007_000A_0006_000A_000D = 0;
		_000F_0009_0005_0006_000A_0008 = 0;
	}

	public _0001_0018_000E_0012_0004_0014(object obj, int idx, int flag)
	{
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 2;
		}
		_obj = obj;
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 7;
		}
		_0006_0008_000D_0007_000A_0006_000A_000D = idx;
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		_000F_0009_0005_0006_000A_0008 = flag;
	}

	public TypeCode _0003_0002_0004_0002_0001_0001_0002_0001_0004_0002_0003_0003_0002_0002_0004_0002()
	{
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (_obj != null)
		{
			TypeCode typeCode = Type.GetTypeCode(((object)_obj).GetType());
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			return typeCode;
		}
		if (false)
		{
			_ = 7;
		}
		return TypeCode.Empty;
	}

	public bool _0002_0005_0005_0007_0007_0003_0002_0007_0006_0005()
	{
		object obj = _obj;
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 4;
		}
		if (obj == null)
		{
			if (false)
			{
				_ = 4;
			}
			return false;
		}
		object obj2 = _obj;
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		return Type.GetTypeCode(((object)obj2).GetType()) == TypeCode.Byte;
	}

	public bool _000A_0010_0014_0002_0001_0007()
	{
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (_obj != null)
		{
			Type type = ((object)_obj).GetType();
			if (1 == 0)
			{
				_ = 4;
			}
			TypeCode typeCode = Type.GetTypeCode(type);
			if (false)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 6;
			}
			return typeCode == TypeCode.SByte;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		return false;
	}

	public bool _0003_0009_0005_0006_0004_0005_0009_0006()
	{
		if (_obj == null)
		{
			return false;
		}
		object obj = _obj;
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		TypeCode typeCode = Type.GetTypeCode(((object)obj).GetType());
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 1;
		}
		return typeCode == TypeCode.UInt16;
	}

	public bool _000A_000D_0002_000A_0007_000C_0001_0009()
	{
		if (_obj != null)
		{
			return Type.GetTypeCode(((object)_obj).GetType()) == TypeCode.UInt32;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		return false;
	}

	public bool _0003_0009_001C_001A_0007_0006()
	{
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 1;
		}
		object obj = _obj;
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (obj != null)
		{
			bool result = Type.GetTypeCode(((object)_obj).GetType()) == TypeCode.UInt64;
			if (1 == 0)
			{
				_ = 5;
			}
			return result;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 4;
		}
		return false;
	}

	public bool _0002_0001_0008_0004_000B_0002_000A_0008()
	{
		object obj = _obj;
		if (1 == 0)
		{
			_ = 4;
		}
		if (obj == null)
		{
			return false;
		}
		object obj2 = _obj;
		if (false)
		{
			_ = 4;
		}
		TypeCode typeCode = Type.GetTypeCode(((object)obj2).GetType());
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		return typeCode == TypeCode.Int16;
	}

	public bool _0002_0006_0001_000C_0013_0011(_0001_0018_000E_0012_0004_0014 _0013_0002_0012_000E_000B_0004)
	{
		if (false)
		{
			_ = 7;
		}
		if (_obj == null)
		{
			return false;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		TypeCode typeCode = Type.GetTypeCode(((object)_obj).GetType());
		TypeCode typeCode2 = Type.GetTypeCode(((object)_0013_0002_0012_000E_000B_0004._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()).GetType());
		if (1 == 0)
		{
			_ = 7;
		}
		return typeCode == typeCode2;
	}

	public bool _0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002()
	{
		if (false)
		{
			_ = 2;
		}
		object obj = _obj;
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (obj == null)
		{
			return false;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 3;
		}
		TypeCode typeCode = Type.GetTypeCode(((object)_obj).GetType());
		if (false)
		{
			_ = 5;
		}
		return typeCode == TypeCode.Int32;
	}

	public bool _0017_0002_0010_0012_0012_000F()
	{
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (_obj == null)
		{
			if (1 == 0)
			{
				_ = 4;
			}
			return false;
		}
		object obj = _obj;
		if (false)
		{
			_ = 6;
		}
		TypeCode typeCode = Type.GetTypeCode(((object)obj).GetType());
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 6;
		}
		return typeCode == TypeCode.Int64;
	}

	public bool _000B_0004_0002_0004_0006_0001_0003_000E()
	{
		if (_obj == null)
		{
			return false;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		object obj = _obj;
		if (1 == 0)
		{
			_ = 4;
		}
		return Type.GetTypeCode(((object)obj).GetType()) == TypeCode.Decimal;
	}

	public bool _001E_0004_001B_0017_000A_0006()
	{
		if (_obj == null)
		{
			if (1 == 0)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 5;
			}
			return false;
		}
		Type type = ((object)_obj).GetType();
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		TypeCode typeCode = Type.GetTypeCode(type);
		if (1 == 0)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		return typeCode == TypeCode.Double;
	}

	public bool _0010_000B_0009_0005_0008_000D_0006_0008()
	{
		object obj = _obj;
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 3;
		}
		if (obj != null)
		{
			TypeCode typeCode = Type.GetTypeCode(((object)_obj).GetType());
			if (1 == 0)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 5;
			}
			return typeCode == TypeCode.Char;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 4;
		}
		return false;
	}

	public bool _0017_0002_0016_001D_0013_000A()
	{
		object obj = _obj;
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (obj == null)
		{
			if (1 == 0)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 4;
			}
			return false;
		}
		object obj2 = _obj;
		if (1 == 0)
		{
			_ = -1;
		}
		TypeCode typeCode = Type.GetTypeCode(((object)obj2).GetType());
		if (false)
		{
			_ = 2;
		}
		return typeCode == TypeCode.Boolean;
	}

	public bool _0004_0001_0009_0005_0001_0007_0002_0008_0004_0003()
	{
		if (_obj == null)
		{
			if (1 == 0)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			return false;
		}
		if (false)
		{
			_ = -1;
		}
		Type type = ((object)_obj).GetType();
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		return Type.GetTypeCode(type) == TypeCode.String;
	}

	public bool _0005_0002_0002_000B_0006_0008_0003_0009()
	{
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = -1;
		}
		return _obj == null;
	}

	public bool _0006_0006_001C_001D_0005_0006()
	{
		if (_obj == null)
		{
			if (1 == 0)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			return false;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 6;
		}
		return Type.GetTypeCode(((object)_obj).GetType()) == TypeCode.Single;
	}

	public bool _000A_000C_0005_000C_0003_0002_000F_0004()
	{
		if (_obj == null)
		{
			return false;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		TypeCode typeCode = Type.GetTypeCode(((object)_obj).GetType());
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = -1;
		}
		if ((uint)(typeCode - 5) <= 10u)
		{
			return true;
		}
		return false;
	}
}
public class _0014_0006_0018_0005_000D_000D
{
	[StructLayout(LayoutKind.Explicit)]
	private struct _0019_0011_0010_0016_0006_0007
	{
		[FieldOffset(0)]
		public int _0014_0005_0001_0009_0003_0006;

		[FieldOffset(4)]
		public int _0008_0009_0003_0004_000E_0012;

		[FieldOffset(8)]
		public uint _0004_0004_0002_0006_0004_0006_0002_0004_0002_0004_0006_0003;

		[FieldOffset(12)]
		public int _0002_0002_0001_0002_0005_0001_0004_0007_0005_0004;

		[FieldOffset(16)]
		public uint _0003_000B_0002_0003_000A_000D_000C_0004;

		[FieldOffset(20)]
		public int _000E_0010_001C_000D_0019_0011;

		[FieldOffset(24)]
		public sbyte _0012_0010_0007_000D_000E_0006_0003_0002;

		[FieldOffset(24)]
		public short _0005_0008_0004_0002_0008_0001_0005_0001_0007_0008;

		[FieldOffset(24)]
		public int _000E_0001_0009_0009_0010_0003;

		[FieldOffset(24)]
		public long _0003_0002_0004_0002_0001_0001_0004_0003_0004_0004_0004_0002_0001_0003_0003_0002;

		[FieldOffset(24)]
		public byte _0005_0009_000D_0005_0004_0001_0001_0009;

		[FieldOffset(24)]
		public ushort _000F_0006_000A_000C_000F_000B;

		[FieldOffset(24)]
		public uint _0006_000B_0007_0001_0004_0007_0009_0004;

		[FieldOffset(24)]
		public ulong _0008_0003_0009_0002_0005_0006_0005_0001_0005_0003;

		[FieldOffset(24)]
		public double _0009_0001_0007_0001_0019_0006;

		[FieldOffset(24)]
		public float _0001_0002_0002_000B_000A_0005_0007_0006;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct _0001_0006_0001_0004_0004_0007_0006_0006_0001_0005
	{
		[FieldOffset(0)]
		public int _0014_0005_0001_0009_0003_0006;

		[FieldOffset(4)]
		public int _0004_0004_0002_0006_0004_0006_0002_0004_0002_0004_0006_0003;

		[FieldOffset(8)]
		public int _0008_0012_0010_0017_0002_0007;

		[FieldOffset(12)]
		public int _0014_0003_0017_0009_000E_000A;

		[FieldOffset(16)]
		public int _0001_0002_0003_0004_0004_0002_0004_0002_0001_0002_0001_0001_0004_0001_0001_0002;

		[FieldOffset(20)]
		public int _0004_0002_0002_0003_0002_0002_0003_0001_0002_0004_0001_0004_0001_0003_0001_0002;

		[FieldOffset(24)]
		public int _000E_0010_001C_000D_0019_0011;

		[FieldOffset(28)]
		public int _0011_0001_0002_0011_0006_0003_000F_0002;

		[FieldOffset(28)]
		public int _0001_0004_000B_000B_0009_0008_0008_0008;
	}

	public class _0003_0009_0004_0009_0001_0007_0002_0004_0008_0002
	{
		private byte[] total_bytes;

		private byte[] local_sig;

		private object arg_this;

		private MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002;

		public _0003_0009_0004_0009_0001_0007_0002_0004_0008_0002(object arg_this, MethodBase method, byte[] code, byte[] local)
		{
			if (1 == 0)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 8;
			}
			this.arg_this = arg_this;
			_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002 = method;
			if (1 == 0)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			total_bytes = code;
			if (false)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 2;
			}
			local_sig = local;
		}

		public object _0010_0015_0009_001B_0008_0006(object _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005, object[] _0008_0013_0010_0001_0008_000B)
		{
			if (1 == 0)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			object obj = 0;
			try
			{
				if (1 == 0)
				{
					_ = 1;
				}
				MethodBase methodBase = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002;
				if (1 == 0)
				{
					_ = 8;
				}
				obj = _0006_0011_000B_000E_0002_000E(_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005, methodBase, total_bytes, local_sig, _0008_0013_0010_0001_0008_000B);
			}
			catch (TargetInvocationException ex)
			{
				if (false)
				{
					_ = 1;
				}
				throw ex.InnerException;
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
			if (false)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			return obj;
		}
	}

	private static byte[] jkl9t4j;

	private static void _000C_000D_000B_000C_0004_0001_000B_000B(uint _000D_0001_0007_0003_0003_0005)
	{
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 6;
		}
		byte[] array = _0001_001B_0008_0010_0011_0007._0006_0005_0001_0002_0002_0006_0001_0003_0001_0003_0002_0004(_000D_0001_0007_0003_0003_0005, 16);
		if (false)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 5;
		}
		_000B_0006_000D_0006_0009_0001_0004_0003._0016_0010_000E_0015_0007_0014(array);
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		jkl9t4j = array;
	}

	private static byte[] _0019_000D_0014_0016_001D_000D(uint _0001_0004_000F_0010_000C_0014, uint _000B_0007_000F_0009_0009_0002_0009_0007, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002)
	{
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		byte[] array = null;
		if (_000B_0007_000F_0009_0009_0002_0009_0007 != 0)
		{
			array = _0001_001B_0008_0010_0011_0007._0006_0005_0001_0002_0002_0006_0001_0003_0001_0003_0002_0004(_0001_0004_000F_0010_000C_0014, (int)_000B_0007_000F_0009_0009_0002_0009_0007);
			if (1 == 0)
			{
				_ = 4;
			}
		}
		else
		{
			array = (byte[])(object)new byte[0];
		}
		return array;
	}

	private static byte[] _0006_0002_0009_0009_0004_0003_0006_0001_0007_0005(uint _000E_000D_000D_0011_000F_000D_000D_0002, int _0008_0004_000C_0002_0008_0001_0004_0002, uint _0017_0012_0019_0007_0019_000F)
	{
		if (false)
		{
			_ = 2;
		}
		byte[] array = _0001_001B_0008_0010_0011_0007._0006_0005_0001_0002_0002_0006_0001_0003_0001_0003_0002_0004(_000E_000D_000D_0011_000F_000D_000D_0002, _0008_0004_000C_0002_0008_0001_0004_0002);
		if (1 == 0)
		{
			_ = 2;
		}
		byte[] _000C_000D_0014_0005_0012_000F = array;
		if (jkl9t4j == null)
		{
			if (1 == 0)
			{
				_ = 0;
			}
			_000C_000D_000B_000C_0004_0001_000B_000B(_0017_0012_0019_0007_0019_000F);
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (_0017_0012_0019_0007_0019_000F != 0)
		{
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004 obj = default(_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004);
			byte[] array2 = jkl9t4j;
			if (1 == 0)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			int num = jkl9t4j.Length;
			if (false)
			{
				_ = 3;
			}
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0007_0004_0004_0004_0005_0006_0001_0007_0001_0007(ref obj, array2, num);
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0005_0003_0003_0005_0003_0003_0005_0007_0007_0001(ref obj, _000C_000D_0014_0005_0012_000F, ref _000C_000D_0014_0005_0012_000F, _0008_0004_000C_0002_0008_0001_0004_0002);
		}
		return _000C_000D_0014_0005_0012_000F;
	}

	public static _0003_0009_0004_0009_0001_0007_0002_0004_0008_0002 _0003_0017_0019_0015_001A_0007(object _0003_000C_0004_000C_0004_000C, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, uint _000E_000D_000D_0011_000F_000D_000D_0002, int _0008_0004_000C_0002_0008_0001_0004_0002, uint _0001_0004_000F_0010_000C_0014, uint _000B_0007_000F_0009_0009_0002_0009_0007, uint _0017_0012_0019_0007_0019_000F)
	{
		byte[] code = _0006_0002_0009_0009_0004_0003_0006_0001_0007_0005(_000E_000D_000D_0011_000F_000D_000D_0002, _0008_0004_000C_0002_0008_0001_0004_0002, _0017_0012_0019_0007_0019_000F);
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 4;
		}
		byte[] local = _0019_000D_0014_0016_001D_000D(_0001_0004_000F_0010_000C_0014, _000B_0007_000F_0009_0009_0002_0009_0007, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002);
		_0003_0009_0004_0009_0001_0007_0002_0004_0008_0002 result = new _0003_0009_0004_0009_0001_0007_0002_0004_0008_0002(_0003_000C_0004_000C_0004_000C, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, code, local);
		if (false)
		{
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		return result;
	}

	private static object _0006_0011_000B_000E_0002_000E(object _0003_000C_0004_000C_0004_000C, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, byte[] _0013_000B_0006_0013_000E_000B, byte[] _0002_0007_0008_0011_0005_000F, object[] _0008_0013_0010_0001_0008_000B)
	{
		Type type = null;
		Type type2 = null;
		_ = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.MetadataToken;
		MethodBase methodBase = null;
		if (_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.DeclaringType != null)
		{
			type = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.DeclaringType;
		}
		else if (_0003_000C_0004_000C_0004_000C != null)
		{
			type = ((object)_0003_000C_0004_000C_0004_000C).GetType();
		}
		methodBase = ((type != null) ? MethodBase.GetMethodFromHandle(_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.MethodHandle, type.TypeHandle) : MethodBase.GetMethodFromHandle(_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.MethodHandle));
		type2 = ((!_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.IsConstructor && !(_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.Name == ".cctor")) ? ((MethodInfo)methodBase).ReturnType : Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle));
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(_0013_000B_0006_0013_000E_000B));
		List<_0017_0001_0017_0008_000D_0001> list = new List<_0017_0001_0017_0008_000D_0001>();
		int num = binaryReader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			int count = Marshal.SizeOf(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0001_0006_0001_0004_0004_0007_0006_0006_0001_0005).TypeHandle));
			GCHandle gCHandle = GCHandle.Alloc(binaryReader.ReadBytes(count), GCHandleType.Pinned);
			_0001_0006_0001_0004_0004_0007_0006_0006_0001_0005 obj = (_0001_0006_0001_0004_0004_0007_0006_0006_0001_0005)Marshal.PtrToStructure(gCHandle.AddrOfPinnedObject(), Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0001_0006_0001_0004_0004_0007_0006_0006_0001_0005).TypeHandle));
			gCHandle.Free();
			int try_ofs = obj._0008_0012_0010_0017_0002_0007;
			int try_len = obj._0014_0003_0017_0009_000E_000A;
			int handler_ofs = obj._0001_0002_0003_0004_0004_0002_0004_0002_0001_0002_0001_0001_0004_0001_0001_0002;
			int handler_len = obj._0004_0002_0002_0003_0002_0002_0003_0001_0002_0004_0001_0004_0001_0003_0001_0002;
			int type3 = obj._000E_0010_001C_000D_0019_0011;
			int data = obj._0011_0001_0002_0011_0006_0003_000F_0002;
			list.Add(new _0017_0001_0017_0008_000D_0001(try_ofs, try_len, handler_ofs, handler_len, type3, data));
		}
		int num2 = binaryReader.ReadInt32();
		List<_0018_0011_0015_000A_0004_000F> list2 = new List<_0018_0011_0015_000A_0004_000F>();
		for (int j = 0; j < num2; j++)
		{
			int count2 = Marshal.SizeOf(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0019_0011_0010_0016_0006_0007).TypeHandle));
			GCHandle gCHandle2 = GCHandle.Alloc(binaryReader.ReadBytes(count2), GCHandleType.Pinned);
			_0019_0011_0010_0016_0006_0007 obj2 = (_0019_0011_0010_0016_0006_0007)Marshal.PtrToStructure(gCHandle2.AddrOfPinnedObject(), Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0019_0011_0010_0016_0006_0007).TypeHandle));
			gCHandle2.Free();
			_0007_0006_0004_0001_0007_0003_0006_0007_0006_0002 obj3 = (_0007_0006_0004_0001_0007_0003_0006_0007_0006_0002)obj2._0002_0002_0001_0002_0005_0001_0004_0007_0005_0004;
			uint num3 = obj2._0003_000B_0002_0003_000A_000D_000C_0004;
			int num4 = obj2._000E_0010_001C_000D_0019_0011;
			int offset = obj2._0008_0009_0003_0004_000E_0012;
			_0001_0018_000E_0012_0004_0014 value = null;
			switch (num4)
			{
			case 1:
				value = new _0001_0018_000E_0012_0004_0014((sbyte)obj2._0012_0010_0007_000D_000E_0006_0003_0002);
				break;
			case 2:
				value = new _0001_0018_000E_0012_0004_0014((short)obj2._0005_0008_0004_0002_0008_0001_0005_0001_0007_0008);
				break;
			case 3:
				value = new _0001_0018_000E_0012_0004_0014((int)obj2._000E_0001_0009_0009_0010_0003);
				break;
			case 4:
				value = new _0001_0018_000E_0012_0004_0014((long)obj2._0003_0002_0004_0002_0001_0001_0004_0003_0004_0004_0004_0002_0001_0003_0003_0002);
				break;
			case 5:
				value = new _0001_0018_000E_0012_0004_0014((byte)obj2._0005_0009_000D_0005_0004_0001_0001_0009);
				break;
			case 6:
				value = new _0001_0018_000E_0012_0004_0014((ushort)obj2._000F_0006_000A_000C_000F_000B);
				break;
			case 7:
				value = new _0001_0018_000E_0012_0004_0014((uint)obj2._0006_000B_0007_0001_0004_0007_0009_0004);
				break;
			case 8:
				value = new _0001_0018_000E_0012_0004_0014((ulong)obj2._0008_0003_0009_0002_0005_0006_0005_0001_0005_0003);
				break;
			case 9:
				value = new _0001_0018_000E_0012_0004_0014((double)obj2._0009_0001_0007_0001_0019_0006);
				break;
			case 10:
				value = new _0001_0018_000E_0012_0004_0014((float)obj2._0001_0002_0002_000B_000A_0005_0007_0006);
				break;
			case 11:
				value = new _0001_0018_000E_0012_0004_0014(null);
				break;
			}
			if (obj3 == _0007_0006_0004_0001_0007_0003_0006_0007_0006_0002._000E_0004_0001_0001_000E_0007_000B_000C)
			{
				Dictionary<int, _0001_0018_000E_0012_0004_0014> dictionary = new Dictionary<int, _0001_0018_000E_0012_0004_0014>();
				int num5 = obj2._000E_0001_0009_0009_0010_0003;
				int num6 = 0;
				if (num3 == 64 || obj3 != _0007_0006_0004_0001_0007_0003_0006_0007_0006_0002._000E_0004_0001_0001_000E_0007_000B_000C)
				{
					do
					{
						int count3 = Marshal.SizeOf(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0019_0011_0010_0016_0006_0007).TypeHandle));
						GCHandle gCHandle3 = GCHandle.Alloc(binaryReader.ReadBytes(count3), GCHandleType.Pinned);
						_0019_0011_0010_0016_0006_0007 obj4 = (_0019_0011_0010_0016_0006_0007)Marshal.PtrToStructure(gCHandle3.AddrOfPinnedObject(), Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0019_0011_0010_0016_0006_0007).TypeHandle));
						gCHandle3.Free();
						_ = obj4._0002_0002_0001_0002_0005_0001_0004_0007_0005_0004;
						dictionary.Add(num6, new _0001_0018_000E_0012_0004_0014((int)obj4._000E_0001_0009_0009_0010_0003));
						num6++;
						j++;
					}
					while (num5 != num6);
				}
				list2.Add(new _0018_0011_0015_000A_0004_000F(obj3, new _0001_0018_000E_0012_0004_0014(dictionary), offset, num3));
			}
			else
			{
				list2.Add(new _0018_0011_0015_000A_0004_000F(obj3, value, offset, num3));
			}
		}
		_001E_0015_0001_001C_000A_0008 obj5 = new _001E_0015_0001_001C_000A_0008(list2, list, _0003_000C_0004_000C_0004_000C, methodBase, _0008_0013_0010_0001_0008_000B);
		object obj6;
		try
		{
			obj6 = obj5._0001_0006_0011_0011_0002_0007_0008_0003()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (1 == 0)
			{
				_ = 7;
			}
			for (int k = 0; k < _0008_0013_0010_0001_0008_000B.Length; k++)
			{
				if (false)
				{
					_ = 4;
				}
				int num7 = k;
				_0003_0003_0003_0004_000A_0009_0006_0006_0006_0002 obj7 = obj5._0006_0013_0004_0013_0017_0008;
				if (1 == 0)
				{
					_ = 1;
				}
				_0008_0013_0010_0001_0008_000B[num7] = obj7._000A_0006_000C_0012_000C_000E(k)._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			}
		}
		catch (TargetInvocationException ex)
		{
			if (false)
			{
				_ = 7;
			}
			if (false)
			{
				_ = -1;
			}
			throw ex.InnerException;
		}
		catch (NotSupportedException ex2)
		{
			string[] obj8 = new string[6]
			{
				"vm not support for method: ",
				(string)(object)_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.DeclaringType.FullName,
				".",
				null,
				null,
				null
			};
			if (1 == 0)
			{
				_ = 2;
			}
			obj8[3] = (string)(object)_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.Name;
			obj8[4] = "\n\n";
			obj8[5] = (string)(object)ex2.Message;
			throw new NotSupportedException(string.Concat((string[])(object)obj8));
		}
		catch (Exception ex3)
		{
			throw ex3;
		}
		if (type2 == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle))
		{
			return null;
		}
		object obj9 = 0;
		if (obj6 != null)
		{
			obj9 = obj6;
			TypeCode typeCode = Type.GetTypeCode(type2);
			if (Type.GetTypeCode(((object)obj6).GetType()) != typeCode)
			{
				switch (Type.GetTypeCode(type2))
				{
				case TypeCode.Char:
				case TypeCode.SByte:
				case TypeCode.Byte:
				case TypeCode.Int16:
				case TypeCode.UInt16:
				case TypeCode.Int32:
				case TypeCode.UInt32:
				case TypeCode.Int64:
				case TypeCode.UInt64:
				case TypeCode.Single:
				case TypeCode.Double:
				case TypeCode.Decimal:
				case TypeCode.DateTime:
				case TypeCode.String:
					try
					{
						Type conversionType = type2;
						if (1 == 0)
						{
							_ = 2;
						}
						object obj10 = Convert.ChangeType(obj6, conversionType);
						if (false)
						{
							_ = 7;
						}
						obj9 = obj10;
					}
					catch (Exception)
					{
						if (1 == 0)
						{
							_ = 3;
						}
						throw;
					}
					break;
				case TypeCode.Boolean:
					obj9 = (((int)obj6 == 0) ? ((object)false) : ((object)true));
					break;
				}
			}
			return obj9;
		}
		return null;
	}
}
