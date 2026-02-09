using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000547 RID: 1351
	public interface IShape
	{
		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06002D6B RID: 11627
		IShape Parent { get; }

		// Token: 0x06002D6C RID: 11628
		void SetLineStyleColor(int lineStyleColor);

		// Token: 0x06002D6D RID: 11629
		void SetLineStyleColor(int red, int green, int blue);

		// Token: 0x06002D6E RID: 11630
		void SetFillColor(int red, int green, int blue);

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06002D6F RID: 11631
		int LineStyleColor { get; }

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06002D70 RID: 11632
		// (set) Token: 0x06002D71 RID: 11633
		int FillColor { get; set; }

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06002D72 RID: 11634
		// (set) Token: 0x06002D73 RID: 11635
		double LineWidth { get; set; }

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06002D74 RID: 11636
		// (set) Token: 0x06002D75 RID: 11637
		LineStyle LineStyle { get; set; }

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06002D76 RID: 11638
		// (set) Token: 0x06002D77 RID: 11639
		bool IsNoFill { get; set; }

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06002D78 RID: 11640
		int CountOfAllChildren { get; }
	}
}
