using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace _0008_0006_0006_0001_000A_000B_0005_0004;

internal class _000C_0002_0014_0011_001C_0008
{
	private struct _0002_0002_000C_0012_0004_0016
	{
		public Type _0013_000A_000D_0003_0009_0012;

		public _0018_000B_000D_001C_0012_0007 _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002;
	}

	private class _000A_0008_0011_0005_0014_0014_000B_0002 : Exception
	{
		public _000A_0008_0011_0005_0014_0014_000B_0002(string s)
		{
			if (1 == 0)
			{
				_ = 4;
			}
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
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			base._002Ector(s);
		}
	}

	private class _0004_0006_0005_0001_0002_0004_0002_0007_0003_0005 : _0010_000A_000F_0001_000D_0004_0005_0002
	{
		private DynamicILInfo _0005_000C_000F_000B_0007_000C_0007_0008;

		private byte[] code;

		private MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002;

		private Type _0003_0012_000B_0008_000B_0010_000A_0002;

		public _0004_0006_0005_0001_0002_0004_0002_0007_0003_0005(DynamicILInfo ilinfo, byte[] code, MethodBase method, Type owner_type)
		{
			if (false)
			{
				_ = 4;
			}
			base._002Ector();
			if (1 == 0)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			_0005_000C_000F_000B_0007_000C_0007_0008 = ilinfo;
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
				_ = 1;
			}
			if (false)
			{
				_ = -1;
			}
			this.code = code;
			if (false)
			{
				_ = 1;
			}
			_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002 = method;
			if (1 == 0)
			{
				_ = 5;
			}
			_0003_0012_000B_0008_000B_0010_000A_0002 = owner_type;
		}

