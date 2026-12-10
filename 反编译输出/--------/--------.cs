using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace _0008_0006_0006_0001_000A_000B_0005_0004;

public abstract class _0006_000A_0003_0006_0003_0004_0004_0005<TNative, TManaged> : IEnumerable, IEnumerable<TManaged> where TNative : struct
{
	[CompilerGenerated]
	private sealed class _0003_000E_0003_0001_0007_0008_0005_0003 : IEnumerator<TManaged>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private TManaged _003C_003E2__current;

		public _0008_0006_0006_0001_000A_000B_0005_0004._0006_000A_0003_0006_0003_0004_0004_0005<TNative, TManaged> _003C_003E4__this;

		private ulong _003Ci_003E5__2;

		TManaged IEnumerator<TManaged>.Current
		{
			[DebuggerHidden]
			get
			{
				if (false)
				{
					_ = 1;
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
					_ = 3;
				}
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
					_ = 8;
				}
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (1 == 0)
				{
					_ = 2;
				}
				TManaged val = _003C_003E2__current;
				if (1 == 0)
				{
					_ = 8;
				}
				if (1 == 0)
				{
					_ = 5;
				}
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
					_ = 0;
				}
				if (false)
				{
					_ = 2;
				}
				return val;
			}
		}

		[DebuggerHidden]
		public _0003_000E_0003_0001_0007_0008_0005_0003(int _003C_003E1__state)
		{
			if (1 == 0)
			{
				_ = 7;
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
				_ = 4;
			}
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
				_ = 0;
			}
			base._002Ector();
			if (1 == 0)
			{
				_ = 2;
			}
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			if (false)
			{
				_ = 5;
			}
			int num = _003C_003E1__state;
			if (1 == 0)
			{
				_ = 8;
			}
			_0008_0006_0006_0001_000A_000B_0005_0004._0006_000A_0003_0006_0003_0004_0004_0005<TNative, TManaged> obj = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0uL;
				break;
			case 1:
			{
				if (1 == 0)
				{
					_ = 4;
				}
				_003C_003E1__state = -1;
				if (1 == 0)
				{
					_ = 5;
				}
				ulong num2 = _003Ci_003E5__2;
				if (false)
				{
					_ = 6;
				}
				if (1 == 0)
				{
					_ = -1;
				}
				long num3 = 1L;
				if (false)
				{
					_ = 1;
				}
				ulong num4 = num2 + (ulong)num3;
				_003Ci_003E5__2 = num4;
				break;
			}
			}
			if (_003Ci_003E5__2 >= obj._count)
			{
				return false;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			_003C_003E2__current = obj[_003Ci_003E5__2];
			_003C_003E1__state = 1;
			if (1 == 0)
			{
				_ = 1;
			}
			return true;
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

		public _0008_0006_0006_0001_000A_000B_0005_0004._0006_000A_0003_0006_0003_0004_0004_0005<TNative, TManaged> _003C_003E4__this;

		private ulong _003Ci_003E5__2;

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
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 5;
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
				_ = 4;
			}
			if (false)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			base._002Ector();
			if (false)
			{
				_ = 4;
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
			_0008_0006_0006_0001_000A_000B_0005_0004._0006_000A_0003_0006_0003_0004_0004_0005<TNative, TManaged> obj = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (1 == 0)
				{
					_ = 8;
				}
				_003Ci_003E5__2 = 0uL;
				if (false)
				{
					_ = 4;
				}
				break;
			case 1:
			{
				_003C_003E1__state = -1;
				ulong num2 = _003Ci_003E5__2 + 1;
				_003Ci_003E5__2 = num2;
				break;
			}
			}
			ulong num3 = _003Ci_003E5__2;
			if (1 == 0)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 8;
			}
			if (num3 < obj._count)
			{
				TManaged val = obj[_003Ci_003E5__2];
				if (false)
				{
					_ = 3;
				}
				object obj2 = val;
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
					_ = -1;
				}
				if (false)
				{
					_ = 0;
				}
				_003C_003E2__current = obj2;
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

	private static readonly ulong _nativeSize;

	protected unsafe byte* _memory;

	protected unsafe byte* _first;

	protected ulong _count;

	public unsafe TManaged this[ulong index]
	{
		get
		{
			ulong count = _count;
			if (false)
			{
				_ = 4;
			}
			if (index > count)
			{
				IndexOutOfRangeException ex = new IndexOutOfRangeException($"{(ulong)index} is greater than array range {(ulong)_count}");
				if (false)
				{
					_ = 4;
				}
				throw ex;
			}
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
			if (1 == 0)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 0;
			}
			byte* first = _first;
			ulong nativeSize = _nativeSize;
			if (false)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			return Construct(first + index * nativeSize);
		}
	}

	public ulong Count
	{
		get
		{
			if (1 == 0)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 2;
			}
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
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			return _count;
		}
	}

	public unsafe _0006_000A_0003_0006_0003_0004_0004_0005(byte* data, ulong offset, ulong count)
	{
		if (false)
		{
			_ = 2;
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
		base._002Ector();
		if (false)
		{
			_ = 6;
		}
		_memory = data;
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
			_ = 7;
		}
		nint num = (nint)offset;
		if (false)
		{
			_ = 8;
		}
		_first = data + num;
		_count = count;
	}

	public IEnumerator<TManaged> GetEnumerator()
	{
		_0003_000E_0003_0001_0007_0008_0005_0003 obj = new _0003_000E_0003_0001_0007_0008_0005_0003(0);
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
			_ = 0;
		}
		if (false)
		{
			_ = 6;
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
			_ = 2;
		}
		if (false)
		{
			_ = 4;
		}
		obj._003C_003E4__this = this;
		return obj;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if (1 == 0)
		{
			_ = 3;
		}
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
			_ = 7;
		}
		if (false)
		{
			_ = 5;
		}
		_0014_000F_0014_0003_0016_0010 obj = new _0014_000F_0014_0003_0016_0010(0);
		if (false)
		{
			_ = -1;
		}
		obj._003C_003E4__this = this;
		if (false)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 7;
		}
		return obj;
	}

	protected unsafe abstract TManaged Construct(void* ptr);

	static _0006_000A_0003_0006_0003_0004_0004_0005()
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
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		_nativeSize = (ulong)System.Runtime.CompilerServices.Unsafe.SizeOf<TNative>();
	}
}
public interface _0002_0002_0009_0005_0002_0003_0007_0009<T> : IEnumerable<T>, IEnumerable
{
	int Count { get; }
}
public struct _0007_0003_0002_000A_000A_0004_0003_0002
{
	[StructLayout(LayoutKind.Sequential, Size = 4)]
	[CompilerGenerated]
	[UnsafeValueType]
	public struct _0011_000E_0001_000B_000B_0008
	{
		public byte _000B_001A_0010_0006_0009_001B;
	}

