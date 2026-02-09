using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001ED RID: 493
	[Obsolete("duplication record, see SerToCrtRecord")]
	public class SeriesToChartGroupRecord : StandardRecord
	{
		// Token: 0x06001195 RID: 4501 RVA: 0x00040B4F File Offset: 0x0003ED4F
		public SeriesToChartGroupRecord()
		{
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x00040B57 File Offset: 0x0003ED57
		public SeriesToChartGroupRecord(RecordInputStream in1)
		{
			this.field_1_chartGroupIndex = in1.ReadShort();
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00040B6C File Offset: 0x0003ED6C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[SeriesToChartGroup]\n");
			stringBuilder.Append("    .chartGroupIndex      = ").Append("0x").Append(HexDump.ToHex(this.ChartGroupIndex)).Append(" (").Append(this.ChartGroupIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/SeriesToChartGroup]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x00040BEE File Offset: 0x0003EDEE
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_chartGroupIndex);
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x00040BFC File Offset: 0x0003EDFC
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x00040BFF File Offset: 0x0003EDFF
		public override short Sid
		{
			get
			{
				return 4165;
			}
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x00040C08 File Offset: 0x0003EE08
		public override object Clone()
		{
			return new SeriesToChartGroupRecord
			{
				field_1_chartGroupIndex = this.field_1_chartGroupIndex
			};
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x00040C28 File Offset: 0x0003EE28
		// (set) Token: 0x0600119D RID: 4509 RVA: 0x00040C30 File Offset: 0x0003EE30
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

		// Token: 0x04000A24 RID: 2596
		public const short sid = 4165;

		// Token: 0x04000A25 RID: 2597
		private short field_1_chartGroupIndex;
	}
}
