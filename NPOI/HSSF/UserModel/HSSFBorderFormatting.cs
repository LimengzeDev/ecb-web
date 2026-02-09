using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.CF;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000347 RID: 839
	public class HSSFBorderFormatting : IBorderFormatting
	{
		// Token: 0x06001FC9 RID: 8137 RVA: 0x0006DA31 File Offset: 0x0006BC31
		public HSSFBorderFormatting(CFRuleRecord cfRuleRecord)
		{
			this.cfRuleRecord = cfRuleRecord;
			this.borderFormatting = cfRuleRecord.BorderFormatting;
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x0006DA4C File Offset: 0x0006BC4C
		public BorderFormatting GetBorderFormattingBlock()
		{
			return this.borderFormatting;
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x0006DA54 File Offset: 0x0006BC54
		// (set) Token: 0x06001FCC RID: 8140 RVA: 0x0006DA61 File Offset: 0x0006BC61
		public BorderStyle BorderBottom
		{
			get
			{
				return this.borderFormatting.BorderBottom;
			}
			set
			{
				this.borderFormatting.BorderBottom = value;
				if (value != BorderStyle.None)
				{
					this.cfRuleRecord.IsBottomBorderModified = true;
				}
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06001FCD RID: 8141 RVA: 0x0006DA7E File Offset: 0x0006BC7E
		// (set) Token: 0x06001FCE RID: 8142 RVA: 0x0006DA8B File Offset: 0x0006BC8B
		public BorderStyle BorderDiagonal
		{
			get
			{
				return this.borderFormatting.BorderDiagonal;
			}
			set
			{
				this.borderFormatting.BorderDiagonal = value;
				if (value != BorderStyle.None)
				{
					this.cfRuleRecord.IsBottomLeftTopRightBorderModified = true;
					this.cfRuleRecord.IsTopLeftBottomRightBorderModified = true;
				}
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06001FCF RID: 8143 RVA: 0x0006DAB4 File Offset: 0x0006BCB4
		// (set) Token: 0x06001FD0 RID: 8144 RVA: 0x0006DAC1 File Offset: 0x0006BCC1
		public BorderStyle BorderLeft
		{
			get
			{
				return this.borderFormatting.BorderLeft;
			}
			set
			{
				this.borderFormatting.BorderLeft = value;
				if (value != BorderStyle.None)
				{
					this.cfRuleRecord.IsLeftBorderModified = true;
				}
			}
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x0006DADE File Offset: 0x0006BCDE
		// (set) Token: 0x06001FD2 RID: 8146 RVA: 0x0006DAEB File Offset: 0x0006BCEB
		public BorderStyle BorderRight
		{
			get
			{
				return this.borderFormatting.BorderRight;
			}
			set
			{
				this.borderFormatting.BorderRight = value;
				if (value != BorderStyle.None)
				{
					this.cfRuleRecord.IsRightBorderModified = true;
				}
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x0006DB08 File Offset: 0x0006BD08
		// (set) Token: 0x06001FD4 RID: 8148 RVA: 0x0006DB15 File Offset: 0x0006BD15
		public BorderStyle BorderTop
		{
			get
			{
				return this.borderFormatting.BorderTop;
			}
			set
			{
				this.borderFormatting.BorderTop = value;
				if (value != BorderStyle.None)
				{
					this.cfRuleRecord.IsTopBorderModified = true;
				}
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x0006DB32 File Offset: 0x0006BD32
		// (set) Token: 0x06001FD6 RID: 8150 RVA: 0x0006DB3F File Offset: 0x0006BD3F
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

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x0006DB5C File Offset: 0x0006BD5C
		// (set) Token: 0x06001FD8 RID: 8152 RVA: 0x0006DB69 File Offset: 0x0006BD69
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

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x0006DB92 File Offset: 0x0006BD92
		// (set) Token: 0x06001FDA RID: 8154 RVA: 0x0006DB9F File Offset: 0x0006BD9F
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

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001FDB RID: 8155 RVA: 0x0006DBBC File Offset: 0x0006BDBC
		// (set) Token: 0x06001FDC RID: 8156 RVA: 0x0006DBC9 File Offset: 0x0006BDC9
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

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06001FDD RID: 8157 RVA: 0x0006DBE6 File Offset: 0x0006BDE6
		// (set) Token: 0x06001FDE RID: 8158 RVA: 0x0006DBF3 File Offset: 0x0006BDF3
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

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06001FDF RID: 8159 RVA: 0x0006DC10 File Offset: 0x0006BE10
		// (set) Token: 0x06001FE0 RID: 8160 RVA: 0x0006DC1D File Offset: 0x0006BE1D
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

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x0006DC3A File Offset: 0x0006BE3A
		// (set) Token: 0x06001FE2 RID: 8162 RVA: 0x0006DC47 File Offset: 0x0006BE47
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

		// Token: 0x04001174 RID: 4468
		private CFRuleRecord cfRuleRecord;

		// Token: 0x04001175 RID: 4469
		private BorderFormatting borderFormatting;
	}
}
