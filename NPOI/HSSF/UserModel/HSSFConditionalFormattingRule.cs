using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.CF;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000355 RID: 853
	public class HSSFConditionalFormattingRule : IConditionalFormattingRule
	{
		// Token: 0x06002151 RID: 8529 RVA: 0x00070C7C File Offset: 0x0006EE7C
		public HSSFConditionalFormattingRule(HSSFWorkbook pWorkbook, CFRuleRecord pRuleRecord)
		{
			this.workbook = pWorkbook;
			this.cfRuleRecord = pRuleRecord;
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06002152 RID: 8530 RVA: 0x00070C92 File Offset: 0x0006EE92
		public CFRuleRecord CfRuleRecord
		{
			get
			{
				return this.cfRuleRecord;
			}
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x00070C9C File Offset: 0x0006EE9C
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

		// Token: 0x06002154 RID: 8532 RVA: 0x00070CF2 File Offset: 0x0006EEF2
		public IFontFormatting GetFontFormatting()
		{
			return this.GetFontFormatting(false);
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x00070CFB File Offset: 0x0006EEFB
		public IFontFormatting CreateFontFormatting()
		{
			return this.GetFontFormatting(true);
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x00070D04 File Offset: 0x0006EF04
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

		// Token: 0x06002157 RID: 8535 RVA: 0x00070D5A File Offset: 0x0006EF5A
		public IBorderFormatting GetBorderFormatting()
		{
			return this.GetBorderFormatting(false);
		}

		// Token: 0x06002158 RID: 8536 RVA: 0x00070D63 File Offset: 0x0006EF63
		public IBorderFormatting CreateBorderFormatting()
		{
			return this.GetBorderFormatting(true);
		}

		// Token: 0x06002159 RID: 8537 RVA: 0x00070D6C File Offset: 0x0006EF6C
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

		// Token: 0x0600215A RID: 8538 RVA: 0x00070DC2 File Offset: 0x0006EFC2
		public IPatternFormatting GetPatternFormatting()
		{
			return this.GetPatternFormatting(false);
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x00070DCB File Offset: 0x0006EFCB
		public IPatternFormatting CreatePatternFormatting()
		{
			return this.GetPatternFormatting(true);
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x0600215C RID: 8540 RVA: 0x00070DD4 File Offset: 0x0006EFD4
		public ConditionType ConditionType
		{
			get
			{
				return (ConditionType)this.cfRuleRecord.ConditionType;
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x00070DE1 File Offset: 0x0006EFE1
		public ComparisonOperator ComparisonOperation
		{
			get
			{
				return (ComparisonOperator)this.cfRuleRecord.ComparisonOperation;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x0600215E RID: 8542 RVA: 0x00070DEE File Offset: 0x0006EFEE
		public string Formula1
		{
			get
			{
				return this.ToFormulaString(this.cfRuleRecord.ParsedExpression1);
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x0600215F RID: 8543 RVA: 0x00070E04 File Offset: 0x0006F004
		public string Formula2
		{
			get
			{
				byte conditionType = this.cfRuleRecord.ConditionType;
				if (conditionType == 1)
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

		// Token: 0x06002160 RID: 8544 RVA: 0x00070E54 File Offset: 0x0006F054
		private string ToFormulaString(Ptg[] ParsedExpression)
		{
			if (ParsedExpression == null)
			{
				return null;
			}
			return HSSFFormulaParser.ToFormulaString(this.workbook, ParsedExpression);
		}

		// Token: 0x04001194 RID: 4500
		private const byte CELL_COMPARISON = 1;

		// Token: 0x04001195 RID: 4501
		private CFRuleRecord cfRuleRecord;

		// Token: 0x04001196 RID: 4502
		private HSSFWorkbook workbook;
	}
}