	[StructLayout(LayoutKind.Sequential, Size = 7)]
	[CompilerGenerated]
	[UnsafeValueType]
	public struct _0001_0003_0007_0008_0009_0005_0009_0008_0004_0006
	{
		public byte _000B_001A_0010_0006_0009_001B;
	}

	public unsafe fixed byte _0003_0002_0008_0003_0007_0003_0009_0006_0001_0003[4];

	public _0006_0006_0001_0006_0004_0003_0002_0006_0004_0002 _0007_0017_000A_0006_000D_0004;

	public _000A_0013_000F_0019_0017_000E _000B_0008_000C_0002_0009_0007;

	public byte _0004_0002_0005_0003_0007_0002_0007_0007_0001_0004;

	public _000A_0009_0012_0007_0009_0005_0007_0003 _000B_0001_0006_0004_000A_000A_0011_0003;

	public byte _0016_0008_0003_001D_001D_000C;

	public unsafe fixed byte _0004_0006_0003_000D_0001_0003_0008_0005[7];

	public _0005_0010_0002_0008_0003_0009_0006_0003 _0004_0008_0008_0003_000A_0004_0006_0005;

	public _0019_0003_0010_0013_0014_000F _0001_0014_000A_0007_0003_000D_0004_0002;

	public int _000D_0006_0003_0017_0009_000E;

	public IntPtr Entry;

	public IntPtr ProgramHeaderOffset;

	public IntPtr SectionHeaderOffset;

	public int _0003_0008_0007_0005_0007_0008_0004_0005_0001_0003;

	public ushort _0008_0008_0008_0004_0011_000E;

	public ushort _000A_0002_0011_0008_0010_0004;

	public ushort _0003_0010_0007_000A_0001_0007;

	public ushort _0008_000D_0002_0003_000C_0005_000C_0008;

	public ushort _0010_0017_0013_000A_0003_0018;

	public ushort _0002_0008_0005_000A_000A_0004_0008_0004;
}
public enum _0005_0010_0002_0008_0003_0009_0006_0003 : ushort
{
	_0007_0001_0015_000C_000B_000D = 0,
	_0003_0007_0008_0008_0003_000A_000A_0002 = 1,
	_000F_0019_0007_0018_000B_0016 = 2,
	_0004_0005_000C_0006_0007_0007_000A_0007 = 3,
	_0005_0006_0008_0002_0008_0001_0003_0002_0008_0003 = 4,
	_0006_0008_0005_0006_0001_0001_0007_0007_0003_0003 = 65024,
	_000B_0006_000E_0011_000A_0004 = 65279,
	_0007_0007_0006_0008_0002_0001_0004_0007_0003_0004 = 65280,
	_0003_0003_0001_0002_0004_0002_0002_0003_0003_0002_0005_0004 = ushort.MaxValue
}
public struct _0006_0001_0014_0007_0001_0007_000E_0002
{
	public uint _0003_0005_0006_0006_0004_0004_0003_0008_0003_0004;

	public _0010_000C_0003_0009_000F_0010 _0004_0008_0008_0003_000A_0004_0006_0005;

	public UIntPtr Flags;

	public UIntPtr VirtualAddress;

	public UIntPtr Offset;

	public UIntPtr Size;

	public uint _001D_0017_001A_000B_000A_0017;

	public uint _0002_0002_0002_0005_0001_0002_0005_0002_0002_0001;

	public UIntPtr Alignment;

	public UIntPtr EntrySize;
}
[StructLayout(LayoutKind.Explicit)]
public struct _0007_0001_0008_0007_0005_0004_0002_0003
{
	public struct _0008_0007_000E_0016_000D_000F
	{
		public uint _0003_0005_0006_0006_0004_0004_0003_0008_0003_0004;

		public byte _0002_0002_0002_0005_0001_0002_0005_0002_0002_0001;

		public byte _000D_0008_000C_0016_000C_0016;

		public ushort _001D_0004_0013_0004_0019_0004;

		public UIntPtr Value;

		public UIntPtr Size;
	}

	public struct _0006_0001_0004_0005_0004_0006_0003_0004_0006_0004_0005_0004
	{
		public uint _0003_0005_0006_0006_0004_0004_0003_0008_0003_0004;

		public uint _0010_001F_0019_0002_000E_000C;

		public uint _0007_0005_000E_0009_000A_000B_0004_0007;

		public byte _0002_0002_0002_0005_0001_0002_0005_0002_0002_0001;

		public byte _000D_0008_000C_0016_000C_0016;

		public ushort _001D_0004_0013_0004_0019_0004;
	}

	[FieldOffset(0)]
	public _0006_0001_0004_0005_0004_0006_0003_0004_0006_0004_0005_0004 _0008_0009_0003_0004_000A_0006_000B_0007;

	[FieldOffset(0)]
	public _0008_0007_000E_0016_000D_000F _0003_0004_0005_0002_0003_0005_0003_0005_0005_0002_0005_0003;
}
public class _0002_0002_0008_000C_0007_0003_0002_0002 : _001A_0011_0010_0007_0009_0012
{
	private int[] m_deltas;

	private int[] m_targetOffsets;

	public int[] Deltas
	{
		get
		{
			if (1 == 0)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			if (false)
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
			if (false)
			{
				_ = 2;
			}
			object obj = ((Array)(object)m_deltas).Clone();
			if (false)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 6;
			}
			if (false)
			{
				_ = 3;
			}
			return (int[])obj;
		}
	}

	public int[] TargetOffsets
	{
		get
		{
			int[] targetOffsets = m_targetOffsets;
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 7;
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
				_ = 4;
			}
			if (targetOffsets == null)
			{
				int num = m_deltas.Length;
				int num2 = 5 + 4 * num;
				if (1 == 0)
				{
					_ = 8;
				}
				m_targetOffsets = (int[])(object)new int[num];
				for (int i = 0; i < num; i++)
				{
					int[] targetOffsets2 = m_targetOffsets;
					if (false)
					{
						_ = 2;
					}
					targetOffsets2[i] = _0001_0006_0002_0005_0005_0005_0004_0002_0004_0002_0002_0006 + m_deltas[i] + num2;
				}
			}
			return m_targetOffsets;
		}
	}

	public _0002_0002_0008_000C_0007_0003_0002_0002(int offset, OpCode opCode, int[] deltas)
	{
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
			_ = 4;
		}
		if (false)
		{
			_ = -1;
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
		base._002Ector(offset, opCode);
		m_deltas = deltas;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (1 == 0)
		{
			_ = 0;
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
		vistor.VisitInlineSwitchInstruction(this);
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 2;
		}
	}
}
public class _0005_0005_0005_0004_0004_0005_0009_0009 : _001A_0011_0010_0007_0009_0012
{
	private byte _0002_0005_0004_0004_0008_0002_0004_0004;

