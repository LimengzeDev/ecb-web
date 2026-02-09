using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000337 RID: 823
	public class SeriesToChartGroupRecord : StandardRecord
	{
		// Token: 0x06001EBD RID: 7869 RVA: 0x00058991 File Offset: 0x00056B91
		public SeriesToChartGroupRecord()
		{
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x00058999 File Offset: 0x00056B99
		public SeriesToChartGroupRecord(RecordInputStream in1)
		{
			this.field_1_chartGroupIndex = in1.ReadShort();
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x000589B0 File Offset: 0x00056BB0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SeriesToChartGroup]\n");
			stringBuilder.Append("    .chartGroupIndex      = ").Append("0x").Append(HexDump.ToHex(this.ChartGroupIndex)).Append(" (").Append(this.ChartGroupIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SeriesToChartGroup]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x00058A32 File Offset: 0x00056C32
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_chartGroupIndex);
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x00058A40 File Offset: 0x00056C40
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06001EC2 RID: 7874 RVA: 0x00058A43 File Offset: 0x00056C43
		public override short Sid
		{
			get
			{
				return SeriesToChartGroupRecord.sid;
			}
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x00058A4C File Offset: 0x00056C4C
		public override object Clone()
		{
			return new SeriesToChartGroupRecord
			{
				field_1_chartGroupIndex = this.field_1_chartGroupIndex
			};
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06001EC4 RID: 7876 RVA: 0x00058A6C File Offset: 0x00056C6C
		// (set) Token: 0x06001EC5 RID: 7877 RVA: 0x00058A74 File Offset: 0x00056C74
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

		// Token: 0x04000EE0 RID: 3808
		public static short sid = 4165;

		// Token: 0x04000EE1 RID: 3809
		private short field_1_chartGroupIndex;
	}
}
