using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004B6 RID: 1206
	public class RepeaterItemEventArgs : EventArgs
	{
		// Token: 0x06003C58 RID: 15448 RVA: 0x000C37A5 File Offset: 0x000C19A5
		public RepeaterItemEventArgs(RepeaterItem item)
		{
			this.item = item;
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06003C59 RID: 15449 RVA: 0x000C37B4 File Offset: 0x000C19B4
		public RepeaterItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04002375 RID: 9077
		private RepeaterItem item;
	}
}