		public override void VisitInlineMethodInstruction(_0008_000C_0011_000E_0006_0003 inlineMethodInstruction)
		{
			_ = inlineMethodInstruction.Method.MethodHandle;
			int token = inlineMethodInstruction.Token;
			DynamicILInfo dynamicILInfo = _0005_000C_000F_000B_0007_000C_0007_0008;
			if (1 == 0)
			{
				_ = 4;
			}
			int num = _0002_0002_0004_0004_0002_0001_0003_0004_0002_0003_0003_0003_0003_0004(token, dynamicILInfo, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, _0003_0012_000B_0008_000B_0010_000A_0002);
			if (1 == 0)
			{
				_ = 3;
			}
			int num2 = num;
			int offset = inlineMethodInstruction.Offset;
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
				_ = 8;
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
				_ = 6;
			}
			_0013_0010_0007_0012_000F_0013(num2, offset + inlineMethodInstruction.OpCode.Size);
		}

		public override void VisitInlineSigInstruction(_0004_0002_0005_0001_0003_0001_0005_0002_0002_0003_0001_0004_0003_0002 inlineSigInstruction)
		{
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			DynamicILInfo dynamicILInfo = _0005_000C_000F_000B_0007_000C_0007_0008;
			if (1 == 0)
			{
				_ = 8;
			}
			int tokenFor = dynamicILInfo.GetTokenFor(inlineSigInstruction.Signature);
			int offset = inlineSigInstruction.Offset;
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			OpCode opCode = inlineSigInstruction.OpCode;
			if (false)
			{
				_ = 5;
			}
			_0013_0010_0007_0012_000F_0013(tokenFor, offset + opCode.Size);
		}

		public override void VisitInlineFieldInstruction(_000E_0009_0016_0008_001D_001B inlineFieldInstruction)
		{
			int num = _0002_0002_0004_0004_0002_0001_0003_0004_0002_0003_0003_0003_0003_0004(inlineFieldInstruction.Token, _0005_000C_000F_000B_0007_000C_0007_0008, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, _0003_0012_000B_0008_000B_0010_000A_0002);
			if (false)
			{
				_ = 5;
			}
			int offset = inlineFieldInstruction.Offset;
			if (1 == 0)
			{
				_ = 1;
			}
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
			if (1 == 0)
			{
				_ = 7;
			}
			_0013_0010_0007_0012_000F_0013(num, offset + inlineFieldInstruction.OpCode.Size);
		}

		public override void VisitInlineStringInstruction(_000F_0012_0015_0003_000A_000C inlineStringInstruction)
		{
			DynamicILInfo dynamicILInfo = _0005_000C_000F_000B_0007_000C_0007_0008;
			string @string = inlineStringInstruction.String;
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
				_ = 2;
			}
			int tokenFor = dynamicILInfo.GetTokenFor(@string);
			int offset = inlineStringInstruction.Offset;
			OpCode opCode = inlineStringInstruction.OpCode;
			if (false)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 3;
			}
			if (false)
			{
				_ = 6;
			}
			_0013_0010_0007_0012_000F_0013(tokenFor, offset + opCode.Size);
			if (false)
			{
				_ = 0;
			}
		}

		public override void VisitInlineTypeInstruction(_0012_0004_0017_0012_0003_0007 inlineTypeInstruction)
		{
			int token = inlineTypeInstruction.Token;
			DynamicILInfo dynamicILInfo = _0005_000C_000F_000B_0007_000C_0007_0008;
			if (1 == 0)
			{
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 0;
			}
			MethodBase methodBase = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002;
			Type type = _0003_0012_000B_0008_000B_0010_000A_0002;
			if (false)
			{
				_ = 0;
			}
			int num = _0002_0002_0004_0004_0002_0001_0003_0004_0002_0003_0003_0003_0003_0004(token, dynamicILInfo, methodBase, type);
			if (false)
			{
				_ = 0;
			}
			int num2 = num;
			int offset = inlineTypeInstruction.Offset;
			if (1 == 0)
			{
				_ = 3;
			}
			OpCode opCode = inlineTypeInstruction.OpCode;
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
				_ = 2;
			}
			_0013_0010_0007_0012_000F_0013(num2, offset + opCode.Size);
			if (false)
			{
				_ = -1;
			}
		}

		public override void VisitInlineTokInstruction(_000B_0008_0008_0007_0002_0004_0008_0004 inlineTokInstruction)
		{
			_ = inlineTokInstruction.Member;
			if (false)
			{
				_ = 7;
			}
			int num = 0;
			int token = inlineTokInstruction.Token;
			if (1 == 0)
			{
				_ = 4;
			}
			num = _0002_0002_0004_0004_0002_0001_0003_0004_0002_0003_0003_0003_0003_0004(token, _0005_000C_000F_000B_0007_000C_0007_0008, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, _0003_0012_000B_0008_000B_0010_000A_0002);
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
				_ = 6;
			}
			if (false)
			{
				_ = 0;
			}
			int num2 = num;
			int offset = inlineTokInstruction.Offset;
			OpCode opCode = inlineTokInstruction.OpCode;
			if (false)
			{
				_ = 8;
			}
			int num3 = offset + opCode.Size;
			if (false)
			{
				_ = 8;
			}
			_0013_0010_0007_0012_000F_0013(num2, num3);
		}

		private void _0013_0010_0007_0012_000F_0013(int _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002, int _0005_0005_0003_0006_0009_0007_0003_0004_0006_0002)
		{
			code[_0005_0005_0003_0006_0009_0007_0003_0004_0006_0002++] = (byte)_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
			code[_0005_0005_0003_0006_0009_0007_0003_0004_0006_0002++] = (byte)(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 8);
			if (false)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 5;
			}
			byte[] array = code;
			int num = _0005_0005_0003_0006_0009_0007_0003_0004_0006_0002;
			int num2 = num + 1;
			if (1 == 0)
			{
				_ = 4;
			}
			if (false)
			{
				_ = 0;
			}
			_0005_0005_0003_0006_0009_0007_0003_0004_0006_0002 = num2;
			int num3 = _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 16;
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
			array[num] = (byte)num3;
			byte[] array2 = code;
			int num4 = _0005_0005_0003_0006_0009_0007_0003_0004_0006_0002++;
			byte num5 = (byte)(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 24);
			if (1 == 0)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			array2[num4] = num5;
		}
	}

	public struct _0006_000F_000C_0012_0008_000B
	{
		public Type _0003_0012_000B_0008_000B_0010_000A_0002;

		public int _0014_0005_0001_0009_0003_0006;
	}

	public class _0018_000B_000D_001C_0012_0007
	{
		public DynamicMethod _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002;

		public _0018_000B_000D_001C_0012_0007(string name, Type returnType, Type[] parameterTypes, Module m, bool skipVisibility)
		{
			if (1 == 0)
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
			if (1 == 0)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			base._002Ector();
			DynamicMethod dynamicMethod = new DynamicMethod(name, returnType, parameterTypes, m, skipVisibility);
			if (false)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002 = dynamicMethod;
		}

		public _0018_000B_000D_001C_0012_0007(string name, Type returnType, Type[] parameterTypes, Type owner, bool skipVisibility)
		{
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
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			DynamicMethod dynamicMethod = new DynamicMethod(name, returnType, parameterTypes, owner, skipVisibility);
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
				_ = 2;
			}
			if (false)
			{
				_ = -1;
			}
			_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002 = dynamicMethod;
		}

		public object _0010_0015_0009_001B_0008_0006(object _0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005, object[] _0019_0003_0009_000D_0008_000C)
		{
			object result;
			try
			{
				object obj = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.Invoke(_0006_0006_0006_0004_0006_0005_0002_0002_0006_0003_0004_0005, _0019_0003_0009_000D_0008_000C);
				if (1 == 0)
				{
					_ = 7;
				}
				if (1 == 0)
				{
					_ = 6;
				}
				result = obj;
			}
			catch (TargetInvocationException ex)
			{
				if (1 == 0)
				{
					_ = 7;
				}
				if (1 == 0)
				{
					_ = 7;
				}
				Exception innerException = ex.InnerException;
				if (false)
				{
					_ = 7;
				}
				if (1 == 0)
				{
					_ = 3;
				}
				throw innerException;
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
			if (false)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 6;
			}
			return result;
		}
	}

	public enum _0008_0004_0008_0001_0007_0008_0003_0006_0006_0002
	{
		_0004_000A_000B_000B_0001_0004_0004_0006 = 0,
		_0015_000A_0017_0002_0017_0007 = 16777216,
		_0007_0006_0006_0003_0006_0007_0005_0007_0001_0006 = 33554432,
		_0002_0009_0004_000B_0002_0004_0009_0004 = 67108864,
		_000F_0008_0019_0009_0011_000F = 100663296,
		_000E_000D_0001_0010_000A_000F = 134217728,
		_0001_0002_0002_0003_0004_0001_0004_0003_0003_0002_0001_0002_0003_0003_0002_0002 = 150994944,
		_0008_000D_000C_000F_000A_0010 = 167772160,
		_0006_0005_0007_0011_0011_0004 = 201326592,
		_0012_0011_0001_0014_0004_0005 = 234881024,
		_0007_0001_0002_0008_0005_0007_0004_000A = 285212672,
		_0001_0003_0001_0003_0003_0001_0001_0003_0002_0004_0002_0002_0004_0004_0001_0002 = 335544320,
		_0002_0002_0008_0006_0002_000A_0007_000A = 385875968,
		_000C_0004_0002_0005_000C_0004_0009_0006 = 419430400,
		_0004_0002_0003_0004_0001_0004_0003_0002_0004_0002_0005_0003_0004_0002 = 436207616,
		_000F_0002_0014_000C_0006_000E = 452984832,
		_0001_0017_0002_0009_0006_0010 = 536870912,
		_0009_0006_0005_0005_0001_0006_0005_0004_0001_0002 = 587202560,
		_0001_0004_0008_0002_0005_0009_0007_0008_0003_0003 = 637534208,
		_0007_0004_0009_0002_0004_000A_0009_000B = 654311424,
		_0003_0004_0004_0004_0004_0004_0004_0004_0003_0001_0004_0004_0003_0004 = 671088640,
		_0014_001A_0005_0008_0001_0009 = 704643072,
		_0009_0007_0011_0014_0013_000E = 721420288,
		_0001_0004_0007_0002_0006_0001_0003_0004_0003_0006 = 738197504,
		_0001_0003_0004_0005_0005_0002_0002_0002_0001_0003_0002_0004 = 1879048192,
		_0012_0011_000C_0008_0007_000D = 1895825408,
		_001E_001D_001B_0002_000D_001A = 1912602624
	}

	public enum _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006
	{
		_000C_000A_000E_0016_000C_0003 = 0,
		_0004_000B_0005_000B_000B_000B_0005_000B = 1,
		_0004_0011_000F_000D_0012_0001 = 2,
		_000A_000A_0012_0019_0002_0003 = 3,
		_0015_0002_000C_0011_0001_0010 = 4,
		_0013_0014_0014_0007_0012_000A_0001_0002 = 5,
		_0007_0004_000E_000C_0007_0002_000C_0007 = 6,
		_0007_0009_0001_0005_0001_0002_0005_0001 = 7,
		_0005_0001_0005_0002_0005_0001_0002_0003_0004_0003_0002_0005_0001_0002 = 8,
		_0016_0016_0011_0004_0019_0001 = 9,
		_0004_0001_0005_0007_0003_0008_0006_0008_0008_0003 = 10,
		_0003_0006_0006_0018_0019_0009 = 11,
		_000E_0010_000D_000B_0007_000D_0002_0003 = 12,
		_0005_0005_0007_0007_000A_0006_0001_0004 = 13,
		_0018_000E_0015_0014_0013_0009 = 14,
		_0008_0004_0005_0008_0006_0001_0001_0002_0005_0002 = 15,
		_001D_0001_0017_0019 = 16,
		_0007_0004_000E_0005_0003_000B_0001_000B = 17,
		_0003_000E_000F_0004_0006_0009_0006_000D = 18,
		_0002_001E_0003_0016_0017_0007 = 19,
		_0007_0008_0001_0008_0006_0007_0006_0004_0002_0003 = 20,
		_000F_0007_000A_0007_000B_000E_0001_0004 = 21,
		_000B_000D_000C_0005_0003_0006 = 22,
		_0003_0009_0005_0001_0009_0001_0008_0004_0002_0003 = 24,
		_0004_0018_0019_0004_0012_0010 = 25,
		_000E_0018_0019_000B_0004_000A = 27,
		_0002_000A_0010_000A_0007_000F_0010_0004 = 28,
		_0001_0010_0015_0001_0008_0008 = 29,
		_000A_0002_000C_000E_0016_0008 = 30,
		_0002_000C_000B_000D_0008_000B_0008_0002 = 31,
		_000E_0018_000E_0005_000D_001A = 32,
		_000C_000C_000A_0002_0007_0001_000A_0008 = 33,
		_0004_0001_0001_0003_0006_0005_0002_0002_0003_0004_0004_0004 = 34,
		_0012_0012_0004_0010_000E_0005 = 64,
		_0001_0008_000A_0002_000C_0006 = 65,
		_0008_000A_000C_0001_0002_0009_0008_0009 = 69
	}

	public enum _0008_0010_0006_000B_0002_0007_0002_0002
	{
		_0009_0017_0012_001A_001B_0012 = 0,
		_001B_001C_000D_0002_0019_000E = 5,
		_0003_0006_0006_0004_0006_0001_0002_0001_0003_0005_0002_0003 = 6,
		_000D_0003_000C_0003_0002_0006_000E_0004 = 7,
		_000D_0009_0006_0002_0005_0008 = 8,
		_0007_0004_0001_0002_0005_0008_0001_0002 = 9,
		_001D_0016_000D_000A_0016_001C = 10,
		_000E_0002_0009_0010_0007_0004_0001_0003 = 11,
		_000A_0010_0009_000D_0007_000C_000A_0003 = 12,
		_0003_000C_0007_0008_000E_000C_0006_0002 = 15,
		_0004_0007_0005_0006_0003_0006_0005_0002_0005_0006 = 32,
		_000F_0006_000C_0005_000E_0001_000B_0002 = 64,
		_0002_0005_000F_000E_0006_0007 = 16
	}

	private static Dictionary<_0006_000F_000C_0012_0008_000B, _0002_0002_000C_0012_0004_0016> lkj2irj;

	public static int _0001_0002_0008_0007_0008_0007_0002_0005_0004_0006;

	public static int _0002_0015_000D_0018_000E_0003;

	public static int _000F_0006_000C_0004_0004_0002_000A_0002;

	public static int _0012_0012_0010_000E_0001_000B;

	private static byte[] jkl9t4j;

	public static StreamWriter _0015_0014_000B_0014_0007_0011;

	public static bool _0006_0008_000B_0002_000E_0001_0006_0003;

	public static T _0003_0009_0008_000E_000D_000E_0003_000B<T>(ref T _0016_0013_000F_001D_0002_001C)
	{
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
			_ = 2;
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
			_ = 2;
		}
		if (false)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 8;
		}
		return _0016_0013_000F_001D_0002_001C;
	}

	public static object _000F_0005_000A_0003_0005_000E(object _0016_0013_000F_001D_0002_001C)
	{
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
			_ = -1;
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
			_ = 0;
		}
		if (false)
		{
			_ = 6;
		}
		return _0016_0013_000F_001D_0002_001C;
	}

	public static object[] _0002_0009_0011_0018_0018_001B(object[] _0006_0004_0006_0002_0003_0008_000A_0003, object _0016_0013_000F_001D_0002_001C)
	{
		object[] array = new object[2];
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
		if (1 == 0)
		{
			_ = 3;
		}
		array[0] = _0006_0004_0006_0002_0003_0008_000A_0003;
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
			_ = -1;
		}
		array[1] = _0016_0013_000F_001D_0002_001C;
		return array;
	}

	public static object[] _0003_0009_0002_0009_0006_0001_0001_0001_0002_0003()
	{
		if (1 == 0)
		{
			_ = 3;
		}
		object[] array = new object[2];
		object obj = new object();
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		array[1] = obj;
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 1;
		}
		array[0] = array[1];
		return array;
	}

	private static int _0001_0008_0002_0003_0007_000A_0001_0001(int _0005_0005_0003_0006_0009_0007_0003_0004_0006_0002, byte[] _0013_000B_0006_0013_000E_000B)
	{
		return _0013_000B_0006_0013_000E_000B[_0005_0005_0003_0006_0009_0007_0003_0004_0006_0002] | (_0013_000B_0006_0013_000E_000B[_0005_0005_0003_0006_0009_0007_0003_0004_0006_0002 + 1] << 8) | (_0013_000B_0006_0013_000E_000B[_0005_0005_0003_0006_0009_0007_0003_0004_0006_0002 + 2] << 16) | (_0013_000B_0006_0013_000E_000B[_0005_0005_0003_0006_0009_0007_0003_0004_0006_0002 + 3] << 24);
	}

	private static int _0002_0002_0004_0004_0002_0001_0003_0004_0002_0003_0003_0003_0003_0004(int _000A_000F_0010_0008_000E_0011, DynamicILInfo _0007_0005_0004_000C_0002_0014_0003_0002, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, Type _0003_0012_000B_0008_000B_0010_000A_0002)
	{
		if (false)
		{
			_ = 8;
		}
		int num = 0;
		Module module = Assembly.GetExecutingAssembly().GetModules()[0];
		ModuleHandle moduleHandle = module.ModuleHandle;
		Type[] array = null;
		Type[] array2 = null;
		RuntimeTypeHandle[] array3 = null;
		RuntimeTypeHandle[] array4 = null;
		int num2 = 0;
		num = _000A_000F_0010_0008_000E_0011;
		if (_0003_0012_000B_0008_000B_0010_000A_0002 != null && _0003_0012_000B_0008_000B_0010_000A_0002.IsGenericType)
		{
			array = _0003_0012_000B_0008_000B_0010_000A_0002.GetGenericArguments();
		}
		if (_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.IsGenericMethod)
		{
			array2 = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.GetGenericArguments();
		}
		if (array != null)
		{
			array3 = new RuntimeTypeHandle[array.Length];
			if (false)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			num2 = 0;
			while (num2 < array.Length)
			{
				array3[num2] = array[num2].TypeHandle;
				int num3 = num2;
				if (1 == 0)
				{
					_ = 2;
				}
				num2 = num3 + 1;
			}
		}
		if (array2 != null)
		{
			array4 = new RuntimeTypeHandle[array2.Length];
			for (num2 = 0; num2 < array2.Length; num2++)
			{
				array4[num2] = array2[num2].TypeHandle;
			}
		}
		switch ((_0008_0004_0008_0001_0007_0008_0003_0006_0006_0002)_0005_0006_000F_0001_0009_0013_000F_0002(_000A_000F_0010_0008_000E_0011))
		{
		case _0008_0004_0008_0001_0007_0008_0003_0006_0006_0002._0015_000A_0017_0002_0017_0007:
		case _0008_0004_0008_0001_0007_0008_0003_0006_0006_0002._0007_0006_0006_0003_0006_0007_0005_0007_0001_0006:
		case _0008_0004_0008_0001_0007_0008_0003_0006_0006_0002._000F_0002_0014_000C_0006_000E:
			num = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(moduleHandle.ResolveTypeHandle(_000A_000F_0010_0008_000E_0011, array3, array4));
			break;
		case _0008_0004_0008_0001_0007_0008_0003_0006_0006_0002._0002_0009_0004_000B_0002_0004_0009_0004:
			num = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(moduleHandle.ResolveFieldHandle(_000A_000F_0010_0008_000E_0011, array3, array4));
			break;
		case _0008_0004_0008_0001_0007_0008_0003_0006_0006_0002._000F_0008_0019_0009_0011_000F:
		{
			if (_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.DeclaringType != null && _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.DeclaringType.IsGenericType && _0003_0012_000B_0008_000B_0010_000A_0002 != null)
			{
				MethodBase methodBase = module.ResolveMethod(_000A_000F_0010_0008_000E_0011, array, array2);
				if (methodBase.DeclaringType != null)
				{
					if (1 == 0)
					{
						_ = 4;
					}
					if (_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.DeclaringType.IsGenericType)
					{
						num = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(moduleHandle.ResolveMethodHandle(_000A_000F_0010_0008_000E_0011, array3, array4), _0003_0012_000B_0008_000B_0010_000A_0002.TypeHandle);
						break;
					}
				}
				if (1 == 0)
				{
					_ = 6;
				}
				methodBase = module.ResolveMethod(_000A_000F_0010_0008_000E_0011);
				if (methodBase.DeclaringType != null)
				{
					num = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(methodBase.MethodHandle, methodBase.DeclaringType.TypeHandle);
					break;
				}
				int tokenFor = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(methodBase.MethodHandle);
				if (false)
				{
					_ = 5;
				}
				num = tokenFor;
				break;
			}
			MethodBase methodBase2 = module.ResolveMethod(_000A_000F_0010_0008_000E_0011);
			if (methodBase2.DeclaringType != null)
			{
				num = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(methodBase2.MethodHandle, methodBase2.DeclaringType.TypeHandle);
				break;
			}
			RuntimeMethodHandle methodHandle = methodBase2.MethodHandle;
			if (1 == 0)
			{
				_ = 3;
			}
			num = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(methodHandle);
			break;
		}
		case _0008_0004_0008_0001_0007_0008_0003_0006_0006_0002._0008_000D_000C_000F_000A_0010:
		{
			MemberInfo memberInfo2 = module.ResolveMember(_000A_000F_0010_0008_000E_0011, array, array2);
			switch (memberInfo2.MemberType)
			{
			case MemberTypes.Constructor:
			case MemberTypes.Method:
				if (memberInfo2.DeclaringType != null)
				{
					if (1 == 0)
					{
						_ = 2;
					}
					num = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(moduleHandle.ResolveMethodHandle(_000A_000F_0010_0008_000E_0011, array3, array4), memberInfo2.DeclaringType.TypeHandle);
				}
				else
				{
					num = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(moduleHandle.ResolveMethodHandle(_000A_000F_0010_0008_000E_0011, array3, array4));
				}
				break;
			case MemberTypes.Field:
				num = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(moduleHandle.ResolveFieldHandle(_000A_000F_0010_0008_000E_0011, array3, array4));
				break;
			}
			break;
		}
		case _0008_0004_0008_0001_0007_0008_0003_0006_0006_0002._0001_0003_0004_0005_0005_0002_0002_0002_0001_0003_0002_0004:
		{
			string literal = module.ResolveString(_000A_000F_0010_0008_000E_0011);
			num = _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(literal);
			break;
		}
		case _0008_0004_0008_0001_0007_0008_0003_0006_0006_0002._0009_0007_0011_0014_0013_000E:
		{
			MemberInfo memberInfo = module.ResolveMember(_000A_000F_0010_0008_000E_0011, array, array2);
			num = ((memberInfo.DeclaringType == null) ? _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(moduleHandle.ResolveMethodHandle(_000A_000F_0010_0008_000E_0011, array3, array4)) : _0007_0005_0004_000C_0002_0014_0003_0002.GetTokenFor(moduleHandle.ResolveMethodHandle(_000A_000F_0010_0008_000E_0011, array3, array4), memberInfo.DeclaringType.TypeHandle));
			break;
		}
		default:
			throw new Exception($"sense: unkown token type for 0x%{(int)_000A_000F_0010_0008_000E_0011:X}");
		}
		return num;
	}

	private static int _0003_0006_0005_0002_000F_0001(byte[] _0013_000E_0006_000C_000D_000A)
	{
		byte num = _0013_000E_0006_000C_000D_000A[0];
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
			_ = 3;
		}
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (2 != (num & 3))
		{
			if (1 == 0)
			{
				_ = 1;
			}
			return 0;
		}
		return 1;
	}

	private static int _0009_0006_0015_000B_0009_0009(byte[] _0013_000E_0006_000C_000D_000A)
	{
		int num = _0003_0006_0005_0002_000F_0001(_0013_000E_0006_000C_000D_000A);
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (num == 1)
		{
			return 1;
		}
		byte num2 = _0013_000E_0006_000C_000D_000A[1];
		if (1 == 0)
		{
			_ = 1;
		}
		int num3 = (num2 & 0xF0) >> 4;
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 2;
		}
		return num3 * 4;
	}

	private static int _000A_0001_000F_0011_0001_000E_0009_0005(byte[] _0013_000E_0006_000C_000D_000A)
	{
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
			_ = 7;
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
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		int num = 0;
		if (_0003_0006_0005_0002_000F_0001(_0013_000E_0006_000C_000D_000A) == 1)
		{
			byte num2 = _0013_000E_0006_000C_000D_000A[0];
			if (false)
			{
				_ = 8;
			}
			num = num2;
			return num / 4;
		}
		return _000F_0014_001A_0010_0004_0003(4, _0013_000E_0006_000C_000D_000A);
	}

	private static int _000F_0012_0005_0007_0002_000C(byte[] _0013_000E_0006_000C_000D_000A)
	{
		int result = 0;
		if (_0003_0006_0005_0002_000F_0001(_0013_000E_0006_000C_000D_000A) != 1)
		{
			int num = _0013_000E_0006_000C_000D_000A[0];
			if (false)
			{
				_ = 8;
			}
			byte num2 = _0013_000E_0006_000C_000D_000A[1];
			if (1 == 0)
			{
				_ = 1;
			}
			int num3 = num2 & 0xF;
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
			num = (num3 << 8) | num;
			if ((num & 8) == 8)
			{
				result = 1;
			}
			return result;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 3;
		}
		return 0;
	}

	private static int _000F_0016_0016_0004_0008_0006(byte[] _0013_000E_0006_000C_000D_000A)
	{
		int num = 0;
		if (false)
		{
			_ = 5;
		}
		int num2 = _0009_0006_0015_000B_0009_0009(_0013_000E_0006_000C_000D_000A);
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		int num3 = _000A_0001_000F_0011_0001_000E_0009_0005(_0013_000E_0006_000C_000D_000A);
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		num = num3;
		int num4 = num2 + num + 3;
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
		return num4 / 4 * 4;
	}

	private static int _000C_0008_0004_000E_0010_0004_0005_0004(byte[] _0013_000E_0006_000C_000D_000A)
	{
		int num = 0;
		if (false)
		{
			_ = 2;
		}
		int num2 = 0;
		int num3 = _0009_0006_0015_000B_0009_0009(_0013_000E_0006_000C_000D_000A);
		num2 = _000A_0001_000F_0011_0001_000E_0009_0005(_0013_000E_0006_000C_000D_000A);
		int num4 = num3 + num2;
		int num5 = num4;
		if (false)
		{
			_ = 8;
		}
		num4 = (num5 + 3) / 4 * 4;
		if ((_0013_000E_0006_000C_000D_000A[num4] & 0x40) == 64)
		{
			num = _0007_0007_0004_0003_0004_0007_0004_0001_0004_0002(num4 + 1, _0013_000E_0006_000C_000D_000A);
			int num6 = 24;
			int num7 = 4;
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
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			int num8 = (num - num7) % num6;
			if (num8 != 0)
			{
				num += num6 - num8;
			}
			_001B_0005_000D_0008_0014_0012(num, num4 + 1, _0013_000E_0006_000C_000D_000A);
		}
		else
		{
			int num9 = num4 + 1;
			if (1 == 0)
			{
				_ = 1;
			}
			num = _0013_000E_0006_000C_000D_000A[num9];
			int num10 = (num - 4) % 12;
			if (num10 != 0)
			{
				int num11 = num;
				if (1 == 0)
				{
					_ = 6;
				}
				num = num11 + (12 - num10);
			}
			if (1 == 0)
			{
				_ = 3;
			}
			_0013_000E_0006_000C_000D_000A[num4 + 1] = (byte)num;
		}
		return num;
	}

	public static byte[] _0005_0005_0001_000A(byte[] _0004_000A_0008_000D_0007_0007_0008_0004)
	{
		if (false)
		{
			_ = -1;
		}
		int num = _000A_0001_000F_0011_0001_000E_0009_0005(_0004_000A_0008_000D_0007_0007_0008_0004);
		int sourceIndex = _0009_0006_0015_000B_0009_0009(_0004_000A_0008_000D_0007_0007_0008_0004);
		byte[] array = new byte[num];
		if (false)
		{
			_ = -1;
		}
		byte[] array2 = (byte[])(object)array;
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
		if (false)
		{
			_ = 6;
		}
		Array.Copy((Array)(object)_0004_000A_0008_000D_0007_0007_0008_0004, sourceIndex, (Array)(object)array2, 0, num);
		return array2;
	}

	public static byte[] _0014_000A_0019_0001_0001_0007(byte[] _0004_000A_0008_000D_0007_0007_0008_0004)
	{
		int num = 0;
		int num2 = 0;
		if (false)
		{
			_ = 3;
		}
		if (false)
		{
			_ = 7;
		}
		int num3 = _000F_0012_0005_0007_0002_000C(_0004_000A_0008_000D_0007_0007_0008_0004);
		if (false)
		{
			_ = 4;
		}
		if (num3 == 1)
		{
			if (1 == 0)
			{
				_ = 7;
			}
			num2 = _000F_0016_0016_0004_0008_0006(_0004_000A_0008_000D_0007_0007_0008_0004);
			num = _000C_0008_0004_000E_0010_0004_0005_0004(_0004_000A_0008_000D_0007_0007_0008_0004);
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = -1;
		}
		byte[] array = new byte[num];
		if (1 == 0)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		byte[] array2 = (byte[])(object)array;
		int sourceIndex = num2;
		if (false)
		{
			_ = 1;
		}
		Array.Copy((Array)(object)_0004_000A_0008_000D_0007_0007_0008_0004, sourceIndex, (Array)(object)array2, 0, num);
		return array2;
	}

	public static int[] _0006_000C_0007_000D_000A_000E(byte[] _0004_000A_0008_000D_0007_0007_0008_0004)
	{
		int[] array = (int[])(object)new int[2];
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
			_ = 4;
		}
		if (false)
		{
			_ = 7;
		}
		if (_0003_0006_0005_0002_000F_0001(_0004_000A_0008_000D_0007_0007_0008_0004) == 1)
		{
			array[0] = 0;
			array[1] = 8;
		}
		else
		{
			short num = _0004_000A_0008_000D_0007_0007_0008_0004[0];
			short num2 = (short)((short)(_0004_000A_0008_000D_0007_0007_0008_0004[1] & 0xF) << 8);
			short num3 = num;
			if (false)
			{
				_ = 4;
			}
			int num4 = num2 | num3;
			if (1 == 0)
			{
				_ = 3;
			}
			num = (short)num4;
			if ((num & _0012_0012_0010_000E_0001_000B) == _0012_0012_0010_000E_0001_000B)
			{
				if (false)
				{
					_ = -1;
				}
				array[0] = 1;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			array[1] = _000C_0004_000F_000E_000B_000A_0008_0005(2, _0004_000A_0008_000D_0007_0007_0008_0004);
		}
		return array;
	}

	private static void _000C_000D_000B_000C_0004_0001_000B_000B(uint _000D_0001_0007_0003_0003_0005)
	{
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
			_ = 4;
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
			_ = 7;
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
			_ = 2;
		}
		byte[] array = _0001_001B_0008_0010_0011_0007._0006_0005_0001_0002_0002_0006_0001_0003_0001_0003_0002_0004(_000D_0001_0007_0003_0003_0005, 16);
		_000B_0006_000D_0006_0009_0001_0004_0003._0016_0010_000E_0015_0007_0014(array);
		jkl9t4j = array;
	}

	private static void _0008_0009_0004_000A_000C_000E_000F_0004(byte[] _0001_0004_0006_0003_0001_0002_0004_0003_0004_0006)
	{
		int num = 0;
		while (true)
		{
			if (false)
			{
				_ = 8;
			}
			if (num >= _0001_0004_0006_0003_0001_0002_0004_0003_0004_0006.Length)
			{
				break;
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
				_ = 8;
			}
			int num2 = num;
			if (1 == 0)
			{
				_ = 0;
			}
			Console.Write($"{(byte)_0001_0004_0006_0003_0001_0002_0004_0003_0004_0006[num2]:X2} ");
			if (false)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 7;
			}
			if (num % 16 == 15)
			{
				Console.Write("\n\t");
			}
			num++;
		}
		Console.Write("\n");
		if (false)
		{
			_ = 2;
		}
	}

	private static byte[] _0006_0002_0009_0009_0004_0003_0006_0001_0007_0005(uint _000E_000D_000D_0011_000F_000D_000D_0002, int _0008_0004_000C_0002_0008_0001_0004_0002, uint _0017_0012_0019_0007_0019_000F)
	{
		byte[] array = _0001_001B_0008_0010_0011_0007._0006_0005_0001_0002_0002_0006_0001_0003_0001_0003_0002_0004(_000E_000D_000D_0011_000F_000D_000D_0002, _0008_0004_000C_0002_0008_0001_0004_0002);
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
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		byte[] _000C_000D_0014_0005_0012_000F = array;
		byte[] array2 = jkl9t4j;
		if (1 == 0)
		{
			_ = 2;
		}
		if (array2 == null)
		{
			_000C_000D_000B_000C_0004_0001_000B_000B(_0017_0012_0019_0007_0019_000F);
		}
		if (_0017_0012_0019_0007_0019_000F != 0)
		{
			if (false)
			{
				_ = -1;
			}
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004 obj = default(_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._000F_0004_000F_0007_000A_0004);
			if (false)
			{
				_ = 2;
			}
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0007_0004_0004_0004_0005_0006_0001_0007_0001_0007(ref obj, jkl9t4j, jkl9t4j.Length);
			_0003_0005_0005_0004_0001_0004_0006_0007_0003_0005._0005_0003_0003_0005_0003_0003_0005_0007_0007_0001(ref obj, _000C_000D_0014_0005_0012_000F, ref _000C_000D_0014_0005_0012_000F, _0008_0004_000C_0002_0008_0001_0004_0002);
		}
		return _000C_000D_0014_0005_0012_000F;
	}

	private static byte[] _0019_000D_0014_0016_001D_000D(uint _0001_0004_000F_0010_000C_0014, uint _000B_0007_000F_0009_0009_0002_0009_0007, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002)
	{
		byte[] array = null;
		if (_000B_0007_000F_0009_0009_0002_0009_0007 != 0)
		{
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
			if (false)
			{
				_ = 3;
			}
			return _0001_001B_0008_0010_0011_0007._0006_0005_0001_0002_0002_0006_0001_0003_0001_0003_0002_0004(_0001_0004_000F_0010_000C_0014, (int)_000B_0007_000F_0009_0009_0002_0009_0007);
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
			_ = -1;
		}
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 7;
		}
		return (byte[])(object)new byte[0];
	}

	private static byte[] _0001_0009_0005_0003_0008_0008_0001_0008_0007_0003(uint _0001_0004_000F_0010_000C_0014, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002)
	{
		if (false)
		{
			_ = 8;
		}
		byte[] array2;
		if (_0001_0004_000F_0010_000C_0014 != 0)
		{
			try
			{
				byte[] array = _0001_001B_0008_0010_0011_0007._0006_0005_0001_0002_0002_0006_0001_0003_0001_0003_0002_0004(_0001_0004_000F_0010_000C_0014, 4);
				int _0014_0005_0001_0009_0003_0006 = 0;
				if (1 == 0)
				{
					_ = 6;
				}
				int num = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(array, ref _0014_0005_0001_0009_0003_0006);
				array2 = _0001_001B_0008_0010_0011_0007._0006_0005_0001_0002_0002_0006_0001_0003_0001_0003_0002_0004(_0001_0004_000F_0010_000C_0014 + (uint)_0014_0005_0001_0009_0003_0006, num);
			}
			catch (Exception)
			{
				Exception ex = new Exception("sense reading local var sig error: " + _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.Name);
				if (false)
				{
					_ = 4;
				}
				if (1 == 0)
				{
					_ = -1;
				}
				if (1 == 0)
				{
					_ = 4;
				}
				throw ex;
			}
		}
		else
		{
			if (1 == 0)
			{
				_ = 8;
			}
			array2 = (byte[])(object)new byte[0];
		}
		byte[] result = array2;
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		return result;
	}

	public static _0018_000B_000D_001C_0012_0007 _0002_0008_0018_000C_001B_0018(object _0003_000C_0004_000C_0004_000C, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, uint _000E_000D_000D_0011_000F_000D_000D_0002, int _0008_0004_000C_0002_0008_0001_0004_0002, uint _0001_0004_000F_0010_000C_0014, uint _000B_0007_000F_0009_0009_0002_0009_0007, uint _0002_0005_0002_0006_0007_000B_000D_0009, uint _0017_0012_0019_0007_0019_000F, int _0014_0005_0001_0009_0003_0006)
	{
		try
		{
			Type type = null;
			if (_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.DeclaringType != null)
			{
				type = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.DeclaringType;
			}
			else if (_0003_000C_0004_000C_0004_000C != null)
			{
				type = ((object)_0003_000C_0004_000C_0004_000C).GetType();
			}
			_0006_000F_000C_0012_0008_000B key = default(_0006_000F_000C_0012_0008_000B);
			key._0003_0012_000B_0008_000B_0010_000A_0002 = type;
			key._0014_0005_0001_0009_0003_0006 = _0014_0005_0001_0009_0003_0006;
			bool flag = false;
			_0002_0002_000C_0012_0004_0016 value;
			lock (lkj2irj)
			{
				flag = lkj2irj.TryGetValue(key, out value);
			}
			if (flag)
			{
				if (value._0013_000A_000D_0003_0009_0012 != type)
				{
					throw new _000A_0008_0011_0005_0014_0014_000B_0002("sense: fail to match method owner type");
				}
				if (false)
				{
					_ = 3;
				}
				return value._0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002;
			}
			_0018_000B_000D_001C_0012_0007 obj = null;
			byte[] array = _0019_000D_0014_0016_001D_000D(_0001_0004_000F_0010_000C_0014, _000B_0007_000F_0009_0009_0002_0009_0007, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002);
			byte[] array2 = _0001_0009_0005_0003_0008_0008_0001_0008_0007_0003(_0002_0005_0002_0006_0007_000B_000D_0009, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002);
			byte[] array3 = _0006_0002_0009_0009_0004_0003_0006_0001_0007_0005(_000E_000D_000D_0011_000F_000D_000D_0002, _0008_0004_000C_0002_0008_0001_0004_0002, _0017_0012_0019_0007_0019_000F);
			byte[] array4 = _0005_0005_0001_000A(array3);
			byte[] array5 = _0014_000A_0019_0001_0001_0007(array3);
			int[] array6 = _0006_000C_0007_000D_000A_000E(array3);
			obj = (value._0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002 = _0002_0007_000A_0006_0001_0009_0002_0001(_0003_000C_0004_000C_0004_000C, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, array4, array, array2, array5, array6, _0014_0005_0001_0009_0003_0006));
			value._0013_000A_000D_0003_0009_0012 = type;
			Dictionary<_0006_000F_000C_0012_0008_000B, _0002_0002_000C_0012_0004_0016> obj2 = lkj2irj;
			Monitor.Enter(obj2);
			try
			{
				lkj2irj[key] = value;
			}
			finally
			{
				if (false)
				{
					_ = 5;
				}
				Monitor.Exit(obj2);
			}
			return obj;
		}
		catch (_000A_0008_0011_0005_0014_0014_000B_0002 obj3)
		{
			throw obj3;
		}
		catch (ThreadAbortException)
		{
			if (false)
			{
				_ = 3;
			}
			return null;
		}
		catch (Exception ex2)
		{
			try
			{
				StackTrace stackTrace = new StackTrace();
				string text = "";
				for (int i = 0; i < stackTrace.FrameCount; i++)
				{
					MethodBase method = stackTrace.GetFrame(i).GetMethod();
					Type reflectedType = method.ReflectedType;
					if (false)
					{
						_ = 1;
					}
					if (reflectedType != null)
					{
						text = text + method.ReflectedType.ToString() + "\n";
					}
				}
				throw new _000A_0008_0011_0005_0014_0014_000B_0002("sense: " + ex2.Message + "\n" + text);
			}
			catch (Exception)
			{
				if (1 == 0)
				{
					_ = 2;
				}
			}
			Exception ex4 = new Exception("sense: " + ex2.Message);
			if (false)
			{
				_ = 3;
			}
			throw ex4;
		}
	}

	public static void _000C_0005_000E_000E_0002_0002_0001_0003()
	{
		if (false)
		{
			_ = 0;
		}
		MethodBase.GetCurrentMethod();
		new object();
		if (false)
		{
			_ = 7;
		}
		((MethodBase)null).Invoke((object)null, (object[])null);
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
			_ = -1;
		}
	}

	private static string _0002_0006_0014_0002_0003_0012(Type _0007_0010_0005_0005_0011_000D_000D_0005)
	{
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
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		if (_0007_0010_0005_0005_0011_000D_000D_0005 != null)
		{
			string result = _0007_0010_0005_0005_0011_000D_000D_0005.ToString();
			if (false)
			{
				_ = 5;
			}
			return result;
		}
		if (false)
		{
			_ = 2;
		}
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		return "null_type";
	}

	public static _0018_000B_000D_001C_0012_0007 _0002_0007_000A_0006_0001_0009_0002_0001(object _0003_000C_0004_000C_0004_000C, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, byte[] _0013_000B_0006_0013_000E_000B, byte[] _0002_0007_0008_0011_0005_000F, byte[] _0010_0017_0012_0005_0003_0002, byte[] _0006_0004_0003_0002_0004_0009_0008_0001_0004_0003, int[] _0004_0002_0002_0004_0001_0001_0002_0004_0001_0003_0001_0004_0001_0001_0003_0002, int _0014_0005_0001_0009_0003_0006)
	{
		Type type = null;
		Type type2 = null;
		_ = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.MetadataToken;
		MethodBase methodBase = null;
		int num = 0;
		DynamicILInfo dynamicILInfo = null;
		if (_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.DeclaringType != null)
		{
			type = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.DeclaringType;
		}
		else if (_0003_000C_0004_000C_0004_000C != null)
		{
			type = ((object)_0003_000C_0004_000C_0004_000C).GetType();
		}
		if (type == null)
		{
			methodBase = MethodBase.GetMethodFromHandle(_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.MethodHandle);
		}
		else
		{
			RuntimeMethodHandle methodHandle = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.MethodHandle;
			if (false)
			{
				_ = 3;
			}
			MethodBase methodFromHandle = MethodBase.GetMethodFromHandle(methodHandle, type.TypeHandle);
			if (1 == 0)
			{
				_ = -1;
			}
			methodBase = methodFromHandle;
		}
		type2 = ((!_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.IsConstructor && !(_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.Name == ".cctor")) ? ((MethodInfo)methodBase).ReturnType : Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(void).TypeHandle));
		ParameterInfo[] parameters = methodBase.GetParameters();
		MethodAttributes num2 = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.Attributes & MethodAttributes.Static;
		if (1 == 0)
		{
			_ = -1;
		}
		Type[] array;
		if (num2 != MethodAttributes.Static)
		{
			if (1 == 0)
			{
				_ = 4;
			}
			array = new Type[parameters.Length + 1];
			array[0] = type;
		}
		else
		{
			array = new Type[parameters.Length];
		}
		for (num = 0; num < parameters.Length; num++)
		{
			array[num + array.Length - parameters.Length] = parameters[num].ParameterType;
		}
		_0018_000B_000D_001C_0012_0007 obj = null;
		obj = ((type != null) ? new _0018_000B_000D_001C_0012_0007(_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.Name + "_", type2, array, type, skipVisibility: true) : new _0018_000B_000D_001C_0012_0007(_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.Name + "_", type2, array, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.Module, skipVisibility: true));
		dynamicILInfo = obj._0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.GetDynamicILInfo();
		if (_0004_0002_0002_0004_0001_0001_0002_0004_0001_0003_0001_0004_0001_0001_0003_0002[0] == 1)
		{
			obj._0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.InitLocals = true;
		}
		_0007_0004_0005_0002_0007_0005_0008_0006_0003_0007(_0013_000B_0006_0013_000E_000B, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, type, dynamicILInfo, _0004_0002_0002_0004_0001_0001_0002_0004_0001_0003_0001_0004_0001_0001_0003_0002);
		if (false)
		{
			_ = 0;
		}
		SignatureHelper _0003_0003_0005_0003_0001_0004_0003_0005_0004_0006_0003_0004 = SignatureHelper.GetLocalVarSigHelper();
		Type[] array2 = null;
		if (false)
		{
			_ = 1;
		}
		Type[] array3 = null;
		if (type != null && type.IsGenericType)
		{
			array2 = type.GetGenericArguments();
		}
		bool isGenericMethod = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.IsGenericMethod;
		if (false)
		{
			_ = -1;
		}
		if (isGenericMethod)
		{
			array3 = _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002.GetGenericArguments();
		}
		if (1 == 0)
		{
			_ = 7;
		}
		if (_0002_0007_0008_0011_0005_000F.Length != 0)
		{
			if (_000C_0008_000C_0013_0011_0007(_0002_0007_0008_0011_0005_000F, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, dynamicILInfo, ref _0003_0003_0005_0003_0001_0004_0003_0005_0004_0006_0003_0004, array2, array3))
			{
				if (false)
				{
					_ = 4;
				}
				dynamicILInfo.SetLocalSignature(_0003_0003_0005_0003_0001_0004_0003_0005_0004_0006_0003_0004.GetSignature());
			}
			else
			{
				dynamicILInfo.SetLocalSignature(_0010_0017_0012_0005_0003_0002);
			}
		}
		else
		{
			dynamicILInfo.SetLocalSignature((byte[])(object)new byte[2] { 7, 0 });
		}
		if (_0006_0004_0003_0002_0004_0009_0008_0001_0004_0003.Length != 0)
		{
			_000D_0011_000A_0005_0016_0005(_0006_0004_0003_0002_0004_0009_0008_0001_0004_0003, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, dynamicILInfo, type);
		}
		if (obj == null)
		{
			throw new Exception("sense: Internal error: dynamic method is null");
		}
		return obj;
	}

	public static void _0007_0004_0005_0002_0007_0005_0008_0006_0003_0007(byte[] _0013_000B_0006_0013_000E_000B, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, Type _0003_0012_000B_0008_000B_0010_000A_0002, DynamicILInfo _0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, int[] _0004_0002_0002_0004_0001_0001_0002_0004_0001_0003_0001_0004_0001_0001_0003_0002)
	{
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
			_ = 4;
		}
		int num = _0013_000B_0006_0013_000E_000B.Length;
		if (1 == 0)
		{
			_ = 8;
		}
		byte[] array = (byte[])(object)new byte[num];
		Array.Copy((Array)(object)_0013_000B_0006_0013_000E_000B, (Array)(object)array, _0013_000B_0006_0013_000E_000B.Length);
		_0019_000C_000E_0010_0018_000D obj = new _0019_000C_000E_0010_0018_000D(_0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, _0013_000B_0006_0013_000E_000B);
		_0004_0006_0005_0001_0002_0004_0002_0007_0003_0005 obj2 = new _0004_0006_0005_0001_0002_0004_0002_0007_0003_0005(_0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, array, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, _0003_0012_000B_0008_000B_0010_000A_0002);
		if (false)
		{
			_ = 3;
		}
		_0004_0006_0005_0001_0002_0004_0002_0007_0003_0005 obj3 = obj2;
		if (1 == 0)
		{
			_ = -1;
		}
		obj._0004_0001_0002_0004_0003_0002_0001_0005_0001_0003_0002_0003(obj3);
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		_0002_0003_0005_0003_0001_0003_0005_0003_0005_0003.SetCode(array, _0004_0002_0002_0004_0001_0001_0002_0004_0001_0003_0001_0004_0001_0001_0003_0002[1]);
		if (1 == 0)
		{
			_ = 4;
		}
	}

	public static bool _000C_0008_000C_0013_0011_0007(byte[] _0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, DynamicILInfo _0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, ref SignatureHelper _0003_0003_0005_0003_0001_0004_0003_0005_0004_0006_0003_0004, Type[] _0003_0002_0001_0002_0004_0002_0004_0003_0001_0004_0001_0002_0003_0002, Type[] _001C_001D_000F_001C_001A_0010)
	{
		int _0014_0005_0001_0009_0003_0006 = 0;
		if (false)
		{
			_ = 3;
		}
		bool result = true;
		int num = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
		if (false)
		{
			_ = 7;
		}
		if (num == 7)
		{
			int num2 = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			if (1 == 0)
			{
				_ = 8;
			}
			int num3 = num2;
			for (int i = 0; i < num3; i++)
			{
				if (false)
				{
					_ = 8;
				}
				if (1 == 0)
				{
					_ = 3;
				}
				Type type = _0014_000A_0010_0017_0016_0007(_0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, _0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006, _0003_0002_0001_0002_0004_0002_0004_0003_0001_0004_0001_0002_0003_0002, _001C_001D_000F_001C_001A_0010);
				if (type == null)
				{
					Exception ex = new Exception("fail to get_local_type");
					if (1 == 0)
					{
						_ = -1;
					}
					throw ex;
				}
				_0003_0003_0005_0003_0001_0004_0003_0005_0004_0006_0003_0004.AddArgument(type);
				if (1 == 0)
				{
					_ = 6;
				}
				if (1 == 0)
				{
					_ = 5;
				}
			}
		}
		if (1 == 0)
		{
			_ = 4;
		}
		return result;
	}

	public static Type _0014_000A_0010_0017_0016_0007(DynamicILInfo _0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, byte[] _0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref int _0014_0005_0001_0009_0003_0006, Type[] _0003_0002_0001_0002_0004_0002_0004_0003_0001_0004_0001_0002_0003_0002, Type[] _001C_001D_000F_001C_001A_0010)
	{
		Type result = null;
		Module module = Assembly.GetExecutingAssembly().GetModules()[0];
		byte num = _0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006[_0014_0005_0001_0009_0003_0006];
		_0014_0005_0001_0009_0003_0006++;
		int num2 = 0;
		switch ((_0007_0005_0007_0004_0004_0006_0005_0005_0004_0006)num)
		{
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._000C_000A_000E_0016_000C_0003:
			result = null;
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0004_000B_0005_000B_000B_000B_0005_000B:
			result = Type.GetType("System.Void");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0004_0011_000F_000D_0012_0001:
			result = Type.GetType("System.Boolean");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._000A_000A_0012_0019_0002_0003:
			result = Type.GetType("System.Char");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0015_0002_000C_0011_0001_0010:
			if (false)
			{
				_ = 6;
			}
			result = Type.GetType("System.SByte");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0013_0014_0014_0007_0012_000A_0001_0002:
			result = Type.GetType("System.Byte");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0007_0004_000E_000C_0007_0002_000C_0007:
		{
			Type type3 = Type.GetType("System.Int16");
			if (1 == 0)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			result = type3;
			break;
		}
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0007_0009_0001_0005_0001_0002_0005_0001:
			result = Type.GetType("System.UInt16");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0005_0001_0005_0002_0005_0001_0002_0003_0004_0003_0002_0005_0001_0002:
			result = Type.GetType("System.Int32");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0016_0016_0011_0004_0019_0001:
			result = Type.GetType("System.UInt32");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0004_0001_0005_0007_0003_0008_0006_0008_0008_0003:
			result = Type.GetType("System.Int64");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0003_0006_0006_0018_0019_0009:
			if (1 == 0)
			{
				_ = 5;
			}
			result = Type.GetType("System.UInt64");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._000E_0010_000D_000B_0007_000D_0002_0003:
			result = Type.GetType("System.Single");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0005_0005_0007_0007_000A_0006_0001_0004:
			result = Type.GetType("System.Double");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0018_000E_0015_0014_0013_0009:
			result = Type.GetType("System.String");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._001D_0001_0017_0019:
			result = _0014_000A_0010_0017_0016_0007(_0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, _0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006, _0003_0002_0001_0002_0004_0002_0004_0003_0001_0004_0001_0002_0003_0002, _001C_001D_000F_001C_001A_0010).MakeByRefType();
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0007_0004_000E_0005_0003_000B_0001_000B:
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0003_000E_000F_0004_0006_0009_0006_000D:
		{
			int metadataToken2 = _0011_000A_0019_000B_000A_0010(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			result = module.ResolveType(metadataToken2);
			break;
		}
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0007_0008_0001_0008_0006_0007_0006_0004_0002_0003:
		{
			Type type2 = _0014_000A_0010_0017_0016_0007(_0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, _0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006, _0003_0002_0001_0002_0004_0002_0004_0003_0001_0004_0001_0002_0003_0002, _001C_001D_000F_001C_001A_0010);
			if (type2 == null)
			{
				break;
			}
			int num7 = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			int num8 = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			int[] array2 = (int[])(object)new int[num7];
			for (num2 = 0; num2 < num8; num2++)
			{
				array2[num2] = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			}
			int num9 = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			int[] array3 = (int[])(object)new int[num9];
			for (num2 = 0; num2 < num9; num2++)
			{
				int num10 = num2;
				if (1 == 0)
				{
					_ = 5;
				}
				if (1 == 0)
				{
					_ = 0;
				}
				array3[num10] = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			}
			result = Array.CreateInstance(type2, array2, array3).GetType();
			break;
		}
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._000F_0007_000A_0007_000B_000E_0001_0004:
		{
			_0007_0005_0007_0004_0004_0006_0005_0005_0004_0006 obj = (_0007_0005_0007_0004_0004_0006_0005_0005_0004_0006)_0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			if (obj != _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0007_0004_000E_0005_0003_000B_0001_000B && obj != _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0003_000E_000F_0004_0006_0009_0006_000D)
			{
				break;
			}
			int metadataToken = _0011_000A_0019_000B_000A_0010(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			int num5 = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			Type[] array = new Type[num5];
			num2 = 0;
			while (true)
			{
				int num6 = num2;
				if (1 == 0)
				{
					_ = 7;
				}
				if (num6 < num5)
				{
					if (1 == 0)
					{
						_ = 3;
					}
					array[num2] = _0014_000A_0010_0017_0016_0007(_0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, _0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006, _0003_0002_0001_0002_0004_0002_0004_0003_0001_0004_0001_0002_0003_0002, _001C_001D_000F_001C_001A_0010);
					num2++;
					continue;
				}
				break;
			}
			result = module.ResolveType(metadataToken).MakeGenericType(array);
			break;
		}
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0003_0009_0005_0001_0009_0001_0008_0004_0002_0003:
			result = Type.GetType("System.IntPtr");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0004_0018_0019_0004_0012_0010:
			result = Type.GetType("System.UIntPtr");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0002_000A_0010_000A_0007_000F_0010_0004:
			result = Type.GetType("System.Object");
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0001_0010_0015_0001_0008_0008:
		{
			Type type = _0014_000A_0010_0017_0016_0007(_0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, _0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006, _0003_0002_0001_0002_0004_0002_0004_0003_0001_0004_0001_0002_0003_0002, _001C_001D_000F_001C_001A_0010);
			if (type != null)
			{
				result = Array.CreateInstance(type, 0).GetType();
			}
			break;
		}
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._000A_0002_000C_000E_0016_0008:
		{
			int num4 = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			if (_001C_001D_000F_001C_001A_0010 != null)
			{
				result = _001C_001D_000F_001C_001A_0010[num4];
			}
			break;
		}
		default:
			throw new Exception("sense: unkown local type in sig");
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0008_0004_0005_0008_0006_0001_0001_0002_0005_0002:
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._000B_000D_000C_0005_0003_0006:
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._000E_0018_0019_000B_0004_000A:
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0002_000C_000B_000D_0008_000B_0008_0002:
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._000E_0018_000E_0005_000D_001A:
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._000C_000C_000A_0002_0007_0001_000A_0008:
			break;
		case _0007_0005_0007_0004_0004_0006_0005_0005_0004_0006._0002_001E_0003_0016_0017_0007:
		{
			if (1 == 0)
			{
				_ = 3;
			}
			int num3 = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0003_0004_0005_0005_0002_0002_0002_0005_0002_0003_0003_0006, ref _0014_0005_0001_0009_0003_0006);
			if (_0003_0002_0001_0002_0004_0002_0004_0003_0001_0004_0001_0002_0003_0002 != null)
			{
				result = _0003_0002_0001_0002_0004_0002_0004_0003_0001_0004_0001_0002_0003_0002[num3];
			}
			break;
		}
		}
		return result;
	}

	public static int _0011_000A_0019_000B_000A_0010(byte[] _0002_0007_000D_000D_000B_0003_000E_0007, ref int _0014_0005_0001_0009_0003_0006)
	{
		if (1 == 0)
		{
			_ = 3;
		}
		byte num = _0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006];
		int num2 = _0014_0005_0001_0009_0003_0006;
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 8;
		}
		if (false)
		{
			_ = 1;
		}
		int num3 = num2 + 1;
		if (1 == 0)
		{
			_ = 7;
		}
		int num4 = num + (_0002_0007_000D_000D_000B_0003_000E_0007[num3] << 8);
		int num5 = _0014_0005_0001_0009_0003_0006;
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		int num6 = num4 + (_0002_0007_000D_000D_000B_0003_000E_0007[num5 + 2] << 16);
		if (false)
		{
			_ = 2;
		}
		int result = num6 + (_0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006 + 3] << 24);
		if (false)
		{
			_ = 8;
		}
		_0014_0005_0001_0009_0003_0006 += 4;
		return result;
	}

	public static int _000F_0003_0001_000E_0005_0013(byte[] _0002_0007_000D_000D_000B_0003_000E_0007, ref int _0014_0005_0001_0009_0003_0006)
	{
		int num = _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(_0002_0007_000D_000D_000B_0003_000E_0007, ref _0014_0005_0001_0009_0003_0006);
		int num2 = num & 3;
		if (false)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 4;
		}
		switch (num2)
		{
		case 0:
		{
			int num4 = 0x2000000 | (num >> 2);
			if (false)
			{
				_ = 2;
			}
			num = num4;
			break;
		}
		case 1:
		{
			int num5 = num;
			if (1 == 0)
			{
				_ = -1;
			}
			num = 0x1000000 | (num5 >> 2);
			break;
		}
		case 2:
			if (false)
			{
				_ = -1;
			}
			num = 0x1B000000 | (num >> 2);
			if (false)
			{
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			break;
		case 3:
		{
			if (false)
			{
				_ = 0;
			}
			int num3 = num;
			if (false)
			{
				_ = -1;
			}
			num = 0x72000000 | (num3 >> 2);
			break;
		}
		}
		return num;
	}

	public static int _0003_0007_0008_0007_0004_0007_0003_0007_0004_0006(byte[] _0002_0007_000D_000D_000B_0003_000E_0007, ref int _0014_0005_0001_0009_0003_0006)
	{
		int num = 0;
		byte num2 = _0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006];
		if (1 == 0)
		{
			_ = 2;
		}
		if ((num2 & 0x80) == 0)
		{
			num = _0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006];
			_0014_0005_0001_0009_0003_0006++;
			if (1 == 0)
			{
				_ = 0;
			}
		}
		else if ((_0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006] & 0xC0) == 128)
		{
			byte num3 = _0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006];
			if (1 == 0)
			{
				_ = 1;
			}
			num = ((num3 & 0x3F) << 8) | _0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006 + 1];
			_0014_0005_0001_0009_0003_0006 += 2;
		}
		else
		{
			if (1 == 0)
			{
				_ = 5;
			}
			if ((_0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006] & 0xE0) == 192)
			{
				int num4 = ((_0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006] & 0x1F) << 24) | (_0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006 + 1] << 16);
				if (1 == 0)
				{
					_ = 7;
				}
				int num5 = num4 | (_0002_0007_000D_000D_000B_0003_000E_0007[_0014_0005_0001_0009_0003_0006 + 2] << 8);
				int num6 = _0014_0005_0001_0009_0003_0006 + 3;
				if (false)
				{
					_ = 6;
				}
				if (1 == 0)
				{
					_ = 6;
				}
				int num7 = num5 | _0002_0007_000D_000D_000B_0003_000E_0007[num6];
				if (1 == 0)
				{
					_ = 4;
				}
				num = num7;
				_0014_0005_0001_0009_0003_0006 += 4;
			}
		}
		int result = num;
		if (1 == 0)
		{
			_ = 0;
		}
		return result;
	}

	public static void _000D_0011_000A_0005_0016_0005(byte[] _0001_0017_0017_0013_000E_000A, MethodBase _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, DynamicILInfo _0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, Type _0003_0012_000B_0008_000B_0010_000A_0002)
	{
		if (_0001_0017_0017_0013_000E_000A == null)
		{
			return;
		}
		bool flag = false;
		if (1 == 0)
		{
			_ = 4;
		}
		int num = 0;
		int num2 = 0;
		byte[] array = (byte[])(object)new byte[_0001_0017_0017_0013_000E_000A.Length];
		Array.Copy((Array)(object)_0001_0017_0017_0013_000E_000A, (Array)(object)array, _0001_0017_0017_0013_000E_000A.Length);
		if (_0001_0017_0017_0013_000E_000A.Length != 0 && (_0001_0017_0017_0013_000E_000A[0] & 0x3F) == 1)
		{
			if (false)
			{
				_ = 8;
			}
			if ((_0001_0017_0017_0013_000E_000A[0] & 0x40) == 64)
			{
				flag = true;
			}
			int num3;
			if (!flag)
			{
				if (false)
				{
					_ = 6;
				}
				num3 = array[1];
			}
			else
			{
				num3 = _0007_0007_0004_0003_0004_0007_0004_0001_0004_0002(1, array);
			}
			num = num3;
			num2 = 4;
			while (num2 < num)
			{
				int num4;
				if (!flag)
				{
					num4 = _000C_0004_000F_000E_000B_000A_0008_0005(num2, array);
				}
				else
				{
					int num5 = num2;
					if (false)
					{
						_ = 0;
					}
					num4 = _000F_0014_001A_0010_0004_0003(num5, array);
				}
				if ((num4 & 1) != 1)
				{
					int num6 = num2 + (flag ? 20 : 8);
					if (false)
					{
						_ = -1;
					}
					if (false)
					{
						_ = 6;
					}
					int num7 = _000F_0014_001A_0010_0004_0003(num6, array);
					if (((uint)num7 & 0xFFFFFFu) != 0)
					{
						int num8 = num7;
						if (false)
						{
							_ = 8;
						}
						if (false)
						{
							_ = 7;
						}
						num7 = _0002_0002_0004_0004_0002_0001_0003_0004_0002_0003_0003_0003_0003_0004(num8, _0002_0003_0005_0003_0001_0003_0005_0003_0005_0003, _0004_0002_0004_0002_0004_0002_0003_0002_0003_0001_0002_0001_0003_0004_0002_0002, _0003_0012_000B_0008_000B_0010_000A_0002);
						if (((uint)num7 & 0xFFFFFFu) != 0)
						{
							_000C_000B_000A_0017_000B_0006(num7, num2 + (flag ? 20 : 8), array);
						}
					}
					else
					{
						_000C_000B_000A_0017_000B_0006(0, num2 + (flag ? 20 : 8), array);
					}
				}
				int num9 = num2;
				int num10;
				if (!flag)
				{
					num10 = 12;
				}
				else
				{
					if (1 == 0)
					{
						_ = 4;
					}
					num10 = 24;
				}
				num2 = num9 + num10;
			}
		}
		_0002_0003_0005_0003_0001_0003_0005_0003_0005_0003.SetExceptions(array);
	}

	private static void _000C_000B_000A_0017_000B_0006(int _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002, int _0014_0005_0001_0009_0003_0006, byte[] _0002_0004_0004_0003_0004_0002_0004_0004_0001_0002_0004_0001_0002_0001)
	{
		int num = _0014_0005_0001_0009_0003_0006;
		if (false)
		{
			_ = 4;
		}
		_0014_0005_0001_0009_0003_0006 = num + 1;
		_0002_0004_0004_0003_0004_0002_0004_0004_0001_0002_0004_0001_0002_0001[num] = (byte)_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
		if (false)
		{
			_ = 1;
		}
		int num2 = _0014_0005_0001_0009_0003_0006;
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 5;
		}
		int num3 = num2 + 1;
		if (1 == 0)
		{
			_ = 0;
		}
		_0014_0005_0001_0009_0003_0006 = num3;
		_0002_0004_0004_0003_0004_0002_0004_0004_0001_0002_0004_0001_0002_0001[num2] = (byte)(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 8);
		if (1 == 0)
		{
			_ = 4;
		}
		_0002_0004_0004_0003_0004_0002_0004_0004_0001_0002_0004_0001_0002_0001[_0014_0005_0001_0009_0003_0006++] = (byte)(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 16);
		int num4 = _0014_0005_0001_0009_0003_0006++;
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		_0002_0004_0004_0003_0004_0002_0004_0004_0001_0002_0004_0001_0002_0001[num4] = (byte)(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 24);
		if (false)
		{
			_ = 2;
		}
	}

	public static int _000C_0004_000F_000E_000B_000A_0008_0005(int _0014_0005_0001_0009_0003_0006, byte[] _0003_0006_000F_000F_000B_000D_0005_0003)
	{
		if (1 == 0)
		{
			_ = 5;
		}
		byte num = _0003_0006_000F_000F_000B_000D_0005_0003[_0014_0005_0001_0009_0003_0006];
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
			_ = 8;
		}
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
			_ = -1;
		}
		return num | (_0003_0006_000F_000F_000B_000D_0005_0003[_0014_0005_0001_0009_0003_0006 + 1] << 8);
	}

	public static void _001B_0005_000D_0008_0014_0012(int _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002, int _0014_0005_0001_0009_0003_0006, byte[] _0003_0006_000F_000F_000B_000D_0005_0003)
	{
		if (false)
		{
			_ = 5;
		}
		int num = _0014_0005_0001_0009_0003_0006;
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		_0014_0005_0001_0009_0003_0006 = num + 1;
		_0003_0006_000F_000F_000B_000D_0005_0003[num] = (byte)_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002;
		int num2 = _0014_0005_0001_0009_0003_0006++;
		int num3 = _0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 8;
		if (false)
		{
			_ = 0;
		}
		_0003_0006_000F_000F_000B_000D_0005_0003[num2] = (byte)num3;
		int num4 = _0014_0005_0001_0009_0003_0006;
		int num5 = num4 + 1;
		if (false)
		{
			_ = 3;
		}
		_0014_0005_0001_0009_0003_0006 = num5;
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
			_ = 7;
		}
		_0003_0006_000F_000F_000B_000D_0005_0003[num4] = (byte)(_0001_0007_0003_000A_0005_0006_0003_0004_0009_0002 >> 16);
	}

	public static int _0007_0007_0004_0003_0004_0007_0004_0001_0004_0002(int _0014_0005_0001_0009_0003_0006, byte[] _0003_0006_000F_000F_000B_000D_0005_0003)
	{
		byte num = _0003_0006_000F_000F_000B_000D_0005_0003[_0014_0005_0001_0009_0003_0006];
		if (false)
		{
			_ = 8;
		}
		int num2 = _0014_0005_0001_0009_0003_0006 + 1;
		if (1 == 0)
		{
			_ = 2;
		}
		byte num3 = _0003_0006_000F_000F_000B_000D_0005_0003[num2];
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		int num4 = num3 << 8;
		if (false)
		{
			_ = 2;
		}
		int num5 = num | num4;
		if (1 == 0)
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
		return num5 | (_0003_0006_000F_000F_000B_000D_0005_0003[_0014_0005_0001_0009_0003_0006 + 2] << 16);
	}

	public static int _000F_0014_001A_0010_0004_0003(int _0014_0005_0001_0009_0003_0006, byte[] _0003_0006_000F_000F_000B_000D_0005_0003)
	{
		return _0003_0006_000F_000F_000B_000D_0005_0003[_0014_0005_0001_0009_0003_0006] | (_0003_0006_000F_000F_000B_000D_0005_0003[_0014_0005_0001_0009_0003_0006 + 1] << 8) | (_0003_0006_000F_000F_000B_000D_0005_0003[_0014_0005_0001_0009_0003_0006 + 2] << 16) | (_0003_0006_000F_000F_000B_000D_0005_0003[_0014_0005_0001_0009_0003_0006 + 3] << 24);
	}

	private static uint _0005_0006_000F_0001_0009_0013_000F_0002(int _000A_000F_0010_0008_000E_0011)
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
			_ = 4;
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
		int result = _000A_000F_0010_0008_000E_0011 & -16777216;
		if (1 == 0)
		{
			_ = -1;
		}
		return (uint)result;
	}

	static _000C_0002_0014_0011_001C_0008()
	{
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 0;
		}
		lkj2irj = new Dictionary<_0006_000F_000C_0012_0008_000B, _0002_0002_000C_0012_0004_0016>();
		if (false)
		{
			_ = 2;
		}
		if (1 == 0)
		{
			_ = 2;
		}
		_0001_0002_0008_0007_0008_0007_0002_0005_0004_0006 = 2;
		_0002_0015_000D_0018_000E_0003 = 3;
		_000F_0006_000C_0004_0004_0002_000A_0002 = 8;
		_0012_0012_0010_000E_0001_000B = 16;
		if (false)
		{
			_ = 2;
		}
		jkl9t4j = null;
		_0015_0014_000B_0014_0007_0011 = null;
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 6;
		}
		_0006_0008_000B_0002_000E_0001_0006_0003 = true;
	}
}
public class _000C_0008_000F_000D_001D_000B : _0008_0006_0006_0001_000A_000B_0005_0004._0003_0005_0006_0006_0001_0001_0006_0004_0001_0007<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003>, IEnumerable<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003>, IEnumerable, _0008_0006_0006_0001_000A_000B_0005_0004._0002_0002_0009_0005_0002_0003_0007_0009<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003>
{
	[CompilerGenerated]
	private sealed class _0002_0008_0001_0002_0003_0008_0008_0003_0008_0004 : IEnumerator<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private _0002_0001_0005_0008_0008_0008_0003_0006_0001_0003 _003C_003E2__current;

