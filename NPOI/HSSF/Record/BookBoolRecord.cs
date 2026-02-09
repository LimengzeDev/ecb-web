using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001BA RID: 442
	public class BookBoolRecord : StandardRecord
	{
		// Token: 0x06000EBC RID: 3772 RVA: 0x000394A4 File Offset: 0x000376A4
		public BookBoolRecord()
		{
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x000394AC File Offset: 0x000376AC
		public BookBoolRecord(RecordInputStream in1)
		{
			this.field_1_save_link_values = in1.ReadShort();
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x000394C0 File Offset: 0x000376C0
		// (set) Token: 0x06000EBF RID: 3775 RVA: 0x000394C8 File Offset: 0x000376C8
		public short SaveLinkValues
		{
			get
			{
				return this.field_1_save_link_values;
			}
			set
			{
				this.field_1_save_link_values = value;
			}
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x000394D4 File Offset: 0x000376D4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BOOKBOOL]\n");
			stringBuilder.Append("    .savelinkvalues  = ").Append(StringUtil.ToHexString(this.SaveLinkValues)).Append("\n");
			stringBuilder.Append("[/BOOKBOOL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x0003952B File Offset: 0x0003772B
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_save_link_values);
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x00039539 File Offset: 0x00037739
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x0003953C File Offset: 0x0003773C
		public override short Sid
		{
			get
			{
				return 218;
			}
		}

		// Token: 0x040008AB RID: 2219
		public const short sid = 218;

		// Token: 0x040008AC RID: 2220
		private short field_1_save_link_values;
	}
}
