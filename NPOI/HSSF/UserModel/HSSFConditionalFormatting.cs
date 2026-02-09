using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000353 RID: 851
	public class HSSFConditionalFormatting : IConditionalFormatting
	{
		// Token: 0x0600213C RID: 8508 RVA: 0x00070B8F File Offset: 0x0006ED8F
		public HSSFConditionalFormatting(HSSFWorkbook workbook, CFRecordsAggregate cfAggregate)
		{
			if (workbook == null)
			{
				throw new ArgumentException("workbook must not be null");
			}
			if (cfAggregate == null)
			{
				throw new ArgumentException("cfAggregate must not be null");
			}
			this._workbook = workbook;
			this.cfAggregate = cfAggregate;
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x0600213D RID: 8509 RVA: 0x00070BC1 File Offset: 0x0006EDC1
		public CFRecordsAggregate CFRecordsAggregate
		{
			get
			{
				return this.cfAggregate;
			}
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x00070BCC File Offset: 0x0006EDCC
		[Obsolete]
		public Region[] GetFormattingRegions()
		{
			CellRangeAddress[] formattingRanges = this.GetFormattingRanges();
			return Region.ConvertCellRangesToRegions(formattingRanges);
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x00070BE6 File Offset: 0x0006EDE6
		public CellRangeAddress[] GetFormattingRanges()
		{
			return this.cfAggregate.Header.CellRanges;
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x00070BF8 File Offset: 0x0006EDF8
		public void SetRule(int idx, HSSFConditionalFormattingRule cfRule)
		{
			this.cfAggregate.SetRule(idx, cfRule.CfRuleRecord);
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x00070C0C File Offset: 0x0006EE0C
		public void SetRule(int idx, IConditionalFormattingRule cfRule)
		{
			this.SetRule(idx, (HSSFConditionalFormattingRule)cfRule);
		}

		// Token: 0x06002142 RID: 8514 RVA: 0x00070C1B File Offset: 0x0006EE1B
		public void AddRule(HSSFConditionalFormattingRule cfRule)
		{
			this.cfAggregate.AddRule(cfRule.CfRuleRecord);
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x00070C2E File Offset: 0x0006EE2E
		public void AddRule(IConditionalFormattingRule cfRule)
		{
			this.AddRule((HSSFConditionalFormattingRule)cfRule);
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x00070C3C File Offset: 0x0006EE3C
		public IConditionalFormattingRule GetRule(int idx)
		{
			CFRuleRecord rule = this.cfAggregate.GetRule(idx);
			return new HSSFConditionalFormattingRule(this._workbook, rule);
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06002145 RID: 8517 RVA: 0x00070C62 File Offset: 0x0006EE62
		public int NumberOfRules
		{
			get
			{
				return this.cfAggregate.NumberOfRules;
			}
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x00070C6F File Offset: 0x0006EE6F
		public override string ToString()
		{
			return this.cfAggregate.ToString();
		}

		// Token: 0x04001192 RID: 4498
		private HSSFWorkbook _workbook;

		// Token: 0x04001193 RID: 4499
		private CFRecordsAggregate cfAggregate;
	}
}
