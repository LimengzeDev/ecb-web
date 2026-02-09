using System;

namespace System.Windows.Forms
{
	// Token: 0x02000299 RID: 665
	public class ItemCheckedEventArgs : EventArgs
	{
		// Token: 0x060026F4 RID: 9972 RVA: 0x000B7909 File Offset: 0x000B5B09
		public ItemCheckedEventArgs(ListViewItem item)
		{
			this.lvi = item;
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x060026F5 RID: 9973 RVA: 0x000B7918 File Offset: 0x000B5B18
		public ListViewItem Item
		{
			get
			{
				return this.lvi;
			}
		}

		// Token: 0x04001074 RID: 4212
		private ListViewItem lvi;
	}
}
