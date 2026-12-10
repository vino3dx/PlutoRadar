using System.Reflection.Emit;

namespace _0008_0006_0006_0001_000A_000B_0005_0004;

public class _0003_0004_0004_0003_0003_0002_0002_0002_0003_0002_0001_0001_0001_0003 : _001A_0011_0010_0007_0009_0012
{
	private int _0003_0002_0004_0002_0004_0004_0003_0004_0004_0001_0002_0002_0004_0004;

	public int Delta
	{
		get
		{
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
				_ = 2;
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
			return _0003_0002_0004_0002_0004_0004_0003_0004_0004_0001_0002_0002_0004_0004;
		}
	}

	public int TargetOffset
	{
		get
		{
			int num = _0001_0006_0002_0005_0005_0005_0004_0002_0004_0002_0002_0006;
			if (false)
			{
				_ = 6;
			}
			int num2 = num + _0003_0002_0004_0002_0004_0004_0003_0004_0004_0001_0002_0002_0004_0004;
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
			if (false)
			{
				_ = 3;
			}
			if (1 == 0)
			{
				_ = 8;
			}
			if (false)
			{
				_ = 7;
			}
			if (false)
			{
				_ = 7;
			}
			int num3 = num2 + 1;
			if (1 == 0)
			{
				_ = 2;
			}
			return num3 + 4;
		}
	}

	public _0003_0004_0004_0003_0003_0002_0002_0002_0003_0002_0001_0001_0001_0003(int offset, OpCode opCode, int delta)
		: base(offset, opCode)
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
			_ = 7;
		}
		if (false)
		{
			_ = 0;
		}
		if (1 == 0)
		{
			_ = 3;
		}
		if (1 == 0)
		{
			_ = 0;
		}
		_0003_0002_0004_0002_0004_0004_0003_0004_0004_0001_0002_0002_0004_0004 = delta;
		if (1 == 0)
		{
			_ = -1;
		}
		if (false)
		{
			_ = 4;
		}
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (1 == 0)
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
			_ = -1;
		}
		vistor.VisitInlineBrTargetInstruction(this);
		if (1 == 0)
		{
			_ = -1;
		}
		if (1 == 0)
		{
			_ = 1;
		}
	}
}
public class _0004_0002_0005_0001_0003_0001_0005_0002_0002_0003_0001_0004_0003_0002 : _001A_0011_0010_0007_0009_0012
{
	private _0010_0011_0001_000A_000C_001A _0011_0008_0012_0012_0007_000F;

	private int _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;

	private byte[] m_signature;

	public byte[] Signature
	{
		get
		{
			if (m_signature == null)
			{
				_0010_0011_0001_000A_000C_001A obj = _0011_0008_0012_0012_0007_000F;
				int token = _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;
				if (1 == 0)
				{
					_ = -1;
				}
				if (false)
				{
					_ = 0;
				}
				byte[] signature = obj.AsSignature(token);
				if (1 == 0)
				{
					_ = 2;
				}
				if (false)
				{
					_ = 4;
				}
				m_signature = signature;
			}
			if (false)
			{
				_ = 4;
			}
			byte[] signature2 = m_signature;
			if (1 == 0)
			{
				_ = 0;
			}
			return signature2;
		}
	}

	public int Token
	{
		get
		{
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
				_ = 4;
			}
			if (false)
			{
				_ = -1;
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
				_ = 1;
			}
			if (1 == 0)
			{
				_ = 4;
			}
			return _0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004;
		}
	}

	public _0004_0002_0005_0001_0003_0001_0005_0002_0002_0003_0001_0004_0003_0002(int offset, OpCode opCode, int token, _0010_0011_0001_000A_000C_001A resolver)
	{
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
			_ = 4;
		}
		if (false)
		{
			_ = 0;
		}
		if (false)
		{
			_ = 7;
		}
		base._002Ector(offset, opCode);
		_0011_0008_0012_0012_0007_000F = resolver;
		if (false)
		{
			_ = -1;
		}
		_0001_0004_0003_0003_0002_0003_0001_0005_0005_0005_0005_0004 = token;
	}

	public override void Accept(_0010_000A_000F_0001_000D_0004_0005_0002 vistor)
	{
		if (false)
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
			_ = 0;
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
		vistor.VisitInlineSigInstruction(this);
	}
}
public interface _0004_0004_0001_0004_0004_0001_0004_0003_0001_0002_0001_0004_0004_0001
{
	byte[] GetByteArray();
}
