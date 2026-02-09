using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000279 RID: 633
	public class LeftMarginRecord : StandardRecord, IMargin
	{
		// Token: 0x060017AF RID: 6063 RVA: 0x0005403B File Offset: 0x0005223B
		public LeftMarginRecord()
		{
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x00054043 File Offset: 0x00052243
		public LeftMarginRecord(RecordInputStream in1)
		{
			this.field_1_margin = in1.ReadDouble();
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x00054058 File Offset: 0x00052258
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[LeftMargin]\n");
			stringBuilder.Append("    .margin               = ").Append(" (").Append(this.Margin).Append(" )\n");
			stringBuilder.Append("[/LeftMargin]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x000540B4 File Offset: 0x000522B4
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteDouble(this.field_1_margin);
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x000540C2 File Offset: 0x000522C2
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060017B4 RID: 6068 RVA: 0x000540C5 File Offset: 0x000522C5
		public override short Sid
		{
			get
			{
				return 38;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x000540C9 File Offset: 0x000522C9
		// (set) Token: 0x060017B6 RID: 6070 RVA: 0x000540D1 File Offset: 0x000522D1
		public double Margin
		{
			get
			{
				return this.field_1_margin;
			}
			set
			{
				this.field_1_margin = value;
			}
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x000540DC File Offset: 0x000522DC
		public override object Clone()
		{
			return new LeftMarginRecord
			{
				field_1_margin = this.field_1_margin
			};
		}

		// Token: 0x04000DD6 RID: 3542
		public const short sid = 38;

		// Token: 0x04000DD7 RID: 3543
		private double field_1_margin;
	}
}
