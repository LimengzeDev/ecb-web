using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001A6 RID: 422
	public class InterfaceHdrRecord : Record
	{
		// Token: 0x06001053 RID: 4179 RVA: 0x0002B72A File Offset: 0x0002992A
		public InterfaceHdrRecord()
		{
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0002B732 File Offset: 0x00029932
		public InterfaceHdrRecord(RecordInputStream in1)
		{
			this.field_1_codepage = in1.ReadShort();
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x0002B746 File Offset: 0x00029946
		// (set) Token: 0x06001056 RID: 4182 RVA: 0x0002B74E File Offset: 0x0002994E
		public short Codepage
		{
			get
			{
				return this.field_1_codepage;
			}
			set
			{
				this.field_1_codepage = value;
			}
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x0002B758 File Offset: 0x00029958
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[INTERFACEHDR]\n");
			stringBuilder.Append("    .codepage        = ").Append(StringUtil.ToHexString(this.Codepage)).Append("\n");
			stringBuilder.Append("[/INTERFACEHDR]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0002B7AF File Offset: 0x000299AF
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 225);
			LittleEndian.PutShort(data, 2 + offset, 2);
			LittleEndian.PutShort(data, 4 + offset, this.Codepage);
			return this.RecordSize;
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x0002B7DC File Offset: 0x000299DC
		public override int RecordSize
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x0002B7DF File Offset: 0x000299DF
		public override short Sid
		{
			get
			{
				return 225;
			}
		}

		// Token: 0x04000722 RID: 1826
		public const short sid = 225;

		// Token: 0x04000723 RID: 1827
		private short field_1_codepage;

		// Token: 0x04000724 RID: 1828
		public static short CODEPAGE = 1200;
	}
}
