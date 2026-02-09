using System;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Util
{
	// Token: 0x020003BD RID: 957
	public class GUID
	{
		// Token: 0x06002640 RID: 9792 RVA: 0x0007A3B0 File Offset: 0x000785B0
		public GUID(ILittleEndianInput in1) : this(in1.ReadInt(), in1.ReadUShort(), in1.ReadUShort(), in1.ReadLong())
		{
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x0007A3D0 File Offset: 0x000785D0
		public GUID(int d1, int d2, int d3, long d4)
		{
			this._d1 = d1;
			this._d2 = d2;
			this._d3 = d3;
			this._d4 = d4;
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x0007A3F5 File Offset: 0x000785F5
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this._d1);
			out1.WriteShort(this._d2);
			out1.WriteShort(this._d3);
			out1.WriteLong(this._d4);
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x0007A428 File Offset: 0x00078628
		public override bool Equals(object obj)
		{
			if (!(obj is GUID))
			{
				return false;
			}
			GUID guid = (GUID)obj;
			return this._d1 == guid._d1 && this._d2 == guid._d2 && this._d3 == guid._d3 && this._d4 == guid._d4;
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x0007A480 File Offset: 0x00078680
		public override int GetHashCode()
		{
			return this._d1 ^ this._d2 ^ this._d3 ^ this._d4.GetHashCode();
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06002645 RID: 9797 RVA: 0x0007A4A2 File Offset: 0x000786A2
		public int D1
		{
			get
			{
				return this._d1;
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06002646 RID: 9798 RVA: 0x0007A4AA File Offset: 0x000786AA
		public int D2
		{
			get
			{
				return this._d2;
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06002647 RID: 9799 RVA: 0x0007A4B2 File Offset: 0x000786B2
		public int D3
		{
			get
			{
				return this._d3;
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06002648 RID: 9800 RVA: 0x0007A4BC File Offset: 0x000786BC
		public long D4
		{
			get
			{
				byte[] array;
				using (MemoryStream memoryStream = new MemoryStream(8))
				{
					BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
					binaryWriter.Write(this._d4);
					array = memoryStream.ToArray();
					binaryWriter.Close();
				}
				Array.Reverse(array);
				return new LittleEndianByteArrayInputStream(array).ReadLong();
			}
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x0007A520 File Offset: 0x00078720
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

		// Token: 0x0600264A RID: 9802 RVA: 0x0007A5D8 File Offset: 0x000787D8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append(this.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x0007A628 File Offset: 0x00078828
		public static GUID Parse(string rep)
		{
			char[] array = rep.ToCharArray();
			if (array.Length != 36)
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

		// Token: 0x0600264C RID: 9804 RVA: 0x0007A6A4 File Offset: 0x000788A4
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

		// Token: 0x0600264D RID: 9805 RVA: 0x0007A6E8 File Offset: 0x000788E8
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

		// Token: 0x0600264E RID: 9806 RVA: 0x0007A718 File Offset: 0x00078918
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

		// Token: 0x0400128F RID: 4751
		private const int TEXT_FORMAT_LENGTH = 36;

		// Token: 0x04001290 RID: 4752
		public const int ENCODED_SIZE = 16;

		// Token: 0x04001291 RID: 4753
		private int _d1;

		// Token: 0x04001292 RID: 4754
		private int _d2;

		// Token: 0x04001293 RID: 4755
		private int _d3;

		// Token: 0x04001294 RID: 4756
		private long _d4;
	}
}
