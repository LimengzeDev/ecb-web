using System;

namespace System.Windows.Forms
{
	// Token: 0x02000294 RID: 660
	internal interface ISupportToolStripPanel
	{
		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x060026E6 RID: 9958
		// (set) Token: 0x060026E7 RID: 9959
		ToolStripPanelRow ToolStripPanelRow { get; set; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x060026E8 RID: 9960
		ToolStripPanelCell ToolStripPanelCell { get; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x060026E9 RID: 9961
		// (set) Token: 0x060026EA RID: 9962
		bool Stretch { get; set; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x060026EB RID: 9963
		bool IsCurrentlyDragging { get; }

		// Token: 0x060026EC RID: 9964
		void BeginDrag();

		// Token: 0x060026ED RID: 9965
		void EndDrag();
	}
}
