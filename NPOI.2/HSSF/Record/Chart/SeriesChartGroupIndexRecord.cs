using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000225 RID: 549
	public class SeriesChartGroupIndexRecord : StandardRecord
	{
		// Token: 0x060013C6 RID: 5062 RVA: 0x00033E41 File Offset: 0x00032041
		public SeriesChartGroupIndexRecord()
		{
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x00033E49 File Offset: 0x00032049
		public SeriesChartGroupIndexRecord(RecordInputStream in1)
		{
			this.field_1_chartGroupIndex = in1.ReadShort();
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00033E60 File Offset: 0x00032060
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SERTOCRT]\n");
			stringBuilder.Append("    .chartGroupIndex      = ").Append("0x").Append(HexDump.ToHex(this.ChartGroupIndex)).Append(" (").Append(this.ChartGroupIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SERTOCRT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x00033EE2 File Offset: 0x000320E2
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_chartGroupIndex);
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060013CA RID: 5066 RVA: 0x00033EF0 File Offset: 0x000320F0
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x060013CB RID: 5067 RVA: 0x00033EF3 File Offset: 0x000320F3
		public override short Sid
		{
			get
			{
				return SeriesChartGroupIndexRecord.sid;
			}
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x00033EFC File Offset: 0x000320FC
		public override object Clone()
		{
			return new SeriesChartGroupIndexRecord
			{
				field_1_chartGroupIndex = this.field_1_chartGroupIndex
			};
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x060013CD RID: 5069 RVA: 0x00033F1C File Offset: 0x0003211C
		// (set) Token: 0x060013CE RID: 5070 RVA: 0x00033F24 File Offset: 0x00032124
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

		// Token: 0x040008EF RID: 2287
		public static short sid = 4165;

		// Token: 0x040008F0 RID: 2288
		private short field_1_chartGroupIndex;
	}
}
