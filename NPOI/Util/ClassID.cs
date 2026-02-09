using System;
using System.Text;
using System.Text.RegularExpressions;

namespace NPOI.Util
{
	// Token: 0x02000308 RID: 776
	public class ClassID
	{
		// Token: 0x06001D45 RID: 7493 RVA: 0x00066AD6 File Offset: 0x00064CD6
		public ClassID(byte[] src, int offset)
		{
			this.Read(src, offset);
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x00066AE8 File Offset: 0x00064CE8
		public ClassID()
		{
			this.bytes = new byte[16];
			for (int i = 0; i < 16; i++)
			{
				this.bytes[i] = 0;
			}
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x00066B20 File Offset: 0x00064D20
		public ClassID(string externalForm)
		{
			this.bytes = new byte[16];
			string text = Regex.Replace(externalForm, "[{}-]", "");
			for (int i = 0; i < text.Length; i += 2)
			{
				this.bytes[i / 2] = (byte)Convert.ToInt64(text.Substring(i, 2), 16);
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x00066B7C File Offset: 0x00064D7C
		public int Length
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001D49 RID: 7497 RVA: 0x00066B80 File Offset: 0x00064D80
		// (set) Token: 0x06001D4A RID: 7498 RVA: 0x00066B88 File Offset: 0x00064D88
		public byte[] Bytes
		{
			get
			{
				return this.bytes;
			}
			set
			{
				for (int i = 0; i < this.bytes.Length; i++)
				{
					this.bytes[i] = value[i];
				}
			}
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x00066BB4 File Offset: 0x00064DB4
		public byte[] Read(byte[] src, int offset)
		{
			this.bytes = new byte[16];
			this.bytes[0] = src[3 + offset];
			this.bytes[1] = src[2 + offset];
			this.bytes[2] = src[1 + offset];
			this.bytes[3] = src[offset];
			this.bytes[4] = src[5 + offset];
			this.bytes[5] = src[4 + offset];
			this.bytes[6] = src[7 + offset];
			this.bytes[7] = src[6 + offset];
			for (int i = 8; i < 16; i++)
			{
				this.bytes[i] = src[i + offset];
			}
			return this.bytes;
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x00066C54 File Offset: 0x00064E54
		public void Write(byte[] dst, int offset)
		{
			if (dst.Length < 16)
			{
				throw new ArrayTypeMismatchException("Destination byte[] must have room for at least 16 bytes, but has a length of only " + dst.Length + ".");
			}
			dst[offset] = this.bytes[3];
			dst[1 + offset] = this.bytes[2];
			dst[2 + offset] = this.bytes[1];
			dst[3 + offset] = this.bytes[0];
			dst[4 + offset] = this.bytes[5];
			dst[5 + offset] = this.bytes[4];
			dst[6 + offset] = this.bytes[7];
			dst[7 + offset] = this.bytes[6];
			for (int i = 8; i < 16; i++)
			{
				dst[i + offset] = this.bytes[i];
			}
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x00066D08 File Offset: 0x00064F08
		public override bool Equals(object o)
		{
			if (o == null || !(o is ClassID))
			{
				return false;
			}
			ClassID classID = (ClassID)o;
			if (this.bytes.Length != classID.bytes.Length)
			{
				return false;
			}
			for (int i = 0; i < this.bytes.Length; i++)
			{
				if (this.bytes[i] != classID.bytes[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x00066D65 File Offset: 0x00064F65
		public override int GetHashCode()
		{
			return Encoding.UTF8.GetString(this.bytes).GetHashCode();
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x00066D7C File Offset: 0x00064F7C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(38);
			stringBuilder.Append('{');
			for (int i = 0; i < 16; i++)
			{
				stringBuilder.Append(HexDump.ToHex(this.bytes[i]));
				if (i == 3 || i == 5 || i == 7 || i == 9)
				{
					stringBuilder.Append('-');
				}
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x04001091 RID: 4241
		public const int LENGTH = 16;

		// Token: 0x04001092 RID: 4242
		public static ClassID OLE10_PACKAGE = new ClassID("{0003000C-0000-0000-C000-000000000046}");

		// Token: 0x04001093 RID: 4243
		public static ClassID PPT_SHOW = new ClassID("{64818D10-4F9B-11CF-86EA-00AA00B929E8}");

		// Token: 0x04001094 RID: 4244
		public static ClassID XLS_WORKBOOK = new ClassID("{00020841-0000-0000-C000-000000000046}");

		// Token: 0x04001095 RID: 4245
		public static ClassID TXT_ONLY = new ClassID("{5e941d80-bf96-11cd-b579-08002b30bfeb}");

		// Token: 0x04001096 RID: 4246
		public static ClassID EXCEL97 = new ClassID("{00020820-0000-0000-C000-000000000046}");

		// Token: 0x04001097 RID: 4247
		public static ClassID EXCEL95 = new ClassID("{00020810-0000-0000-C000-000000000046}");

		// Token: 0x04001098 RID: 4248
		public static ClassID WORD97 = new ClassID("{00020906-0000-0000-C000-000000000046}");

		// Token: 0x04001099 RID: 4249
		public static ClassID WORD95 = new ClassID("{00020900-0000-0000-C000-000000000046}");

		// Token: 0x0400109A RID: 4250
		public static ClassID POWERPOINT97 = new ClassID("{64818D10-4F9B-11CF-86EA-00AA00B929E8}");

		// Token: 0x0400109B RID: 4251
		public static ClassID POWERPOINT95 = new ClassID("{EA7BAE70-FB3B-11CD-A903-00AA00510EA3}");

		// Token: 0x0400109C RID: 4252
		public static ClassID EQUATION30 = new ClassID("{0002CE02-0000-0000-C000-000000000046}");

		// Token: 0x0400109D RID: 4253
		protected byte[] bytes;
	}
}
