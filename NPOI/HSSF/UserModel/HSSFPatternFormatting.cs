using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.CF;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003AB RID: 939
	public class HSSFPatternFormatting : IPatternFormatting
	{
		// Token: 0x060023FC RID: 9212 RVA: 0x00074E7D File Offset: 0x0007307D
		public HSSFPatternFormatting(CFRuleRecord cfRuleRecord)
		{
			this.cfRuleRecord = cfRuleRecord;
			this.patternFormatting = cfRuleRecord.PatternFormatting;
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060023FD RID: 9213 RVA: 0x00074E98 File Offset: 0x00073098
		public PatternFormatting PatternFormattingBlock
		{
			get
			{
				return this.patternFormatting;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060023FE RID: 9214 RVA: 0x00074EA0 File Offset: 0x000730A0
		// (set) Token: 0x060023FF RID: 9215 RVA: 0x00074EAD File Offset: 0x000730AD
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

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06002400 RID: 9216 RVA: 0x00074ECA File Offset: 0x000730CA
		// (set) Token: 0x06002401 RID: 9217 RVA: 0x00074ED7 File Offset: 0x000730D7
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

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06002402 RID: 9218 RVA: 0x00074EF4 File Offset: 0x000730F4
		// (set) Token: 0x06002403 RID: 9219 RVA: 0x00074F01 File Offset: 0x00073101
		public short FillPattern
		{
			get
			{
				return (short)this.patternFormatting.FillPattern;
			}
			set
			{
				this.patternFormatting.FillPattern = (FillPattern)value;
				if (value != 0)
				{
					this.cfRuleRecord.IsPatternStyleModified = true;
				}
			}
		}

		// Token: 0x04001262 RID: 4706
		private CFRuleRecord cfRuleRecord;

		// Token: 0x04001263 RID: 4707
		private PatternFormatting patternFormatting;
	}
}
