using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001BE RID: 446
	public class BottomMarginRecord : StandardRecord, IMargin
	{
		// Token: 0x06000EE7 RID: 3815 RVA: 0x000399BF File Offset: 0x00037BBF
		public BottomMarginRecord()
		{
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x000399C7 File Offset: 0x00037BC7
		public BottomMarginRecord(RecordInputStream in1)
		{
			this.field_1_margin = in1.ReadDouble();
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x000399DC File Offset: 0x00037BDC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[BottomMargin]\n");
			stringBuilder.Append("    .margin               = ").Append(" (").Append(this.Margin).Append(" )\n");
			stringBuilder.Append("[/BottomMargin]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00039A38 File Offset: 0x00037C38
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteDouble(this.field_1_margin);
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x00039A46 File Offset: 0x00037C46
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x00039A49 File Offset: 0x00037C49
		public override short Sid
		{
			get
			{
				return 41;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x00039A4D File Offset: 0x00037C4D
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x00039A55 File Offset: 0x00037C55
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

		// Token: 0x06000EEF RID: 3823 RVA: 0x00039A60 File Offset: 0x00037C60
		public override object Clone()
		{
			return new BottomMarginRecord
			{
				field_1_margin = this.field_1_margin
			};
		}

		// Token: 0x040008B3 RID: 2227
		public const short sid = 41;

		// Token: 0x040008B4 RID: 2228
		private double field_1_margin;
	}
}
