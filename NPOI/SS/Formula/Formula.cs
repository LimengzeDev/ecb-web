using System;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x020003FE RID: 1022
	public class Formula
	{
		// Token: 0x06002799 RID: 10137 RVA: 0x0007F8E4 File Offset: 0x0007DAE4
		private Formula(byte[] byteEncoding, int encodedTokenLen)
		{
			this._byteEncoding = byteEncoding;
			this._encodedTokenLen = encodedTokenLen;
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x0007F8FA File Offset: 0x0007DAFA
		public static Formula Read(int encodedTokenLen, ILittleEndianInput in1)
		{
			return Formula.Read(encodedTokenLen, in1, encodedTokenLen);
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x0007F904 File Offset: 0x0007DB04
		public static Formula Read(int encodedTokenLen, ILittleEndianInput in1, int totalEncodedLen)
		{
			byte[] array = new byte[totalEncodedLen];
			in1.ReadFully(array);
			return new Formula(array, encodedTokenLen);
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x0600279C RID: 10140 RVA: 0x0007F928 File Offset: 0x0007DB28
		public Ptg[] Tokens
		{
			get
			{
				ILittleEndianInput @in = new LittleEndianByteArrayInputStream(this._byteEncoding);
				return Ptg.ReadTokens(this._encodedTokenLen, @in);
			}
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x0007F94D File Offset: 0x0007DB4D
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._encodedTokenLen);
			out1.Write(this._byteEncoding);
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x0007F967 File Offset: 0x0007DB67
		public void SerializeTokens(ILittleEndianOutput out1)
		{
			out1.Write(this._byteEncoding, 0, this._encodedTokenLen);
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x0007F97C File Offset: 0x0007DB7C
		public void SerializeArrayConstantData(ILittleEndianOutput out1)
		{
			int len = this._byteEncoding.Length - this._encodedTokenLen;
			out1.Write(this._byteEncoding, this._encodedTokenLen, len);
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x060027A0 RID: 10144 RVA: 0x0007F9AC File Offset: 0x0007DBAC
		public int EncodedSize
		{
			get
			{
				return 2 + this._byteEncoding.Length;
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x060027A1 RID: 10145 RVA: 0x0007F9B8 File Offset: 0x0007DBB8
		public int EncodedTokenSize
		{
			get
			{
				return this._encodedTokenLen;
			}
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x0007F9C0 File Offset: 0x0007DBC0
		public static Formula Create(Ptg[] ptgs)
		{
			if (ptgs == null || ptgs.Length < 1)
			{
				return Formula.EMPTY;
			}
			int encodedSize = Ptg.GetEncodedSize(ptgs);
			byte[] array = new byte[encodedSize];
			Ptg.SerializePtgs(ptgs, array, 0);
			int encodedSizeWithoutArrayData = Ptg.GetEncodedSizeWithoutArrayData(ptgs);
			return new Formula(array, encodedSizeWithoutArrayData);
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x0007FA01 File Offset: 0x0007DC01
		public static Ptg[] GetTokens(Formula formula)
		{
			if (formula == null)
			{
				return null;
			}
			return formula.Tokens;
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x0007FA0E File Offset: 0x0007DC0E
		public Formula Copy()
		{
			return this;
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x060027A5 RID: 10149 RVA: 0x0007FA14 File Offset: 0x0007DC14
		public CellReference ExpReference
		{
			get
			{
				byte[] byteEncoding = this._byteEncoding;
				if (byteEncoding.Length != 5)
				{
					return null;
				}
				switch (byteEncoding[0])
				{
				case 1:
				case 2:
				{
					int @ushort = LittleEndian.GetUShort(byteEncoding, 1);
					int ushort2 = LittleEndian.GetUShort(byteEncoding, 3);
					return new CellReference(@ushort, ushort2);
				}
				default:
					return null;
				}
			}
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x0007FA5D File Offset: 0x0007DC5D
		public bool IsSame(Formula other)
		{
			return Arrays.Equals(this._byteEncoding, other._byteEncoding);
		}

		// Token: 0x04001313 RID: 4883
		private static readonly Formula EMPTY = new Formula(new byte[0], 0);

		// Token: 0x04001314 RID: 4884
		private byte[] _byteEncoding;

		// Token: 0x04001315 RID: 4885
		private int _encodedTokenLen;
	}
}
