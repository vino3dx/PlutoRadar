using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace _0008_0006_0006_0001_000A_000B_0005_0004
{
	public class _0009_0001_0011_000F_0011_000C_000B_0002
	{
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private unsafe delegate void _0006_0006_0003_0007_0004_0002_0003_0006_0006_0005(int argc, byte** argv, byte** envp);

		private static readonly byte[] MagicSymbol;

		private unsafe byte* _000A_000E_0006_0017_0009_0004;

		private unsafe byte* _000B_0008_0002_0001_000C_000B;

		private ulong _000A_0003_000E_000A_0003_0013_0002_0002;

		private unsafe _0007_0003_0002_000A_000A_0004_0003_0002* _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005;

		private _0004_000B_000D_0004_0006_0014 _0002_0005_0005_0005_0001_0002_0001_0002_0001_0001_0005_0004_0004_0002;

		private _0006_0003_0004_0005_0002_0006_0003_0006_0001_0001_0001_0004 _0005_0001_0001_0001_0005_0005_0002_0003_0004_0003_0002_0001_0002_0002;

		public readonly _000C_0008_000F_000D_001D_000B _0017_0008_001A_0008_0018_0013;

		public readonly _0013_0012_0007_0002_0013_0013 _0018_000A_0015_0013_0002_000C;

		public readonly _0006_000A_0004_000A_0009_0010 _000B_000B_0002_0002_0002_0002_0009_0005;

		private readonly Dictionary<string, IntPtr> _dependencyHandles = new Dictionary<string, IntPtr>();

		public _0004_000B_000D_0004_0006_0014 SymbolArray
		{
			get
			{
				if (1 == 0)
				{
					_ = 7;
				}
				if (false)
				{
					_ = 8;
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
					_ = 1;
				}
				if (_0002_0005_0005_0005_0001_0002_0001_0002_0001_0001_0005_0004_0004_0002 != null)
				{
					return _0002_0005_0005_0005_0001_0002_0001_0002_0001_0001_0005_0004_0004_0002;
				}
				_0009_0013_0018_0014_001A_000F();
				return _0002_0005_0005_0005_0001_0002_0001_0002_0001_0001_0005_0004_0004_0002;
			}
		}

		public _0006_0003_0004_0005_0002_0006_0003_0006_0001_0001_0001_0004 StringTable
		{
			get
			{
				if (1 == 0)
				{
					_ = 7;
				}
				if (1 == 0)
				{
					_ = 7;
				}
				if (false)
				{
					_ = 3;
				}
				if (1 == 0)
				{
					_ = 8;
				}
				_0006_0003_0004_0005_0002_0006_0003_0006_0001_0001_0001_0004 obj = _0005_0001_0001_0001_0005_0005_0002_0003_0004_0003_0002_0001_0002_0002;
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
					_ = 7;
				}
				if (obj != null)
				{
					if (false)
					{
						_ = 8;
					}
					_0006_0003_0004_0005_0002_0006_0003_0006_0001_0001_0001_0004 result = _0005_0001_0001_0001_0005_0005_0002_0003_0004_0003_0002_0001_0002_0002;
					if (1 == 0)
					{
						_ = 2;
					}
					return result;
				}
				_0009_0002_0006_0001_0004_0007_0008_0009_0007_0002();
				return _0005_0001_0001_0001_0005_0005_0002_0003_0004_0003_0002_0001_0002_0002;
			}
		}

		public unsafe _0009_0001_0011_000F_0011_000C_000B_0002(byte* ptr)
		{
			_000A_000E_0006_0017_0009_0004 = ptr;
			_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005 = (_0007_0003_0002_000A_000A_0004_0003_0002*)ptr;
			if (_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->_0003_0002_0008_0003_0007_0003_0009_0006_0001_0003._000B_001A_0010_0006_0009_001B == MagicSymbol[0])
			{
				byte num = (&_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->_0003_0002_0008_0003_0007_0003_0009_0006_0001_0003._000B_001A_0010_0006_0009_001B)[1];
				byte num2 = MagicSymbol[1];
				if (1 == 0)
				{
					_ = 4;
				}
				if (num == num2)
				{
					_0007_0003_0002_000A_000A_0004_0003_0002* intPtr = _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005;
					if (false)
					{
						_ = 4;
					}
					if ((&intPtr->_0003_0002_0008_0003_0007_0003_0009_0006_0001_0003._000B_001A_0010_0006_0009_001B)[2] == MagicSymbol[2] && (&_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->_0003_0002_0008_0003_0007_0003_0009_0006_0001_0003._000B_001A_0010_0006_0009_001B)[3] == MagicSymbol[3])
					{
						_000A_0006_0003_0007_0004_0001_0008_000A(_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->_000A_0002_0011_0008_0010_0004 == sizeof(_000B_0006_000A_0005_0003_000A));
						_000A_0006_0003_0007_0004_0001_0008_000A(_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->_0008_000D_0002_0003_000C_0005_000C_0008 == sizeof(_0006_0001_0014_0007_0001_0007_000E_0002));
						_0017_0008_001A_0008_0018_0013 = new _000C_0008_000F_000D_001D_000B(ptr, (ulong)(long)_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->ProgramHeaderOffset, _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->_0003_0010_0007_000A_0001_0007);
						_0018_000A_0015_0013_0002_000C = new _0013_0012_0007_0002_0013_0013(ptr, (ulong)(long)_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->SectionHeaderOffset, _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->_0010_0017_0013_000A_0003_0018, _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005->_0002_0008_0005_000A_000A_0004_0008_0004);
						IEnumerator<_0006_000A_0004_000A_0009_0010> enumerator = _0018_000A_0015_0013_0002_000C.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								if (false)
								{
									_ = 4;
								}
								_0006_000A_0004_000A_0009_0010 current = enumerator.Current;
								if (current.Type == _0010_000C_0003_0009_000F_0010._0008_0005_000F_0003_0007_0005)
								{
									if (false)
									{
										_ = -1;
									}
									_000B_000B_0002_0002_0002_0002_0009_0005 = current;
								}
							}
							return;
						}
						finally
						{
							if (false)
							{
								_ = 8;
							}
							if (enumerator != null)
							{
								if (false)
								{
									_ = 7;
								}
								if (false)
								{
									_ = -1;
								}
								enumerator.Dispose();
							}
						}
					}
				}
			}
			throw new InvalidOperationException("Not a valid ELF header.");
		}

		[DllImport("libc", EntryPoint = "mmap")]
		public static extern IntPtr _0007_0003_0005_0004_0006_0006_0005_0005_0008_0006(IntPtr _0010_000E_0010_0003_0012_000A_000E_0002, UIntPtr _0012_000B_0007_000F_000E_0011, int _0003_0001_0002_0002_0002_0002_0002_0004_0002_0002_0003_0002_0001_0004_0002_0002, int _0011_000B_0013_0008_0013_000F, int _000F_0006_000F_0006_0002_000C_000F_0002, int _0008_0009_0003_0004_000E_0012);

		[DllImport("libc", EntryPoint = "munmap")]
		public static extern int _0006_000B_0005_0009_0009_0004_0001_0001(IntPtr _0010_000E_0010_0003_0012_000A_000E_0002, UIntPtr _0012_000B_0007_000F_000E_0011, int _0003_0001_0002_0002_0002_0002_0002_0004_0002_0002_0003_0002_0001_0004_0002_0002, int _0011_000B_0013_0008_0013_000F);

		[DllImport("libc", EntryPoint = "mprotect")]
		public static extern IntPtr _0001_0001_0004_0001_0001_0002_0003_0001_0002_0005_0001_0004(IntPtr _0010_000E_0010_0003_0012_000A_000E_0002, UIntPtr _0012_000B_0007_000F_000E_0011, int _0003_0001_0002_0002_0002_0002_0002_0004_0002_0002_0003_0002_0001_0004_0002_0002);

		[DllImport("libdl.so.2", EntryPoint = "dlopen")]
		public static extern IntPtr _0003_0008_0006_0001_000B_0003([MarshalAs(UnmanagedType.LPStr)] string _000A_0016_000D_0013_0004_000E, int _000D_000F_000D_000E_000B_000F_0009_0002 = 1);

		[DllImport("libdl.so.2", EntryPoint = "dlsym")]
		public static extern IntPtr _0005_0004_0002_000C_000A_0007(IntPtr _0001_0007_0001_0004_0009_0003_0004_0006, [MarshalAs(UnmanagedType.LPStr)] string _000A_0016_000D_0013_0004_000E);

		public static IntPtr _0004_000A_000A_0004_0009_0001_0008_0009_0003_0002(IntPtr _0015_0012_0007_0019_0006_0006, ulong _0012_000B_0007_000F_000E_0011, _0005_0003_0003_001E_0011_0003 _0003_0001_0002_0002_0002_0002_0002_0004_0002_0002_0003_0002_0001_0004_0002_0002, _0003_0001_0008_0007_0003_0007_0001_0003_0007_0004 _0011_000B_0013_0008_0013_000F)
		{
			UIntPtr intPtr = (UIntPtr)_0012_000B_0007_000F_000E_0011;
			_0003_0001_0008_0007_0003_0007_0001_0003_0007_0004 num = _0011_000B_0013_0008_0013_000F | _0003_0001_0008_0007_0003_0007_0001_0003_0007_0004._0009_0005_0007_0006_0004_000B_000C_0004;
			if (1 == 0)
			{
				_ = 0;
			}
			IntPtr intPtr2 = _0007_0003_0005_0004_0006_0006_0005_0005_0008_0006(_0015_0012_0007_0019_0006_0006, intPtr, (int)_0003_0001_0002_0002_0002_0002_0002_0004_0002_0002_0003_0002_0001_0004_0002_0002, (int)num, -1, 0);
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			long num2 = (long)intPtr2;
			long num3 = -1L;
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
				_ = 7;
			}
			if (num2 == num3)
			{
				if (false)
				{
					_ = 2;
				}
				if (1 == 0)
				{
					_ = 4;
				}
				if (false)
				{
					_ = 4;
				}
				throw new InvalidOperationException($"mmap failed with {(int)Marshal.GetLastWin32Error()}");
			}
			return intPtr2;
		}

		public static int _0006_000B_0008_000A_0004_0007_0009_0006(IntPtr _0015_0012_0007_0019_0006_0006, ulong _0012_000B_0007_000F_000E_0011, _0005_0003_0003_001E_0011_0003 _0003_0001_0002_0002_0002_0002_0002_0004_0002_0002_0003_0002_0001_0004_0002_0002, _0003_0001_0008_0007_0003_0007_0001_0003_0007_0004 _0011_000B_0013_0008_0013_000F)
		{
			UIntPtr intPtr = (UIntPtr)_0012_000B_0007_000F_000E_0011;
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 7;
			}
			int num = _0006_000B_0005_0009_0009_0004_0001_0001(_0015_0012_0007_0019_0006_0006, intPtr, (int)_0003_0001_0002_0002_0002_0002_0002_0004_0002_0002_0003_0002_0001_0004_0002_0002, (int)(_0011_000B_0013_0008_0013_000F | _0003_0001_0008_0007_0003_0007_0001_0003_0007_0004._0009_0005_0007_0006_0004_000B_000C_0004));
			if (false)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			long num2 = num;
			if (1 == 0)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (num2 != -1)
			{
				return num;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			InvalidOperationException ex = new InvalidOperationException($"mmap failed with {(int)Marshal.GetLastWin32Error()}");
			if (1 == 0)
			{
				_ = 3;
			}
			throw ex;
		}

		public static IntPtr _0005_0007_0001_0004_0001_0019(IntPtr _0015_0012_0007_0019_0006_0006, ulong _0012_000B_0007_000F_000E_0011, _0005_0003_0003_001E_0011_0003 _0003_0001_0002_0002_0002_0002_0002_0004_0002_0002_0003_0002_0001_0004_0002_0002)
		{
			if (false)
			{
				_ = 8;
			}
			long num = (long)_0001_0001_0004_0001_0001_0002_0003_0001_0002_0005_0001_0004(_0015_0012_0007_0019_0006_0006, (UIntPtr)_0012_000B_0007_000F_000E_0011, (int)_0003_0001_0002_0002_0002_0002_0002_0004_0002_0002_0003_0002_0001_0004_0002_0002);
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
				_ = -1;
			}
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
			if (num != 0L)
			{
				InvalidOperationException ex = new InvalidOperationException($"mprotect failed with {(int)Marshal.GetLastWin32Error()}");
				if (1 == 0)
				{
					_ = 6;
				}
				if (1 == 0)
				{
					_ = 2;
				}
				throw ex;
			}
			return (IntPtr)num;
		}

		public static ulong _0014_0001_0013_0016_0010_0010(ulong _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002)
		{
			if (1 == 0)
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
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			long num = -4096L;
			if (1 == 0)
			{
				_ = 7;
			}
			return _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 & (ulong)num;
		}

		public unsafe static void* _000D_0010_0004_0007_0005_0008_0001_0006(void* _000D_0018_000C_0009_0008_0008, void* _000B_000E_000A_000C_0005_000B_0008_0002, uint _0004_0005_0003_0005_0002_0005_0003_0002_0001_0006)
		{
			uint num = _0004_0005_0003_0005_0002_0005_0003_0002_0001_0006 >> 3;
			uint num2 = _0004_0005_0003_0005_0002_0005_0003_0002_0001_0006 & 7;
			if (1 == 0)
			{
				_ = 2;
			}
			uint num3 = num2;
			ulong* ptr = (ulong*)_000B_000E_000A_000C_0005_000B_0008_0002;
			ulong* ptr2 = (ulong*)_000D_0018_000C_0009_0008_0008;
			while (num-- != 0)
			{
				*ptr2 = *ptr;
				if (false)
				{
					_ = 8;
				}
				ulong* num4 = ptr2;
				if (1 == 0)
				{
					_ = 2;
				}
				if (1 == 0)
				{
					_ = 2;
				}
				ptr2 = num4 + 1;
				ptr++;
			}
			byte* ptr3 = (byte*)ptr;
			byte* ptr4 = (byte*)ptr2;
			while (true)
			{
				uint num5 = num3;
				if (1 == 0)
				{
					_ = 1;
				}
				num3 = num5 - 1;
				if (num5 == 0)
				{
					break;
				}
				byte* intPtr = ptr4;
				byte* intPtr2 = ptr3;
				if (1 == 0)
				{
					_ = 5;
				}
				*intPtr = *intPtr2;
				if (false)
				{
					_ = 5;
				}
				byte* num6 = ptr4 + 1;
				if (1 == 0)
				{
					_ = 5;
				}
				ptr4 = num6;
				if (false)
				{
					_ = 6;
				}
				ptr3++;
			}
			return _000D_0018_000C_0009_0008_0008;
		}

		public unsafe void _0005_0004_0001_0005_0005_0005_0003_0004_0001_0004()
		{
			ulong num = ulong.MaxValue;
			ulong num2 = 0uL;
			List<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003> list = new List<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003>();
			if (1 == 0)
			{
				_ = 0;
			}
			List<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003> list2 = list;
			IEnumerator<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003> enumerator = _0017_0008_001A_0008_0018_0013.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003 current = enumerator.Current;
					if (current.Type == _0013_0004_0005_0008_0018_0013._000E_0005_0001_000E_000E_0005_0007_0003)
					{
						list2.Add(current);
					}
				}
			}
			finally
			{
				if (enumerator != null)
				{
					if (1 == 0)
					{
						_ = 5;
					}
					enumerator.Dispose();
				}
			}
			if (false)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			if (list2.Count == 0)
			{
				return;
			}
			if (false)
			{
				_ = 1;
			}
			foreach (_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003 item in list2)
			{
				num = Math.Min(num, item.VirtualAddress);
				num2 = Math.Max(num2, item.VirtualAddress + item.MemorySize);
			}
			ulong num3 = num2 - num;
			IntPtr intPtr = _0004_000A_000A_0004_0009_0001_0008_0009_0003_0002(IntPtr.Zero, num2 - num, _0005_0003_0003_001E_0011_0003._0017_000A_000F_000D_0013_0018, _0003_0001_0008_0007_0003_0007_0001_0003_0007_0004._000D_000B_0002_000F_000B_0005_0001_000C | _0003_0001_0008_0007_0003_0007_0001_0003_0007_0004._0009_0005_0007_0006_0004_000B_000C_0004);
			List<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003>.Enumerator enumerator3 = list2.GetEnumerator();
			try
			{
				while (enumerator3.MoveNext())
				{
					_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003 current3 = enumerator3.Current;
					_0005_0003_0003_001E_0011_0003 obj = _0005_0003_0003_001E_0011_0003._0007_0001_0015_000C_000B_000D;
					uint flags = current3.Flags;
					ulong num4 = (ulong)(long)intPtr + current3.VirtualAddress;
					ulong num5 = _0014_0001_0013_0016_0010_0010(num4);
					ulong num6 = num4 - num5;
					_0005_0007_0001_0004_0001_0019((IntPtr)(long)num5, current3.MemorySize + num6, _0005_0003_0003_001E_0011_0003._0003_0006_0010_0016_000B_0018);
					if ((flags & (true ? 1u : 0u)) != 0)
					{
						obj |= _0005_0003_0003_001E_0011_0003._0006_000C_0009_000C_0005_0016;
					}
					if ((flags & 4u) != 0)
					{
						obj |= _0005_0003_0003_001E_0011_0003._0003_0007_000D_0006_0002_0001_000A_0008;
					}
					if ((flags & 2u) != 0)
					{
						obj |= _0005_0003_0003_001E_0011_0003._0017_000A_000F_000D_0013_0018;
					}
					_000D_0010_0004_0007_0005_0008_0001_0006((void*)num4, _000A_000E_0006_0017_0009_0004 + current3.Offset, (uint)current3.FileSize);
					_0005_0007_0001_0004_0001_0019((IntPtr)(long)num5, current3.MemorySize, obj);
				}
			}
			finally
			{
				if (false)
				{
					_ = 5;
				}
				if (1 == 0)
				{
					_ = 8;
				}
				((IDisposable)enumerator3).Dispose();
				if (1 == 0)
				{
					_ = 6;
				}
			}
			_000B_0008_0002_0001_000C_000B = (byte*)(void*)intPtr;
			_000A_0003_000E_000A_0003_0013_0002_0002 = num3;
		}

		public unsafe void _0019_0008_0011_0010_000B_0003()
		{
			_0006_000A_0004_000A_0009_0010 obj = _000B_000B_0002_0002_0002_0002_0009_0005;
			List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003> list = new List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003>();
			if (false)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003> list2 = list;
			using (IEnumerator<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003> enumerator = obj._0001_0008_0002_0002_0001_0001_0005_0008_0007_0003.GetEnumerator())
			{
				while (true)
				{
					bool num = enumerator.MoveNext();
					if (false)
					{
						_ = 1;
					}
					if (num)
					{
						_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 current = enumerator.Current;
						if (false)
						{
							_ = 5;
						}
						list2.Add(current);
						continue;
					}
					break;
				}
			}
			if (false)
			{
				_ = 7;
			}
			UIntPtr uIntPtr = UIntPtr.Zero;
			List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003>.Enumerator enumerator2 = list2.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 current2 = enumerator2.Current;
					if (current2.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0003_0003_0003_0002_0001_0002_0004_0003_0003_0002_0004_0004_0002_0004_0001_0002)
					{
						uIntPtr = current2.Pointer;
						break;
					}
				}
			}
			finally
			{
				if (false)
				{
					_ = 1;
				}
				if (false)
				{
					_ = 2;
				}
				((IDisposable)enumerator2).Dispose();
			}
			enumerator2 = list2.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 current3 = enumerator2.Current;
					if (current3.Tag != _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0004_0009_0001_000A_0004_0002_0007_0001)
					{
						continue;
					}
					string text = Marshal.PtrToStringAnsi((IntPtr)(void*)(_000A_000E_0006_0017_0009_0004 + (ulong)uIntPtr + current3.Value));
					IntPtr intPtr = _0003_0008_0006_0001_000B_0003(text);
					bool flag = false;
					foreach (KeyValuePair<string, IntPtr> dependencyHandle in _dependencyHandles)
					{
						if (((IntPtr)(nint)dependencyHandle.Value).Equals((object)(nint)intPtr))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						_dependencyHandles.Add(text, intPtr);
					}
				}
			}
			finally
			{
				if (false)
				{
					_ = -1;
				}
				if (false)
				{
					_ = 4;
				}
				((IDisposable)enumerator2).Dispose();
			}
		}

		public unsafe void _0009_0002_0006_0001_0004_0007_0008_0009_0007_0002()
		{
			_0006_000A_0004_000A_0009_0010 obj = _000B_000B_0002_0002_0002_0002_0009_0005;
			if (1 == 0)
			{
				_ = 3;
			}
			_000A_000A_000F_0006_0002_000C_000A_0008 obj2 = obj._0001_0008_0002_0002_0001_0001_0005_0008_0007_0003;
			if (1 == 0)
			{
				_ = 7;
			}
			IEnumerator<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003> enumerator = obj2.GetEnumerator();
			try
			{
				while (true)
				{
					if (1 == 0)
					{
						_ = 6;
					}
					bool num = enumerator.MoveNext();
					if (1 == 0)
					{
						_ = 8;
					}
					if (num)
					{
						_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 current = enumerator.Current;
						if (current.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0003_0003_0003_0002_0001_0002_0004_0003_0003_0002_0004_0004_0002_0004_0001_0002)
						{
							_0005_0001_0001_0001_0005_0005_0002_0003_0004_0003_0002_0001_0002_0002 = new _0006_0003_0004_0005_0002_0006_0003_0006_0001_0001_0001_0004(_000A_000E_0006_0017_0009_0004, current.Value);
							break;
						}
						continue;
					}
					break;
				}
			}
			finally
			{
				if (false)
				{
					_ = 1;
				}
				if (enumerator != null)
				{
					if (false)
					{
						_ = 8;
					}
					enumerator.Dispose();
				}
			}
		}

		public unsafe void _0009_0013_0018_0014_001A_000F()
		{
			_0006_000A_0004_000A_0009_0010 obj = _000B_000B_0002_0002_0002_0002_0009_0005;
			List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003> list = new List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003>();
			IEnumerator<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003> enumerator = obj._0001_0008_0002_0002_0001_0001_0005_0008_0007_0003.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					if (false)
					{
						_ = 1;
					}
					_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 current = enumerator.Current;
					list.Add(current);
				}
			}
			finally
			{
				if (enumerator != null)
				{
					if (false)
					{
						_ = 3;
					}
					enumerator.Dispose();
				}
			}
			if (1 == 0)
			{
				_ = 5;
			}
			long num = 0L;
			if (false)
			{
				_ = 0;
			}
			ulong num2 = (ulong)num;
			using (List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (false)
					{
						_ = 0;
					}
					_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 current2 = enumerator2.Current;
					if (current2.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0004_0002_0006_0006_0005_0001_0003_0002_0004_0006_0003_0002)
					{
						num2 = current2.Value;
						break;
					}
				}
			}
			ulong num3 = 0uL;
			ulong offset = 0uL;
			ulong num4 = 0uL;
			IEnumerator<_0006_000A_0004_000A_0009_0010> enumerator3 = _0018_000A_0015_0013_0002_000C.GetEnumerator();
			try
			{
				while (enumerator3.MoveNext())
				{
					_0006_000A_0004_000A_0009_0010 current3 = enumerator3.Current;
					if (current3.Offset == num2)
					{
						num3 = current3.EntrySize;
						num4 = current3.Size;
						offset = current3.Offset;
					}
				}
			}
			finally
			{
				if (enumerator3 != null)
				{
					if (1 == 0)
					{
						_ = 5;
					}
					enumerator3.Dispose();
				}
			}
			if (false)
			{
				_ = 3;
			}
			_0004_000B_000D_0004_0006_0014 obj2 = new _0004_000B_000D_0004_0006_0014(_000A_000E_0006_0017_0009_0004, offset, num4 / num3);
			UIntPtr uIntPtr = UIntPtr.Zero;
			foreach (_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 item in list)
			{
				if (item.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0003_0003_0003_0002_0001_0002_0004_0003_0003_0002_0004_0004_0002_0004_0001_0002)
				{
					uIntPtr = item.Pointer;
				}
			}
			IEnumerator<_0006_0006_0003_0004_0006_0006_0003_0003_0001_0002> enumerator4 = obj2.GetEnumerator();
			try
			{
				while (enumerator4.MoveNext())
				{
					enumerator4.Current._0007_0005_0001_0001_0003_0001_0001_0007_0006_0001 = _000A_000E_0006_0017_0009_0004 + (ulong)uIntPtr;
				}
			}
			finally
			{
				if (1 == 0)
				{
					_ = 5;
				}
				enumerator4?.Dispose();
			}
			if (false)
			{
				_ = -1;
			}
			_0002_0005_0005_0005_0001_0002_0001_0002_0001_0001_0005_0004_0004_0002 = obj2;
		}

		public unsafe void _000D_0007_0016_000A_0004_0001()
		{
			_0006_000A_0004_000A_0009_0010 obj = _000B_000B_0002_0002_0002_0002_0009_0005;
			List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003> list = new List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003>();
			IEnumerator<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003> enumerator = obj._0001_0008_0002_0002_0001_0001_0005_0008_0007_0003.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 current = enumerator.Current;
					list.Add(current);
				}
			}
			finally
			{
				if (enumerator != null)
				{
					if (1 == 0)
					{
						_ = 0;
					}
					enumerator.Dispose();
				}
			}
			ulong num = 0uL;
			if (1 == 0)
			{
				_ = 4;
			}
			ulong num2 = 0uL;
			ulong num3 = 0uL;
			foreach (_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 item in list)
			{
				if (item.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0017_000E_0007_0010_0001_000A && num == 0L)
				{
					num = item.Value;
				}
				if (item.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0004_0006_0006_0002_0001_0002_0005_0002_0001_0005_0004_0006 && num2 == 0L)
				{
					num2 = item.Value;
				}
				if (item.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0002_0001_0002_0003_0004_0003_0002_0003_0004_0004_0001_0001_0001_0003_0003_0002 && num3 == 0L)
				{
					ulong value = item.Value;
					if (false)
					{
						_ = 8;
					}
					num3 = value;
				}
			}
			_0014_000F_0015_000F_0009_000C obj2 = new _0014_000F_0015_000F_0009_000C(_000A_000E_0006_0017_0009_0004, num, num2 / num3);
			ulong num4 = 0uL;
			using (List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (true)
				{
					if (false)
					{
						_ = 6;
					}
					if (1 == 0)
					{
						_ = 2;
					}
					if (enumerator2.MoveNext())
					{
						_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 current3 = enumerator2.Current;
						if (current3.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0008_0006_0002_0004_0005_0008_0002_0001 && num4 == 0L)
						{
							num4 = current3.Value;
						}
						continue;
					}
					break;
				}
			}
			ulong offset = 0uL;
			ulong num5 = 0uL;
			ulong num6 = 0uL;
			foreach (_0006_000A_0004_000A_0009_0010 item2 in _0018_000A_0015_0013_0002_000C)
			{
				if (item2.Offset == num4)
				{
					if (false)
					{
						_ = 0;
					}
					offset = item2.Offset;
					num5 = item2.Size;
					num6 = item2.EntrySize;
				}
			}
			_0014_000F_0015_000F_0009_000C obj3 = new _0014_000F_0015_000F_0009_000C(_000A_000E_0006_0017_0009_0004, offset, num5 / num6);
			foreach (_000D_0010_0005_0011_000D_000A item3 in obj2)
			{
				void** ptr = (void**)(_000B_0008_0002_0001_000C_000B + item3.Offset);
				IntPtr intPtr = IntPtr.Zero;
				if (item3._0007_0001_0007_0009_0006_0004_0007_0008())
				{
					intPtr = _000E_001B_001D_0015_0010_0006(item3);
				}
				if (item3.Type._0004_000B_0008_000A_000B_000D_000E_0004())
				{
					continue;
				}
				if (item3.Type._0004_0003_0004_0002_0001_0003_0003_0001_0004_0002_0004_0003_0002_0002())
				{
					*ptr = _000B_0008_0002_0001_000C_000B + item3.Addend;
					continue;
				}
				if (item3.Type._0010_0002_0007_000A_000D_0011_0005_0003() || item3.Type._0009_0007_0001_0002_0014_0007() || item3.Type._0002_0009_0009_0008_000E_000A_0011_0003())
				{
					*ptr = (void*)((ulong)(long)intPtr + item3.Addend);
					continue;
				}
				if (item3.Type._0001_000C_0009_000E_000D_0003_0009_0003())
				{
					ushort* ptr2 = (ushort*)ptr;
					*ptr2 = (ushort)((ulong)(long)intPtr + item3.Addend);
					continue;
				}
				if (item3.Type._0008_0018_000D_0001_0016_0005())
				{
					*ptr = (void*)((ulong)(long)intPtr + item3.Addend);
					continue;
				}
				if (item3.Type._0004_000D_000C_000E_0007_0006_0003_0003())
				{
					_0006_0006_0003_0004_0006_0006_0003_0003_0001_0002 obj4 = SymbolArray[item3.Symbol];
					if (false)
					{
						_ = 3;
					}
					_0006_0006_0003_0004_0006_0006_0003_0003_0001_0002 obj5 = obj4;
					*ptr = (void*)obj5.Value;
					continue;
				}
				throw new NotImplementedException($"Unimplemented relocation type: {item3.Type}");
			}
			if (1 == 0)
			{
				_ = -1;
			}
			foreach (_000D_0010_0005_0011_000D_000A item4 in obj3)
			{
				void** ptr3 = (void**)(_000B_0008_0002_0001_000C_000B + item4.Offset);
				IntPtr intPtr2 = IntPtr.Zero;
				if (item4._0007_0001_0007_0009_0006_0004_0007_0008())
				{
					intPtr2 = _000E_001B_001D_0015_0010_0006(item4);
				}
				if (item4.Type._0004_000B_0008_000A_000B_000D_000E_0004())
				{
					continue;
				}
				if (item4.Type._0004_0003_0004_0002_0001_0003_0003_0001_0004_0002_0004_0003_0002_0002())
				{
					*ptr3 = _000B_0008_0002_0001_000C_000B + item4.Addend;
					continue;
				}
				if (item4.Type._0010_0002_0007_000A_000D_0011_0005_0003() || item4.Type._0009_0007_0001_0002_0014_0007() || item4.Type._0002_0009_0009_0008_000E_000A_0011_0003())
				{
					*ptr3 = (void*)((ulong)(long)intPtr2 + item4.Addend);
					continue;
				}
				if (item4.Type._0001_000C_0009_000E_000D_0003_0009_0003())
				{
					ushort* ptr4 = (ushort*)ptr3;
					*ptr4 = (ushort)((ulong)(long)intPtr2 + item4.Addend);
					continue;
				}
				if (item4.Type._0008_0018_000D_0001_0016_0005())
				{
					*ptr3 = (void*)((ulong)(long)intPtr2 + item4.Addend);
					continue;
				}
				if (item4.Type._0004_000D_000C_000E_0007_0006_0003_0003())
				{
					_0004_000B_000D_0004_0006_0014 symbolArray = SymbolArray;
					if (1 == 0)
					{
						_ = 1;
					}
					_0006_0006_0003_0004_0006_0006_0003_0003_0001_0002 obj6 = symbolArray[item4.Symbol];
					*ptr3 = (void*)obj6.Value;
					continue;
				}
				throw new NotImplementedException($"Unimplemented relocation type: {item4.Type}");
			}
		}

		private unsafe IntPtr _000E_001B_001D_0015_0010_0006(_000D_0010_0005_0011_000D_000A _0005_0008_0018_001B_000C_0016)
		{
			_0006_0006_0003_0004_0006_0006_0003_0003_0001_0002 obj = SymbolArray[_0005_0008_0018_001B_000C_0016.Symbol];
			if (obj.Value != 0L)
			{
				return (IntPtr)(void*)(_000B_0008_0002_0001_000C_000B + obj.Value);
			}
			IntPtr result;
			if (obj.Binding != _0009_000C_000D_0019_001A_001C._0004_0008_0005_000D_0008_0004_0007_0003)
			{
				Dictionary<string, IntPtr>.Enumerator enumerator = _dependencyHandles.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						if (false)
						{
							_ = 6;
						}
						IntPtr intPtr = _0005_0004_0002_000C_000A_0007(enumerator.Current.Value, obj._0002_0001_0003_0003_0002_0003_0004_0003_0003_0003_0002_0004_0004_0001(StringTable));
						if (intPtr == IntPtr.Zero)
						{
							continue;
						}
						if (false)
						{
							_ = -1;
						}
						if (false)
						{
							_ = 5;
						}
						result = intPtr;
						goto IL_00ee;
					}
				}
				finally
				{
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
						_ = 6;
					}
					if (1 == 0)
					{
						_ = -1;
					}
					((IDisposable)enumerator).Dispose();
				}
			}
			return IntPtr.Zero;
			IL_00ee:
			if (1 == 0)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			return result;
		}

		public unsafe void _000E_0004_0004_000C_0005_0002_0001_0006()
		{
			if (false)
			{
				_ = 3;
			}
			List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003> list = new List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003>();
			IEnumerator<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003> enumerator = _000B_000B_0002_0002_0002_0002_0009_0005._0001_0008_0002_0002_0001_0001_0005_0008_0007_0003.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 current = enumerator.Current;
					if (1 == 0)
					{
						_ = 0;
					}
					_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 item = current;
					if (false)
					{
						_ = 3;
					}
					list.Add(item);
				}
			}
			finally
			{
				if (false)
				{
					_ = 3;
				}
				if (false)
				{
					_ = 0;
				}
				if (enumerator != null)
				{
					if (false)
					{
						_ = 7;
					}
					enumerator.Dispose();
				}
			}
			ulong num = 0uL;
			ulong num2 = 0uL;
			ulong num3 = 0uL;
			List<_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003>.Enumerator enumerator2 = list.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					_0006_0008_0009_0009_0009_0009_0006_0004_0007_0003 current2 = enumerator2.Current;
					if (1 == 0)
					{
						_ = 4;
					}
					if (current2.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0009_0011_0006_001A_0006_0018)
					{
						num = current2.Value;
					}
					if (current2.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0001_0009_0003_0003_0008_000B_000B_0001)
					{
						num2 = current2.Value;
					}
					if (current2.Tag == _0007_0002_0006_0009_0007_0003_0002_0006_0005_0005._0006_0004_0005_0002_0005_0003_0003_0006_0001_0003)
					{
						num3 = current2.Value / (ulong)sizeof(IntPtr);
					}
				}
			}
			finally
			{
				if (false)
				{
					_ = 8;
				}
				((IDisposable)enumerator2).Dispose();
			}
			if (1 == 0)
			{
				_ = 5;
			}
			Marshal.GetDelegateForFunctionPointer((IntPtr)(void*)(_000B_0008_0002_0001_000C_000B + num), Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0006_0006_0003_0007_0004_0002_0003_0006_0006_0005).TypeHandle));
			IntPtr[] array = new IntPtr[num3];
			Marshal.Copy((IntPtr)(void*)(_000B_0008_0002_0001_000C_000B + num2), array, 0, (int)num3);
			IntPtr[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				((_0006_0006_0003_0007_0004_0002_0003_0006_0006_0005)Marshal.GetDelegateForFunctionPointer(array2[i], Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0006_0006_0003_0007_0004_0002_0003_0006_0006_0005).TypeHandle)))(0, null, null);
			}
		}

		public unsafe void _0005_0005_0002_0002_0003_0005_0006_0004_0001_0002_0001_0003(List<KeyValuePair<string, IntPtr>> _0004_0004_000D_0003_0007_000D_0005_0002)
		{
			if (false)
			{
				_ = 2;
			}
			_0006_0003_0004_0005_0002_0006_0003_0006_0001_0001_0001_0004 stringTable = StringTable;
			if (false)
			{
				_ = 6;
			}
			if (false)
			{
				_ = 6;
			}
			IEnumerator<_0006_0006_0003_0004_0006_0006_0003_0003_0001_0002> enumerator = SymbolArray.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					_0006_0006_0003_0004_0006_0006_0003_0003_0001_0002 current = enumerator.Current;
					string text = current._0002_0001_0003_0003_0002_0003_0004_0003_0003_0003_0002_0004_0004_0001(stringTable);
					IntPtr intPtr = (IntPtr)(void*)(_000B_0008_0002_0001_000C_000B + current.Value);
					if (false)
					{
						_ = 8;
					}
					IntPtr value = intPtr;
					if (false)
					{
						_ = 4;
					}
					if (((string)(object)text).Length > 0)
					{
						_0004_0004_000D_0003_0007_000D_0005_0002.Add(new KeyValuePair<string, IntPtr>(text, value));
					}
				}
			}
			finally
			{
				if (false)
				{
					_ = 8;
				}
				enumerator?.Dispose();
			}
		}

		public unsafe IntPtr _0016_0012_0014_0010_000E_000D(string _000A_0016_000D_0013_0004_000E)
		{
			if (false)
			{
				_ = 3;
			}
			_0006_0003_0004_0005_0002_0006_0003_0006_0001_0001_0001_0004 stringTable = StringTable;
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			_0006_0003_0004_0005_0002_0006_0003_0006_0001_0001_0001_0004 obj = stringTable;
			IntPtr result;
			foreach (_0006_0006_0003_0004_0006_0006_0003_0003_0001_0002 item in SymbolArray)
			{
				if (1 == 0)
				{
					_ = 8;
				}
				if (1 == 0)
				{
					_ = 2;
				}
				_0006_0006_0003_0004_0006_0006_0003_0003_0001_0002 obj2 = item;
				if (1 == 0)
				{
					_ = 7;
				}
				if (!((string)(object)obj2._0002_0001_0003_0003_0002_0003_0004_0003_0003_0003_0002_0004_0004_0001(obj)).Equals(_000A_0016_000D_0013_0004_000E))
				{
					continue;
				}
				result = (IntPtr)(void*)(_000B_0008_0002_0001_000C_000B + obj2.Value);
				goto IL_00a3;
			}
			return IntPtr.Zero;
			IL_00a3:
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 3;
			}
			return result;
		}

		public unsafe IntPtr _0005_0001_0003_0005_0003_0004_0007_0007_0007_0001_0001_0002()
		{
			if (1 == 0)
			{
				_ = 6;
			}
			IntPtr result = (IntPtr)(void*)_000B_0008_0002_0001_000C_000B;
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
				_ = 1;
			}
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
				_ = 6;
			}
			return result;
		}

		public ulong _0007_0009_0008_0008_0003_0006_000A_0005()
		{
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
				_ = 3;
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
				_ = 5;
			}
			ulong result = _000A_0003_000E_000A_0003_0013_0002_0002;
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
				_ = 8;
			}
			return result;
		}

		public unsafe void _0006_000D_0007_0014_0019_0006()
		{
			if (false)
			{
				_ = 1;
			}
			_0006_000B_0008_000A_0004_0007_0009_0006((IntPtr)(void*)_000B_0008_0002_0001_000C_000B, _000A_0003_000E_000A_0003_0013_0002_0002, _0005_0003_0003_001E_0011_0003._0017_000A_000F_000D_0013_0018, _0003_0001_0008_0007_0003_0007_0001_0003_0007_0004._000D_000B_0002_000F_000B_0005_0001_000C | _0003_0001_0008_0007_0003_0007_0001_0003_0007_0004._0009_0005_0007_0006_0004_000B_000C_0004);
		}

		private static void _000A_0006_0003_0007_0004_0001_0008_000A(bool _0005_0008_000D_0003_0009_000B_000B_0001)
		{
			if (!_0005_0008_000D_0003_0009_000B_000B_0001)
			{
				InvalidOperationException ex = new InvalidOperationException("Invalid ELF header");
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
				if (1 == 0)
				{
					_ = 4;
				}
				if (1 == 0)
				{
					_ = 8;
				}
				throw ex;
			}
		}

		static _0009_0001_0011_000F_0011_000C_000B_0002()
		{
			if (1 == 0)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			byte[] array = new byte[4];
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
				_ = 2;
			}
			if (false)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			RuntimeHelpers.InitializeArray((Array)(object)array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			MagicSymbol = (byte[])(object)array;
		}
	}
	public class _000C_0004_0002_0003_000A_000A_0006_0007 : _001A_0011_0010_0007_0009_0012
	{
		private sbyte _0003_0002_0004_0002_0004_0004_0003_0004_0004_0001_0002_0002_0004_0004;

		public sbyte Delta
		{
			get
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
					_ = 3;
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
					_ = 3;
				}
				sbyte result = _0003_0002_0004_0002_0004_0004_0003_0004_0004_0001_0002_0002_0004_0004;
				if (false)
				{
					_ = 2;
				}
				return result;
			}
		}

		public int TargetOffset
		{
			get
			{
				int num = _0001_0006_0002_0005_0005_0005_0004_0002_0004_0002_0002_0006 + _0003_0002_0004_0002_0004_0004_0003_0004_0004_0001_0002_0002_0004_0004;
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
				if (false)
				{
					_ = 5;
				}
				int num2 = num + 1;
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
				if (false)
				{
					_ = -1;
				}
				if (1 == 0)
				{
					_ = 2;
				}
				return num2 + 1;
			}
		}

		public _000C_0004_0002_0003_000A_000A_0006_0007(int offset, OpCode opCode, sbyte delta)
		{
			if (false)
			{
				_ = 7;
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
				_ = 1;
			}
			base._002Ector(offset, opCode);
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
			if (1 == 0)
			{
				_ = 7;
			}
			_0003_0002_0004_0002_0004_0004_0003_0004_0004_0001_0002_0002_0004_0004 = delta;
		}

		public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
		{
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
				_ = 6;
			}
			vistor.VisitShortInlineBrTargetInstruction(this);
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
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 8;
			}
		}
	}
	public class _0009_0003_0006_0003_0002_0005_0006_0003 : _001A_0011_0010_0007_0009_0012
	{
		private int _0003_0007_0005_0007_0003_0004_0005_0006_0003_0004;

		public int Int32
		{
			get
			{
				if (1 == 0)
				{
					_ = 3;
				}
				if (1 == 0)
				{
					_ = 5;
				}
				if (1 == 0)
				{
					_ = 3;
				}
				if (1 == 0)
				{
					_ = 7;
				}
				int result = _0003_0007_0005_0007_0003_0004_0005_0006_0003_0004;
				if (1 == 0)
				{
					_ = 6;
				}
				return result;
			}
		}

		public _0009_0003_0006_0003_0002_0005_0006_0003(int offset, OpCode opCode, int value)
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
				_ = 3;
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
			if (false)
			{
				_ = 4;
			}
			base._002Ector(offset, opCode);
			_0003_0007_0005_0007_0003_0004_0005_0006_0003_0004 = value;
		}

		public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
		{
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
				_ = 8;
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
				_ = 5;
			}
			if (false)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			vistor.VisitInlineIInstruction(this);
		}
	}
	public class _000B_0008_0008_0007_0002_0004_0008_0004 : _001A_0011_0010_0007_0009_0012
	{
		private _0010_0011_0001_000A_000C_001A _0011_0008_0012_0012_0007_000F;

		private int _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;

		private MemberInfo _0011_0002_0002_0002_0014_0015;

		public MemberInfo Member
		{
			get
			{
				MemberInfo memberInfo = _0011_0002_0002_0002_0014_0015;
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
					_ = 2;
				}
				if (memberInfo == null)
				{
					MemberInfo memberInfo2 = _0011_0008_0012_0012_0007_000F.AsMember(Token);
					if (1 == 0)
					{
						_ = 7;
					}
					_0011_0002_0002_0002_0014_0015 = memberInfo2;
				}
				if (1 == 0)
				{
					_ = 2;
				}
				if (1 == 0)
				{
					_ = 6;
				}
				MemberInfo result = _0011_0002_0002_0002_0014_0015;
				if (false)
				{
					_ = 6;
				}
				return result;
			}
		}

		public int Token
		{
			get
			{
				if (false)
				{
					_ = 7;
				}
				int result = _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;
				if (1 == 0)
				{
					_ = 7;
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
				if (1 == 0)
				{
					_ = 1;
				}
				if (1 == 0)
				{
					_ = 2;
				}
				return result;
			}
		}

		public _000B_0008_0008_0007_0002_0004_0008_0004(int offset, OpCode opCode, int token, _0010_0011_0001_000A_000C_001A resolver)
		{
			if (false)
			{
				_ = 6;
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
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			if (false)
			{
				_ = -1;
			}
			_0011_0008_0012_0012_0007_000F = resolver;
			_0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004 = token;
			if (1 == 0)
			{
				_ = 1;
			}
		}

		public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
		{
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
				_ = 8;
			}
			if (false)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			vistor.VisitInlineTokInstruction(this);
		}
	}
	public class _000B_0006_000D_0006_0009_0001_0004_0003
	{
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate IntPtr _000A_0003_000E_0009_0005_0007_0009_0008(string name);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate IntPtr _0008_0002_000C_0012_0011_0003(IntPtr image, string name);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate IntPtr _000A_001C_0003_0018_0011_0005(_0010_000D_000C_0017_0009_0013 loader, IntPtr pfile);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate void _0003_0015_000E_0014_0012_000D(IntPtr image);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate int _0006_0006_0002_0002_0005_0002_0002_0003_0001_0006_0004_0002(IntPtr code, int size, [MarshalAs(UnmanagedType.LPArray)] byte[] input, int input_size, [MarshalAs(UnmanagedType.LPArray)] byte[] output, ref int output_size, int type);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate IntPtr _0001_0016_0013_0005_0010_0007(IntPtr dst, IntPtr src, int size);

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct _000D_0014_0014_0013_0007_0008
		{
			public IntPtr message;

			public IntPtr zero0;

			public _000A_0003_000E_0009_0005_0007_0009_0008 _0012_000F_0012_0007_0003_000E_000C_0002;

			public _0008_0002_000C_0012_0011_0003 _0001_0009_0011_0004_0005_0002;

			public IntPtr execute;

			public _0001_0016_0013_0005_0010_0007 _000D_000B_0006_000B_0001_000D;

			public IntPtr zero1;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct _0011_000E_0014_000E_0003_0002
		{
			public int _000D_000C_0006_000F_0004_000A_0002_000A;

			public uint _0001_0003_0004_0004_0003_0002_0005_0001_0004_0004;

			public _000D_0014_0014_0013_0007_0008 _000B_0006_000C_0018_000D_000B;
		}

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Ansi)]
		public delegate int _0003_001C_000E_0007_0012_000F(ref _0011_000E_0014_000E_0003_0002 plugin, IntPtr options);

		private static int _0002_0003_0004_0002_0004_0001_0002_0004_0002_0001_0001_0003_0004_0002 = 32;

		private static int _0001_0001_0005_0003_0005_0005_0004_0005_0001_0002_0005_0004;

		private static int _001C_0002_0006_0011;

		private static int _0010_0013_000D_0010_0007_000A;

		public static IntPtr imagebase;

		public static bool _0002_0005_0004_000A_0007_000D_0003_000A;

		private static int _000D_000F_000D_000E_000B_000F_0009_0002;

		private static int _000F_0004_000C_0009_0006_000D;

		public static byte[] g_loader_context;

		public static _0010_000D_000C_0017_0009_0013 _0008_0001_0005_000A_000C_0001_000C_0007;

		public static _0011_000E_0014_000E_0003_0002 _0004_0007_0006_0001_000D_0006_000B_0008;

		private static List<_0005_0008_0001_0005_0009_0009_0009_0003> g_module;

		public static byte[] vb_key;

		private static void _0018_0004_0017_0009_0009_0014(int _000B_0006_0008_0004_0009_000C)
		{
			if (1 == 0)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 6;
			}
			if (false)
			{
				_ = -1;
			}
			Environment.Exit(_000B_0006_0008_0004_0009_000C);
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			Environment.FailFast($"{(int)_000B_0006_0008_0004_0009_000C:X}");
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
				_ = 7;
			}
		}

		public static IntPtr _0007_0004_0007_0005_0007_0007_0005_0004(int _0001_0004_0006_0003_0001_0002_0004_0003_0004_0006)
		{
			if (false)
			{
				_ = 4;
			}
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
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			IntPtr result = Marshal.AllocHGlobal(_0001_0004_0006_0003_0001_0002_0004_0003_0004_0006);
			if (1 == 0)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 5;
			}
			return result;
		}

		public static IntPtr _0004_0003_0002_0004_0002_0002_0003_0001_0001_0001_0004_0003_0004_0002_0004_0002(IntPtr _0002_0008_0009_0002_0012_0005, IntPtr _000C_0018_0014_000B_0011_0012, int _0001_0004_0006_0003_0001_0002_0004_0003_0004_0006)
		{
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 6;
			}
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004 obj = default(_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004);
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0007_0004_0004_0004_0005_0006_0001_0007_0001_0007(ref obj, _0008_0001_0005_000A_000C_0001_000C_0007.key, 16);
			byte[] _000C_000D_0014_0005_0012_000F = (byte[])(object)new byte[_0001_0004_0006_0003_0001_0002_0004_0003_0004_0006];
			Marshal.Copy(_000C_0018_0014_000B_0011_0012, _000C_000D_0014_0005_0012_000F, 0, _0001_0004_0006_0003_0001_0002_0004_0003_0004_0006);
			if (false)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 8;
			}
			byte[] array = _000C_000D_0014_0005_0012_000F;
			if (1 == 0)
			{
				_ = 4;
			}
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0005_0003_0003_0005_0003_0003_0005_0007_0007_0001(ref obj, array, ref _000C_000D_0014_0005_0012_000F, _0001_0004_0006_0003_0001_0002_0004_0003_0004_0006);
			if (1 == 0)
			{
				_ = 7;
			}
			Marshal.Copy(_000C_000D_0014_0005_0012_000F, 0, _0002_0008_0009_0002_0012_0005, _0001_0004_0006_0003_0001_0002_0004_0003_0004_0006);
			if (1 == 0)
			{
				_ = 6;
			}
			return _0002_0008_0009_0002_0012_0005;
		}

		public static void _0005_0007_0006_0006_0006_000A_0003_0005(IntPtr _0015_0004_0009_0015_000E_0016)
		{
			if (false)
			{
				_ = -1;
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
				_ = 0;
			}
			Marshal.FreeHGlobal(_0015_0004_0009_0015_000E_0016);
			if (1 == 0)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 4;
			}
		}

		private static IntPtr _0001_0009_0011_0004_0005_0002(IntPtr _000C_001C_0015_0010_001D_001F, string _000A_0016_000D_0013_0004_000E)
		{
			if (_000D_000F_000D_000E_000B_000F_0009_0002 == _0001_0001_0005_0003_0005_0005_0004_0005_0001_0002_0005_0004 || _000D_000F_000D_000E_000B_000F_0009_0002 == _0002_0003_0004_0002_0004_0001_0002_0004_0002_0001_0001_0003_0004_0002)
			{
				return _0001_0011_0004_0002_0001_0010._0001_0009_0011_0004_0005_0002(_000C_001C_0015_0010_001D_001F, _000A_0016_000D_0013_0004_000E);
			}
			return _0017_0011_000A_0016_0004_0007._0001_0009_0011_0004_0005_0002(_000C_001C_0015_0010_001D_001F, _000A_0016_000D_0013_0004_000E);
		}

		public static IntPtr _0012_000F_0012_0007_0003_000E_000C_0002(string _000A_0016_000D_0013_0004_000E)
		{
			if (1 == 0)
			{
				_ = 5;
			}
			if (string.IsNullOrEmpty(_000A_0016_000D_0013_0004_000E))
			{
				IntPtr result = imagebase;
				if (1 == 0)
				{
					_ = 5;
				}
				return result;
			}
			List<_0005_0008_0001_0005_0009_0009_0009_0003>.Enumerator enumerator = g_module.GetEnumerator();
			IntPtr result2;
			try
			{
				while (enumerator.MoveNext())
				{
					_0005_0008_0001_0005_0009_0009_0009_0003 current = enumerator.Current;
					int i = 0;
					byte[] array = (byte[])(object)new byte[12];
					for (; i < 12; i++)
					{
						if (false)
						{
							_ = 0;
						}
						array[i] = (byte)((current.name[i] - 1) ^ current.key[i]);
						byte num = array[i];
						if (false)
						{
							_ = 2;
						}
						if (num == 0)
						{
							break;
						}
					}
					string @string = Encoding.ASCII.GetString(array, 0, i);
					if (!(_000A_0016_000D_0013_0004_000E == @string))
					{
						continue;
					}
					result2 = (IntPtr)(long)current._000C_001C_0015_0010_001D_001F;
					goto IL_00e4;
				}
			}
			finally
			{
				if (1 == 0)
				{
					_ = 4;
				}
				((IDisposable)enumerator).Dispose();
				if (false)
				{
					_ = 1;
				}
			}
			return IntPtr.Zero;
			IL_00e4:
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 4;
			}
			return result2;
		}

		public static int _0002_000C_0009_000C_0009_0005_0003_0008(object[] _0004_000D_000C_0004_0001_0008_000B_0008, int _0013_000B_0006_0013_000E_000B, int _000D_000C_0006_000F_0004_000A_0002_000A, int _0013_000A_000D_0003_0009_0012)
		{
			IntPtr intPtr = imagebase;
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
				_ = 2;
			}
			IntPtr code = _0001_001B_0008_0010_0011_0007._0001_0007_0007_0001_0006_0002_0005_0006_0005_0004(intPtr, (uint)_0013_000B_0006_0013_000E_000B);
			byte[] array = _0001_001B_0008_0010_0011_0007._000D_000F_000D_000C_0009_000C_0011_0005(_0004_000D_000C_0004_0001_0008_000B_0008);
			if (false)
			{
				_ = 8;
			}
			byte[] array2 = array;
			byte[] array3 = (byte[])(object)new byte[array2.Length];
			int output_size = array2.Length;
			((_0006_0006_0002_0002_0005_0002_0002_0003_0001_0006_0004_0002)Marshal.GetDelegateForFunctionPointer(_0004_0007_0006_0001_000D_0006_000B_0008._000B_0006_000C_0018_000D_000B.execute, Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0006_0006_0002_0002_0005_0002_0002_0003_0001_0006_0004_0002).TypeHandle)))(code, _000D_000C_0006_000F_0004_000A_0002_000A, array2, output_size, array3, ref output_size, _0013_000A_000D_0003_0009_0012);
			if (1 == 0)
			{
				_ = 6;
			}
			object[] array4 = _0001_001B_0008_0010_0011_0007._0008_0009_0009_0009_0002_0001_0001_0008_0002_0002(array3);
			for (int i = 0; i < array4.Length; i++)
			{
				_0004_000D_000C_0004_0001_0008_000B_0008[i] = array4[i];
				if (1 == 0)
				{
					_ = 0;
				}
				if (false)
				{
					_ = 1;
				}
			}
			return 0;
		}

		public static int _000D_000B_0006_000B_0001_000D(byte[] _0002_0008_0009_0002_0012_0005, byte[] _000C_0018_0014_000B_0011_0012)
		{
			IntPtr intPtr = (nint)_000C_0018_0014_000B_0011_0012.LongLength;
			if (false)
			{
				_ = 6;
			}
			int num = (int)(nint)intPtr;
			IntPtr intPtr2 = Marshal.AllocHGlobal(num);
			Marshal.Copy(_000C_0018_0014_000B_0011_0012, 0, intPtr2, num);
			if (1 == 0)
			{
				_ = 8;
			}
			_0001_0016_0013_0005_0010_0007 obj = _0004_0007_0006_0001_000D_0006_000B_0008._000B_0006_000C_0018_000D_000B._000D_000B_0006_000B_0001_000D;
			if (1 == 0)
			{
				_ = 5;
			}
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
				_ = 1;
			}
			obj(intPtr2, intPtr2, num);
			if (1 == 0)
			{
				_ = 0;
			}
			Marshal.Copy(intPtr2, _0002_0008_0009_0002_0012_0005, 0, num);
			if (false)
			{
				_ = 4;
			}
			Marshal.FreeHGlobal(intPtr2);
			return 0;
		}

		public static IntPtr _0016_0010_000E_0015_0007_0014(IntPtr _0002_0008_0009_0002_0012_0005, IntPtr _000C_0018_0014_000B_0011_0012, int _000D_000C_0006_000F_0004_000A_0002_000A)
		{
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004 obj = default(_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004);
			byte[] array = (byte[])(object)new byte[32];
			if (1 == 0)
			{
				_ = 2;
			}
			int num = 0;
			while (true)
			{
				int num2 = num;
				if (false)
				{
					_ = 1;
				}
				if (num2 >= 32)
				{
					break;
				}
				int num3 = num;
				if (false)
				{
					_ = 0;
				}
				array[num3] = (byte)((vb_key[num] ^ 0x3C) - 195);
				if (false)
				{
					_ = 5;
				}
				num++;
			}
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0007_0004_0004_0004_0005_0006_0001_0007_0001_0007(ref obj, array, 32);
			byte[] _000C_000D_0014_0005_0012_000F = (byte[])(object)new byte[_000D_000C_0006_000F_0004_000A_0002_000A];
			Marshal.Copy(_000C_0018_0014_000B_0011_0012, _000C_000D_0014_0005_0012_000F, 0, _000D_000C_0006_000F_0004_000A_0002_000A);
			byte[] array2 = _000C_000D_0014_0005_0012_000F;
			if (1 == 0)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 1;
			}
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0005_0003_0003_0005_0003_0003_0005_0007_0007_0001(ref obj, array2, ref _000C_000D_0014_0005_0012_000F, _000D_000C_0006_000F_0004_000A_0002_000A);
			byte[] source = _000C_000D_0014_0005_0012_000F;
			if (false)
			{
				_ = 1;
			}
			Marshal.Copy(source, 0, _0002_0008_0009_0002_0012_0005, _000D_000C_0006_000F_0004_000A_0002_000A);
			return _0002_0008_0009_0002_0012_0005;
		}

		public static void _0005_0008_0001_000F_000B_0006_0011_0002(_0010_000D_000C_0017_0009_0013 _0006_000B_0007_0003_000E_0009_0004_0003)
		{
			if (1 == 0)
			{
				_ = 3;
			}
			object structure = _0004_0007_0006_0001_000D_0006_000B_0008;
			if (1 == 0)
			{
				_ = -1;
			}
			_0004_0007_0006_0001_000D_0006_000B_0008._000D_000C_0006_000F_0004_000A_0002_000A = Marshal.SizeOf(structure);
			if (false)
			{
				_ = 2;
			}
			_0004_0007_0006_0001_000D_0006_000B_0008._0001_0003_0004_0004_0003_0002_0005_0001_0004_0004 = _0006_000B_0007_0003_000E_0009_0004_0003._0001_0003_0004_0004_0003_0002_0005_0001_0004_0004;
			_0004_0007_0006_0001_000D_0006_000B_0008._000B_0006_000C_0018_000D_000B.message = IntPtr.Zero;
			_0004_0007_0006_0001_000D_0006_000B_0008._000B_0006_000C_0018_000D_000B._0012_000F_0012_0007_0003_000E_000C_0002 = _0012_000F_0012_0007_0003_000E_000C_0002;
			ref _000D_0014_0014_0013_0007_0008 reference = ref _0004_0007_0006_0001_000D_0006_000B_0008._000B_0006_000C_0018_000D_000B;
			_0008_0002_000C_0012_0011_0003 obj = _0001_0009_0011_0004_0005_0002;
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
			reference._0001_0009_0011_0004_0005_0002 = obj;
			if (false)
			{
				_ = 5;
			}
			ref _000D_0014_0014_0013_0007_0008 reference2 = ref _0004_0007_0006_0001_000D_0006_000B_0008._000B_0006_000C_0018_000D_000B;
			_0001_0016_0013_0005_0010_0007 obj2 = _0016_0010_000E_0015_0007_0014;
			if (1 == 0)
			{
				_ = -1;
			}
			if (false)
			{
				_ = 5;
			}
			reference2._000D_000B_0006_000B_0001_000D = obj2;
		}

		public static IntPtr _0004_0004_0009_000A_0003_000C_0009_0007(_0005_0008_0001_0005_0009_0009_0009_0003 _0003_0005_0003_0006_0007_0008_0003_0003, IntPtr _0016_000D_0004_0014_0013_0015)
		{
			IntPtr intPtr = _0016_000D_0004_0014_0013_0015;
			if (((uint)Marshal.ReadInt32(_0016_000D_0004_0014_0013_0015, 4) & (true ? 1u : 0u)) != 0)
			{
				int num = Marshal.ReadInt32(_0016_000D_0004_0014_0013_0015, 0);
				IntPtr intPtr2 = _0007_0004_0007_0005_0007_0007_0005_0004(num);
				IntPtr source = _0001_001B_0008_0010_0011_0007._0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(_0016_000D_0004_0014_0013_0015, 16u);
				IntPtr destination = _0001_001B_0008_0010_0011_0007._0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(intPtr2, 16u);
				int num2 = num - 16;
				if (1 == 0)
				{
					_ = 6;
				}
				if (false)
				{
					_ = 6;
				}
				int num3 = num2;
				_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004 obj = default(_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004);
				_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0007_0004_0004_0004_0005_0006_0001_0007_0001_0007(ref obj, _0003_0005_0003_0006_0007_0008_0003_0003.key, 16);
				byte[] _000C_000D_0014_0005_0012_000F = (byte[])(object)new byte[num3];
				Marshal.Copy(source, _000C_000D_0014_0005_0012_000F, 0, num3);
				_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0005_0003_0003_0005_0003_0003_0005_0007_0007_0001(ref obj, _000C_000D_0014_0005_0012_000F, ref _000C_000D_0014_0005_0012_000F, num3);
				if (1 == 0)
				{
					_ = 3;
				}
				Marshal.Copy(_000C_000D_0014_0005_0012_000F, 0, destination, num3);
				if (1 == 0)
				{
					_ = 3;
				}
				if (1 == 0)
				{
					_ = 4;
				}
				if (1 == 0)
				{
					_ = 7;
				}
				if (1 == 0)
				{
					_ = 4;
				}
				if (1 == 0)
				{
					_ = 6;
				}
				Marshal.WriteInt32(intPtr2, num);
				int val = Marshal.ReadInt32(_0016_000D_0004_0014_0013_0015, 8);
				Marshal.WriteInt32(intPtr2, 8, val);
				intPtr = intPtr2;
			}
			int num4 = Marshal.ReadInt32(intPtr, 8);
			if (num4 != 0)
			{
				for (int num5 = Marshal.ReadInt32(intPtr, num4); num5 != 0; num5 = Marshal.ReadInt32(intPtr, num4))
				{
					int num6 = Marshal.ReadInt32(intPtr, num5);
					IntPtr intPtr3 = _0001_001B_0008_0010_0011_0007._0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(intPtr, (uint)num6);
					_0001_001B_0008_0010_0011_0007._0013_000C_000A_0010_001D_0007(intPtr, num5, intPtr3);
					int num7 = num4;
					if (false)
					{
						_ = 6;
					}
					num4 = num7 + 4;
				}
			}
			return intPtr;
		}

		public static int _0009_0013_0006_0012_000E_0008(ref _0005_0008_0001_0005_0009_0009_0009_0003 _0003_0005_0003_0006_0007_0008_0003_0003)
		{
			if (_000D_000F_000D_000E_000B_000F_0009_0002 == _0001_0001_0005_0003_0005_0005_0004_0005_0001_0002_0005_0004 || _000D_000F_000D_000E_000B_000F_0009_0002 == _0002_0003_0004_0002_0004_0001_0002_0004_0002_0001_0001_0003_0004_0002)
			{
				_0010_000D_000C_0017_0009_0013 obj = _0008_0001_0005_000A_000C_0001_000C_0007;
				IntPtr intPtr = imagebase;
				if (1 == 0)
				{
					_ = 8;
				}
				IntPtr intPtr2 = _0001_0011_0004_0002_0001_0010._001C_0015_0004_0005_0013_0005(obj, _0001_001B_0008_0010_0011_0007._0001_0007_0007_0001_0006_0002_0005_0006_0005_0004(intPtr, (uint)_0003_0005_0003_0006_0007_0008_0003_0003._000C_001C_0015_0010_001D_001F));
				if (1 == 0)
				{
					_ = -1;
				}
				bool num = intPtr2 == IntPtr.Zero;
				if (1 == 0)
				{
					_ = 4;
				}
				if (num)
				{
					return 10;
				}
				if (false)
				{
					_ = 8;
				}
				if (1 == 0)
				{
					_ = 8;
				}
				_0003_0005_0003_0006_0007_0008_0003_0003._000C_001C_0015_0010_001D_001F = (ulong)(long)intPtr2;
			}
			else
			{
				_0010_000D_000C_0017_0009_0013 obj2 = _0008_0001_0005_000A_000C_0001_000C_0007;
				IntPtr intPtr3 = imagebase;
				ulong num2 = _0003_0005_0003_0006_0007_0008_0003_0003._000C_001C_0015_0010_001D_001F;
				if (false)
				{
					_ = 1;
				}
				if (false)
				{
					_ = 8;
				}
				IntPtr intPtr4 = _0001_001B_0008_0010_0011_0007._0001_0007_0007_0001_0006_0002_0005_0006_0005_0004(intPtr3, (uint)num2);
				if (false)
				{
					_ = 4;
				}
				IntPtr intPtr5 = _0017_0011_000A_0016_0004_0007._001C_0015_0004_0005_0013_0005(obj2, intPtr4);
				if (intPtr5 == IntPtr.Zero)
				{
					return 10;
				}
				_0003_0005_0003_0006_0007_0008_0003_0003._000C_001C_0015_0010_001D_001F = (ulong)(long)intPtr5;
			}
			return 0;
		}

		public static void _0005_0011_0005_000D_0006_000D(IntPtr _000C_001C_0015_0010_001D_001F, int _000D_000F_000D_000E_000B_000F_0009_0002)
		{
			if (false)
			{
				_ = 1;
			}
			if (_000D_000F_000D_000E_000B_000F_0009_0002 != _0001_0001_0005_0003_0005_0005_0004_0005_0001_0002_0005_0004)
			{
				if (1 == 0)
				{
					_ = 1;
				}
				if (1 == 0)
				{
					_ = 8;
				}
				if (_000D_000F_000D_000E_000B_000F_0009_0002 != _0002_0003_0004_0002_0004_0001_0002_0004_0002_0001_0001_0003_0004_0002)
				{
					if (false)
					{
						_ = 6;
					}
					if (false)
					{
						_ = 0;
					}
					_0017_0011_000A_0016_0004_0007._0003_000B_0002_000B_0005_0003_0001_0006(_000C_001C_0015_0010_001D_001F);
					if (1 == 0)
					{
						_ = 4;
					}
					if (1 == 0)
					{
						_ = 8;
					}
					return;
				}
			}
			if (1 == 0)
			{
				_ = 3;
			}
			_0001_0011_0004_0002_0001_0010._0003_000B_0002_000B_0005_0003_0001_0006(_000C_001C_0015_0010_001D_001F);
		}

		public static IntPtr _0007_0007_0005_0004_0001_0004_0003_0002(IntPtr _000C_001C_0015_0010_001D_001F, string _000A_0016_000D_0013_0004_000E)
		{
			if (_000D_000F_000D_000E_000B_000F_0009_0002 == _0001_0001_0005_0003_0005_0005_0004_0005_0001_0002_0005_0004 || _000D_000F_000D_000E_000B_000F_0009_0002 == _0002_0003_0004_0002_0004_0001_0002_0004_0002_0001_0001_0003_0004_0002)
			{
				return _0001_0011_0004_0002_0001_0010._0001_0009_0011_0004_0005_0002(_000C_001C_0015_0010_001D_001F, _000A_0016_000D_0013_0004_000E);
			}
			return _0017_0011_000A_0016_0004_0007._0001_0009_0011_0004_0005_0002(_000C_001C_0015_0010_001D_001F, _000A_0016_000D_0013_0004_000E);
		}

		public static int _001F_0010_001A_001B_0018_000B(ref _0011_000E_0014_000E_0003_0002 _0006_0001_0013_000E_0005_0013)
		{
			int num = 0;
			IntPtr intPtr = _0001_001B_0008_0010_0011_0007._0001_0007_0007_0001_0006_0002_0005_0006_0005_0004(imagebase, _0008_0001_0005_000A_000C_0001_000C_0007._0003_0005_0003_0006_0007_0008_0003_0003);
			_000F_0004_000C_0009_0006_000D = Marshal.SizeOf(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(IntPtr).TypeHandle));
			if (_0002_0005_0004_000A_0007_000D_0003_000A)
			{
				if (_000F_0004_000C_0009_0006_000D == 4)
				{
					_000D_000F_000D_000E_000B_000F_0009_0002 = _0002_0003_0004_0002_0004_0001_0002_0004_0002_0001_0001_0003_0004_0002;
				}
				else if (_000F_0004_000C_0009_0006_000D == 8)
				{
					_000D_000F_000D_000E_000B_000F_0009_0002 = _0001_0001_0005_0003_0005_0005_0004_0005_0001_0002_0005_0004;
				}
			}
			else
			{
				int num2 = _000F_0004_000C_0009_0006_000D;
				if (false)
				{
					_ = 1;
				}
				if (num2 == 4)
				{
					_000D_000F_000D_000E_000B_000F_0009_0002 = _001C_0002_0006_0011;
				}
				else if (_000F_0004_000C_0009_0006_000D == 8)
				{
					_000D_000F_000D_000E_000B_000F_0009_0002 = _0010_0013_000D_0010_0007_000A;
				}
			}
			object obj = Marshal.PtrToStructure(intPtr, Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0005_0008_0001_0005_0009_0009_0009_0003).TypeHandle));
			if (1 == 0)
			{
				_ = 1;
			}
			_0005_0008_0001_0005_0009_0009_0009_0003 _0003_0005_0003_0006_0007_0008_0003_0003 = (_0005_0008_0001_0005_0009_0009_0009_0003)obj;
			bool flag = false;
			while (_0003_0005_0003_0006_0007_0008_0003_0003._000C_001C_0015_0010_001D_001F != 0L)
			{
				long num3 = _0003_0005_0003_0006_0007_0008_0003_0003._000D_000F_000D_000E_000B_000F_0009_0002;
				int num4 = _000D_000F_000D_000E_000B_000F_0009_0002;
				if (1 == 0)
				{
					_ = -1;
				}
				if (num3 == num4)
				{
					num = _0009_0013_0006_0012_000E_0008(ref _0003_0005_0003_0006_0007_0008_0003_0003);
					if (num != 0)
					{
						_0018_0004_0017_0009_0009_0014(num);
					}
					g_module.Add(_0003_0005_0003_0006_0007_0008_0003_0003);
					int i = 0;
					byte[] array = (byte[])(object)new byte[12];
					for (; i < 12; i++)
					{
						array[i] = (byte)((_0003_0005_0003_0006_0007_0008_0003_0003.name[i] - 1) ^ _0003_0005_0003_0006_0007_0008_0003_0003.key[i]);
						if (array[i] == 0)
						{
							break;
						}
					}
					Encoding aSCII = Encoding.ASCII;
					int count = i;
					if (false)
					{
						_ = 7;
					}
					aSCII.GetString(array, 0, count);
					IntPtr intPtr2 = _0007_0007_0005_0004_0001_0004_0003_0002((IntPtr)(long)_0003_0005_0003_0006_0007_0008_0003_0003._000C_001C_0015_0010_001D_001F, "vb_onload");
					bool num5 = intPtr2 != IntPtr.Zero;
					if (1 == 0)
					{
						_ = 5;
					}
					if (num5)
					{
						int num6 = 0;
						IntPtr options = IntPtr.Zero;
						if (_0003_0005_0003_0006_0007_0008_0003_0003._0008_0008_0005_000B_0003_0004_0002_0007 != 0L)
						{
							IntPtr intPtr3 = _0004_0004_0009_000A_0003_000C_0009_0007(_0003_0005_0003_0006_0007_0008_0003_0003, _0001_001B_0008_0010_0011_0007._0001_0007_0007_0001_0006_0002_0005_0006_0005_0004(imagebase, (uint)_0003_0005_0003_0006_0007_0008_0003_0003._0008_0008_0005_000B_0003_0004_0002_0007));
							if (intPtr3 != IntPtr.Zero)
							{
								options = _0001_001B_0008_0010_0011_0007._0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(intPtr3, 16u);
								num6 = Marshal.ReadInt32(intPtr3, 4);
							}
						}
						int num7 = ((_0003_001C_000E_0007_0012_000F)Marshal.GetDelegateForFunctionPointer(intPtr2, Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0003_001C_000E_0007_0012_000F).TypeHandle)))(ref _0006_0001_0013_000E_0005_0013, options);
						if (1 == 0)
						{
							_ = 1;
						}
						if (num7 != 0)
						{
							if (num7 == -86050082)
							{
								_0005_0011_0005_000D_0006_000D((IntPtr)(long)_0003_0005_0003_0006_0007_0008_0003_0003._000C_001C_0015_0010_001D_001F, _000D_000F_000D_000E_000B_000F_0009_0002);
								_0003_0005_0003_0006_0007_0008_0003_0003._000C_001C_0015_0010_001D_001F = 0uL;
							}
							else
							{
								if (((uint)num6 & 2u) != 0)
								{
									_0005_0011_0005_000D_0006_000D((IntPtr)(long)_0003_0005_0003_0006_0007_0008_0003_0003._000C_001C_0015_0010_001D_001F, _000D_000F_000D_000E_000B_000F_0009_0002);
									_0003_0005_0003_0006_0007_0008_0003_0003._000C_001C_0015_0010_001D_001F = 0uL;
									flag = true;
									break;
								}
								_0018_0004_0017_0009_0009_0014(12);
							}
						}
					}
				}
				intPtr = _0001_001B_0008_0010_0011_0007._0004_0002_0007_0002_0006_0003_0002_0002_0007_0002(intPtr, (uint)Marshal.SizeOf(_0003_0005_0003_0006_0007_0008_0003_0003));
				IntPtr ptr = intPtr;
				if (false)
				{
					_ = 0;
				}
				_0003_0005_0003_0006_0007_0008_0003_0003 = (_0005_0008_0001_0005_0009_0009_0009_0003)Marshal.PtrToStructure(ptr, Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_0005_0008_0001_0005_0009_0009_0009_0003).TypeHandle));
			}
			if (flag)
			{
				Exception ex = new Exception("The assembly refused to load");
				if (1 == 0)
				{
					_ = 4;
				}
				throw ex;
			}
			int num8 = _0008_0001_0005_000A_000C_0001_000C_0007.key.Length;
			IntPtr intPtr4 = Marshal.AllocHGlobal(num8);
			Marshal.Copy(_0008_0001_0005_000A_000C_0001_000C_0007.key, 0, intPtr4, num8);
			_0004_0007_0006_0001_000D_0006_000B_0008._000B_0006_000C_0018_000D_000B._000D_000B_0006_000B_0001_000D(intPtr4, intPtr4, num8);
			Marshal.Copy(intPtr4, _0008_0001_0005_000A_000C_0001_000C_0007.key, 0, num8);
			if (false)
			{
				_ = 4;
			}
			Marshal.FreeHGlobal(intPtr4);
			return num;
		}

		public static void _002E_002Ecctor()
		{
		}

		public static void _0008_0001_0001_0001_0006_0006_0004_0002()
		{
			throw new Exception("Runtime exception");
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static string _000A_000D_000C_0006_0006_000C_0005_000B(string _0005_0003_0007_0004_0005_0007_0005_0005_0006_0003)
		{
			throw new Exception("Runtime exception");
		}

		public static void _0016_0010_000E_0015_0007_0014(byte[] _0002_0008_0009_0002_0012_0005)
		{
			if (1 == 0)
			{
				_ = 1;
			}
			if (_0001_001B_0008_0010_0011_0007._0004_0004_0004_0001_0002_0002_0007_0004_0007_0007)
			{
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
					_ = 1;
				}
				if (false)
				{
					_ = 8;
				}
				_0002_0014_0010_0011_0014_0017(_0002_0008_0009_0002_0012_0005);
				return;
			}
			int num = _0002_0008_0009_0002_0012_0005.Length;
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			if (1 == 0)
			{
				_ = 8;
			}
			Marshal.Copy(_0002_0008_0009_0002_0012_0005, 0, intPtr, num);
			_0001_0016_0013_0005_0010_0007 obj = _0004_0007_0006_0001_000D_0006_000B_0008._000B_0006_000C_0018_000D_000B._000D_000B_0006_000B_0001_000D;
			if (false)
			{
				_ = 1;
			}
			obj(intPtr, intPtr, num);
			Marshal.Copy(intPtr, _0002_0008_0009_0002_0012_0005, 0, num);
			if (1 == 0)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 8;
			}
			Marshal.FreeHGlobal(intPtr);
		}

		public static void _0002_0014_0010_0011_0014_0017(byte[] _0002_0008_0009_0002_0012_0005)
		{
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004 obj = default(_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004);
			if (false)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			byte[] array = (byte[])(object)new byte[32];
			if (1 == 0)
			{
				_ = 4;
			}
			int num = 0;
			while (true)
			{
				if (1 == 0)
				{
					_ = 7;
				}
				if (false)
				{
					_ = 6;
				}
				if (num >= 32)
				{
					break;
				}
				int num2 = num;
				int num3 = vb_key[num] ^ 0x3C;
				if (1 == 0)
				{
					_ = 4;
				}
				array[num2] = (byte)(num3 - 195);
				int num4 = num;
				if (1 == 0)
				{
					_ = 1;
				}
				num = num4 + 1;
			}
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0007_0004_0004_0004_0005_0006_0001_0007_0001_0007(ref obj, array, 32);
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0005_0003_0003_0005_0003_0003_0005_0007_0007_0001(ref obj, _0002_0008_0009_0002_0012_0005, ref _0002_0008_0009_0002_0012_0005, _0002_0008_0009_0002_0012_0005.Length);
		}

		static _000B_0006_000D_0006_0009_0001_0004_0003()
		{
			if (1 == 0)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			_0001_0001_0005_0003_0005_0005_0004_0005_0001_0002_0005_0004 = 64;
			if (false)
			{
				_ = 0;
			}
			_001C_0002_0006_0011 = 256;
			_0010_0013_000D_0010_0007_000A = 512;
			_0002_0005_0004_000A_0007_000D_0003_000A = true;
			if (1 == 0)
			{
				_ = 3;
			}
			_000D_000F_000D_000E_000B_000F_0009_0002 = 0;
			_000F_0004_000C_0009_0006_000D = 0;
			byte[] array = new byte[48];
			if (false)
			{
				_ = 8;
			}
			RuntimeHelpers.InitializeArray((Array)(object)array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			g_loader_context = (byte[])(object)array;
			g_module = new List<_0005_0008_0001_0005_0009_0009_0009_0003>();
			byte[] array2 = new byte[32];
			if (false)
			{
				_ = 4;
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
				_ = 6;
			}
			RuntimeHelpers.InitializeArray((Array)(object)array2, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			vb_key = (byte[])(object)array2;
		}
	}
	public class _000B_0001_0004_000E_0009_0006_0003_0008 : _0010_0011_0001_000A_000C_001A
	{
		private Module _000A_0001_0010_000D_000B_0010;

		private MethodBase _0007_000F_000B_0016_0015_0008;

		private Type[] m_methodContext;

		private Type[] m_typeContext;

		public _000B_0001_0004_000E_0009_0006_0003_0008(MethodBase method)
		{
			_0007_000F_000B_0016_0015_0008 = method;
			_000A_0001_0010_000D_000B_0010 = method.Module;
			if (false)
			{
				_ = 0;
			}
			if (false)
			{
				_ = 7;
			}
			object methodContext;
			if (!(method is ConstructorInfo))
			{
				methodContext = method.GetGenericArguments();
				if (false)
				{
					_ = 7;
				}
				if (1 == 0)
				{
					_ = 1;
				}
			}
			else
			{
				if (1 == 0)
				{
					_ = 3;
				}
				if (false)
				{
					_ = 1;
				}
				methodContext = null;
			}
			m_methodContext = (Type[])methodContext;
			Type[] typeContext = ((method.DeclaringType == null) ? null : method.DeclaringType.GetGenericArguments());
			if (1 == 0)
			{
				_ = 3;
			}
			if (false)
			{
				_ = 6;
			}
			m_typeContext = typeContext;
		}

		public MethodBase AsMethod(int token)
		{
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
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			Module module = _000A_0001_0010_000D_000B_0010;
			if (false)
			{
				_ = 0;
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
				_ = 0;
			}
			Type[] typeContext = m_typeContext;
			if (false)
			{
				_ = 1;
			}
			return module.ResolveMethod(token, typeContext, m_methodContext);
		}

		public FieldInfo AsField(int token)
		{
			Module module = _000A_0001_0010_000D_000B_0010;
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
				_ = 0;
			}
			Type[] typeContext = m_typeContext;
			if (1 == 0)
			{
				_ = 0;
			}
			return module.ResolveField(token, typeContext, m_methodContext);
		}

		public Type AsType(int token)
		{
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			Module module = _000A_0001_0010_000D_000B_0010;
			Type[] typeContext = m_typeContext;
			Type[] methodContext = m_methodContext;
			if (false)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 2;
			}
			Type result = module.ResolveType(token, typeContext, methodContext);
			if (1 == 0)
			{
				_ = 1;
			}
			return result;
		}

		public MemberInfo AsMember(int token)
		{
			Module module = _000A_0001_0010_000D_000B_0010;
			Type[] typeContext = m_typeContext;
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
				_ = -1;
			}
			if (false)
			{
				_ = 2;
			}
			if (false)
			{
				_ = -1;
			}
			return module.ResolveMember(token, typeContext, m_methodContext);
		}

		public string AsString(int token)
		{
			Module module = _000A_0001_0010_000D_000B_0010;
			if (false)
			{
				_ = 4;
			}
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
				_ = 1;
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
				_ = 7;
			}
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			return module.ResolveString(token);
		}

		public byte[] AsSignature(int token)
		{
			Module module = _000A_0001_0010_000D_000B_0010;
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 4;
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
				_ = 8;
			}
			byte[] result = module.ResolveSignature(token);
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
				_ = 5;
			}
			if (false)
			{
				_ = 5;
			}
			return result;
		}
	}
	public class _0009_000F_0001_000F_000C_0001_0006_000C
	{
		public Dictionary<int, _0001_0018_000E_0012_0004_0014> Params;

		public _0009_000F_0001_000F_000C_0001_0006_000C()
		{
			Dictionary<int, _0001_0018_000E_0012_0004_0014> @params = new Dictionary<int, _0001_0018_000E_0012_0004_0014>();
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
				_ = 1;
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
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			Params = @params;
			if (1 == 0)
			{
				_ = -1;
			}
		}

		public _0009_000F_0001_000F_000C_0001_0006_000C(_0001_0018_000E_0012_0004_0014[] pm)
		{
			Params = new Dictionary<int, _0001_0018_000E_0012_0004_0014>();
			if (false)
			{
				_ = 3;
			}
			int num = 0;
			while (true)
			{
				if (false)
				{
					_ = 8;
				}
				if (num >= pm.Length)
				{
					break;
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
					_ = 2;
				}
				Dictionary<int, _0001_0018_000E_0012_0004_0014> @params = Params;
				int key = num;
				_0001_0018_000E_0012_0004_0014 obj = pm[num];
				if (false)
				{
					_ = 0;
				}
				if (false)
				{
					_ = 8;
				}
				_0001_0018_000E_0012_0004_0014 value = new _0001_0018_000E_0012_0004_0014(obj._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002(), pm[num]._0011_000A_0006_0013_0010_0010(), pm[num]._0015_0002_0006_000C_0006_0015());
				if (1 == 0)
				{
					_ = 4;
				}
				@params[key] = value;
				num++;
			}
			if (1 == 0)
			{
				_ = 0;
			}
		}

		public void _000D_0014_0008_000D_0019_001A(int _0014_0005_0001_0009_0003_0006, object _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002)
		{
			Dictionary<int, _0001_0018_000E_0012_0004_0014> @params = Params;
			if (1 == 0)
			{
				_ = -1;
			}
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
				_ = 7;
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
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 1;
			}
			@params[_0014_0005_0001_0009_0003_0006] = new _0001_0018_000E_0012_0004_0014(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002, Params[_0014_0005_0001_0009_0003_0006]._0011_000A_0006_0013_0010_0010(), Params[_0014_0005_0001_0009_0003_0006]._0015_0002_0006_000C_0006_0015());
		}

		public void _0002_0004_0003_0002_0002_0003_0004_0003_0003_0004_0001_0004_0003_0001_0004_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, object[] _0008_0013_0010_0001_0008_000B)
		{
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			if (_0008_0013_0010_0001_0008_000B == null)
			{
				return;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			if (false)
			{
				_ = 1;
			}
			int num = 0;
			while (true)
			{
				int num2 = num;
				if (1 == 0)
				{
					_ = 4;
				}
				if (num2 >= _0008_0013_0010_0001_0008_000B.Length)
				{
					break;
				}
				Params[num] = new _0001_0018_000E_0012_0004_0014(_0008_0013_0010_0001_0008_000B[num], Params[num]._0011_000A_0006_0013_0010_0010(), Params[num]._0015_0002_0006_000C_0006_0015());
				if (Params[num]._0015_0002_0006_000C_0006_0015() == 1)
				{
					_0010_000B_0014_001F_0012_000B._0002_000B_0009_0006_0008_0006_000D_000B._000D_0014_0008_000D_0019_001A(Params[num]._0011_000A_0006_0013_0010_0010(), new _0001_0018_000E_0012_0004_0014(_0008_0013_0010_0001_0008_000B[num]));
				}
				else
				{
					if (1 == 0)
					{
						_ = 0;
					}
					Dictionary<int, _0001_0018_000E_0012_0004_0014> @params = Params;
					if (false)
					{
						_ = 6;
					}
					if (@params[num]._0015_0002_0006_000C_0006_0015() == 2)
					{
						_0003_0003_0003_0004_000A_0009_0006_0006_0006_0002 obj = _0010_000B_0014_001F_0012_000B._0006_0013_0004_0013_0017_0008;
						_0001_0018_000E_0012_0004_0014 obj2 = Params[num];
						if (false)
						{
							_ = 0;
						}
						obj._000D_0014_0008_000D_0019_001A(obj2._0011_000A_0006_0013_0010_0010(), new _0001_0018_000E_0012_0004_0014(_0008_0013_0010_0001_0008_000B[num]));
					}
				}
				int num3 = num;
				if (1 == 0)
				{
					_ = 4;
				}
				num = num3 + 1;
			}
		}

		public _0001_0018_000E_0012_0004_0014 _000A_0006_000C_0012_000C_000E(int _0014_0005_0001_0009_0003_0006)
		{
			if (false)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 1;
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
				_ = 3;
			}
			return Params[_0014_0005_0001_0009_0003_0006];
		}

		public object[] _0003_0001_0001_0003_0003_0001_0001_0004_0003_0004_0006_0002(ParameterInfo[] _000B_0002_000B_0001_0005_000A)
		{
			if (_000B_0002_000B_0001_0005_000A.Length == 0)
			{
				return null;
			}
			object[] array = new object[_000B_0002_000B_0001_0005_000A.Length];
			for (int num = Params.Count - 1; num >= 0; num--)
			{
				Type parameterType = _000B_0002_000B_0001_0005_000A[num].ParameterType;
				object obj = Params[num]._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
				if (parameterType.BaseType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(Enum).TypeHandle))
				{
					if (false)
					{
						_ = 7;
					}
					array[num] = Enum.ToObject(parameterType, obj);
					if (false)
					{
						_ = 8;
					}
				}
				else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(bool).TypeHandle))
				{
					array[num] = (Convert.ToBoolean(obj) ? ((byte)1) : ((byte)0)) != 0;
				}
				else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(short).TypeHandle))
				{
					array[num] = (short)Convert.ToInt16(obj);
				}
				else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(int).TypeHandle))
				{
					array[num] = (int)Convert.ToInt32(obj);
				}
				else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(long).TypeHandle))
				{
					if (false)
					{
						_ = 4;
					}
					array[num] = (long)Convert.ToInt64(obj);
				}
				else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(ushort).TypeHandle))
				{
					array[num] = (ushort)Convert.ToUInt16(obj);
				}
				else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(uint).TypeHandle))
				{
					int num2 = num;
					object obj2 = (uint)Convert.ToUInt32(obj);
					if (false)
					{
						_ = -1;
					}
					array[num2] = obj2;
				}
				else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(ulong).TypeHandle))
				{
					array[num] = (ulong)Convert.ToUInt64(obj);
				}
				else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(byte).TypeHandle))
				{
					array[num] = (byte)Convert.ToByte(obj);
				}
				else
				{
					if (1 == 0)
					{
						_ = 8;
					}
					if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(sbyte).TypeHandle))
					{
						array[num] = (sbyte)Convert.ToSByte(obj);
					}
					else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(string).TypeHandle))
					{
						array[num] = Convert.ToString(obj);
					}
					else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(double).TypeHandle))
					{
						int num3 = num;
						double num4 = Convert.ToDouble(obj);
						if (1 == 0)
						{
							_ = 6;
						}
						if (false)
						{
							_ = -1;
						}
						array[num3] = (double)num4;
						if (1 == 0)
						{
							_ = -1;
						}
					}
					else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(decimal).TypeHandle))
					{
						array[num] = Convert.ToDecimal(obj);
					}
					else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(float).TypeHandle))
					{
						array[num] = (float)Convert.ToSingle(obj);
					}
					else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(char).TypeHandle))
					{
						array[num] = (char)Convert.ToChar(obj);
					}
					else
					{
						if (false)
						{
							_ = -1;
						}
						if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(string).TypeHandle))
						{
							array[num] = Convert.ToString(obj);
						}
						else if (parameterType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(decimal).TypeHandle))
						{
							array[num] = Convert.ToDecimal(obj);
						}
						else
						{
							array[num] = obj;
						}
					}
				}
			}
			return array;
		}
	}
}
namespace _0003_0004_000B_0006_0001_0001_000C_0005
{
	[CompilerGenerated]
	internal sealed class _000B_0005_0007_0001_0005_0006_0004_0008
	{
		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 32)]
		private struct _0008_0009_0009_0009_0011_0007_0003_0003
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 48)]
		private struct _0007_0007_000C_0015_0002_001A
		{
		}

		[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 704)]
		private struct _0012_0010_0006_000D_000D_000B
		{
		}

		internal static readonly int _0011_0011_000A_0014_0013_0007/* Not supported: data(7F 45 4C 46) */;

		internal static readonly _0007_0007_000C_0015_0002_001A _0003_0001_0001_0003_0005_0002_0003_0002_0004_0004_0003_0002/* Not supported: data(30 00 00 00 00 00 00 00 00 00 00 00 AC 7E 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 A7 36 8A DE 76 80 E2 6D 23 56 04 63 A5 18 5B 82) */;

		internal static readonly _0008_0009_0009_0009_0011_0007_0003_0003 _000C_0001_000E_0008_000A_0002_0002_0002/* Not supported: data(47 4E 55 00 F4 61 FF 2B 7D 1B D8 97 19 F8 FF 58 E6 47 85 E1 94 9D 1A DC 45 D5 EC BB E3 92 7C 46) */;

		internal static readonly _0012_0010_0006_000D_000D_000B _0011_0009_0015_000F_000A_0008/* Not supported: data(4A 4E 54 4D 9B 1F F6 30 9B 1F F7 30 AE 03 00 06 9A 1F F7 30 88 03 00 06 AA 1F F7 30 5C 03 00 06 88 1F F7 30 7E 03 00 06 DD 1F F7 30 82 03 00 06 AF 1F F7 30 96 03 00 06 B7 1F F7 30 C6 03 00 06 B9 1F F7 30 A6 03 00 06 D6 1F F7 30 AE 03 00 06 D3 1F F7 30 BC 03 00 06 D9 1F F7 30 92 03 00 06 83 1F F7 30 72 03 00 06 D0 1F F7 30 90 03 00 06 DB 1F F7 30 AE 03 00 06 A9 1F F7 30 5E 03 00 06 BF 1F F7 30 AA 03 00 06 8A 1F F7 30 76 03 00 06 8C 1F F7 30 70 03 00 06 B1 1F F7 30 8C 03 00 06 87 1F F7 30 52 03 00 06 85 1F F7 30 56 03 00 06 CE 1F F7 30 AE 03 00 06 95 1F F7 30 62 03 00 06 8F 1F F7 30 6A 03 00 06 90 1F F7 30 B2 03 00 06 82 1F F7 30 74 03 00 06 AB 1F F7 30 86 03 00 06 A1 1F F7 30 9C 03 00 06 A6 1F F7 30 D2 03 00 06 A4 1F F7 30 AE 03 00 06 86 1F F7 30 5A 03 00 06 B3 1F F7 30 8A 03 00 06 D8 1F F7 30 94 03 00 06 A3 1F F7 30 DC 03 00 06 9E 1F F7 30 D0 03 00 06 BE 1F F7 30 AC 03 00 06 91 1F F7 30 B0 03 00 06 97 1F F7 30 B2 03 00 06 D7 1F F7 30 AE 03 00 06 8B 1F F7 30 66 03 00 06 AE 1F F7 30 BA 03 00 06 CB 1F F7 30 AE 03 00 06 D2 1F F7 30 CE 03 00 06 CF 1F F7 30 AE 03 00 06 C9 1F F7 30 AE 03 00 06 BB 1F F7 30 58 03 00 06 A8 1F F7 30 98 03 00 06 DA 1F F7 30 CC 03 00 06 BA 1F F7 30 A0 03 00 06 B2 1F F7 30 8E 03 00 06 A2 1F F7 30 DA 03 00 06 D5 1F F7 30 9A 03 00 06 99 1F F7 30 AE 03 00 06 8E 1F F7 30 6C 03 00 06 84 1F F7 30 54 03 00 06 89 1F F7 30 78 03 00 06 B6 1F F7 30 CA 03 00 06 96 1F F7 30 60 03 00 06 94 1F F7 30 64 03 00 06 CA 1F F7 30 AE 03 00 06 A7 1F F7 30 B8 03 00 06 9F 1F F7 30 B4 03 00 06 8D 1F F7 30 6E 03 00 06 B5 1F F7 30 9E 03 00 06 B4 1F F7 30 68 03 00 06 A5 1F F7 30 AE 03 00 06 B0 1F F7 30 AE 03 00 06 92 1F F7 30 C4 03 00 06 81 1F F7 30 BE 03 00 06 BC 1F F7 30 A4 03 00 06 A0 1F F7 30 C0 03 00 06 C8 1F F7 30 AE 03 00 06 9D 1F F7 30 C2 03 00 06 D4 1F F7 30 AE 03 00 06 BD 1F F7 30 A2 03 00 06 DC 1F F7 30 84 03 00 06 9C 1F F7 30 D8 03 00 06 98 1F F7 30 AE 03 00 06 AD 1F F7 30 D4 03 00 06 80 1F F7 30 D6 03 00 06 D1 1F F7 30 AE 03 00 06 B8 1F F7 30 A8 03 00 06 93 1F F7 30 B6 03 00 06 DE 1F F7 30 80 03 00 06 DF 1F F7 30 AE 03 00 06 AC 1F F7 30 C8 03 00 06 DD DD DD DD DD DD DD DD) */;
	}
}
