using System;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000352 RID: 850
	public interface IConditionalFormatting
	{
		// Token: 0x06002137 RID: 8503
		CellRangeAddress[] GetFormattingRanges();

		// Token: 0x06002138 RID: 8504
		void SetRule(int idx, IConditionalFormattingRule cfRule);

		// Token: 0x06002139 RID: 8505
		void AddRule(IConditionalFormattingRule cfRule);

		// Token: 0x0600213A RID: 8506
		IConditionalFormattingRule GetRule(int idx);

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x0600213B RID: 8507
		int NumberOfRules { get; }
	}
}
