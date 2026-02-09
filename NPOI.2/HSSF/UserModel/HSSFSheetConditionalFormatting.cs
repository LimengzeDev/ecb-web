using System;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003E1 RID: 993
	public class HSSFSheetConditionalFormatting
	{
		// Token: 0x060023F2 RID: 9202 RVA: 0x0006C138 File Offset: 0x0006A338
		public HSSFSheetConditionalFormatting(HSSFWorkbook workbook, InternalSheet sheet)
		{
			this._workbook = workbook;
			this._conditionalFormattingTable = sheet.ConditionalFormattingTable;
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x0006C154 File Offset: 0x0006A354
		public HSSFConditionalFormattingRule CreateConditionalFormattingRule(ComparisonOperator comparisonOperation, string formula1, string formula2)
		{
			HSSFWorkbook workbook = this._workbook;
			CFRuleRecord pRuleRecord = CFRuleRecord.Create(workbook, comparisonOperation, formula1, formula2);
			return new HSSFConditionalFormattingRule(workbook, pRuleRecord);
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x0006C17C File Offset: 0x0006A37C
		public HSSFConditionalFormattingRule CreateConditionalFormattingRule(string formula)
		{
			HSSFWorkbook workbook = this._workbook;
			CFRuleRecord pRuleRecord = CFRuleRecord.Create(workbook, formula);
			return new HSSFConditionalFormattingRule(workbook, pRuleRecord);
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x0006C1A0 File Offset: 0x0006A3A0
		public int AddConditionalFormatting(HSSFConditionalFormatting cf)
		{
			CFRecordsAggregate cfAggregate = cf.CFRecordsAggregate.CloneCFAggregate();
			return this._conditionalFormattingTable.Add(cfAggregate);
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x0006C1C8 File Offset: 0x0006A3C8
		public int AddConditionalFormatting(CellRangeAddress[] regions, HSSFConditionalFormattingRule[] cfRules)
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
				array[num] = cfRules[num].CfRuleRecord;
			}
			CFRecordsAggregate cfAggregate = new CFRecordsAggregate(regions, array);
			return this._conditionalFormattingTable.Add(cfAggregate);
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x0006C248 File Offset: 0x0006A448
		public int AddConditionalFormatting(CellRangeAddress[] regions, HSSFConditionalFormattingRule rule1)
		{
			return this.AddConditionalFormatting(regions, new HSSFConditionalFormattingRule[]
			{
				rule1
			});
		}

		// Token: 0x060023F8 RID: 9208 RVA: 0x0006C268 File Offset: 0x0006A468
		public int AddConditionalFormatting(CellRangeAddress[] regions, HSSFConditionalFormattingRule rule1, HSSFConditionalFormattingRule rule2)
		{
			return this.AddConditionalFormatting(regions, new HSSFConditionalFormattingRule[]
			{
				rule1,
				rule2
			});
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x0006C28C File Offset: 0x0006A48C
		public HSSFConditionalFormatting GetConditionalFormattingAt(int index)
		{
			CFRecordsAggregate cfrecordsAggregate = this._conditionalFormattingTable.Get(index);
			if (cfrecordsAggregate == null)
			{
				return null;
			}
			return new HSSFConditionalFormatting(this._workbook, cfrecordsAggregate);
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x060023FA RID: 9210 RVA: 0x0006C2B7 File Offset: 0x0006A4B7
		public int NumConditionalFormattings
		{
			get
			{
				return this._conditionalFormattingTable.Count;
			}
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x0006C2C4 File Offset: 0x0006A4C4
		public void RemoveConditionalFormatting(int index)
		{
			this._conditionalFormattingTable.Remove(index);
		}

		// Token: 0x040010F9 RID: 4345
		private HSSFWorkbook _workbook;

		// Token: 0x040010FA RID: 4346
		private ConditionalFormattingTable _conditionalFormattingTable;
	}
}
