using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.CF;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200034A RID: 842
	public class HSSFPatternFormatting
	{
		// Token: 0x06001F9D RID: 8093 RVA: 0x0005B96F File Offset: 0x00059B6F
		public HSSFPatternFormatting(CFRuleRecord cfRuleRecord)
		{
			this.cfRuleRecord = cfRuleRecord;
			this.patternFormatting = cfRuleRecord.PatternFormatting;
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06001F9E RID: 8094 RVA: 0x0005B98A File Offset: 0x00059B8A
		public PatternFormatting PatternFormattingBlock
		{
			get
			{
				return this.patternFormatting;
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06001F9F RID: 8095 RVA: 0x0005B992 File Offset: 0x00059B92
		// (set) Token: 0x06001FA0 RID: 8096 RVA: 0x0005B99F File Offset: 0x00059B9F
		public short FillBackgroundColor
		{
			get
			{
				return this.patternFormatting.FillBackgroundColor;
			}
			set
			{
				this.patternFormatting.FillBackgroundColor = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsPatternBackgroundColorModified = true;
				}
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06001FA1 RID: 8097 RVA: 0x0005B9BC File Offset: 0x00059BBC
		// (set) Token: 0x06001FA2 RID: 8098 RVA: 0x0005B9C9 File Offset: 0x00059BC9
		public short FillForegroundColor
		{
			get
			{
				return this.patternFormatting.FillForegroundColor;
			}
			set
			{
				this.patternFormatting.FillForegroundColor = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsPatternColorModified = true;
				}
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06001FA3 RID: 8099 RVA: 0x0005B9E6 File Offset: 0x00059BE6
		// (set) Token: 0x06001FA4 RID: 8100 RVA: 0x0005B9F3 File Offset: 0x00059BF3
		public short FillPattern
		{
			get
			{
				return this.patternFormatting.FillPattern;
			}
			set
			{
				this.patternFormatting.FillPattern = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsPatternStyleModified = true;
				}
			}
		}

		// Token: 0x04000F43 RID: 3907
		public static short NO_Fill = PatternFormatting.NO_Fill;

		// Token: 0x04000F44 RID: 3908
		public static short SOLID_FOREGROUND = PatternFormatting.SOLID_FOREGROUND;

		// Token: 0x04000F45 RID: 3909
		public static short FINE_DOTS = PatternFormatting.FINE_DOTS;

		// Token: 0x04000F46 RID: 3910
		public static short ALT_BARS = PatternFormatting.ALT_BARS;

		// Token: 0x04000F47 RID: 3911
		public static short SPARSE_DOTS = PatternFormatting.SPARSE_DOTS;

		// Token: 0x04000F48 RID: 3912
		public static short THICK_HORZ_BANDS = PatternFormatting.THICK_HORZ_BANDS;

		// Token: 0x04000F49 RID: 3913
		public static short THICK_VERT_BANDS = PatternFormatting.THICK_VERT_BANDS;

		// Token: 0x04000F4A RID: 3914
		public static short THICK_BACKWARD_DIAG = PatternFormatting.THICK_BACKWARD_DIAG;

		// Token: 0x04000F4B RID: 3915
		public static short THICK_FORWARD_DIAG = PatternFormatting.THICK_FORWARD_DIAG;

		// Token: 0x04000F4C RID: 3916
		public static short BIG_SPOTS = PatternFormatting.BIG_SPOTS;

		// Token: 0x04000F4D RID: 3917
		public static short BRICKS = PatternFormatting.BRICKS;

		// Token: 0x04000F4E RID: 3918
		public static short THIN_HORZ_BANDS = PatternFormatting.THIN_HORZ_BANDS;

		// Token: 0x04000F4F RID: 3919
		public static short THIN_VERT_BANDS = PatternFormatting.THIN_VERT_BANDS;

		// Token: 0x04000F50 RID: 3920
		public static short THIN_BACKWARD_DIAG = PatternFormatting.THIN_BACKWARD_DIAG;

		// Token: 0x04000F51 RID: 3921
		public static short THIN_FORWARD_DIAG = PatternFormatting.THIN_FORWARD_DIAG;

		// Token: 0x04000F52 RID: 3922
		public static short SQUARES = PatternFormatting.SQUARES;

		// Token: 0x04000F53 RID: 3923
		public static short DIAMONDS = PatternFormatting.DIAMONDS;

		// Token: 0x04000F54 RID: 3924
		public static short LESS_DOTS = PatternFormatting.LESS_DOTS;

		// Token: 0x04000F55 RID: 3925
		public static short LEAST_DOTS = PatternFormatting.LEAST_DOTS;

		// Token: 0x04000F56 RID: 3926
		private CFRuleRecord cfRuleRecord;

		// Token: 0x04000F57 RID: 3927
		private PatternFormatting patternFormatting;
	}
}
