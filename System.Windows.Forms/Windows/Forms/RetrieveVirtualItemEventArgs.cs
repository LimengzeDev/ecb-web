using System;

namespace System.Windows.Forms
{
	// Token: 0x02000333 RID: 819
	public class RetrieveVirtualItemEventArgs : EventArgs
	{
		// Token: 0x06003284 RID: 12932 RVA: 0x000EB21A File Offset: 0x000E941A
		public RetrieveVirtualItemEventArgs(int itemIndex)
		{
			this.itemIndex = itemIndex;
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06003285 RID: 12933 RVA: 0x000EB229 File Offset: 0x000E9429
		public int ItemIndex
		{
			get
			{
				return this.itemIndex;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06003286 RID: 12934 RVA: 0x000EB231 File Offset: 0x000E9431
		// (set) Token: 0x06003287 RID: 12935 RVA: 0x000EB239 File Offset: 0x000E9439
		public ListViewItem Item
		{
			get
			{
				return this.item;
			}
			set
			{
				this.item = value;
			}
		}

		// Token: 0x04001E52 RID: 7762
		private int itemIndex;

		// Token: 0x04001E53 RID: 7763
		private ListViewItem item;
	}
}