	public byte Byte
	{
		get
		{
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
				_ = 5;
			}
			if (false)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			return _0002_0005_0004_0004_0008_0002_0004_0004;
		}
	}

	public _0005_0005_0005_0004_0004_0005_0009_0009(int offset, OpCode opCode, byte value)
	{
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		base._002Ector(offset, opCode);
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
			_ = 2;
		}
		if (false)
		{
			_ = 4;
		}
		_0002_0005_0004_0004_0008_0002_0004_0004 = value;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (1 == 0)
		{
			_ = 5;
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
			_ = -1;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 6;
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
			_ = 4;
		}
		vistor.VisitShortInlineIInstruction(this);
	}
}
public class _0006_0001_0006_0006_0008_000D_0001_000D : _001A_0011_0010_0007_0009_0012
{
	private ushort _0003_0003_0001_0003_0003_0004_0002_0002_0003_0001_0004_0002_0003_0004;

	public ushort Ordinal
	{
		get
		{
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
				_ = 3;
			}
			if (false)
			{
				_ = 0;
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
				_ = -1;
			}
			if (false)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			return _0003_0003_0001_0003_0003_0004_0002_0002_0003_0001_0004_0002_0003_0004;
		}
	}

	public _0006_0001_0006_0006_0008_000D_0001_000D(int offset, OpCode opCode, ushort ordinal)
	{
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 3;
		}
		base._002Ector(offset, opCode);
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 7;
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
			_ = 4;
		}
		if (false)
		{
			_ = 4;
		}
		_0003_0003_0001_0003_0003_0004_0002_0002_0003_0001_0004_0002_0003_0004 = ordinal;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (1 == 0)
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
		vistor.VisitInlineVarInstruction(this);
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 3;
		}
	}
}
public class _000E_000D_0007_0009_0007_0009_0008_000B : _0004_0004_0001_0004_0004_0001_0004_0003_0001_0002_0001_0004_0004_0001
{
	private MethodBase _0006_0008_0005_0003_0007_0008_0009_0009;

	private byte[] m_byteArray;

	public _000E_000D_0007_0009_0007_0009_0008_000B(MethodBase method)
	{
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 7;
		}
		base._002Ector();
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 0;
		}
		_0006_0008_0005_0003_0007_0008_0009_0009 = method;
	}

	public byte[] GetByteArray()
	{
		if (m_byteArray == null)
		{
			if (false)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			MethodBody methodBody = _0006_0008_0005_0003_0007_0008_0009_0009.GetMethodBody();
			object byteArray;
			if (methodBody != null)
			{
				if (false)
				{
					_ = 3;
				}
				byteArray = methodBody.GetILAsByteArray();
				if (false)
				{
					_ = 2;
				}
				if (1 == 0)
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
			}
			else
			{
				if (false)
				{
					_ = 6;
				}
				byteArray = new byte[0];
			}
			m_byteArray = (byte[])byteArray;
		}
		return m_byteArray;
	}
}
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct _0005_0008_0001_0005_0009_0009_0009_0003
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
	public byte[] name;

	public uint _000D_000F_000D_000E_000B_000F_0009_0002;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
	public byte[] key;

	public ulong _000C_001C_0015_0010_001D_001F;

	public ulong _0008_0008_0005_000B_0003_0004_0002_0007;

	public uint _000A_0006_0002_0001_0001_0008_0002_0004;

	public uint _0008_0003_000D_0008_000D_000A_0005_0005;
}
public abstract class _0010_000A_000F_0001_000D_0004_0005_0002
{
	public virtual void VisitInlineBrTargetInstruction(_0003_0004_0004_0003_0003_0002_0002_0002_0003_0002_0001_0001_0001_0003 inlineBrTargetInstruction)
	{
	}

	public virtual void VisitInlineFieldInstruction(_000E_0009_0016_0008_001D_001B inlineFieldInstruction)
	{
	}

	public virtual void VisitInlineIInstruction(_0009_0003_0006_0003_0002_0005_0006_0003 inlineIInstruction)
	{
	}

	public virtual void VisitInlineI8Instruction(_0014_0009_000E_0003_0013_0010 inlineI8Instruction)
	{
	}

	public virtual void VisitInlineMethodInstruction(_0008_000C_0011_000E_0006_0003 inlineMethodInstruction)
	{
	}

	public virtual void VisitInlineNoneInstruction(_0006_000D_0015_0016_0003_0003 inlineNoneInstruction)
	{
	}

	public virtual void VisitInlineRInstruction(_0003_0011_000D_0003_0011_000D inlineRInstruction)
	{
	}

	public virtual void VisitInlineSigInstruction(_0004_0002_0005_0001_0003_0001_0005_0002_0002_0003_0001_0004_0003_0002 inlineSigInstruction)
	{
	}

	public virtual void VisitInlineStringInstruction(_000F_0012_0015_0003_000A_000C inlineStringInstruction)
	{
	}

	public virtual void VisitInlineSwitchInstruction(_0002_0002_0008_000C_0007_0003_0002_0002 inlineSwitchInstruction)
	{
	}

	public virtual void VisitInlineTokInstruction(_000B_0008_0008_0007_0002_0004_0008_0004 inlineTokInstruction)
	{
	}

	public virtual void VisitInlineTypeInstruction(_0012_0004_0017_0012_0003_0007 inlineTypeInstruction)
	{
	}

	public virtual void VisitInlineVarInstruction(_0006_0001_0006_0006_0008_000D_0001_000D inlineVarInstruction)
	{
	}

	public virtual void VisitShortInlineBrTargetInstruction(_000C_0004_0002_0003_000A_000A_0006_0007 shortInlineBrTargetInstruction)
	{
	}

	public virtual void VisitShortInlineIInstruction(_0005_0005_0005_0004_0004_0005_0009_0009 shortInlineIInstruction)
	{
	}

	public virtual void VisitShortInlineRInstruction(_0002_0009_000B_000E_000D_0014 shortInlineRInstruction)
	{
	}

