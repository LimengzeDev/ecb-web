using System;
using NPOI.HSSF.Record.CF;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200007B RID: 123
	public class XSSFSheetConditionalFormatting : ISheetConditionalFormatting
	{
		// Token: 0x060007AD RID: 1965 RVA: 0x0001D2F1 File Offset: 0x0001B4F1
		internal XSSFSheetConditionalFormatting(XSSFSheet sheet)
		{
			this._sheet = sheet;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0001D300 File Offset: 0x0001B500
		public IConditionalFormattingRule CreateConditionalFormattingRule(ComparisonOperator comparisonOperation, string formula1, string formula2)
		{
			XSSFConditionalFormattingRule xssfconditionalFormattingRule = new XSSFConditionalFormattingRule(this._sheet);
			CT_CfRule ctcfRule = xssfconditionalFormattingRule.GetCTCfRule();
			ctcfRule.AddFormula(formula1);
			if (formula2 != null)
			{
				ctcfRule.AddFormula(formula2);
			}
			ctcfRule.type = ST_CfType.cellIs;
			ST_ConditionalFormattingOperator value;
			switch (comparisonOperation)
			{
			case 1:
				value = ST_ConditionalFormattingOperator.between;
				break;
			case 2:
				value = ST_ConditionalFormattingOperator.notBetween;
				break;
			case 3:
				value = ST_ConditionalFormattingOperator.equal;
				break;
			case 4:
				value = ST_ConditionalFormattingOperator.notEqual;
				break;
			case 5:
				value = ST_ConditionalFormattingOperator.greaterThan;
				break;
			case 6:
				value = ST_ConditionalFormattingOperator.lessThan;
				break;
			case 7:
				value = ST_ConditionalFormattingOperator.greaterThanOrEqual;
				break;
			case 8:
				value = ST_ConditionalFormattingOperator.lessThanOrEqual;
				break;
			default:
				throw new ArgumentException("Unknown comparison operator: " + comparisonOperation);
			}
			ctcfRule.@operator = new ST_ConditionalFormattingOperator?(value);
			return xssfconditionalFormattingRule;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x0001D3A7 File Offset: 0x0001B5A7
		public IConditionalFormattingRule CreateConditionalFormattingRule(ComparisonOperator comparisonOperation, string formula)
		{
			return this.CreateConditionalFormattingRule(comparisonOperation, formula, null);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0001D3B4 File Offset: 0x0001B5B4
		public IConditionalFormattingRule CreateConditionalFormattingRule(string formula)
		{
			XSSFConditionalFormattingRule xssfconditionalFormattingRule = new XSSFConditionalFormattingRule(this._sheet);
			CT_CfRule ctcfRule = xssfconditionalFormattingRule.GetCTCfRule();
			ctcfRule.AddFormula(formula);
			ctcfRule.type = ST_CfType.expression;
			return xssfconditionalFormattingRule;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0001D3E4 File Offset: 0x0001B5E4
		public int AddConditionalFormatting(CellRangeAddress[] regions, IConditionalFormattingRule[] cfRules)
		{
			if (regions == null)
			{
				throw new ArgumentException("regions must not be null");
			}
			foreach (CellRangeAddress cellRangeAddress in regions)
			{
				cellRangeAddress.Validate(SpreadsheetVersion.EXCEL2007);
			}
			if (cfRules == null)
			{
				throw new ArgumentException("cfRules must not be null");
			}
			if (cfRules.Length == 0)
			{
				throw new ArgumentException("cfRules must not be empty");
			}
			if (cfRules.Length > 3)
			{
				throw new ArgumentException("Number of rules must not exceed 3");
			}
			CellRangeAddress[] array = CellRangeUtil.MergeCellRanges(regions);
			CT_ConditionalFormatting ct_ConditionalFormatting = this._sheet.GetCTWorksheet().AddNewConditionalFormatting();
			string text = string.Empty;
			foreach (CellRangeAddress cellRangeAddress2 in array)
			{
				if (text.Length == 0)
				{
					text = cellRangeAddress2.FormatAsString();
				}
				else
				{
					text = text + " " + cellRangeAddress2.FormatAsString();
				}
			}
			ct_ConditionalFormatting.sqref = text;
			int num = 1;
			foreach (CT_ConditionalFormatting ct_ConditionalFormatting2 in this._sheet.GetCTWorksheet().conditionalFormatting)
			{
				num += ct_ConditionalFormatting2.sizeOfCfRuleArray();
			}
			foreach (IConditionalFormattingRule conditionalFormattingRule in cfRules)
			{
				XSSFConditionalFormattingRule xssfconditionalFormattingRule = (XSSFConditionalFormattingRule)conditionalFormattingRule;
				xssfconditionalFormattingRule.GetCTCfRule().priority = num++;
				ct_ConditionalFormatting.AddNewCfRule().Set(xssfconditionalFormattingRule.GetCTCfRule());
			}
			return this._sheet.GetCTWorksheet().SizeOfConditionalFormattingArray() - 1;
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0001D574 File Offset: 0x0001B774
		public int AddConditionalFormatting(CellRangeAddress[] regions, IConditionalFormattingRule rule1)
		{
			return this.AddConditionalFormatting(regions, (rule1 == null) ? null : new XSSFConditionalFormattingRule[]
			{
				(XSSFConditionalFormattingRule)rule1
			});
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x0001D5A0 File Offset: 0x0001B7A0
		public int AddConditionalFormatting(CellRangeAddress[] regions, IConditionalFormattingRule rule1, IConditionalFormattingRule rule2)
		{
			return this.AddConditionalFormatting(regions, (rule1 == null) ? null : new XSSFConditionalFormattingRule[]
			{
				(XSSFConditionalFormattingRule)rule1,
				(XSSFConditionalFormattingRule)rule2
			});
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x0001D5D4 File Offset: 0x0001B7D4
		public int AddConditionalFormatting(IConditionalFormatting cf)
		{
			XSSFConditionalFormatting xssfconditionalFormatting = (XSSFConditionalFormatting)cf;
			CT_Worksheet ctworksheet = this._sheet.GetCTWorksheet();
			ctworksheet.AddNewConditionalFormatting().Set(xssfconditionalFormatting.GetCTConditionalFormatting());
			return ctworksheet.SizeOfConditionalFormattingArray() - 1;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0001D610 File Offset: 0x0001B810
		public IConditionalFormatting GetConditionalFormattingAt(int index)
		{
			this.CheckIndex(index);
			CT_ConditionalFormatting conditionalFormattingArray = this._sheet.GetCTWorksheet().GetConditionalFormattingArray(index);
			return new XSSFConditionalFormatting(this._sheet, conditionalFormattingArray);
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0001D642 File Offset: 0x0001B842
		public int NumConditionalFormattings
		{
			get
			{
				return this._sheet.GetCTWorksheet().SizeOfConditionalFormattingArray();
			}
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0001D654 File Offset: 0x0001B854
		public void RemoveConditionalFormatting(int index)
		{
			this.CheckIndex(index);
			this._sheet.GetCTWorksheet().conditionalFormatting.RemoveAt(index);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x0001D674 File Offset: 0x0001B874
		private void CheckIndex(int index)
		{
			int numConditionalFormattings = this.NumConditionalFormattings;
			if (index < 0 || index >= numConditionalFormattings)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified CF index ",
					index,
					" is outside the allowable range (0..",
					numConditionalFormattings - 1,
					")"
				}));
			}
		}

		// Token: 0x040001C5 RID: 453
		private XSSFSheet _sheet;
	}
}
