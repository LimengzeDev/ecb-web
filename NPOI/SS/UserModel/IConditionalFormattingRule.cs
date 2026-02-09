using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000354 RID: 852
	public interface IConditionalFormattingRule
	{
		// Token: 0x06002147 RID: 8519
		IBorderFormatting CreateBorderFormatting();

		// Token: 0x06002148 RID: 8520
		IBorderFormatting GetBorderFormatting();

		// Token: 0x06002149 RID: 8521
		IFontFormatting CreateFontFormatting();

		// Token: 0x0600214A RID: 8522
		IFontFormatting GetFontFormatting();

		// Token: 0x0600214B RID: 8523
		IPatternFormatting CreatePatternFormatting();

		// Token: 0x0600214C RID: 8524
		IPatternFormatting GetPatternFormatting();

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x0600214D RID: 8525
		ConditionType ConditionType { get; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600214E RID: 8526
		ComparisonOperator ComparisonOperation { get; }

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x0600214F RID: 8527
		string Formula1 { get; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06002150 RID: 8528
		string Formula2 { get; }
	}
}
