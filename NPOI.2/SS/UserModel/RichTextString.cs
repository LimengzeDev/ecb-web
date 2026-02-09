using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000195 RID: 405
	public interface RichTextString
	{
		// Token: 0x06000F7C RID: 3964
		void ApplyFont(int startIndex, int endIndex, short fontIndex);

		// Token: 0x06000F7D RID: 3965
		void ApplyFont(int startIndex, int endIndex, Font font);

		// Token: 0x06000F7E RID: 3966
		void ApplyFont(Font font);

		// Token: 0x06000F7F RID: 3967
		short GetFontAtIndex(int i);

		// Token: 0x06000F80 RID: 3968
		void ClearFormatting();

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000F81 RID: 3969
		string String { get; }

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000F82 RID: 3970
		int Length { get; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000F83 RID: 3971
		int NumFormattingRuns { get; }

		// Token: 0x06000F84 RID: 3972
		int GetIndexOfFormattingRun(int index);

		// Token: 0x06000F85 RID: 3973
		void ApplyFont(short fontIndex);
	}
}
