using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003BA RID: 954
	public class HSSFSheetConditionalFormatting : ISheetConditionalFormatting
	{
		// Token: 0x0600262C RID: 9772 RVA: 0x00079C86 File Offset: 0x00077E86
		public HSSFSheetConditionalFormatting(HSSFSheet sheet)
		{
			this._sheet = sheet;
			this._conditionalFormattingTable = sheet.Sheet.ConditionalFormattingTable;
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x00079CA8 File Offset: 0x00077EA8
		public IConditionalFormattingRule CreateConditionalFormattingRule(ComparisonOperator comparisonOperation, string formula1, string formula2)
		{
			HSSFWorkbook pWorkbook = (HSSFWorkbook)this._sheet.Workbook;
			CFRuleRecord pRuleRecord = CFRuleRecord.Create(this._sheet, (byte)comparisonOperation, formula1, formula2);
			return new HSSFConditionalFormattingRule(pWorkbook, pRuleRecord);
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x00079CDC File Offset: 0x00077EDC
		public IConditionalFormattingRule CreateConditionalFormattingRule(string formula)
		{
			HSSFWorkbook pWorkbook = (HSSFWorkbook)this._sheet.Workbook;
			CFRuleRecord pRuleRecord = CFRuleRecord.Create(this._sheet, formula);
			return new HSSFConditionalFormattingRule(pWorkbook, pRuleRecord);
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x00079D10 File Offset: 0x00077F10
		public IConditionalFormattingRule CreateConditionalFormattingRule(ComparisonOperator comparisonOperation, string formula1)
		{
			HSSFWorkbook pWorkbook = (HSSFWorkbook)this._sheet.Workbook;
			CFRuleRecord pRuleRecord = CFRuleRecord.Create(this._sheet, (byte)comparisonOperation, formula1, null);
			return new HSSFConditionalFormattingRule(pWorkbook, pRuleRecord);
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x00079D44 File Offset: 0x00077F44
		public int AddConditionalFormatting(IConditionalFormatting cf)
		{
			CFRecordsAggregate cfAggregate = ((HSSFConditionalFormatting)cf).CFRecordsAggregate.CloneCFAggregate();
			return this._conditionalFormattingTable.Add(cfAggregate);
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x00079D70 File Offset: 0x00077F70
		public int AddConditionalFormatting(CellRangeAddress[] regions, IConditionalFormattingRule[] cfRules)
		{
			if (regions == null)
			{
				throw new ArgumentException("regions must not be null");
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
			CFRuleRecord[] array = new CFRuleRecord[cfRules.Length];
			for (int num = 0; num != cfRules.Length; num++)
			{
				array[num] = ((HSSFConditionalFormattingRule)cfRules[num]).CfRuleRecord;
			}
			CFRecordsAggregate cfAggregate = new CFRecordsAggregate(regions, array);
			return this._conditionalFormattingTable.Add(cfAggregate);
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x00079DF8 File Offset: 0x00077FF8
		public int AddConditionalFormatting(CellRangeAddress[] regions, HSSFConditionalFormattingRule rule1)
		{
			return this.AddConditionalFormatting(regions, (rule1 == null) ? null : new HSSFConditionalFormattingRule[]
			{
				rule1
			});
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x00079E1E File Offset: 0x0007801E
		public int AddConditionalFormatting(CellRangeAddress[] regions, IConditionalFormattingRule rule1)
		{
			return this.AddConditionalFormatting(regions, (HSSFConditionalFormattingRule)rule1);
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x00079E30 File Offset: 0x00078030
		public int AddConditionalFormatting(CellRangeAddress[] regions, IConditionalFormattingRule rule1, IConditionalFormattingRule rule2)
		{
			return this.AddConditionalFormatting(regions, new HSSFConditionalFormattingRule[]
			{
				(HSSFConditionalFormattingRule)rule1,
				(HSSFConditionalFormattingRule)rule2
			});
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x00079E60 File Offset: 0x00078060
		public IConditionalFormatting GetConditionalFormattingAt(int index)
		{
			CFRecordsAggregate cfrecordsAggregate = this._conditionalFormattingTable.Get(index);
			if (cfrecordsAggregate == null)
			{
				return null;
			}
			return new HSSFConditionalFormatting((HSSFWorkbook)this._sheet.Workbook, cfrecordsAggregate);
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06002636 RID: 9782 RVA: 0x00079E95 File Offset: 0x00078095
		public int NumConditionalFormattings
		{
			get
			{
				return this._conditionalFormattingTable.Count;
			}
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x00079EA2 File Offset: 0x000780A2
		public void RemoveConditionalFormatting(int index)
		{
			this._conditionalFormattingTable.Remove(index);
		}

		// Token: 0x04001288 RID: 4744
		private HSSFSheet _sheet;

		// Token: 0x04001289 RID: 4745
		private ConditionalFormattingTable _conditionalFormattingTable;
	}
}
