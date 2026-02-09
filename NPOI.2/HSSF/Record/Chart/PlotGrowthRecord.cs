using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020003D3 RID: 979
	public class PlotGrowthRecord : StandardRecord
	{
		// Token: 0x06002355 RID: 9045 RVA: 0x00068128 File Offset: 0x00066328
		public PlotGrowthRecord()
		{
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x00068130 File Offset: 0x00066330
		public PlotGrowthRecord(RecordInputStream in1)
		{
			this.field_1_horizontalScale = in1.ReadInt();
			this.field_2_verticalScale = in1.ReadInt();
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x00068150 File Offset: 0x00066350
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[PLOTGROWTH]\n");
			stringBuilder.Append("    .horizontalScale      = ").Append("0x").Append(HexDump.ToHex(this.HorizontalScale)).Append(" (").Append(this.HorizontalScale).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .verticalScale        = ").Append("0x").Append(HexDump.ToHex(this.VerticalScale)).Append(" (").Append(this.VerticalScale).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/PLOTGROWTH]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x00068223 File Offset: 0x00066423
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_horizontalScale);
			out1.WriteInt(this.field_2_verticalScale);
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06002359 RID: 9049 RVA: 0x0006823D File Offset: 0x0006643D
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x00068240 File Offset: 0x00066440
		public override short Sid
		{
			get
			{
				return 4196;
			}
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x00068248 File Offset: 0x00066448
		public override object Clone()
		{
			return new PlotGrowthRecord
			{
				field_1_horizontalScale = this.field_1_horizontalScale,
				field_2_verticalScale = this.field_2_verticalScale
			};
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x0600235C RID: 9052 RVA: 0x00068274 File Offset: 0x00066474
		// (set) Token: 0x0600235D RID: 9053 RVA: 0x0006827C File Offset: 0x0006647C
		public int HorizontalScale
		{
			get
			{
				return this.field_1_horizontalScale;
			}
			set
			{
				this.field_1_horizontalScale = value;
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x0600235E RID: 9054 RVA: 0x00068285 File Offset: 0x00066485
		// (set) Token: 0x0600235F RID: 9055 RVA: 0x0006828D File Offset: 0x0006648D
		public int VerticalScale
		{
			get
			{
				return this.field_2_verticalScale;
			}
			set
			{
				this.field_2_verticalScale = value;
			}
		}

		// Token: 0x04001099 RID: 4249
		public const short sid = 4196;

		// Token: 0x0400109A RID: 4250
		private int field_1_horizontalScale;

		// Token: 0x0400109B RID: 4251
		private int field_2_verticalScale;
	}
}
