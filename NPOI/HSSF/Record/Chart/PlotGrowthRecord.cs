using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001E4 RID: 484
	public class PlotGrowthRecord : StandardRecord
	{
		// Token: 0x06001127 RID: 4391 RVA: 0x0003FA34 File Offset: 0x0003DC34
		public PlotGrowthRecord()
		{
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0003FA3C File Offset: 0x0003DC3C
		public PlotGrowthRecord(RecordInputStream in1)
		{
			this.field_1_horizontalScale = in1.ReadInt();
			this.field_2_verticalScale = in1.ReadInt();
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0003FA5C File Offset: 0x0003DC5C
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

		// Token: 0x0600112A RID: 4394 RVA: 0x0003FB2F File Offset: 0x0003DD2F
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_horizontalScale);
			out1.WriteInt(this.field_2_verticalScale);
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0003FB49 File Offset: 0x0003DD49
		protected override int DataSize
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x0003FB4C File Offset: 0x0003DD4C
		public override short Sid
		{
			get
			{
				return 4196;
			}
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x0003FB54 File Offset: 0x0003DD54
		public override object Clone()
		{
			return new PlotGrowthRecord
			{
				field_1_horizontalScale = this.field_1_horizontalScale,
				field_2_verticalScale = this.field_2_verticalScale
			};
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x0600112E RID: 4398 RVA: 0x0003FB80 File Offset: 0x0003DD80
		// (set) Token: 0x0600112F RID: 4399 RVA: 0x0003FB88 File Offset: 0x0003DD88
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

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x0003FB91 File Offset: 0x0003DD91
		// (set) Token: 0x06001131 RID: 4401 RVA: 0x0003FB99 File Offset: 0x0003DD99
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

		// Token: 0x040009EE RID: 2542
		public const short sid = 4196;

		// Token: 0x040009EF RID: 2543
		private int field_1_horizontalScale;

		// Token: 0x040009F0 RID: 2544
		private int field_2_verticalScale;
	}
}
