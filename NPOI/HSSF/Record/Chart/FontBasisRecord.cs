using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001DD RID: 477
	public class FontBasisRecord : StandardRecord
	{
		// Token: 0x060010B2 RID: 4274 RVA: 0x0003E6D4 File Offset: 0x0003C8D4
		public FontBasisRecord()
		{
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0003E6DC File Offset: 0x0003C8DC
		public FontBasisRecord(RecordInputStream in1)
		{
			this.field_1_xBasis = in1.ReadShort();
			this.field_2_yBasis = in1.ReadShort();
			this.field_3_heightBasis = in1.ReadShort();
			this.field_4_scale = in1.ReadShort();
			this.field_5_indexToFontTable = in1.ReadShort();
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0003E72C File Offset: 0x0003C92C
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

		// Token: 0x060010B5 RID: 4277 RVA: 0x0003E8F2 File Offset: 0x0003CAF2
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_xBasis);
			out1.WriteShort((int)this.field_2_yBasis);
			out1.WriteShort((int)this.field_3_heightBasis);
			out1.WriteShort((int)this.field_4_scale);
			out1.WriteShort((int)this.field_5_indexToFontTable);
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x0003E930 File Offset: 0x0003CB30
		protected override int DataSize
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0003E934 File Offset: 0x0003CB34
		public override short Sid
		{
			get
			{
				return 4192;
			}
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0003E93C File Offset: 0x0003CB3C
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

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0003E98C File Offset: 0x0003CB8C
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x0003E994 File Offset: 0x0003CB94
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

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x0003E99D File Offset: 0x0003CB9D
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x0003E9A5 File Offset: 0x0003CBA5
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

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x0003E9AE File Offset: 0x0003CBAE
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x0003E9B6 File Offset: 0x0003CBB6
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

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0003E9BF File Offset: 0x0003CBBF
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x0003E9C7 File Offset: 0x0003CBC7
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

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0003E9D0 File Offset: 0x0003CBD0
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x0003E9D8 File Offset: 0x0003CBD8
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

		// Token: 0x040009A8 RID: 2472
		public const short sid = 4192;

		// Token: 0x040009A9 RID: 2473
		private short field_1_xBasis;

		// Token: 0x040009AA RID: 2474
		private short field_2_yBasis;

		// Token: 0x040009AB RID: 2475
		private short field_3_heightBasis;

		// Token: 0x040009AC RID: 2476
		private short field_4_scale;

		// Token: 0x040009AD RID: 2477
		private short field_5_indexToFontTable;
	}
}
