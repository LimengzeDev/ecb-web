using System;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003B9 RID: 953
	public interface ISheetConditionalFormatting
	{
		// Token: 0x06002622 RID: 9762
		int AddConditionalFormatting(CellRangeAddress[] regions, IConditionalFormattingRule rule);

		// Token: 0x06002623 RID: 9763
		int AddConditionalFormatting(CellRangeAddress[] regions, IConditionalFormattingRule rule1, IConditionalFormattingRule rule2);

		// Token: 0x06002624 RID: 9764
		int AddConditionalFormatting(CellRangeAddress[] regions, IConditionalFormattingRule[] cfRules);

		// Token: 0x06002625 RID: 9765
		int AddConditionalFormatting(IConditionalFormatting cf);

		// Token: 0x06002626 RID: 9766
		IConditionalFormattingRule CreateConditionalFormattingRule(ComparisonOperator comparisonOperation, string formula1, string formula2);

		// Token: 0x06002627 RID: 9767
		IConditionalFormattingRule CreateConditionalFormattingRule(ComparisonOperator comparisonOperation, string formula);

		// Token: 0x06002628 RID: 9768
		IConditionalFormattingRule CreateConditionalFormattingRule(string formula);

		// Token: 0x06002629 RID: 9769
		IConditionalFormatting GetConditionalFormattingAt(int index);

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x0600262A RID: 9770
		int NumConditionalFormattings { get; }

		// Token: 0x0600262B RID: 9771
		void RemoveConditionalFormatting(int index);
	}
}