		public _000C_0008_000F_000D_001D_000B _003C_003E4__this;

		private int _003Ci_003E5__2;

		_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003 IEnumerator<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003>.Current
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
		public _0002_0008_0001_0002_0003_0008_0008_0003_0008_0004(int _003C_003E1__state)
		{
			if (1 == 0)
			{
				_ = 8;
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
			if (1 == 0)
			{
				_ = -1;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 0;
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
			_000C_0008_000F_000D_001D_000B obj = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
			{
				_003C_003E1__state = -1;
				int num2 = _003Ci_003E5__2 + 1;
				if (false)
				{
					_ = 4;
				}
				if (false)
				{
					_ = 1;
				}
				int num3 = num2;
				if (false)
				{
					_ = 6;
				}
				_003Ci_003E5__2 = num3;
				break;
			}
			}
			if (_003Ci_003E5__2 >= obj._0001_0003_0006_0002_0002_0006_0001_000C)
			{
				return false;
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
				_ = 7;
			}
			_003C_003E2__current = obj[_003Ci_003E5__2];
			_003C_003E1__state = 1;
			if (1 == 0)
			{
				_ = 2;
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
	private sealed class _000F_0014_0019_0018_0016_0011 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public _000C_0008_000F_000D_001D_000B _003C_003E4__this;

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
		public _000F_0014_0019_0018_0016_0011(int _003C_003E1__state)
		{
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
				_ = 7;
			}
			if (1 == 0)
			{
				_ = 5;
			}
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			base._002Ector();
			this._003C_003E1__state = _003C_003E1__state;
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
				_ = 0;
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			if (false)
			{
				_ = -1;
			}
			int num = _003C_003E1__state;
			if (false)
			{
				_ = 8;
			}
			if (1 == 0)
			{
				_ = 2;
			}
			_000C_0008_000F_000D_001D_000B obj = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					if (false)
					{
						_ = 8;
					}
					return false;
				}
				if (1 == 0)
				{
					_ = 5;
				}
				_003C_003E1__state = -1;
				int num2 = _003Ci_003E5__2 + 1;
				_003Ci_003E5__2 = num2;
			}
			else
			{
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
			}
			if (_003Ci_003E5__2 < obj._0001_0003_0006_0002_0002_0006_0001_000C)
			{
				_003C_003E2__current = obj[_003Ci_003E5__2];
				if (1 == 0)
				{
					_ = 6;
				}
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

	private unsafe byte* _000A_000E_0006_0017_0009_0004;

	private unsafe _000B_0006_000A_0005_0003_000A* _000A_000A_000D_0002_000A_0009_0009_0003;

	private int _0001_0003_0006_0002_0002_0006_0001_000C;

	public unsafe _0002_0001_0005_0008_0008_0008_0003_0006_0001_0003 this[int index]
	{
		get
		{
			if (index >= _0001_0003_0006_0002_0002_0006_0001_000C)
			{
				IndexOutOfRangeException ex = new IndexOutOfRangeException($"Index {(int)index} out of range {(int)_0001_0003_0006_0002_0002_0006_0001_000C}");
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
				if (false)
				{
					_ = 2;
				}
				if (1 == 0)
				{
					_ = 7;
				}
				throw ex;
			}
			_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003 result = new _0002_0001_0005_0008_0008_0008_0003_0006_0001_0003(_000A_000E_0006_0017_0009_0004, _000A_000A_000D_0002_000A_0009_0009_0003 + index);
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
				_ = 4;
			}
			return result;
		}
	}

	public int Count
	{
		get
		{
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
				_ = 1;
			}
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
				_ = 6;
			}
			return _0001_0003_0006_0002_0002_0006_0001_000C;
		}
	}

	public unsafe _000C_0008_000F_000D_001D_000B(byte* data, ulong offset, int count)
	{
		_000A_000E_0006_0017_0009_0004 = data;
		if (false)
		{
			_ = 5;
		}
		nint num = (nint)offset;
		if (1 == 0)
		{
			_ = 6;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		_000A_000A_000D_0002_000A_0009_0009_0003 = (_000B_0006_000A_0005_0003_000A*)(data + num);
		if (1 == 0)
		{
			_ = 1;
		}
		if (false)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 8;
		}
		_0001_0003_0006_0002_0002_0006_0001_000C = count;
		if (false)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
	}

	public IEnumerator<_0002_0001_0005_0008_0008_0008_0003_0006_0001_0003> GetEnumerator()
	{
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		_0002_0008_0001_0002_0003_0008_0008_0003_0008_0004 obj = new _0002_0008_0001_0002_0003_0008_0008_0003_0008_0004(0);
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		if (false)
		{
			_ = 7;
		}
		if (1 == 0)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 6;
		}
		obj._003C_003E4__this = this;
		return obj;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if (false)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 1;
		}
		_000F_0014_0019_0018_0016_0011 obj = new _000F_0014_0019_0018_0016_0011(0);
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
		obj._003C_003E4__this = this;
		return obj;
	}
}
public class _000D_0010_0005_0011_000D_000A
{
	private unsafe byte* _000A_000E_0006_0017_0009_0004;

