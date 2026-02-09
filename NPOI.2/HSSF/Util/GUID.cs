using System;
using System.Text;
using NPOI.HSSF.Record;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Util
{
	// Token: 0x0200028D RID: 653
	public class GUID
	{
		// Token: 0x060017AA RID: 6058 RVA: 0x000427C5 File Offset: 0x000409C5
		public GUID(LittleEndianInput in1) : this(in1.ReadInt(), in1.ReadUShort(), in1.ReadUShort(), in1.ReadLong())
		{
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x000427E5 File Offset: 0x000409E5
		public GUID(int d1, int d2, int d3, long d4)
		{
			this._d1 = d1;
			this._d2 = d2;
			this._d3 = d3;
			this._d4 = d4;
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x0004280A File Offset: 0x00040A0A
		public void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(this._d1);
			out1.WriteShort(this._d2);
			out1.WriteShort(this._d3);
			out1.WriteLong(this._d4);
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x0004283C File Offset: 0x00040A3C
		public override bool Equals(object obj)
		{
			GUID guid = (GUID)obj;
			return this._d1 == guid._d1 && this._d2 == guid._d2 && this._d3 == guid._d3 && this._d4 == guid._d4;
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060017AE RID: 6062 RVA: 0x0004288A File Offset: 0x00040A8A
		public int D1
		{
			get
			{
				return this._d1;
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x00042892 File Offset: 0x00040A92
		public int D2
		{
			get
			{
				return this._d2;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060017B0 RID: 6064 RVA: 0x0004289A File Offset: 0x00040A9A
		public int D3
		{
			get
			{
				return this._d3;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x000428A2 File Offset: 0x00040AA2
		public long D4
		{
			get
			{
				return this._d4;
			}
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x000428AC File Offset: 0x00040AAC
		public string FormatAsString()
		{
			StringBuilder stringBuilder = new StringBuilder(36);
			int length = "0x".Length;
			stringBuilder.Append(HexDump.IntToHex(this._d1), length, 8);
			stringBuilder.Append("-");
			stringBuilder.Append(HexDump.ShortToHex(this._d2), length, 4);
			stringBuilder.Append("-");
			stringBuilder.Append(HexDump.ShortToHex(this._d3), length, 4);
			stringBuilder.Append("-");
			char[] value = HexDump.LongToHex(this.D4);
			stringBuilder.Append(value, length, 4);
			stringBuilder.Append("-");
			stringBuilder.Append(value, length + 4, 12);
			return stringBuilder.ToString();
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x00042964 File Offset: 0x00040B64
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x000429B4 File Offset: 0x00040BB4
		public static GUID Parse(string rep)
		{
			char[] array = rep.ToCharArray();
			if (array.Length != GUID.TEXT_FORMAT_LENGTH)
			{
				throw new RecordFormatException("supplied text is the wrong length for a GUID");
			}
			int d = (GUID.ParseShort(array, 0) << 16) + GUID.ParseShort(array, 4);
			int d2 = GUID.ParseShort(array, 9);
			int d3 = GUID.ParseShort(array, 14);
			for (int i = 23; i > 19; i--)
			{
				array[i] = array[i - 1];
			}
			long d4 = GUID.ParseLELong(array, 20);
			return new GUID(d, d2, d3, d4);
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x00042A34 File Offset: 0x00040C34
		private static long ParseLELong(char[] cc, int startIndex)
		{
			long num = 0L;
			for (int i = startIndex + 14; i >= startIndex; i -= 2)
			{
				num <<= 4;
				num += (long)GUID.ParseHexChar(cc[i]);
				num <<= 4;
				num += (long)GUID.ParseHexChar(cc[i + 1]);
			}
			return num;
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x00042A78 File Offset: 0x00040C78
		private static int ParseShort(char[] cc, int startIndex)
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				num <<= 4;
				num += GUID.ParseHexChar(cc[startIndex + i]);
			}
			return num;
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x00042AA8 File Offset: 0x00040CA8
		private static int ParseHexChar(char c)
		{
			if (c >= '0' && c <= '9')
			{
				return (int)(c - '0');
			}
			if (c >= 'A' && c <= 'F')
			{
				return (int)(c - 'A' + '\n');
			}
			if (c >= 'a' && c <= 'f')
			{
				return (int)(c - 'a' + '\n');
			}
			throw new RecordFormatException("Bad hex char '" + c + "'");
		}

		// Token: 0x04000B54 RID: 2900
		private static int TEXT_FORMAT_LENGTH = 36;

		// Token: 0x04000B55 RID: 2901
		public static int ENCODED_SIZE = 16;

		// Token: 0x04000B56 RID: 2902
		private int _d1;

		// Token: 0x04000B57 RID: 2903
		private int _d2;

		// Token: 0x04000B58 RID: 2904
		private int _d3;

		// Token: 0x04000B59 RID: 2905
		private long _d4;
	}
}