	public virtual void VisitShortInlineVarInstruction(_0015_0009_000D_001C_0013_0018 shortInlineVarInstruction)
	{
	}
}
public class _0007_0007_0004_0009_0009_000B_0002_0008
{
	public static void _0008_0007_0005_0006_0006_0007_0002_0007(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (false)
		{
			_ = 8;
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
			_ = 3;
		}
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
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = -1;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0005_0002_0003_0005_0005_000A_000C_0004
{
	public static void _0017_0017_0007_0002_0002_0014(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		int num = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		MethodBase methodBase = null;
		if (false)
		{
			_ = 0;
		}
		if ((num & 0xFF000000u) == 100663296)
		{
			methodBase = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0008_000B_0010_0004_000E_0016(num);
		}
		else if ((num & 0xFF000000u) == 721420288)
		{
			methodBase = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0008_000B_0010_0004_000E_0016(num);
		}
		else if ((num & 0xFF000000u) == 167772160)
		{
			methodBase = (MethodBase)_0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._000A_000F_0005_000A_0008_0004_000D_000C(num);
		}
		Type type = null;
		type = ((!methodBase.IsConstructor && !(methodBase.Name == ".cctor")) ? ((MethodInfo)methodBase).ReturnType : Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle));
		MethodBase methodBase2 = methodBase;
		if (false)
		{
			_ = 2;
		}
		_0009_000F_0001_000F_000C_0001_0006_000C obj = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0006_0009_0004_0001_0006_0005_0009_0009_0004_0006(_0010_000B_0014_001F_0012_000B, methodBase2.GetParameters());
		object[] array = obj._0003_0001_0001_0003_0003_0001_0001_0004_0003_0004_0006_0002(methodBase.GetParameters());
		_0001_0018_000E_0012_0004_0014 obj2 = null;
		object obj3 = null;
		MethodBase methodBase3 = methodBase;
		if (1 == 0)
		{
			_ = 7;
		}
		if (!methodBase3.IsStatic)
		{
			obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
			obj3 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		}
		if (1 == 0)
		{
			_ = 1;
		}
		object obj4 = null;
		if (obj3 != null)
		{
			if (((object)obj3).GetType() == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0016_0012_000F_000E_0015_0015).TypeHandle))
			{
				_0001_0018_000E_0012_0004_0014 obj5 = ((_0016_0012_000F_000E_0015_0015)obj3)._000A_0006_000C_0012_000C_000E(_0010_000B_0014_001F_0012_000B);
				object obj6 = null;
				obj6 = ((obj5 != null) ? obj5._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() : Activator.CreateInstance(methodBase.DeclaringType));
				obj4 = methodBase.Invoke(obj6, array);
				if (obj4 == null)
				{
					((_0016_0012_000F_000E_0015_0015)obj3)._0001_0003_0001_0005_0005_0005_0001_0003_0003_0003_0001_0004_0004_0002(_0010_000B_0014_001F_0012_000B, obj6);
				}
				else
				{
					((_0016_0012_000F_000E_0015_0015)obj3)._0001_0003_0001_0005_0005_0005_0001_0003_0003_0003_0001_0004_0004_0002(_0010_000B_0014_001F_0012_000B, obj4);
				}
			}
			else
			{
				_ = methodBase.Attributes;
				if (methodBase.IsVirtual)
				{
					ParameterInfo[] parameters = methodBase.GetParameters();
					Type[] array2 = new Type[parameters.Length];
					for (int i = 0; i < parameters.Length; i++)
					{
						array2[i + array2.Length - parameters.Length] = parameters[i].ParameterType;
					}
					Type type2 = ((object)obj3).GetType();
					while (type2 != methodBase.DeclaringType && type2.BaseType != null)
					{
						type2 = type2.BaseType;
					}
					obj4 = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0006_0004_0008_000B_000D_0005(type2.GetMethod(methodBase.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, methodBase.CallingConvention, array2, null), obj3, array);
					if (type != Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle))
					{
						if (obj4 != null)
						{
							_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj4);
						}
						else
						{
							_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(new _0001_0018_000E_0012_0004_0014(null));
						}
					}
					else if (methodBase.IsConstructor || (methodBase.CallingConvention & CallingConventions.HasThis) != 0)
					{
						if (false)
						{
							_ = 7;
						}
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj3);
					}
					else
					{
						_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(new _0001_0018_000E_0012_0004_0014(null));
					}
				}
				else if (!methodBase.IsStatic && !methodBase.IsVirtual)
				{
					obj4 = methodBase.Invoke(obj3, array);
					if (type != Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle))
					{
						if (obj4 != null)
						{
							_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj4);
						}
						else
						{
							_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(new _0001_0018_000E_0012_0004_0014(null));
						}
					}
					else if (!methodBase.IsConstructor && (methodBase.CallingConvention & CallingConventions.HasThis) == 0)
					{
					}
				}
				else if (methodBase.IsAbstract && ((object)obj3).GetType().IsAbstract)
				{
					obj4 = methodBase.Invoke(obj3, array);
					if (type != Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle))
					{
						if (obj4 != null)
						{
							_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj4);
						}
						else
						{
							_0005_001B_000D_000B_000B_0002 obj7 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
							_0001_0018_000E_0012_0004_0014 obj8 = new _0001_0018_000E_0012_0004_0014(null);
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
								_ = 2;
							}
							obj7._0002_0001_0004_0011_0009_000F(obj8);
						}
					}
				}
				else
				{
					obj4 = methodBase.Invoke(obj3, array);
					if (type != Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle))
					{
						if (obj4 != null)
						{
							_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj4);
						}
						else
						{
							_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(new _0001_0018_000E_0012_0004_0014(null));
						}
					}
				}
			}
		}
		else
		{
			obj4 = methodBase.Invoke(null, array);
			if (type != Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle))
			{
				if (obj4 != null)
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj4);
				}
				else
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(new _0001_0018_000E_0012_0004_0014(null));
				}
			}
		}
		if (!methodBase.IsStatic && obj2._0015_0002_0006_000C_0006_0015() == 1)
		{
			_0010_000B_0014_001F_0012_000B._0002_000B_0009_0006_0008_0006_000D_000B._000D_0014_0008_000D_0019_001A(obj2._0011_000A_0006_0013_0010_0010(), new _0001_0018_000E_0012_0004_0014(obj3));
		}
		obj._0002_0004_0003_0002_0002_0003_0004_0003_0003_0004_0001_0004_0003_0001_0004_0002(_0010_000B_0014_001F_0012_000B, array);
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0008_0002_0006_0008_000A_0011_0008_0004
{
	public static void _0005_0007_0002_0004_0004_0003_0006_0001_0006_0001(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		bool flag = false;
		if (obj2._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			short num = (short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (false)
			{
				_ = 8;
			}
			flag = num <= Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			object obj3 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (1 == 0)
			{
				_ = 5;
			}
			flag = (int)obj3 <= Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0017_0002_0010_0012_0012_000F())
		{
			flag = (long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			flag = (ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			if (false)
			{
				_ = 1;
			}
			if (obj._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				flag = (uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else
			{
				if (1 == 0)
				{
					_ = 8;
				}
				flag = (uint)(uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= (uint)(int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			}
		}
		else if (obj2._0003_0009_001C_001A_0007_0006())
		{
			if (false)
			{
				_ = 5;
			}
			if (obj._0003_0009_001C_001A_0007_0006())
			{
				flag = (ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			}
			else
			{
				bool num2 = (ulong)(ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= (ulong)(long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (false)
				{
					_ = 1;
				}
				flag = num2;
			}
		}
		else if (obj2._001E_0004_001B_0017_000A_0006())
		{
			flag = !double.IsNaN((double)(double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) && !double.IsNaN(Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) && (double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			flag = (byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
		{
			flag = (decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._000A_0010_0014_0002_0001_0007())
		{
			flag = (sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else if (obj2._0006_0006_001C_001D_0005_0006())
		{
			if (float.IsNaN((float)(float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) || float.IsNaN(Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())))
			{
				flag = false;
			}
			else
			{
				object obj4 = obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (false)
				{
					_ = 7;
				}
				bool num3 = !((float)obj4 <= Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()));
				if (false)
				{
					_ = 2;
				}
				flag = !num3;
			}
		}
		else
		{
			if (!obj2._0010_000B_0009_0005_0008_000D_0006_0008())
			{
				throw new InvalidOperationException("what is this?");
			}
			flag = (char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() <= Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		if (flag)
		{
			int num4 = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			int num5 = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(num4);
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num5;
		}
		else
		{
			if (false)
			{
				_ = 4;
			}
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _0005_000D_000B_000E_0006_0001_0006_0003
{
	public static void _000B_000B_000F_000C_0002_0005_0009_0003(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0005_001B_000D_000B_000B_0002 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
		if (false)
		{
			_ = 3;
		}
		_0001_0018_000E_0012_0004_0014 obj3 = obj2._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		bool flag = false;
		if (obj3._0002_0001_0008_0004_000B_0002_000A_0008())
		{
			flag = (short)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		else
		{
			bool num = obj3._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002();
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
				_ = 8;
			}
			if (num)
			{
				bool num2 = (int)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				if (1 == 0)
				{
					_ = 1;
				}
				flag = num2;
			}
			else
			{
				if (false)
				{
					_ = 0;
				}
				if (obj3._0017_0002_0010_0012_0012_000F())
				{
					flag = (long)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				}
				else if (obj3._0003_0009_0005_0006_0004_0005_0009_0006())
				{
					flag = (ushort)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				}
				else if (obj3._000A_000D_0002_000A_0007_000C_0001_0009())
				{
					flag = ((!obj._000A_000D_0002_000A_0007_000C_0001_0009()) ? ((uint)(uint)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < (uint)(int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) : ((uint)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj3._0003_0009_001C_001A_0007_0006())
				{
					flag = ((!obj._0003_0009_001C_001A_0007_0006()) ? ((ulong)(ulong)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < (ulong)(long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) : ((ulong)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())));
				}
				else if (obj3._001E_0004_001B_0017_000A_0006())
				{
					flag = !double.IsNaN((double)(double)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) && !double.IsNaN(Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) && (double)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				}
				else if (obj3._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
				{
					flag = (byte)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				}
				else if (obj3._000B_0004_0002_0004_0006_0001_0003_000E())
				{
					flag = (decimal)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
				}
				else
				{
					if (false)
					{
						_ = -1;
					}
					if (obj3._000A_0010_0014_0002_0001_0007())
					{
						flag = (sbyte)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
					}
					else if (obj3._0006_0006_001C_001D_0005_0006())
					{
						if (float.IsNaN((float)(float)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) || float.IsNaN(Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())))
						{
							flag = false;
						}
						else
						{
							if (1 == 0)
							{
								_ = 0;
							}
							flag = (float)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
						}
					}
					else
					{
						if (!obj3._0010_000B_0009_0005_0008_000D_0006_0008())
						{
							throw new InvalidOperationException("what is this?");
						}
						flag = (char)obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() < Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
					}
				}
			}
		}
		if (flag)
		{
			int num3 = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			int num4 = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(num3);
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num4;
			if (false)
			{
				_ = 1;
			}
		}
		else
		{
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _0002_0002_0001_0008_0008_0001_0005_0005
{
	public static void _0006_0004_0007_0002_0004_0006_0004_0003_0001_0006(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (false)
		{
			_ = -1;
		}
		int num = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (false)
		{
			_ = 3;
		}
		int num2 = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(num);
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 1;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num2;
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _0007_000E_0006_000A_0005_0002_0003_0006
{
	public static void _0001_0010_0005_000E_0009_0009_0005_0003(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if ((!obj2._000A_000C_0005_000C_0003_0002_000F_0004() && !obj2._0017_0002_0016_001D_0013_000A()) || (!obj._000A_000C_0005_000C_0003_0002_000F_0004() && !obj._0017_0002_0016_001D_0013_000A()))
		{
			if (obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == null && obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == null)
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
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((short)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
		}
		else if (obj2._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002() && obj._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			if (false)
			{
				_ = 8;
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((int)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == (int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1 : 0));
		}
		else if (obj2._0017_0002_0010_0012_0012_000F() && obj._0017_0002_0010_0012_0012_000F())
		{
			if (1 == 0)
			{
				_ = 3;
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((long)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == (long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1 : 0));
		}
		else if (obj2._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			ushort num = (ushort)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (false)
			{
				_ = 6;
			}
			obj3._0002_0001_0004_0011_0009_000F((int)((num == Convert.ToUInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
		}
		else if (obj2._000A_000D_0002_000A_0007_000C_0001_0009())
		{
			if (obj._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToUInt32(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
			}
			else
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((uint)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == (uint)(int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1 : 0));
			}
		}
		else if (obj2._0003_0009_001C_001A_0007_0006())
		{
			if (obj._0003_0009_001C_001A_0007_0006())
			{
				if (false)
				{
					_ = 2;
				}
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToUInt64(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
			}
			else
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((ulong)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == (ulong)(long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) ? 1 : 0));
			}
		}
		else if (obj2._001E_0004_001B_0017_000A_0006())
		{
			if (double.IsNaN((double)(double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) || double.IsNaN(Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())))
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(0);
			}
			else
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((double)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToDouble(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
			}
		}
		else if (obj2._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((byte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
		}
		else if (obj2._000B_0004_0002_0004_0006_0001_0003_000E())
		{
			_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			object obj5 = (int)(((decimal)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToDecimal(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0);
			if (1 == 0)
			{
				_ = 7;
			}
			obj4._0002_0001_0004_0011_0009_000F(obj5);
		}
		else
		{
			bool num2 = obj2._000A_0010_0014_0002_0001_0007();
			if (1 == 0)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			if (num2)
			{
				_0005_001B_000D_000B_000B_0002 obj6 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				if (false)
				{
					_ = 3;
				}
				obj6._0002_0001_0004_0011_0009_000F((int)(((sbyte)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToSByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
			}
			else if (obj2._0006_0006_001C_001D_0005_0006())
			{
				if (float.IsNaN((float)(float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) || float.IsNaN(Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())))
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(0);
				}
				else
				{
					_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((float)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToSingle(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
				}
			}
			else if (obj2._0010_000B_0009_0005_0008_000D_0006_0008())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((int)(((char)obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == Convert.ToChar(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
			}
			else if (obj2._0017_0002_0016_001D_0013_000A())
			{
				_0005_001B_000D_000B_000B_0002 obj7 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				if (false)
				{
					_ = 0;
				}
				obj7._0002_0001_0004_0011_0009_000F((int)((Convert.ToByte(obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002()) == Convert.ToByte(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())) ? 1 : 0));
			}
			else if (obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002() == obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002())
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(1);
			}
			else
			{
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(0);
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _000E_0006_000E_0008_0006_0008_0001_0006
{
	public static void _0002_0003_0004_0002_0004_0006_0001_0004_0001_0007(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (false)
		{
			_ = 6;
		}
		_ = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		bool num = obj._0002_0001_0008_0004_000B_0002_000A_0008();
		if (false)
		{
			_ = 6;
		}
		if (num)
		{
			if (false)
			{
				_ = 3;
			}
			object obj2 = obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			if (1 == 0)
			{
				_ = 1;
			}
			short num2 = (short)obj2;
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num2);
		}
		else if (obj._0003_0002_0003_0002_0004_0003_0003_0003_0001_0004_0004_0001_0002_0002())
		{
			int num3 = (int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num3);
			if (1 == 0)
			{
				_ = 5;
			}
		}
		else if (obj._0017_0002_0010_0012_0012_000F())
		{
			long num4 = (long)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num4);
		}
		else if (obj._0003_0009_0005_0006_0004_0005_0009_0006())
		{
			ushort num5 = (ushort)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)num5);
		}
		else
		{
			if (false)
			{
				_ = 8;
			}
			if (obj._000A_000D_0002_000A_0007_000C_0001_0009())
			{
				uint num6 = (uint)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				double num7 = num6;
				if (false)
				{
					_ = 6;
				}
				obj3._0002_0001_0004_0011_0009_000F((double)num7);
			}
			else if (obj._0003_0009_001C_001A_0007_0006())
			{
				ulong num8 = (ulong)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (false)
				{
					_ = -1;
				}
				_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				object obj5 = (double)(double)num8;
				if (false)
				{
					_ = -1;
				}
				obj4._0002_0001_0004_0011_0009_000F(obj5);
			}
			else if (obj._001E_0004_001B_0017_000A_0006())
			{
				double num9 = (double)(double)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)num9);
			}
			else if (obj._0002_0005_0005_0007_0007_0003_0002_0007_0006_0005())
			{
				byte b = (byte)(byte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)b);
			}
			else if (obj._000B_0004_0002_0004_0006_0001_0003_000E())
			{
				decimal num10 = (decimal)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)num10);
			}
			else if (obj._000A_0010_0014_0002_0001_0007())
			{
				sbyte b2 = (sbyte)(sbyte)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)b2);
			}
			else if (obj._0006_0006_001C_001D_0005_0006())
			{
				float num11 = (float)(float)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)num11);
			}
			else if (obj._0010_000B_0009_0005_0008_000D_0006_0008())
			{
				char c = (char)(char)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F((double)(double)(int)c);
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _0003_0009_0003_0003_0007_0009_0002_0006
{
	public static void _0014_0014_0003_0004_0011_000B(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006;
		if (1 == 0)
		{
			_ = 2;
		}
		int num = (int)obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (false)
		{
			_ = 2;
		}
		int num2 = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(num);
		if (_0010_000B_0014_001F_0012_000B._000B_0003_0013_0014_001E_0010)
		{
			_0010_000B_0014_001F_0012_000B._0002_0007_0006_0004_0003_0005_0001_0006_0004_0004 = num;
			if (false)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			if (_0010_000B_0014_001F_0012_000B._0006_000C_000D_000B_0008_0009_000A_0005 != 0)
			{
				int num3 = _0010_000B_0014_001F_0012_000B._0012_0014_001D_0018_000C_0019(_0010_000B_0014_001F_0012_000B._0006_000C_000D_000B_0008_0009_000A_0005);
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
					_ = 2;
				}
				_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num3;
			}
		}
		else if (_0010_000B_0014_001F_0012_000B._0004_0012_0002_000A_0006_000C_0004_0002 || _0010_000B_0014_001F_0012_000B._0002_0001_0009_0014_0002_001B)
		{
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num2;
		}
		else
		{
			_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num2;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _0008_0009_000E_0003_000E_0007_0003_0009
{
	public static void _0003_0008_000B_000A_0006_0014_0004_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		int metadataToken = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		Type type = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0008_0009_000E_0003_000E_0007_0003_0009).TypeHandle).Module.ResolveType(metadataToken);
		if (!type.IsValueType)
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(null);
		}
		else
		{
			if (false)
			{
				_ = 2;
			}
			object obj = Activator.CreateInstance(type);
			if (false)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj);
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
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
		int num2 = num + 1;
		if (1 == 0)
		{
			_ = -1;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num2;
		if (1 == 0)
		{
			_ = 8;
		}
	}
}
public class _0005_000C_000B_0002_000B_0003_000A_0001
{
	public static void _000D_0009_0005_000B_0007_0007(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		MethodBase methodBase = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0008_000B_0010_0004_000E_0016((int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		_0009_000F_0001_000F_000C_0001_0006_000C obj = _0003_0002_0005_0004_0004_0002_0001_0004_0002_0004_0003_0003._0006_0009_0004_0001_0006_0005_0009_0009_0004_0006(_0010_000B_0014_001F_0012_000B, methodBase.GetParameters());
		object[] array = obj._0003_0001_0001_0003_0003_0001_0001_0004_0003_0004_0006_0002(methodBase.GetParameters());
		object obj2 = null;
		if (methodBase is ConstructorInfo constructorInfo)
		{
			if (methodBase.IsStatic)
			{
				obj2 = constructorInfo.Invoke(null, array);
			}
			else if (array == null)
			{
				if (1 == 0)
				{
					_ = -1;
				}
				MethodInfo method = constructorInfo.DeclaringType.GetMethod(".cctor");
				if (1 == 0)
				{
					_ = 5;
				}
				if (method != null)
				{
					Type declaringType = constructorInfo.DeclaringType;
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
					obj2 = Activator.CreateInstance(declaringType, null);
				}
				else
				{
					obj2 = constructorInfo.Invoke(array);
				}
			}
			else
			{
				obj2 = constructorInfo.Invoke(array);
				if (1 == 0)
				{
					_ = 7;
				}
			}
		}
		else
		{
			obj2 = methodBase.Invoke(null, array);
		}
		obj._0002_0004_0003_0002_0002_0003_0004_0003_0003_0004_0001_0004_0003_0001_0004_0002(_0010_000B_0014_001F_0012_000B, array);
		if (obj2 != null)
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj2);
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (false)
		{
			_ = 7;
		}
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 + 1;
		if (false)
		{
			_ = 6;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num;
		if (false)
		{
			_ = 3;
		}
	}
}
public class _0004_0001_000E_000A_0006_000E_000E_000A
{
	public static void _000A_000B_000B_000C_0001_0001_0007_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = -1;
		}
		_0005_001B_000D_000B_000B_0002 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0001_0002_0005_0005_0004_0002_0003_0002_0003_0001_0001_0002_0002();
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		obj._0002_0001_0004_0011_0009_000F(obj2);
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = -1;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
		if (false)
		{
			_ = -1;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num + 1;
	}
}
public class _0006_0002_0001_0006_0003_0009_0007_0007
{
	public static void _0013_0004_0004_0009_0007_0010(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0005_001B_000D_000B_000B_0002 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
		if (false)
		{
			_ = 8;
		}
		obj._0002_0001_0004_0011_0009_000F(_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006);
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 6;
		}
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
		if (1 == 0)
		{
			_ = 3;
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
			_ = 8;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num + 1;
		if (1 == 0)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 6;
		}
	}
}
public class _0001_000C_0008_0001_0009_0008_0006_0003
{
	public static void _000D_0003_0006_0005_0007_0003_000E_0005(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (false)
		{
			_ = 6;
		}
		short num = Convert.ToInt16(_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & (true ? 1u : 0u)) != 0)
		{
			_0001_0018_000E_0012_0004_0014 obj = _0010_000B_0014_001F_0012_000B._0002_000B_0009_0006_0008_0006_000D_000B._000A_0006_000C_0012_000C_000E(num);
			if (obj == null)
			{
				_001B_0003_000B_0009_001F_001B obj2 = _0010_000B_0014_001F_0012_000B._0002_000B_0009_0006_0008_0006_000D_000B;
				_0001_0018_000E_0012_0004_0014 obj3 = new _0001_0018_000E_0012_0004_0014(new object());
				if (1 == 0)
				{
					_ = -1;
				}
				obj2._000D_0014_0008_000D_0019_001A(num, obj3);
			}
			_0005_001B_000D_000B_000B_0002 obj4 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (1 == 0)
			{
				_ = 3;
			}
			obj4._0002_0001_0004_0011_0009_000F(obj);
		}
		else
		{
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
			_0005_001B_000D_000B_000B_0002 obj5 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (false)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			obj5._0002_0001_0004_0011_0009_000F(_0010_000B_0014_001F_0012_000B._0002_000B_0009_0006_0008_0006_000D_000B._000A_0006_000C_0012_000C_000E(num));
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		int num2 = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
		if (1 == 0)
		{
			_ = -1;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num2 + 1;
	}
}
public class _0003_0009_0009_0009_000E_000F_000D_0002
{
	public static void _000A_0002_0008_0007_000B_0008(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		int metadataToken = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		_0005_001B_000D_000B_000B_0002 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
		if (1 == 0)
		{
			_ = 5;
		}
		obj._0002_0001_0004_0011_0009_000F(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0003_0009_0009_0009_000E_000F_000D_0002).TypeHandle).Module.ResolveString(metadataToken));
		if (1 == 0)
		{
			_ = 8;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (false)
		{
			_ = 5;
		}
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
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
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num + 1;
	}
}
public class _0001_0008_0009_0004_0006_0006_0001_0006
{
	public static void _0003_0011_0010_0002_000D_0006(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		_0001_0018_000E_0012_0004_0014 obj = _000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006;
		if (false)
		{
			_ = 7;
		}
		short num = Convert.ToInt16(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 6;
		}
		short num2 = num;
		_0001_0018_000E_0012_0004_0014 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = -1;
		}
		_0010_000B_0014_001F_0012_000B._0002_000B_0009_0006_0008_0006_000D_000B._000D_0014_0008_000D_0019_001A(num2, obj2);
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (1 == 0)
		{
			_ = 6;
		}
		int num3 = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
		if (false)
		{
			_ = -1;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num3 + 1;
	}
}
public class _000E_0011_0011_000B_0006_000B_0001_0003
{
	public static void _000A_000C_0003_0003_0003_0003_000D_0008(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		int metadataToken = (int)_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (1 == 0)
		{
			_ = -1;
		}
		Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0003_0005_0001_0006_0002_0002_0006_0005_0002_0005).TypeHandle).Module.ResolveType(metadataToken);
		if (1 == 0)
		{
			_ = 7;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 2;
		}
		_0005_001B_000D_000B_000B_0002 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
		if (false)
		{
			_ = 3;
		}
		_0001_0018_000E_0012_0004_0014 obj2 = obj._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
		if (false)
		{
			_ = -1;
		}
		obj2._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (false)
		{
			_ = -1;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 + 1;
		if (false)
		{
			_ = 0;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num;
	}
}
public class _0002_000E_000B_0007_0004_000B_0009_0005
{
	public static void _0007_0011_0010_000B_0010_0006(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		object obj = _000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		int num = (int)obj;
		if (1 == 0)
		{
			_ = 0;
		}
		int metadataToken = num;
		FieldInfo fieldInfo = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0002_000E_000B_0007_0004_000B_0009_0005).TypeHandle).Module.ResolveField(metadataToken);
		object obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (obj2 != null)
		{
			if (1 == 0)
			{
				_ = 2;
			}
			TypeCode typeCode = Type.GetTypeCode(fieldInfo.FieldType);
			if (1 == 0)
			{
				_ = 3;
			}
			Type type = ((object)obj2).GetType();
			if (1 == 0)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 0;
			}
			if (Type.GetTypeCode(type) != typeCode)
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
					obj2 = Convert.ChangeType(obj2, fieldInfo.FieldType);
					break;
				case TypeCode.Boolean:
				{
					if ((int)obj2 != 0)
					{
						obj2 = true;
						break;
					}
					object obj3 = false;
					if (1 == 0)
					{
						_ = 6;
					}
					obj2 = obj3;
					break;
				}
				}
			}
		}
		fieldInfo.SetValue(null, obj2);
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		int num2 = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
		if (1 == 0)
		{
			_ = -1;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num2 + 1;
	}
}
internal class _000E_0005_0006_0005_0005_000D_0003_0004
{
	private delegate IntPtr _0004_0009_0007_0008_0006_0004_000A_0007_000A_0002(object obj);

	private delegate object _0009_000B_0005_000C_0001_0004_0002_0004(IntPtr obj);

	private static readonly _0004_0009_0007_0008_0006_0004_000A_0007_000A_0002 _0011_0009_0001_0012_0015_0012;

	private static readonly _0009_000B_0005_000C_0001_0004_0002_0004 _0010_0016_0004_0015_0001_0018;

	static _000E_0005_0006_0005_0005_000D_0003_0004()
	{
		DynamicMethod dynamicMethod = _0019_0015_0014_0002_0017_000D<object, IntPtr>("GetAddressFromIL");
		DynamicMethod dynamicMethod2 = _0019_0015_0014_0002_0017_000D<IntPtr, object>("GetObjectFromIL");
		if (1 == 0)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		_000E_001C_0001_0019_000F_0004(dynamicMethod);
		_000E_001C_0001_0019_000F_0004(dynamicMethod2);
		if (false)
		{
			_ = 6;
		}
		_0011_0009_0001_0012_0015_0012 = dynamicMethod.CreateDelegate(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0004_0009_0007_0008_0006_0004_000A_0007_000A_0002).TypeHandle)) as _0004_0009_0007_0008_0006_0004_000A_0007_000A_0002;
		_0009_000B_0005_000C_0001_0004_0002_0004 obj = dynamicMethod2.CreateDelegate(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0009_000B_0005_000C_0001_0004_0002_0004).TypeHandle)) as _0009_000B_0005_000C_0001_0004_0002_0004;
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
			_ = -1;
		}
		if (false)
		{
			_ = 2;
		}
		_0010_0016_0004_0015_0001_0018 = obj;
	}

	private static DynamicMethod _0019_0015_0014_0002_0017_000D<T, TResult>(string _000A_0016_000D_0013_0004_000E)
	{
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(TResult).TypeHandle);
		Type[] array = new Type[1];
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 6;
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
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		array[0] = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(T).TypeHandle);
		if (1 == 0)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		DynamicMethod result = new DynamicMethod(_000A_0016_000D_0013_0004_000E, typeFromHandle, array, Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_000E_0005_0006_0005_0005_000D_0003_0004).TypeHandle), skipVisibility: true);
		if (false)
		{
			_ = 2;
		}
		return result;
	}

	private static void _000E_001C_0001_0019_000F_0004(DynamicMethod _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002)
	{
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 4;
		}
		ILGenerator iLGenerator = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.GetILGenerator();
		if (1 == 0)
		{
			_ = 3;
		}
		iLGenerator.Emit(OpCodes.Ldarg_0);
		if (false)
		{
			_ = 1;
		}
		OpCode ret = OpCodes.Ret;
		if (false)
		{
			_ = 1;
		}
		iLGenerator.Emit(ret);
	}

	public static IntPtr _0005_0006_0007_0003_0004_0008_0001_0004_0005_0005<T>(ref T _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005) where T : class
	{
		_0004_0009_0007_0008_0006_0004_000A_0007_000A_0002 obj = _0011_0009_0001_0012_0015_0012;
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 4;
		}
		T obj2 = _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005;
		if (false)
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
			_ = 4;
		}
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
		return obj(obj2);
	}

	public static T _0011_0012_0017_0008_0007_0002<T>(IntPtr _0001_0011_0003_000B_0004_000F) where T : class
	{
		_0009_000B_0005_000C_0001_0004_0002_0004 obj = _0010_0016_0004_0015_0001_0018;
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
		T obj2 = obj(_0001_0011_0003_000B_0004_000F) as T;
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		return (T)obj2;
	}

	public static IntPtr _0011_000A_0015_0004_0012_0008<T>(T _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005) where T : class
	{
		if (1 == 0)
		{
			_ = 0;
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
			_ = 5;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 8;
		}
		return GCHandle.ToIntPtr(GCHandle.Alloc(_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005, GCHandleType.Normal));
	}

	public static T _0004_0003_0003_0002_0001_0003_0002_0004_0002_0002_0002_0001_0004_0001_0002_0002<T>(IntPtr _0001_0011_0003_000B_0004_000F) where T : class
	{
		GCHandle gCHandle = GCHandle.FromIntPtr(_0001_0011_0003_000B_0004_000F);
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
			_ = 5;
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
			_ = 4;
		}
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
			_ = 2;
		}
		T result = gCHandle.Target as T;
		gCHandle.Free();
		return result;
	}
}
internal class _000F_0007_0010_0005_0005_0004_0006_0002 : Exception
{
	private Exception _0006_0004_0003_0002_0004_0009_0008_0001_0004_0003;

	public _000F_0007_0010_0005_0005_0004_0006_0002(Exception e)
	{
		if (false)
		{
			_ = 1;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		base._002Ector();
		if (1 == 0)
		{
			_ = 7;
		}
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
			_ = 8;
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
			_ = 4;
		}
		_0006_0004_0003_0002_0004_0009_0008_0001_0004_0003 = e;
	}

	public Exception _000A_0006_000C_0012_000C_000E()
	{
		if (1 == 0)
		{
			_ = 8;
		}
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
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		return _0006_0004_0003_0002_0004_0009_0008_0001_0004_0003;
	}
}