	private unsafe _0010_0007_0005_000F_0016_0010* _0003_0005_0002_0012_0007_000F_0001_0003;

	public unsafe ulong Offset
	{
		get
		{
			if (false)
			{
				_ = 0;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			_0010_0007_0005_000F_0016_0010* intPtr = _0003_0005_0002_0012_0007_000F_0001_0003;
			if (1 == 0)
			{
				_ = 4;
			}
			UIntPtr offset = intPtr->Offset;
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
				_ = 7;
			}
			if (false)
			{
				_ = 6;
			}
			if (false)
			{
				_ = -1;
			}
			return (ulong)offset;
		}
	}

	public unsafe _0007_0014_0013_000D_000C_0009 Type
	{
		get
		{
			if (IntPtr.Size == 8)
			{
				ulong num = (ulong)_0003_0005_0002_0012_0007_000F_0001_0003->Info;
				if (false)
				{
					_ = 7;
				}
				_0007_0014_0013_000D_000C_0009 result = new _0007_0014_0013_000D_000C_0009(num & 0xFFFFFFFFu);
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
					_ = -1;
				}
				if (false)
				{
					_ = -1;
				}
				if (1 == 0)
				{
					_ = 6;
				}
				return result;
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
			return new _0007_0014_0013_000D_000C_0009((ulong)_0003_0005_0002_0012_0007_000F_0001_0003->Info & 0xFF);
		}
	}

