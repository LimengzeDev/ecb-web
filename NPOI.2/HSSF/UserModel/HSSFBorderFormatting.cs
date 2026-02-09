using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.CF;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000012 RID: 18
	public class HSSFBorderFormatting
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00003004 File Offset: 0x00001204
		public HSSFBorderFormatting(CFRuleRecord cfRuleRecord)
		{
			this.cfRuleRecord = cfRuleRecord;
			this.borderFormatting = cfRuleRecord.BorderFormatting;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000301F File Offset: 0x0000121F
		public BorderFormatting GetBorderFormattingBlock()
		{
			return this.borderFormatting;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003027 File Offset: 0x00001227
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00003034 File Offset: 0x00001234
		public short BorderBottom
		{
			get
			{
				return this.borderFormatting.BorderBottom;
			}
			set
			{
				this.borderFormatting.BorderBottom = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsBottomBorderModified = true;
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003051 File Offset: 0x00001251
		// (set) Token: 0x060000AA RID: 170 RVA: 0x0000305E File Offset: 0x0000125E
		public short BorderDiagonal
		{
			get
			{
				return this.borderFormatting.BorderDiagonal;
			}
			set
			{
				this.borderFormatting.BorderDiagonal = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsBottomLeftTopRightBorderModified = true;
					this.cfRuleRecord.IsTopLeftBottomRightBorderModified = true;
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00003087 File Offset: 0x00001287
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00003094 File Offset: 0x00001294
		public short BorderLeft
		{
			get
			{
				return this.borderFormatting.BorderLeft;
			}
			set
			{
				this.borderFormatting.BorderLeft = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsLeftBorderModified = true;
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000030B1 File Offset: 0x000012B1
		// (set) Token: 0x060000AE RID: 174 RVA: 0x000030BE File Offset: 0x000012BE
		public short BorderRight
		{
			get
			{
				return this.borderFormatting.BorderRight;
			}
			set
			{
				this.borderFormatting.BorderRight = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsRightBorderModified = true;
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000AF RID: 175 RVA: 0x000030DB File Offset: 0x000012DB
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x000030E8 File Offset: 0x000012E8
		public short BorderTop
		{
			get
			{
				return this.borderFormatting.BorderTop;
			}
			set
			{
				this.borderFormatting.BorderTop = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsTopBorderModified = true;
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00003105 File Offset: 0x00001305
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00003112 File Offset: 0x00001312
		public short BottomBorderColor
		{
			get
			{
				return this.borderFormatting.BottomBorderColor;
			}
			set
			{
				this.borderFormatting.BottomBorderColor = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsBottomBorderModified = true;
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x0000312F File Offset: 0x0000132F
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x0000313C File Offset: 0x0000133C
		public short DiagonalBorderColor
		{
			get
			{
				return this.borderFormatting.DiagonalBorderColor;
			}
			set
			{
				this.borderFormatting.DiagonalBorderColor = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsBottomLeftTopRightBorderModified = true;
					this.cfRuleRecord.IsTopLeftBottomRightBorderModified = true;
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003165 File Offset: 0x00001365
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00003172 File Offset: 0x00001372
		public short LeftBorderColor
		{
			get
			{
				return this.borderFormatting.LeftBorderColor;
			}
			set
			{
				this.borderFormatting.LeftBorderColor = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsLeftBorderModified = true;
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000318F File Offset: 0x0000138F
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000319C File Offset: 0x0000139C
		public short RightBorderColor
		{
			get
			{
				return this.borderFormatting.RightBorderColor;
			}
			set
			{
				this.borderFormatting.RightBorderColor = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsRightBorderModified = true;
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000031B9 File Offset: 0x000013B9
		// (set) Token: 0x060000BA RID: 186 RVA: 0x000031C6 File Offset: 0x000013C6
		public short TopBorderColor
		{
			get
			{
				return this.borderFormatting.TopBorderColor;
			}
			set
			{
				this.borderFormatting.TopBorderColor = value;
				if (value != 0)
				{
					this.cfRuleRecord.IsTopBorderModified = true;
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000031E3 File Offset: 0x000013E3
		// (set) Token: 0x060000BC RID: 188 RVA: 0x000031F0 File Offset: 0x000013F0
		public bool IsBackwardDiagonalOn
		{
			get
			{
				return this.borderFormatting.IsBackwardDiagonalOn;
			}
			set
			{
				this.borderFormatting.IsBackwardDiagonalOn = value;
				if (value)
				{
					this.cfRuleRecord.IsTopLeftBottomRightBorderModified = value;
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000320D File Offset: 0x0000140D
		// (set) Token: 0x060000BE RID: 190 RVA: 0x0000321A File Offset: 0x0000141A
		public bool IsForwardDiagonalOn
		{
			get
			{
				return this.borderFormatting.IsForwardDiagonalOn;
			}
			set
			{
				this.borderFormatting.IsForwardDiagonalOn = value;
				if (value)
				{
					this.cfRuleRecord.IsBottomLeftTopRightBorderModified = value;
				}
			}
		}

		// Token: 0x04000083 RID: 131
		public static short BORDER_NONE = BorderFormatting.BORDER_NONE;

		// Token: 0x04000084 RID: 132
		public static short BORDER_THIN = BorderFormatting.BORDER_THIN;

		// Token: 0x04000085 RID: 133
		public static short BORDER_MEDIUM = BorderFormatting.BORDER_MEDIUM;

		// Token: 0x04000086 RID: 134
		public static short BORDER_DASHED = BorderFormatting.BORDER_DASHED;

		// Token: 0x04000087 RID: 135
		public static short BORDER_HAIR = BorderFormatting.BORDER_HAIR;

		// Token: 0x04000088 RID: 136
		public static short BORDER_THICK = BorderFormatting.BORDER_THICK;

		// Token: 0x04000089 RID: 137
		public static short BORDER_DOUBLE = BorderFormatting.BORDER_DOUBLE;

		// Token: 0x0400008A RID: 138
		public static short BORDER_DOTTED = BorderFormatting.BORDER_DOTTED;

		// Token: 0x0400008B RID: 139
		public static short BORDER_MEDIUM_DASHED = BorderFormatting.BORDER_MEDIUM_DASHED;

		// Token: 0x0400008C RID: 140
		public static short BORDER_DASH_DOT = BorderFormatting.BORDER_DASH_DOT;

		// Token: 0x0400008D RID: 141
		public static short BORDER_MEDIUM_DASH_DOT = BorderFormatting.BORDER_MEDIUM_DASH_DOT;

		// Token: 0x0400008E RID: 142
		public static short BORDER_DASH_DOT_DOT = BorderFormatting.BORDER_DASH_DOT_DOT;

		// Token: 0x0400008F RID: 143
		public static short BORDER_MEDIUM_DASH_DOT_DOT = BorderFormatting.BORDER_MEDIUM_DASH_DOT_DOT;

		// Token: 0x04000090 RID: 144
		public static short BORDER_SLANTED_DASH_DOT = BorderFormatting.BORDER_SLANTED_DASH_DOT;

		// Token: 0x04000091 RID: 145
		private CFRuleRecord cfRuleRecord;

		// Token: 0x04000092 RID: 146
		private BorderFormatting borderFormatting;
	}
}
