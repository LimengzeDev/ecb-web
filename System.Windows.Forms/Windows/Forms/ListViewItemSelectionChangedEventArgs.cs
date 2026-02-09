using System;

namespace System.Windows.Forms
{
	// Token: 0x020002CF RID: 719
	public class ListViewItemSelectionChangedEventArgs : EventArgs
	{
		// Token: 0x06002B4F RID: 11087 RVA: 0x000CB08C File Offset: 0x000C928C
		public ListViewItemSelectionChangedEventArgs(ListViewItem item, int itemIndex, bool isSelected)
		{
			this.item = item;
			this.itemIndex = itemIndex;
			this.isSelected = isSelected;
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06002B50 RID: 11088 RVA: 0x000CB0A9 File Offset: 0x000C92A9
		public bool IsSelected
		{
			get
			{
				return this.isSelected;
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06002B51 RID: 11089 RVA: 0x000CB0B1 File Offset: 0x000C92B1
		public ListViewItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x000CB0B9 File Offset: 0x000C92B9
		public int ItemIndex
		{
			get
			{
				return this.itemIndex;
			}
		}

		// Token: 0x04001286 RID: 4742
		private ListViewItem item;

		// Token: 0x04001287 RID: 4743
		private int itemIndex;

		// Token: 0x04001288 RID: 4744
		private bool isSelected;
	}
}
