using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001E0 RID: 480
	public class LineFormatRecord : StandardRecord
	{
		// Token: 0x060010F3 RID: 4339 RVA: 0x0003F2A1 File Offset: 0x0003D4A1
		public LineFormatRecord()
		{
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0003F2D0 File Offset: 0x0003D4D0
		public LineFormatRecord(RecordInputStream in1)
		{
			this.field_1_lineColor = in1.ReadInt();
			this.field_2_linePattern = in1.ReadShort();
			this.field_3_weight = in1.ReadShort();
			this.field_4_format = in1.ReadShort();
			this.field_5_colourPaletteIndex = in1.ReadShort();
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0003F344 File Offset: 0x0003D544
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[LINEFORMAT]\n");
			stringBuilder.Append("    .lineColor            = ").Append("0x").Append(HexDump.ToHex(this.LineColor)).Append(" (").Append(this.LineColor).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .linePattern          = ").Append("0x").Append(HexDump.ToHex(this.LinePattern)).Append(" (").Append(this.LinePattern).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .weight               = ").Append("0x").Append(HexDump.ToHex(this.Weight)).Append(" (").Append(this.Weight).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .format               = ").Append("0x").Append(HexDump.ToHex(this.Format)).Append(" (").Append(this.Format).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .auto                     = ").Append(this.IsAuto).Append('\n');
			stringBuilder.Append("         .drawTicks                = ").Append(this.IsDrawTicks).Append('\n');
			stringBuilder.Append("         .unknown                  = ").Append(this.IsUnknown).Append('\n');
			stringBuilder.Append("    .colourPaletteIndex   = ").Append("0x").Append(HexDump.ToHex(this.ColourPaletteIndex)).Append(" (").Append(this.ColourPaletteIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/LINEFORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0003F564 File Offset: 0x0003D764
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_lineColor);
			out1.WriteShort((int)this.field_2_linePattern);
			out1.WriteShort((int)this.field_3_weight);
			out1.WriteShort((int)this.field_4_format);
			out1.WriteShort((int)this.field_5_colourPaletteIndex);
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0003F5A2 File Offset: 0x0003D7A2
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x0003F5A6 File Offset: 0x0003D7A6
		public override short Sid
		{
			get
			{
				return 4103;
			}
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0003F5B0 File Offset: 0x0003D7B0
		public override object Clone()
		{
			return new LineFormatRecord
			{
				field_1_lineColor = this.field_1_lineColor,
				field_2_linePattern = this.field_2_linePattern,
				field_3_weight = this.field_3_weight,
				field_4_format = this.field_4_format,
				field_5_colourPaletteIndex = this.field_5_colourPaletteIndex
			};
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x0003F600 File Offset: 0x0003D800
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x0003F608 File Offset: 0x0003D808
		public int LineColor
		{
			get
			{
				return this.field_1_lineColor;
			}
			set
			{
				this.field_1_lineColor = value;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x0003F611 File Offset: 0x0003D811
		// (set) Token: 0x060010FD RID: 4349 RVA: 0x0003F619 File Offset: 0x0003D819
		public short LinePattern
		{
			get
			{
				return this.field_2_linePattern;
			}
			set
			{
				this.field_2_linePattern = value;
				if (value == 5)
				{
					this.field_3_weight = -1;
					this.field_5_colourPaletteIndex = 77;
				}
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0003F635 File Offset: 0x0003D835
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x0003F63D File Offset: 0x0003D83D
		public short Weight
		{
			get
			{
				return this.field_3_weight;
			}
			set
			{
				this.field_3_weight = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x0003F646 File Offset: 0x0003D846
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x0003F64E File Offset: 0x0003D84E
		public short Format
		{
			get
			{
				return this.field_4_format;
			}
			set
			{
				this.field_4_format = value;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0003F657 File Offset: 0x0003D857
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x0003F65F File Offset: 0x0003D85F
		public short ColourPaletteIndex
		{
			get
			{
				return this.field_5_colourPaletteIndex;
			}
			set
			{
				this.field_5_colourPaletteIndex = value;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0003F668 File Offset: 0x0003D868
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x0003F67B File Offset: 0x0003D87B
		public bool IsAuto
		{
			get
			{
				return this.auto.IsSet((int)this.field_4_format);
			}
			set
			{
				this.field_4_format = this.auto.SetShortBoolean(this.field_4_format, value);
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0003F695 File Offset: 0x0003D895
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x0003F6A8 File Offset: 0x0003D8A8
		public bool IsDrawTicks
		{
			get
			{
				return this.drawTicks.IsSet((int)this.field_4_format);
			}
			set
			{
				this.field_4_format = this.drawTicks.SetShortBoolean(this.field_4_format, value);
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x0003F6C2 File Offset: 0x0003D8C2
		// (set) Token: 0x06001109 RID: 4361 RVA: 0x0003F6D5 File Offset: 0x0003D8D5
		public bool IsUnknown
		{
			get
			{
				return this.Unknown.IsSet((int)this.field_4_format);
			}
			set
			{
				this.field_4_format = this.Unknown.SetShortBoolean(this.field_4_format, value);
			}
		}

		// Token: 0x040009CC RID: 2508
		public const short sid = 4103;

		// Token: 0x040009CD RID: 2509
		public const short LINE_PATTERN_SOLID = 0;

		// Token: 0x040009CE RID: 2510
		public const short LINE_PATTERN_DASH = 1;

		// Token: 0x040009CF RID: 2511
		public const short LINE_PATTERN_DOT = 2;

		// Token: 0x040009D0 RID: 2512
		public const short LINE_PATTERN_DASH_DOT = 3;

		// Token: 0x040009D1 RID: 2513
		public const short LINE_PATTERN_DASH_DOT_DOT = 4;

		// Token: 0x040009D2 RID: 2514
		public const short LINE_PATTERN_NONE = 5;

		// Token: 0x040009D3 RID: 2515
		public const short LINE_PATTERN_DARK_GRAY_PATTERN = 6;

		// Token: 0x040009D4 RID: 2516
		public const short LINE_PATTERN_MEDIUM_GRAY_PATTERN = 7;

		// Token: 0x040009D5 RID: 2517
		public const short LINE_PATTERN_LIGHT_GRAY_PATTERN = 8;

		// Token: 0x040009D6 RID: 2518
		public const short WEIGHT_HAIRLINE = -1;

		// Token: 0x040009D7 RID: 2519
		public const short WEIGHT_NARROW = 0;

		// Token: 0x040009D8 RID: 2520
		public const short WEIGHT_MEDIUM = 1;

		// Token: 0x040009D9 RID: 2521
		public const short WEIGHT_WIDE = 2;

		// Token: 0x040009DA RID: 2522
		private int field_1_lineColor;

		// Token: 0x040009DB RID: 2523
		private short field_2_linePattern;

		// Token: 0x040009DC RID: 2524
		private short field_3_weight;

		// Token: 0x040009DD RID: 2525
		private short field_4_format;

		// Token: 0x040009DE RID: 2526
		private BitField auto = BitFieldFactory.GetInstance(1);

		// Token: 0x040009DF RID: 2527
		private BitField drawTicks = BitFieldFactory.GetInstance(4);

		// Token: 0x040009E0 RID: 2528
		private BitField Unknown = BitFieldFactory.GetInstance(8);

		// Token: 0x040009E1 RID: 2529
		private short field_5_colourPaletteIndex;
	}
}
