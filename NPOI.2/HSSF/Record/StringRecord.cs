using System;
using System.Text;
using NPOI.HSSF.Record.Cont;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020003E7 RID: 999
	[Serializable]
	public class StringRecord : ContinuableRecord
	{
		// Token: 0x06002416 RID: 9238 RVA: 0x0006C50B File Offset: 0x0006A70B
		public StringRecord()
		{
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x0006C514 File Offset: 0x0006A714
		public StringRecord(RecordInputStream in1)
		{
			int len = (int)in1.ReadShort();
			this.field_2_unicode_flag = (in1.ReadByte() != 0);
			byte[] str = in1.ReadRemainder();
			if (this.field_2_unicode_flag)
			{
				this.field_3_string = StringUtil.GetFromUnicodeLE(str, 0, len);
				return;
			}
			this.field_3_string = StringUtil.GetFromCompressedUnicode(str, 0, len);
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x0006C56C File Offset: 0x0006A76C
		protected override void Serialize(ContinuableRecordOutput out1)
		{
			out1.WriteShort(this.field_3_string.Length);
			out1.WriteStringData(this.field_3_string);
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x0006C58B File Offset: 0x0006A78B
		public override short Sid
		{
			get
			{
				return 519;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x0600241A RID: 9242 RVA: 0x0006C592 File Offset: 0x0006A792
		// (set) Token: 0x0600241B RID: 9243 RVA: 0x0006C59A File Offset: 0x0006A79A
		public string String
		{
			get
			{
				return this.field_3_string;
			}
			set
			{
				this.field_3_string = value;
				this.field_2_unicode_flag = StringUtil.HasMultibyte(value);
			}
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x0006C5B0 File Offset: 0x0006A7B0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[STRING]\n");
			stringBuilder.Append("    .string            = ").Append(this.field_3_string).Append("\n");
			stringBuilder.Append("[/STRING]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x0006C604 File Offset: 0x0006A804
		public override object Clone()
		{
			return new StringRecord
			{
				field_2_unicode_flag = this.field_2_unicode_flag,
				field_3_string = this.field_3_string
			};
		}

		// Token: 0x0400110B RID: 4363
		public const short sid = 519;

		// Token: 0x0400110C RID: 4364
		private bool field_2_unicode_flag;

		// Token: 0x0400110D RID: 4365
		private string field_3_string;
	}
}
