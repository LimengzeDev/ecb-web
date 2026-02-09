using System;
using NPOI.HSSF.Record.Formula;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.SS.Formula
{
	// Token: 0x0200028A RID: 650
	public class Formula
	{
		// Token: 0x06001791 RID: 6033 RVA: 0x0004221B File Offset: 0x0004041B
		private Formula(byte[] byteEncoding, int encodedTokenLen)
		{
			this._byteEncoding = byteEncoding;
			this._encodedTokenLen = encodedTokenLen;
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x00042231 File Offset: 0x00040431
		public static Formula Read(int encodedTokenLen, LittleEndianInput in1)
		{
			return Formula.Read(encodedTokenLen, in1, encodedTokenLen);
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x0004223C File Offset: 0x0004043C
		public static Formula Read(int encodedTokenLen, LittleEndianInput in1, int totalEncodedLen)
		{
			byte[] array = new byte[totalEncodedLen];
			in1.ReadFully(array);
			return new Formula(array, encodedTokenLen);
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001794 RID: 6036 RVA: 0x00042260 File Offset: 0x00040460
		public Ptg[] Tokens
		{
			get
			{
				LittleEndianInput @in = new LittleEndianByteArrayInputStream(this._byteEncoding);
				return Ptg.ReadTokens(this._encodedTokenLen, @in);
			}
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x00042285 File Offset: 0x00040485
		public void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort(this._encodedTokenLen);
			out1.Write(this._byteEncoding);
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x0004229F File Offset: 0x0004049F
		public void SerializeTokens(LittleEndianOutput out1)
		{
			out1.Write(this._byteEncoding, 0, this._encodedTokenLen);
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x000422B4 File Offset: 0x000404B4
		public void SerializeArrayConstantData(LittleEndianOutput out1)
		{
			int len = this._byteEncoding.Length - this._encodedTokenLen;
			out1.Write(this._byteEncoding, this._encodedTokenLen, len);
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001798 RID: 6040 RVA: 0x000422E4 File Offset: 0x000404E4
		public int EncodedSize
		{
			get
			{
				return 2 + this._byteEncoding.Length;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06001799 RID: 6041 RVA: 0x000422F0 File Offset: 0x000404F0
		public int EncodedTokenSize
		{
			get
			{
				return this._encodedTokenLen;
			}
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x000422F8 File Offset: 0x000404F8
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

		// Token: 0x0600179B RID: 6043 RVA: 0x00042339 File Offset: 0x00040539
		public static Ptg[] GetTokens(Formula formula)
		{
			if (formula == null)
			{
				return null;
			}
			return formula.Tokens;
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x00042346 File Offset: 0x00040546
		public Formula Copy()
		{
			return this;
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x0004234C File Offset: 0x0004054C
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
					int @ushort = (int)LittleEndian.GetUShort(byteEncoding, 1);
					int ushort2 = (int)LittleEndian.GetUShort(byteEncoding, 3);
					return new CellReference(@ushort, ushort2);
				}
				default:
					return null;
				}
			}
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x00042395 File Offset: 0x00040595
		public bool IsSame(Formula other)
		{
			return Arrays.Equals(this._byteEncoding, other._byteEncoding);
		}

		// Token: 0x04000B4A RID: 2890
		private static Formula EMPTY = new Formula(new byte[0], 0);

		// Token: 0x04000B4B RID: 2891
		private byte[] _byteEncoding;

		// Token: 0x04000B4C RID: 2892
		private int _encodedTokenLen;
	}
}
