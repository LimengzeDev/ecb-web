using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002C4 RID: 708
	public class TopMarginRecord : StandardRecord, IMargin
	{
		// Token: 0x06001B02 RID: 6914 RVA: 0x0005F351 File Offset: 0x0005D551
		public TopMarginRecord()
		{
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x0005F359 File Offset: 0x0005D559
		public TopMarginRecord(RecordInputStream in1)
		{
			this.field_1_margin = in1.ReadDouble();
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x0005F370 File Offset: 0x0005D570
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[TopMargin]\n");
			stringBuilder.Append("    .margin               = ").Append(" (").Append(this.Margin).Append(" )\n");
			stringBuilder.Append("[/TopMargin]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x0005F3CC File Offset: 0x0005D5CC
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteDouble(this.field_1_margin);
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001B06 RID: 6918 RVA: 0x0005F3DA File Offset: 0x0005D5DA
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001B07 RID: 6919 RVA: 0x0005F3DD File Offset: 0x0005D5DD
		public override short Sid
		{
			get
			{
				return 40;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06001B08 RID: 6920 RVA: 0x0005F3E1 File Offset: 0x0005D5E1
		// (set) Token: 0x06001B09 RID: 6921 RVA: 0x0005F3E9 File Offset: 0x0005D5E9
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

		// Token: 0x06001B0A RID: 6922 RVA: 0x0005F3F4 File Offset: 0x0005D5F4
		public override object Clone()
		{
			return new TopMarginRecord
			{
				field_1_margin = this.field_1_margin
			};
		}

		// Token: 0x04000FB2 RID: 4018
		public const short sid = 40;

		// Token: 0x04000FB3 RID: 4019
		private double field_1_margin;
	}
}
