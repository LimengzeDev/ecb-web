using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000059 RID: 89
	public class FbiRecord : StandardRecord
	{
		// Token: 0x060001DE RID: 478 RVA: 0x00009854 File Offset: 0x00007A54
		public FbiRecord()
		{
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000985C File Offset: 0x00007A5C
		public FbiRecord(RecordInputStream in1)
		{
			this.field_1_xBasis = in1.ReadShort();
			this.field_2_yBasis = in1.ReadShort();
			this.field_3_heightBasis = in1.ReadShort();
			this.field_4_scale = in1.ReadShort();
			this.field_5_indexToFontTable = in1.ReadShort();
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000098AC File Offset: 0x00007AAC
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

		// Token: 0x060001E1 RID: 481 RVA: 0x00009A72 File Offset: 0x00007C72
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_xBasis);
			out1.WriteShort((int)this.field_2_yBasis);
			out1.WriteShort((int)this.field_3_heightBasis);
			out1.WriteShort((int)this.field_4_scale);
			out1.WriteShort((int)this.field_5_indexToFontTable);
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00009AB0 File Offset: 0x00007CB0
		protected override int DataSize
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00009AB4 File Offset: 0x00007CB4
		public override short Sid
		{
			get
			{
				return 4192;
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00009ABC File Offset: 0x00007CBC
		public override object Clone()
		{
			return new FbiRecord
			{
				field_1_xBasis = this.field_1_xBasis,
				field_2_yBasis = this.field_2_yBasis,
				field_3_heightBasis = this.field_3_heightBasis,
				field_4_scale = this.field_4_scale,
				field_5_indexToFontTable = this.field_5_indexToFontTable
			};
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00009B0C File Offset: 0x00007D0C
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x00009B14 File Offset: 0x00007D14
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

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00009B1D File Offset: 0x00007D1D
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x00009B25 File Offset: 0x00007D25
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

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00009B2E File Offset: 0x00007D2E
		// (set) Token: 0x060001EA RID: 490 RVA: 0x00009B36 File Offset: 0x00007D36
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

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00009B3F File Offset: 0x00007D3F
		// (set) Token: 0x060001EC RID: 492 RVA: 0x00009B47 File Offset: 0x00007D47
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

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00009B50 File Offset: 0x00007D50
		// (set) Token: 0x060001EE RID: 494 RVA: 0x00009B58 File Offset: 0x00007D58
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

		// Token: 0x0400017F RID: 383
		public const short sid = 4192;

		// Token: 0x04000180 RID: 384
		private short field_1_xBasis;

		// Token: 0x04000181 RID: 385
		private short field_2_yBasis;

		// Token: 0x04000182 RID: 386
		private short field_3_heightBasis;

		// Token: 0x04000183 RID: 387
		private short field_4_scale;

		// Token: 0x04000184 RID: 388
		private short field_5_indexToFontTable;
	}
}
