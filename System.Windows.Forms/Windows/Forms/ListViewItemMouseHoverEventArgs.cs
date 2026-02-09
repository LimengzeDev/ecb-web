using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002CD RID: 717
	[ComVisible(true)]
	public class ListViewItemMouseHoverEventArgs : EventArgs
	{
		// Token: 0x06002B49 RID: 11081 RVA: 0x000CB075 File Offset: 0x000C9275
		public ListViewItemMouseHoverEventArgs(ListViewItem item)
		{
			this.item = item;
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06002B4A RID: 11082 RVA: 0x000CB084 File Offset: 0x000C9284
		public ListViewItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04001285 RID: 4741
		private readonly ListViewItem item;
	}
}
