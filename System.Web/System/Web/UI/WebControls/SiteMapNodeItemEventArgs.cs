using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004CA RID: 1226
	public class SiteMapNodeItemEventArgs : EventArgs
	{
		// Token: 0x06003CEE RID: 15598 RVA: 0x000C4DF1 File Offset: 0x000C2FF1
		public SiteMapNodeItemEventArgs(SiteMapNodeItem item)
		{
			this._item = item;
		}

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x06003CEF RID: 15599 RVA: 0x000C4E00 File Offset: 0x000C3000
		public SiteMapNodeItem Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x0400239C RID: 9116
		private SiteMapNodeItem _item;
	}
}
