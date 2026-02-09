using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000006 RID: 6
	public interface Shape
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001E RID: 30
		Shape Parent { get; }

		// Token: 0x0600001F RID: 31
		void SetLineStyleColor(int lineStyleColor);

		// Token: 0x06000020 RID: 32
		void SetLineStyleColor(int red, int green, int blue);

		// Token: 0x06000021 RID: 33
		void SetFillColor(int red, int green, int blue);

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000022 RID: 34
		int LineStyleColor { get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000023 RID: 35
		// (set) Token: 0x06000024 RID: 36
		int FillColor { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000025 RID: 37
		// (set) Token: 0x06000026 RID: 38
		int LineWidth { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000027 RID: 39
		// (set) Token: 0x06000028 RID: 40
		int LineStyle { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000029 RID: 41
		// (set) Token: 0x0600002A RID: 42
		bool IsNoFill { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002B RID: 43
		int CountOfAllChildren { get; }
	}
}
