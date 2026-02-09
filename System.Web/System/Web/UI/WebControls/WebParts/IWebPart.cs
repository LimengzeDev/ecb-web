using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000546 RID: 1350
	public interface IWebPart
	{
		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x060044CE RID: 17614
		// (set) Token: 0x060044CF RID: 17615
		string CatalogIconImageUrl { get; set; }

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x060044D0 RID: 17616
		// (set) Token: 0x060044D1 RID: 17617
		string Description { get; set; }

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x060044D2 RID: 17618
		string Subtitle { get; }

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x060044D3 RID: 17619
		// (set) Token: 0x060044D4 RID: 17620
		string Title { get; set; }

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x060044D5 RID: 17621
		// (set) Token: 0x060044D6 RID: 17622
		string TitleIconImageUrl { get; set; }

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x060044D7 RID: 17623
		// (set) Token: 0x060044D8 RID: 17624
		string TitleUrl { get; set; }
	}
}
