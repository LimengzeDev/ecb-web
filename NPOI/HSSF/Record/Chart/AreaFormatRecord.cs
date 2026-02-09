using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001C9 RID: 457
	public class AreaFormatRecord : StandardRecord
	{
		// Token: 0x06000FCB RID: 4043 RVA: 0x0003BD35 File Offset: 0x00039F35
		public AreaFormatRecord()
		{
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0003BD58 File Offset: 0x00039F58
		public AreaFormatRecord(RecordInputStream in1)
		{
			this.field_1_foregroundColor = in1.ReadInt();
			this.field_2_backgroundColor = in1.ReadInt();
			this.field_3_pattern = in1.ReadShort();
			this.field_4_formatFlags = in1.ReadShort();
			this.field_5_forecolorIndex = in1.ReadShort();
			this.field_6_backcolorIndex = in1.ReadShort();
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0003BDCC File Offset: 0x00039FCC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[AREAFORMAT]\n");
			stringBuilder.Append("    .foregroundColor      = ").Append("0x").Append(HexDump.ToHex(this.ForegroundColor)).Append(" (").Append(this.ForegroundColor).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .backgroundColor      = ").Append("0x").Append(HexDump.ToHex(this.BackgroundColor)).Append(" (").Append(this.BackgroundColor).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .pattern              = ").Append("0x").Append(HexDump.ToHex(this.Pattern)).Append(" (").Append(this.Pattern).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .formatFlags          = ").Append("0x").Append(HexDump.ToHex(this.FormatFlags)).Append(" (").Append(this.FormatFlags).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("         .automatic                = ").Append(this.IsAutomatic).Append('\n');
			stringBuilder.Append("         .invert                   = ").Append(this.IsInvert).Append('\n');
			stringBuilder.Append("    .forecolorIndex       = ").Append("0x").Append(HexDump.ToHex(this.ForecolorIndex)).Append(" (").Append(this.ForecolorIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("    .backcolorIndex       = ").Append("0x").Append(HexDump.ToHex(this.BackcolorIndex)).Append(" (").Append(this.BackcolorIndex).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/AREAFORMAT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0003C020 File Offset: 0x0003A220
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_foregroundColor);
			out1.WriteInt(this.field_2_backgroundColor);
			out1.WriteShort((int)this.field_3_pattern);
			out1.WriteShort((int)this.field_4_formatFlags);
			out1.WriteShort((int)this.field_5_forecolorIndex);
			out1.WriteShort((int)this.field_6_backcolorIndex);
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000FCF RID: 4047 RVA: 0x0003C075 File Offset: 0x0003A275
		protected override int DataSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x0003C079 File Offset: 0x0003A279
		public override short Sid
		{
			get
			{
				return 4106;
			}
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0003C080 File Offset: 0x0003A280
		public override object Clone()
		{
			return new AreaFormatRecord
			{
				field_1_foregroundColor = this.field_1_foregroundColor,
				field_2_backgroundColor = this.field_2_backgroundColor,
				field_3_pattern = this.field_3_pattern,
				field_4_formatFlags = this.field_4_formatFlags,
				field_5_forecolorIndex = this.field_5_forecolorIndex,
				field_6_backcolorIndex = this.field_6_backcolorIndex
			};
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x0003C0DC File Offset: 0x0003A2DC
		// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x0003C0E4 File Offset: 0x0003A2E4
		public int ForegroundColor
		{
			get
			{
				return this.field_1_foregroundColor;
			}
			set
			{
				this.field_1_foregroundColor = value;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x0003C0ED File Offset: 0x0003A2ED
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x0003C0F5 File Offset: 0x0003A2F5
		public int BackgroundColor
		{
			get
			{
				return this.field_2_backgroundColor;
			}
			set
			{
				this.field_2_backgroundColor = value;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x0003C0FE File Offset: 0x0003A2FE
		// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x0003C106 File Offset: 0x0003A306
		public short Pattern
		{
			get
			{
				return this.field_3_pattern;
			}
			set
			{
				this.field_3_pattern = value;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x0003C10F File Offset: 0x0003A30F
		// (set) Token: 0x06000FD9 RID: 4057 RVA: 0x0003C117 File Offset: 0x0003A317
		public short FormatFlags
		{
			get
			{
				return this.field_4_formatFlags;
			}
			set
			{
				this.field_4_formatFlags = value;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x0003C120 File Offset: 0x0003A320
		// (set) Token: 0x06000FDB RID: 4059 RVA: 0x0003C128 File Offset: 0x0003A328
		public short ForecolorIndex
		{
			get
			{
				return this.field_5_forecolorIndex;
			}
			set
			{
				this.field_5_forecolorIndex = value;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x0003C131 File Offset: 0x0003A331
		// (set) Token: 0x06000FDD RID: 4061 RVA: 0x0003C139 File Offset: 0x0003A339
		public short BackcolorIndex
		{
			get
			{
				return this.field_6_backcolorIndex;
			}
			set
			{
				this.field_6_backcolorIndex = value;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x0003C142 File Offset: 0x0003A342
		// (set) Token: 0x06000FDF RID: 4063 RVA: 0x0003C155 File Offset: 0x0003A355
		public bool IsAutomatic
		{
			get
			{
				return this.automatic.IsSet((int)this.field_4_formatFlags);
			}
			set
			{
				this.field_4_formatFlags = this.automatic.SetShortBoolean(this.field_4_formatFlags, value);
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x0003C16F File Offset: 0x0003A36F
		// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x0003C182 File Offset: 0x0003A382
		public bool IsInvert
		{
			get
			{
				return this.invert.IsSet((int)this.field_4_formatFlags);
			}
			set
			{
				this.field_4_formatFlags = this.invert.SetShortBoolean(this.field_4_formatFlags, value);
			}
		}

		// Token: 0x04000924 RID: 2340
		public const short FILL_PATTERN_NONE = 0;

		// Token: 0x04000925 RID: 2341
		public const short FILL_PATTERN_SOLID = 1;

		// Token: 0x04000926 RID: 2342
		public const short FILL_PATTERN_MEDIUM_GRAY = 2;

		// Token: 0x04000927 RID: 2343
		public const short FILL_PATTERN_DARK_GRAY = 3;

		// Token: 0x04000928 RID: 2344
		public const short FILL_PATTERN_LIGHT_GRAY = 4;

		// Token: 0x04000929 RID: 2345
		public const short FILL_PATTERN_HORIZONTAL_STRIPES = 5;

		// Token: 0x0400092A RID: 2346
		public const short FILL_PATTERN_VERTICAL_STRIPES = 6;

		// Token: 0x0400092B RID: 2347
		public const short FILL_PATTERN_DOWNWARD_DIAGONAL_STRIPES = 7;

		// Token: 0x0400092C RID: 2348
		public const short FILL_PATTERN_UPWARD_DIAGONAL_STRIPES = 8;

		// Token: 0x0400092D RID: 2349
		public const short FILL_PATTERN_GRID = 9;

		// Token: 0x0400092E RID: 2350
		public const short FILL_PATTERN_TRELLIS = 10;

		// Token: 0x0400092F RID: 2351
		public const short FILL_PATTERN_LIGHT_HORIZONTAL_STRIPES = 11;

		// Token: 0x04000930 RID: 2352
		public const short FILL_PATTERN_LIGHT_VERTICAL_STRIPES = 12;

		// Token: 0x04000931 RID: 2353
		public const short FILL_PATTERN_LIGHTDOWN = 13;

		// Token: 0x04000932 RID: 2354
		public const short FILL_PATTERN_LIGHTUP = 14;

		// Token: 0x04000933 RID: 2355
		public const short FILL_PATTERN_LIGHT_GRID = 15;

		// Token: 0x04000934 RID: 2356
		public const short FILL_PATTERN_LIGHT_TRELLIS = 16;

		// Token: 0x04000935 RID: 2357
		public const short FILL_PATTERN_GRAYSCALE_1_8 = 17;

		// Token: 0x04000936 RID: 2358
		public const short FILL_PATTERN_GRAYSCALE_1_16 = 18;

		// Token: 0x04000937 RID: 2359
		public const short sid = 4106;

		// Token: 0x04000938 RID: 2360
		private int field_1_foregroundColor;

		// Token: 0x04000939 RID: 2361
		private int field_2_backgroundColor;

		// Token: 0x0400093A RID: 2362
		private short field_3_pattern;

		// Token: 0x0400093B RID: 2363
		private short field_4_formatFlags;

		// Token: 0x0400093C RID: 2364
		private BitField automatic = BitFieldFactory.GetInstance(1);

		// Token: 0x0400093D RID: 2365
		private BitField invert = BitFieldFactory.GetInstance(2);

		// Token: 0x0400093E RID: 2366
		private short field_5_forecolorIndex;

		// Token: 0x0400093F RID: 2367
		private short field_6_backcolorIndex;
	}
}
