using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200009C RID: 156
	public class FontBasisRecord : StandardRecord
	{
		// Token: 0x060004BC RID: 1212 RVA: 0x0000BF5D File Offset: 0x0000A15D
		public FontBasisRecord()
		{
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0000BF68 File Offset: 0x0000A168
		public FontBasisRecord(RecordInputStream in1)
		{
			this.field_1_xBasis = in1.ReadShort();
			this.field_2_yBasis = in1.ReadShort();
			this.field_3_heightBasis = in1.ReadShort();
			this.field_4_scale = in1.ReadShort();
			this.field_5_indexToFontTable = in1.ReadShort();
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[FBI]\n");
			stringBuilder.Append("    .xBasis               = ").Append("0x").Append(HexDump.ToHex(this.XBasis)).Append(" (").Append(this.XBasis).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .yBasis               = ").Append("0x").Append(HexDump.ToHex(this.YBasis)).Append(" (").Append(this.YBasis).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .heightBasis          = ").Append("0x").Append(HexDump.ToHex(this.HeightBasis)).Append(" (").Append(this.HeightBasis).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .scale                = ").Append("0x").Append(HexDump.ToHex(this.Scale)).Append(" (").Append(this.Scale).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .indexToFontTable     = ").Append("0x").Append(HexDump.ToHex(this.IndexToFontTable)).Append(" (").Append(this.IndexToFontTable).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/FBI]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0000C17E File Offset: 0x0000A37E
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_xBasis);
			out1.WriteShort((int)this.field_2_yBasis);
			out1.WriteShort((int)this.field_3_heightBasis);
			out1.WriteShort((int)this.field_4_scale);
			out1.WriteShort((int)this.field_5_indexToFontTable);
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0000C1BC File Offset: 0x0000A3BC
		protected override int DataSize
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
		public override short Sid
		{
			get
			{
				return 4192;
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0000C1C8 File Offset: 0x0000A3C8
		public override object Clone()
		{
			return new FontBasisRecord
			{
				field_1_xBasis = this.field_1_xBasis,
				field_2_yBasis = this.field_2_yBasis,
				field_3_heightBasis = this.field_3_heightBasis,
				field_4_scale = this.field_4_scale,
				field_5_indexToFontTable = this.field_5_indexToFontTable
			};
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0000C218 File Offset: 0x0000A418
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0000C220 File Offset: 0x0000A420
		public short XBasis
		{
			get
			{
				return this.field_1_xBasis;
			}
			set
			{
				this.field_1_xBasis = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0000C229 File Offset: 0x0000A429
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0000C231 File Offset: 0x0000A431
		public short YBasis
		{
			get
			{
				return this.field_2_yBasis;
			}
			set
			{
				this.field_2_yBasis = value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0000C23A File Offset: 0x0000A43A
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x0000C242 File Offset: 0x0000A442
		public short HeightBasis
		{
			get
			{
				return this.field_3_heightBasis;
			}
			set
			{
				this.field_3_heightBasis = value;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0000C24B File Offset: 0x0000A44B
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x0000C253 File Offset: 0x0000A453
		public short Scale
		{
			get
			{
				return this.field_4_scale;
			}
			set
			{
				this.field_4_scale = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0000C25C File Offset: 0x0000A45C
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x0000C264 File Offset: 0x0000A464
		public short IndexToFontTable
		{
			get
			{
				return this.field_5_indexToFontTable;
			}
			set
			{
				this.field_5_indexToFontTable = value;
			}
		}

		// Token: 0x0400022E RID: 558
		public const short sid = 4192;

		// Token: 0x0400022F RID: 559
		private short field_1_xBasis;

		// Token: 0x04000230 RID: 560
		private short field_2_yBasis;

		// Token: 0x04000231 RID: 561
		private short field_3_heightBasis;

		// Token: 0x04000232 RID: 562
		private short field_4_scale;

		// Token: 0x04000233 RID: 563
		private short field_5_indexToFontTable;
	}
}
