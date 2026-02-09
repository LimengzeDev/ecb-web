using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002A8 RID: 680
	public class RightMarginRecord : StandardRecord, IMargin
	{
		// Token: 0x06001985 RID: 6533 RVA: 0x0005A7DC File Offset: 0x000589DC
		public RightMarginRecord()
		{
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x0005A7E4 File Offset: 0x000589E4
		public RightMarginRecord(RecordInputStream in1)
		{
			this.field_1_margin = in1.ReadDouble();
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x0005A7F8 File Offset: 0x000589F8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[RightMargin]\n");
			stringBuilder.Append("    .margin               = ").Append(" (").Append(this.Margin).Append(" )\n");
			stringBuilder.Append("[/RightMargin]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06001988 RID: 6536 RVA: 0x0005A854 File Offset: 0x00058A54
		public override short Sid
		{
			get
			{
				return 39;
			}
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x0005A858 File Offset: 0x00058A58
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteDouble(this.field_1_margin);
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x0600198A RID: 6538 RVA: 0x0005A866 File Offset: 0x00058A66
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x0600198B RID: 6539 RVA: 0x0005A869 File Offset: 0x00058A69
		// (set) Token: 0x0600198C RID: 6540 RVA: 0x0005A871 File Offset: 0x00058A71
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

		// Token: 0x0600198D RID: 6541 RVA: 0x0005A87C File Offset: 0x00058A7C
		public override object Clone()
		{
			return new RightMarginRecord
			{
				field_1_margin = this.field_1_margin
			};
		}

		// Token: 0x04000ECF RID: 3791
		public const short sid = 39;

		// Token: 0x04000ED0 RID: 3792
		private double field_1_margin;
	}
}
