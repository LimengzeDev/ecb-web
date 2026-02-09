using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020002D1 RID: 721
	public class LineFormatRecord : StandardRecord
	{
		// Token: 0x06001A47 RID: 6727 RVA: 0x00049AD3 File Offset: 0x00047CD3
		public LineFormatRecord()
		{
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x00049B00 File Offset: 0x00047D00
		public LineFormatRecord(RecordInputStream in1)
		{
			this.field_1_lineColor = in1.ReadInt();
			this.field_2_linePattern = in1.ReadShort();
			this.field_3_weight = in1.ReadShort();
			this.field_4_format = in1.ReadShort();
			this.field_5_colourPaletteIndex = in1.ReadShort();
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x00049B74 File Offset: 0x00047D74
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

		// Token: 0x06001A4A RID: 6730 RVA: 0x00049D94 File Offset: 0x00047F94
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_lineColor);
			out1.WriteShort((int)this.field_2_linePattern);
			out1.WriteShort((int)this.field_3_weight);
			out1.WriteShort((int)this.field_4_format);
			out1.WriteShort((int)this.field_5_colourPaletteIndex);
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001A4B RID: 6731 RVA: 0x00049DD2 File Offset: 0x00047FD2
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x00049DD6 File Offset: 0x00047FD6
		public override short Sid
		{
			get
			{
				return 4103;
			}
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x00049DE0 File Offset: 0x00047FE0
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

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001A4E RID: 6734 RVA: 0x00049E30 File Offset: 0x00048030
		// (set) Token: 0x06001A4F RID: 6735 RVA: 0x00049E38 File Offset: 0x00048038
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

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001A50 RID: 6736 RVA: 0x00049E41 File Offset: 0x00048041
		// (set) Token: 0x06001A51 RID: 6737 RVA: 0x00049E49 File Offset: 0x00048049
		public short LinePattern
		{
			get
			{
				return this.field_2_linePattern;
			}
			set
			{
				this.field_2_linePattern = value;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001A52 RID: 6738 RVA: 0x00049E52 File Offset: 0x00048052
		// (set) Token: 0x06001A53 RID: 6739 RVA: 0x00049E5A File Offset: 0x0004805A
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

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001A54 RID: 6740 RVA: 0x00049E63 File Offset: 0x00048063
		// (set) Token: 0x06001A55 RID: 6741 RVA: 0x00049E6B File Offset: 0x0004806B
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

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001A56 RID: 6742 RVA: 0x00049E74 File Offset: 0x00048074
		// (set) Token: 0x06001A57 RID: 6743 RVA: 0x00049E7C File Offset: 0x0004807C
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

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001A58 RID: 6744 RVA: 0x00049E85 File Offset: 0x00048085
		// (set) Token: 0x06001A59 RID: 6745 RVA: 0x00049E98 File Offset: 0x00048098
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

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001A5A RID: 6746 RVA: 0x00049EB2 File Offset: 0x000480B2
		// (set) Token: 0x06001A5B RID: 6747 RVA: 0x00049EC5 File Offset: 0x000480C5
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

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001A5C RID: 6748 RVA: 0x00049EDF File Offset: 0x000480DF
		// (set) Token: 0x06001A5D RID: 6749 RVA: 0x00049EF2 File Offset: 0x000480F2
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

		// Token: 0x04000C6F RID: 3183
		public const short sid = 4103;

		// Token: 0x04000C70 RID: 3184
		private int field_1_lineColor;

		// Token: 0x04000C71 RID: 3185
		private short field_2_linePattern;

		// Token: 0x04000C72 RID: 3186
		public static short LINE_PATTERN_SOLID = 0;

		// Token: 0x04000C73 RID: 3187
		public static short LINE_PATTERN_DASH = 1;

		// Token: 0x04000C74 RID: 3188
		public static short LINE_PATTERN_DOT = 2;

		// Token: 0x04000C75 RID: 3189
		public static short LINE_PATTERN_DASH_DOT = 3;

		// Token: 0x04000C76 RID: 3190
		public static short LINE_PATTERN_DASH_DOT_DOT = 4;

		// Token: 0x04000C77 RID: 3191
		public static short LINE_PATTERN_NONE = 5;

		// Token: 0x04000C78 RID: 3192
		public static short LINE_PATTERN_DARK_GRAY_PATTERN = 6;

		// Token: 0x04000C79 RID: 3193
		public static short LINE_PATTERN_MEDIUM_GRAY_PATTERN = 7;

		// Token: 0x04000C7A RID: 3194
		public static short LINE_PATTERN_LIGHT_GRAY_PATTERN = 8;

		// Token: 0x04000C7B RID: 3195
		private short field_3_weight;

		// Token: 0x04000C7C RID: 3196
		public static short WEIGHT_HAIRLINE = -1;

		// Token: 0x04000C7D RID: 3197
		public static short WEIGHT_NARROW = 0;

		// Token: 0x04000C7E RID: 3198
		public static short WEIGHT_MEDIUM = 1;

		// Token: 0x04000C7F RID: 3199
		public static short WEIGHT_WIDE = 2;

		// Token: 0x04000C80 RID: 3200
		private short field_4_format;

		// Token: 0x04000C81 RID: 3201
		private BitField auto = BitFieldFactory.GetInstance(1);

		// Token: 0x04000C82 RID: 3202
		private BitField drawTicks = BitFieldFactory.GetInstance(4);

		// Token: 0x04000C83 RID: 3203
		private BitField Unknown = BitFieldFactory.GetInstance(4);

		// Token: 0x04000C84 RID: 3204
		private short field_5_colourPaletteIndex;
	}
}
