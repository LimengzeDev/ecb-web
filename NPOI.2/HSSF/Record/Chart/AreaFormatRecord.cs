using System;
using System.Text;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200030F RID: 783
	public class AreaFormatRecord : StandardRecord
	{
		// Token: 0x06001CE8 RID: 7400 RVA: 0x00052680 File Offset: 0x00050880
		public AreaFormatRecord()
		{
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x000526A0 File Offset: 0x000508A0
		public AreaFormatRecord(RecordInputStream in1)
		{
			this.field_1_foregroundColor = in1.ReadInt();
			this.field_2_backgroundColor = in1.ReadInt();
			this.field_3_pattern = in1.ReadShort();
			this.field_4_formatFlags = in1.ReadShort();
			this.field_5_forecolorIndex = in1.ReadShort();
			this.field_6_backcolorIndex = in1.ReadShort();
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x00052714 File Offset: 0x00050914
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

		// Token: 0x06001CEB RID: 7403 RVA: 0x00052968 File Offset: 0x00050B68
		public override void Serialize(LittleEndianOutput out1)
		{
			out1.WriteInt(this.field_1_foregroundColor);
			out1.WriteInt(this.field_2_backgroundColor);
			out1.WriteShort((int)this.field_3_pattern);
			out1.WriteShort((int)this.field_4_formatFlags);
			out1.WriteShort((int)this.field_5_forecolorIndex);
			out1.WriteShort((int)this.field_6_backcolorIndex);
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001CEC RID: 7404 RVA: 0x000529BD File Offset: 0x00050BBD
		protected override int DataSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x000529C1 File Offset: 0x00050BC1
		public override short Sid
		{
			get
			{
				return 4106;
			}
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x000529C8 File Offset: 0x00050BC8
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

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x00052A24 File Offset: 0x00050C24
		// (set) Token: 0x06001CF0 RID: 7408 RVA: 0x00052A2C File Offset: 0x00050C2C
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

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001CF1 RID: 7409 RVA: 0x00052A35 File Offset: 0x00050C35
		// (set) Token: 0x06001CF2 RID: 7410 RVA: 0x00052A3D File Offset: 0x00050C3D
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

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001CF3 RID: 7411 RVA: 0x00052A46 File Offset: 0x00050C46
		// (set) Token: 0x06001CF4 RID: 7412 RVA: 0x00052A4E File Offset: 0x00050C4E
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

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x00052A57 File Offset: 0x00050C57
		// (set) Token: 0x06001CF6 RID: 7414 RVA: 0x00052A5F File Offset: 0x00050C5F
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

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x00052A68 File Offset: 0x00050C68
		// (set) Token: 0x06001CF8 RID: 7416 RVA: 0x00052A70 File Offset: 0x00050C70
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

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x00052A79 File Offset: 0x00050C79
		// (set) Token: 0x06001CFA RID: 7418 RVA: 0x00052A81 File Offset: 0x00050C81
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

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001CFB RID: 7419 RVA: 0x00052A8A File Offset: 0x00050C8A
		// (set) Token: 0x06001CFC RID: 7420 RVA: 0x00052A9D File Offset: 0x00050C9D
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

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001CFD RID: 7421 RVA: 0x00052AB7 File Offset: 0x00050CB7
		// (set) Token: 0x06001CFE RID: 7422 RVA: 0x00052ACA File Offset: 0x00050CCA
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

		// Token: 0x04000DA6 RID: 3494
		public const short FILL_PATTERN_NONE = 0;

		// Token: 0x04000DA7 RID: 3495
		public const short FILL_PATTERN_SOLID = 1;

		// Token: 0x04000DA8 RID: 3496
		public const short FILL_PATTERN_MEDIUM_GRAY = 2;

		// Token: 0x04000DA9 RID: 3497
		public const short FILL_PATTERN_DARK_GRAY = 3;

		// Token: 0x04000DAA RID: 3498
		public const short FILL_PATTERN_LIGHT_GRAY = 4;

		// Token: 0x04000DAB RID: 3499
		public const short FILL_PATTERN_HORIZONTAL_STRIPES = 5;

		// Token: 0x04000DAC RID: 3500
		public const short FILL_PATTERN_VERTICAL_STRIPES = 6;

		// Token: 0x04000DAD RID: 3501
		public const short FILL_PATTERN_DOWNWARD_DIAGONAL_STRIPES = 7;

		// Token: 0x04000DAE RID: 3502
		public const short FILL_PATTERN_UPWARD_DIAGONAL_STRIPES = 8;

		// Token: 0x04000DAF RID: 3503
		public const short FILL_PATTERN_GRID = 9;

		// Token: 0x04000DB0 RID: 3504
		public const short FILL_PATTERN_TRELLIS = 10;

		// Token: 0x04000DB1 RID: 3505
		public const short FILL_PATTERN_LIGHT_HORIZONTAL_STRIPES = 11;

		// Token: 0x04000DB2 RID: 3506
		public const short FILL_PATTERN_LIGHT_VERTICAL_STRIPES = 12;

		// Token: 0x04000DB3 RID: 3507
		public const short FILL_PATTERN_LIGHTDOWN = 13;

		// Token: 0x04000DB4 RID: 3508
		public const short FILL_PATTERN_LIGHTUP = 14;

		// Token: 0x04000DB5 RID: 3509
		public const short FILL_PATTERN_LIGHT_GRID = 15;

		// Token: 0x04000DB6 RID: 3510
		public const short FILL_PATTERN_LIGHT_TRELLIS = 16;

		// Token: 0x04000DB7 RID: 3511
		public const short FILL_PATTERN_GRAYSCALE_1_8 = 17;

		// Token: 0x04000DB8 RID: 3512
		public const short FILL_PATTERN_GRAYSCALE_1_16 = 18;

		// Token: 0x04000DB9 RID: 3513
		public const short sid = 4106;

		// Token: 0x04000DBA RID: 3514
		private int field_1_foregroundColor;

		// Token: 0x04000DBB RID: 3515
		private int field_2_backgroundColor;

		// Token: 0x04000DBC RID: 3516
		private short field_3_pattern;

		// Token: 0x04000DBD RID: 3517
		private short field_4_formatFlags;

		// Token: 0x04000DBE RID: 3518
		private BitField automatic = BitFieldFactory.GetInstance(1);

		// Token: 0x04000DBF RID: 3519
		private BitField invert = BitFieldFactory.GetInstance(2);

		// Token: 0x04000DC0 RID: 3520
		private short field_5_forecolorIndex;

		// Token: 0x04000DC1 RID: 3521
		private short field_6_backcolorIndex;
	}
}