	public unsafe ulong Symbol
	{
		get
		{
			if (IntPtr.Size != 8)
			{
				UIntPtr info = _0003_0005_0002_0012_0007_000F_0001_0003->Info;
				if (false)
				{
					_ = 1;
				}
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
					_ = 3;
				}
				if (false)
				{
					_ = 8;
				}
				if (1 == 0)
				{
					_ = -1;
				}
				return (ulong)info >> 8;
			}
			if (false)
			{
				_ = 1;
			}
			if (false)
			{
				_ = 6;
			}
			ulong num = (ulong)_0003_0005_0002_0012_0007_000F_0001_0003->Info;
			if (false)
			{
				_ = 6;
			}
			return num >> 32;
		}
	}

	public unsafe ulong Addend
	{
		get
		{
			IntPtr addend = _0003_0005_0002_0012_0007_000F_0001_0003->Addend;
			if (1 == 0)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 3;
			}
			if (false)
			{
				_ = 2;
			}
			if (1 == 0)
			{
				_ = -1;
			}
			return (ulong)(long)addend;
		}
	}

	public bool _0007_0001_0007_0009_0006_0004_0007_0008()
	{
		_0007_0014_0013_000D_000C_0009 type = Type;
		if (false)
		{
			_ = 0;
		}
		_0007_0014_0013_000D_000C_0009 obj = type;
		if (1 == 0)
		{
			_ = 1;
		}
		if (!obj._0001_000C_0009_000E_000D_0003_0009_0003())
		{
			if (false)
			{
				_ = 6;
			}
			if (!Type._0002_0009_0009_0008_000E_000A_0011_0003())
			{
				if (1 == 0)
				{
					_ = 6;
				}
				if (false)
				{
					_ = 6;
				}
				_0007_0014_0013_000D_000C_0009 type2 = Type;
				if (1 == 0)
				{
					_ = 6;
				}
				obj = type2;
				if (!obj._0010_0002_0007_000A_000D_0011_0005_0003())
				{
					return Type._0009_0007_0001_0002_0014_0007();
				}
			}
		}
		return true;
	}

	public unsafe _000D_0010_0005_0011_000D_000A(byte* memory, _0010_0007_0005_000F_0016_0010* obj)
	{
		if (false)
		{
			_ = 8;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		base._002Ector();
		if (1 == 0)
		{
			_ = 1;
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
		_000A_000E_0006_0017_0009_0004 = memory;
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
			_ = 1;
		}
		_0003_0005_0002_0012_0007_000F_0001_0003 = obj;
	}
}
public enum _000A_0013_000F_0019_0017_000E : byte
{
	_0005_0005_0002_0004_0002_0006_0003_0001_0004_0006_0005_0005 = 1,
	_0005_000D_0011_001C_001B_0002
}
[StructLayout(LayoutKind.Explicit)]
public struct _000B_0006_000A_0005_0003_000A
{
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct _0006_0001_0004_0005_0004_0006_0003_0004_0006_0004_0005_0004
	{
		public _0013_0004_0005_0008_0018_0013 _0004_0008_0008_0003_000A_0004_0006_0005;

		public uint _0005_0006_0004_0003_0003_0002_0003_0004_0006_0002;

		public uint _0003_0002_0003_0004_0003_0003_0002_0002_0001_0002_0003_0004_0002_0004;

		public uint _0004_0005_0003_0002_0006_0002_0005_0005_0004_0001_0006_0006;

		public uint _0009_0009_0005_0013_0001_0004;

		public uint _0006_0004_0001_0001_0006_0002_0004_0004_0001_0003;

		public uint _0001_0016_0015_0019_000C_0002;

		public uint _0014_0001_0013_0016_0010_0010;
	}

