using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.CF
{
	// Token: 0x02000310 RID: 784
	public class PatternFormatting : ICloneable
	{
		// Token: 0x06001CFF RID: 7423 RVA: 0x00052AE4 File Offset: 0x00050CE4
		public PatternFormatting()
		{
			this.field_15_pattern_style = 0;
			this.field_16_pattern_color_indexes = 0;
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x00052AFA File Offset: 0x00050CFA
		public PatternFormatting(RecordInputStream in1)
		{
			this.field_15_pattern_style = in1.ReadShort();
			this.field_16_pattern_color_indexes = in1.ReadShort();
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001D01 RID: 7425 RVA: 0x00052B1A File Offset: 0x00050D1A
		// (set) Token: 0x06001D02 RID: 7426 RVA: 0x00052B2C File Offset: 0x00050D2C
		public short FillPattern
		{
			get
			{
				return PatternFormatting.FillPatternStyle.GetShortValue(this.field_15_pattern_style);
			}
			set
			{
				this.field_15_pattern_style = PatternFormatting.FillPatternStyle.SetShortValue(this.field_15_pattern_style, value);
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001D03 RID: 7427 RVA: 0x00052B45 File Offset: 0x00050D45
		// (set) Token: 0x06001D04 RID: 7428 RVA: 0x00052B57 File Offset: 0x00050D57
		public short FillBackgroundColor
		{
			get
			{
				return PatternFormatting.patternBackgroundColorIndex.GetShortValue(this.field_16_pattern_color_indexes);
			}
			set
			{
				this.field_16_pattern_color_indexes = PatternFormatting.patternBackgroundColorIndex.SetShortValue(this.field_16_pattern_color_indexes, value);
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001D05 RID: 7429 RVA: 0x00052B70 File Offset: 0x00050D70
		// (set) Token: 0x06001D06 RID: 7430 RVA: 0x00052B82 File Offset: 0x00050D82
		public short FillForegroundColor
		{
			get
			{
				return PatternFormatting.patternColorIndex.GetShortValue(this.field_16_pattern_color_indexes);
			}
			set
			{
				this.field_16_pattern_color_indexes = PatternFormatting.patternColorIndex.SetShortValue(this.field_16_pattern_color_indexes, value);
			}
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x00052B9C File Offset: 0x00050D9C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("    [Pattern Formatting]\n");
			stringBuilder.Append("          .Fillpattern= ").Append(StringUtil.ToHexString(this.FillPattern)).Append("\n");
			stringBuilder.Append("          .fgcoloridx= ").Append(StringUtil.ToHexString(this.FillForegroundColor)).Append("\n");
			stringBuilder.Append("          .bgcoloridx= ").Append(StringUtil.ToHexString(this.FillBackgroundColor)).Append("\n");
			stringBuilder.Append("    [/Pattern Formatting]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x00052C40 File Offset: 0x00050E40
		public object Clone()
		{
			return new PatternFormatting
			{
				field_15_pattern_style = this.field_15_pattern_style,
				field_16_pattern_color_indexes = this.field_16_pattern_color_indexes
			};
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x00052C6C File Offset: 0x00050E6C
		public int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, this.field_15_pattern_style);
			offset += 2;
			LittleEndian.PutShort(data, offset, this.field_16_pattern_color_indexes);
			offset += 2;
			return 4;
		}

		// Token: 0x04000DC2 RID: 3522
		public static short NO_Fill = 0;

		// Token: 0x04000DC3 RID: 3523
		public static short SOLID_FOREGROUND = 1;

		// Token: 0x04000DC4 RID: 3524
		public static short FINE_DOTS = 2;

		// Token: 0x04000DC5 RID: 3525
		public static short ALT_BARS = 3;

		// Token: 0x04000DC6 RID: 3526
		public static short SPARSE_DOTS = 4;

		// Token: 0x04000DC7 RID: 3527
		public static short THICK_HORZ_BANDS = 5;

		// Token: 0x04000DC8 RID: 3528
		public static short THICK_VERT_BANDS = 6;

		// Token: 0x04000DC9 RID: 3529
		public static short THICK_BACKWARD_DIAG = 7;

		// Token: 0x04000DCA RID: 3530
		public static short THICK_FORWARD_DIAG = 8;

		// Token: 0x04000DCB RID: 3531
		public static short BIG_SPOTS = 9;

		// Token: 0x04000DCC RID: 3532
		public static short BRICKS = 10;

		// Token: 0x04000DCD RID: 3533
		public static short THIN_HORZ_BANDS = 11;

		// Token: 0x04000DCE RID: 3534
		public static short THIN_VERT_BANDS = 12;

		// Token: 0x04000DCF RID: 3535
		public static short THIN_BACKWARD_DIAG = 13;

		// Token: 0x04000DD0 RID: 3536
		public static short THIN_FORWARD_DIAG = 14;

		// Token: 0x04000DD1 RID: 3537
		public static short SQUARES = 15;

		// Token: 0x04000DD2 RID: 3538
		public static short DIAMONDS = 16;

		// Token: 0x04000DD3 RID: 3539
		public static short LESS_DOTS = 17;

		// Token: 0x04000DD4 RID: 3540
		public static short LEAST_DOTS = 18;

		// Token: 0x04000DD5 RID: 3541
		private short field_15_pattern_style;

		// Token: 0x04000DD6 RID: 3542
		private static BitField FillPatternStyle = BitFieldFactory.GetInstance(64512);

		// Token: 0x04000DD7 RID: 3543
		private short field_16_pattern_color_indexes;

		// Token: 0x04000DD8 RID: 3544
		private static BitField patternColorIndex = BitFieldFactory.GetInstance(127);

		// Token: 0x04000DD9 RID: 3545
		private static BitField patternBackgroundColorIndex = BitFieldFactory.GetInstance(16256);
	}
}
