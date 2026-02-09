using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003B1 RID: 945
	public interface IRichTextString
	{
		// Token: 0x0600246F RID: 9327
		void ApplyFont(int startIndex, int endIndex, short fontIndex);

		// Token: 0x06002470 RID: 9328
		void ApplyFont(int startIndex, int endIndex, IFont font);

		// Token: 0x06002471 RID: 9329
		void ApplyFont(IFont font);

		// Token: 0x06002472 RID: 9330
		void ClearFormatting();

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06002473 RID: 9331
		string String { get; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06002474 RID: 9332
		int Length { get; }

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06002475 RID: 9333
		int NumFormattingRuns { get; }

		// Token: 0x06002476 RID: 9334
		int GetIndexOfFormattingRun(int index);

		// Token: 0x06002477 RID: 9335
		void ApplyFont(short fontIndex);
	}
}