	public struct _0008_0007_000E_0016_000D_000F
	{
		public _0013_0004_0005_0008_0018_0013 _0004_0008_0008_0003_000A_0004_0006_0005;

		public uint _0001_0016_0015_0019_000C_0002;

		public UIntPtr Offset;

		public UIntPtr VirtualAddress;

		public UIntPtr PhysicalAddress;

		public UIntPtr FileSize;

		public UIntPtr MemorySize;

		public UIntPtr Align;
	}

	[FieldOffset(0)]
	public _0006_0001_0004_0005_0004_0006_0003_0004_0006_0004_0005_0004 _0008_0009_0003_0004_000A_0006_000B_0007;

	[FieldOffset(0)]
	public _0008_0007_000E_0016_000D_000F _0003_0004_0005_0002_0003_0005_0003_0005_0005_0002_0005_0003;
}
public class _0009_0002_0005_000F_0009_0006
{
	public static void _0008_0007_0007_0001_0005_0002_0003_0001_0007_0006(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005.Count == 0)
		{
			_0005_001B_000D_000B_000B_0002 obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			_0001_0018_000E_0012_0004_0014 obj2 = new _0001_0018_000E_0012_0004_0014(null);
			if (1 == 0)
			{
				_ = 6;
			}
			obj._0002_0001_0004_0011_0009_000F(obj2);
			if (false)
			{
				_ = 5;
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
				_ = 2;
			}
			if (1 == 0)
			{
				_ = 6;
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0016_0017_0003_0014_0011_0002;
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 + 1;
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
		if (1 == 0)
		{
			_ = 8;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num;
	}
}
public class _000A_0011_0019_0004_001C_001D
{
	public static void _0007_0004_0005_0005_0006_0004_0004_0002_0002_0003(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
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
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 4;
		}
		_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (1 == 0)
		{
			_ = 4;
		}
		if (false)
		{
			_ = 7;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
	}
}
public class _000A_0004_0003_0007_000E_0007
{
	public static void _0015_0005_0004_0016_0016_001A(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		object obj = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (1 == 0)
		{
			_ = 3;
		}
		object obj2 = obj;
		Type type = ((object)obj2).GetType();
		DynamicMethod dynamicMethod = new DynamicMethod("", type, new Type[1] { type }, type);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldind_Ref);
		iLGenerator.Emit(OpCodes.Ret);
		if (1 == 0)
		{
			_ = -1;
		}
		object obj3 = dynamicMethod.Invoke(null, new object[1] { obj2 });
		if (1 == 0)
		{
			_ = 8;
		}
		object obj4 = obj3;
		if (1 == 0)
		{
			_ = 5;
		}
		if (false)
		{
			_ = 1;
		}
		_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(obj4);
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		if (1 == 0)
		{
			_ = 4;
		}
		int num = _0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002;
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 3;
		}
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002 = num + 1;
	}
}
public class _000C_0015_0003_0004_0012_0006
{
	public static void _0009_0001_000C_0008_0004_000C_0007_0002(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if (1 == 0)
		{
			_ = 7;
		}
		_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(new _0001_0018_000E_0012_0004_0014(null));
		if (false)
		{
			_ = 1;
		}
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
			_ = 1;
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _000A_0019_0016_0001_0004_0005
{
	public static void _0002_000C_0009_000A_0005_000E_0002_0005(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		object obj = _000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
		if (1 == 0)
		{
			_ = -1;
		}
		int num = (int)obj;
		if ((num & 0xFF000000u) == 100663296)
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_000A_0019_0016_0001_0004_0005).TypeHandle).Module.ResolveMethod(num).MethodHandle);
		}
		else if ((num & 0xFF000000u) == 67108864)
		{
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_000A_0019_0016_0001_0004_0005).TypeHandle).Module.ResolveField(num).FieldHandle);
		}
		else if ((num & 0xFF000000u) == 167772160)
		{
			_0005_001B_000D_000B_000B_0002 obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
			if (false)
			{
				_ = 5;
			}
			if (1 == 0)
			{
				_ = 7;
			}
			obj2._0002_0001_0004_0011_0009_000F(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_000A_0019_0016_0001_0004_0005).TypeHandle).Module.ResolveMember(num));
		}
		else if ((num & 0xFF000000u) == 16777216)
		{
			if (1 == 0)
			{
				_ = 8;
			}
			_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0002_0001_0004_0011_0009_000F(Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_000A_0019_0016_0001_0004_0005).TypeHandle).Module.ResolveType(num).TypeHandle);
		}
		else
		{
			if (false)
			{
				_ = -1;
			}
			if ((num & 0xFF000000u) == 33554432)
			{
				if (1 == 0)
				{
					_ = 0;
				}
				_0005_001B_000D_000B_000B_0002 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005;
				if (1 == 0)
				{
					_ = 7;
				}
				Module module = Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(_000A_0019_0016_0001_0004_0005).TypeHandle).Module;
				if (1 == 0)
				{
					_ = 1;
				}
				if (false)
				{
					_ = 8;
				}
				obj3._0002_0001_0004_0011_0009_000F(module.ResolveType(num).TypeHandle);
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
public class _000D_0016_0005_0015_0017_0012
{
	public static void _0009_0008_0016_0009_0008_000B(_001E_0015_0001_001C_000A_0008 _0010_000B_0014_001F_0012_000B, _0018_0011_0015_000A_0004_000F _000F_000B_0008_0006_0011_0010, out _0017_001A_0008_0015_0015_0012 _0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002)
	{
		if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 0x20u) != 0)
		{
			if (1 == 0)
			{
				_ = 4;
			}
			Convert.ToInt32(_000F_000B_0008_0006_0011_0010._0005_0009_0009_0005_0006_0003_0005_0006._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			if (false)
			{
				_ = 2;
			}
			object value = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			int index = Convert.ToInt32(_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			Array obj = (Array)_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			obj.GetType().GetElementType();
			obj.SetValue(value, index);
		}
		else
		{
			object obj2 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			_0001_0018_000E_0012_0004_0014 obj3 = _0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005();
			if (1 == 0)
			{
				_ = 3;
			}
			int num = Convert.ToInt32(obj3._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002());
			if (1 == 0)
			{
				_ = -1;
			}
			int index2 = num;
			if (false)
			{
				_ = 6;
			}
			Array array = (Array)_0010_000B_0014_001F_0012_000B._0008_0004_0008_0008_0009_0004_0009_0005._0003_0002_0002_0004_0002_0003_0006_0001_0003_0003_0006_0005()._0007_0006_0002_0003_0003_0006_0004_0004_0007_0002_0001_0002();
			Type elementType = array.GetType().GetElementType();
			if ((_000F_000B_0008_0006_0011_0010._0001_0016_0015_0019_000C_0002 & 0x10u) != 0)
			{
				array.SetValue(obj2, index2);
			}
			else
			{
				switch (Type.GetTypeCode(elementType))
				{
				case TypeCode.Boolean:
					obj2 = (Convert.ToBoolean(obj2) ? ((byte)1) : ((byte)0)) != 0;
					break;
				case TypeCode.Char:
					obj2 = (char)Convert.ToChar(obj2);
					break;
				case TypeCode.SByte:
					obj2 = (sbyte)Convert.ToSByte(obj2);
					break;
				case TypeCode.Int16:
					obj2 = (short)Convert.ToInt16(obj2);
					break;
				case TypeCode.UInt16:
					obj2 = (ushort)Convert.ToUInt16(obj2);
					break;
				case TypeCode.Int32:
					obj2 = (int)Convert.ToInt32(obj2);
					break;
				case TypeCode.UInt32:
				{
					object value2 = obj2;
					if (1 == 0)
					{
						_ = 5;
					}
					obj2 = (uint)Convert.ToUInt32(value2);
					break;
				}
				case TypeCode.Int64:
					obj2 = (long)Convert.ToInt64(obj2);
					break;
				case TypeCode.UInt64:
				{
					object obj5 = (ulong)Convert.ToUInt64(obj2);
					if (1 == 0)
					{
						_ = 2;
					}
					obj2 = obj5;
					break;
				}
				case TypeCode.Single:
					obj2 = (float)Convert.ToSingle(obj2);
					break;
				case TypeCode.Double:
					obj2 = (double)Convert.ToDouble(obj2);
					break;
				case TypeCode.Decimal:
					obj2 = Convert.ToDecimal(obj2);
					break;
				case TypeCode.DateTime:
				{
					object obj4 = Convert.ToDateTime(obj2);
					if (false)
					{
						_ = -1;
					}
					obj2 = obj4;
					break;
				}
				case TypeCode.String:
					obj2 = Convert.ToString(obj2);
					break;
				default:
					if (elementType.BaseType == Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(Enum).TypeHandle))
					{
						obj2 = Enum.ToObject(elementType, obj2);
					}
					break;
				case TypeCode.Empty:
				case TypeCode.Object:
				case TypeCode.DBNull:
					break;
				case TypeCode.Byte:
					if (1 == 0)
					{
						_ = 5;
					}
					obj2 = (byte)Convert.ToByte(obj2);
					break;
				}
				array.SetValue(obj2, index2);
			}
		}
		_0001_0002_0003_0002_0001_0003_0002_0004_0001_0004_0003_0001_0004_0002 = _0017_001A_0008_0015_0015_0012._0008_000B_001B_000D_0009_000A;
		_0010_000B_0014_001F_0012_000B._0006_0003_0004_0004_0001_0006_0006_0003_0006_0002++;
	}
}
