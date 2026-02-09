using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001E7 RID: 487
	public class SeriesChartGroupIndexRecord : StandardRecord
	{
		// Token: 0x06001145 RID: 4421 RVA: 0x0003FE77 File Offset: 0x0003E077
		public SeriesChartGroupIndexRecord()
		{
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0003FE7F File Offset: 0x0003E07F
		public SeriesChartGroupIndexRecord(RecordInputStream in1)
		{
			this.field_1_chartGroupIndex = in1.ReadShort();
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x0003FE94 File Offset: 0x0003E094
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SERTOCRT]\n");
			stringBuilder.Append("    .chartGroupIndex      = ").Append("0x").Append(HexDump.ToHex(this.ChartGroupIndex)).Append(" (").Append(this.ChartGroupIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SERTOCRT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x0003FF16 File Offset: 0x0003E116
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_chartGroupIndex);
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x0003FF24 File Offset: 0x0003E124
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x0003FF27 File Offset: 0x0003E127
		public override short Sid
		{
			get
			{
				return SeriesChartGroupIndexRecord.sid;
			}
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x0003FF30 File Offset: 0x0003E130
		public override object Clone()
		{
			return new SeriesChartGroupIndexRecord
			{
				field_1_chartGroupIndex = this.field_1_chartGroupIndex
			};
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x0003FF50 File Offset: 0x0003E150
		// (set) Token: 0x0600114D RID: 4429 RVA: 0x0003FF58 File Offset: 0x0003E158
		public short ChartGroupIndex
		{
			get
			{
				return this.field_1_chartGroupIndex;
			}
			set
			{
				this.field_1_chartGroupIndex = value;
			}
		}

		// Token: 0x040009FE RID: 2558
		public static short sid = 4165;

		// Token: 0x040009FF RID: 2559
		private short field_1_chartGroupIndex;
	}
}
