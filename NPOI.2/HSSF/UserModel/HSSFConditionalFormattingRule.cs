using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.CF;
using NPOI.HSSF.Record.Formula;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000381 RID: 897
	public class HSSFConditionalFormattingRule
	{
		// Token: 0x0600213C RID: 8508 RVA: 0x000615B0 File Offset: 0x0005F7B0
		public HSSFConditionalFormattingRule(HSSFWorkbook pWorkbook, CFRuleRecord pRuleRecord)
		{
			this.workbook = pWorkbook;
			this.cfRuleRecord = pRuleRecord;
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x0600213D RID: 8509 RVA: 0x000615C6 File Offset: 0x0005F7C6
		public CFRuleRecord CfRuleRecord
		{
			get
			{
				return this.cfRuleRecord;
			}
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x000615D0 File Offset: 0x0005F7D0
		private HSSFFontFormatting GetFontFormatting(bool Create)
		{
			FontFormatting fontFormatting = this.cfRuleRecord.FontFormatting;
			if (fontFormatting != null)
			{
				this.cfRuleRecord.FontFormatting = fontFormatting;
				return new HSSFFontFormatting(this.cfRuleRecord);
			}
			if (Create)
			{
				fontFormatting = new FontFormatting();
				this.cfRuleRecord.FontFormatting = fontFormatting;
				return new HSSFFontFormatting(this.cfRuleRecord);
			}
			return null;
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x00061626 File Offset: 0x0005F826
		public HSSFFontFormatting GetFontFormatting()
		{
			return this.GetFontFormatting(false);
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x0006162F File Offset: 0x0005F82F
		public HSSFFontFormatting CreateFontFormatting()
		{
			return this.GetFontFormatting(true);
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x00061638 File Offset: 0x0005F838
		private HSSFBorderFormatting GetBorderFormatting(bool Create)
		{
			BorderFormatting borderFormatting = this.cfRuleRecord.BorderFormatting;
			if (borderFormatting != null)
			{
				this.cfRuleRecord.BorderFormatting = borderFormatting;
				return new HSSFBorderFormatting(this.cfRuleRecord);
			}
			if (Create)
			{
				borderFormatting = new BorderFormatting();
				this.cfRuleRecord.BorderFormatting = borderFormatting;
				return new HSSFBorderFormatting(this.cfRuleRecord);
			}
			return null;
		}

		// Token: 0x06002142 RID: 8514 RVA: 0x0006168E File Offset: 0x0005F88E
		public HSSFBorderFormatting GetBorderFormatting()
		{
			return this.GetBorderFormatting(false);
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x00061697 File Offset: 0x0005F897
		public HSSFBorderFormatting CreateBorderFormatting()
		{
			return this.GetBorderFormatting(true);
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x000616A0 File Offset: 0x0005F8A0
		private HSSFPatternFormatting GetPatternFormatting(bool Create)
		{
			PatternFormatting patternFormatting = this.cfRuleRecord.PatternFormatting;
			if (patternFormatting != null)
			{
				this.cfRuleRecord.PatternFormatting = patternFormatting;
				return new HSSFPatternFormatting(this.cfRuleRecord);
			}
			if (Create)
			{
				patternFormatting = new PatternFormatting();
				this.cfRuleRecord.PatternFormatting = patternFormatting;
				return new HSSFPatternFormatting(this.cfRuleRecord);
			}
			return null;
		}

		// Token: 0x06002145 RID: 8517 RVA: 0x000616F6 File Offset: 0x0005F8F6
		public HSSFPatternFormatting GetPatternFormatting()
		{
			return this.GetPatternFormatting(false);
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x000616FF File Offset: 0x0005F8FF
		public HSSFPatternFormatting CreatePatternFormatting()
		{
			return this.GetPatternFormatting(true);
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06002147 RID: 8519 RVA: 0x00061708 File Offset: 0x0005F908
		public string Formula1
		{
			get
			{
				return this.ToFormulaString(this.cfRuleRecord.GetParsedExpression1());
			}
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x0006171C File Offset: 0x0005F91C
		public string Formula2
		{
			get
			{
				byte conditionType = this.cfRuleRecord.ConditionType;
				if (conditionType == HSSFConditionalFormattingRule.CELL_COMPARISON)
				{
					switch (this.cfRuleRecord.ComparisonOperation)
					{
					case 1:
					case 2:
						return this.ToFormulaString(this.cfRuleRecord.ParsedExpression2);
					}
				}
				return null;
			}
		}

		// Token: 0x06002149 RID: 8521 RVA: 0x00061770 File Offset: 0x0005F970
		private string ToFormulaString(Ptg[] ParsedExpression)
		{
			if (ParsedExpression == null)
			{
				return null;
			}
			return HSSFFormulaParser.ToFormulaString(this.workbook, ParsedExpression);
		}

		// Token: 0x04000FCE RID: 4046
		private static byte CELL_COMPARISON = 1;

		// Token: 0x04000FCF RID: 4047
		private CFRuleRecord cfRuleRecord;

		// Token: 0x04000FD0 RID: 4048
		private HSSFWorkbook workbook;
	}
}
