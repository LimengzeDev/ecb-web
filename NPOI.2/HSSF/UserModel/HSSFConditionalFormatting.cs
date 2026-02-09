using System;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020002E7 RID: 743
	public class HSSFConditionalFormatting
	{
		// Token: 0x06001AFB RID: 6907 RVA: 0x0004BECF File Offset: 0x0004A0CF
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

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x0004BF01 File Offset: 0x0004A101
		public CFRecordsAggregate CFRecordsAggregate
		{
			get
			{
				return this.cfAggregate;
			}
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x0004BF0C File Offset: 0x0004A10C
		public Region[] GetFormattingRegions()
		{
			CellRangeAddress[] formattingRanges = this.GetFormattingRanges();
			return Region.ConvertCellRangesToRegions(formattingRanges);
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x0004BF26 File Offset: 0x0004A126
		public CellRangeAddress[] GetFormattingRanges()
		{
			return this.cfAggregate.Header.CellRanges;
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x0004BF38 File Offset: 0x0004A138
		public void SetRule(int idx, HSSFConditionalFormattingRule cfRule)
		{
			this.cfAggregate.SetRule(idx, cfRule.CfRuleRecord);
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x0004BF4C File Offset: 0x0004A14C
		public void AddRule(HSSFConditionalFormattingRule cfRule)
		{
			this.cfAggregate.AddRule(cfRule.CfRuleRecord);
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x0004BF60 File Offset: 0x0004A160
		public HSSFConditionalFormattingRule GetRule(int idx)
		{
			CFRuleRecord rule = this.cfAggregate.GetRule(idx);
			return new HSSFConditionalFormattingRule(this._workbook, rule);
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001B02 RID: 6914 RVA: 0x0004BF86 File Offset: 0x0004A186
		public int NumberOfRules
		{
			get
			{
				return this.cfAggregate.NumberOfRules;
			}
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x0004BF93 File Offset: 0x0004A193
		public override string ToString()
		{
			return this.cfAggregate.ToString();
		}

		// Token: 0x04000CFD RID: 3325
		private HSSFWorkbook _workbook;

		// Token: 0x04000CFE RID: 3326
		private CFRecordsAggregate cfAggregate;
	}
}
