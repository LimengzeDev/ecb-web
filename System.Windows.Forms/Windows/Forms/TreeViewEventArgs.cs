using System;

namespace System.Windows.Forms
{
	// Token: 0x0200040D RID: 1037
	public class TreeViewEventArgs : EventArgs
	{
		// Token: 0x06004752 RID: 18258 RVA: 0x00130BA7 File Offset: 0x0012EDA7
		public TreeViewEventArgs(TreeNode node)
		{
			this.node = node;
		}

		// Token: 0x06004753 RID: 18259 RVA: 0x00130BB6 File Offset: 0x0012EDB6
		public TreeViewEventArgs(TreeNode node, TreeViewAction action)
		{
			this.node = node;
			this.action = action;
		}

		// Token: 0x170011D6 RID: 4566
		// (get) Token: 0x06004754 RID: 18260 RVA: 0x00130BCC File Offset: 0x0012EDCC
		public TreeNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x170011D7 RID: 4567
		// (get) Token: 0x06004755 RID: 18261 RVA: 0x00130BD4 File Offset: 0x0012EDD4
		public TreeViewAction Action
		{
			get
			{
				return this.action;
			}
		}

		// Token: 0x040026A3 RID: 9891
		private TreeNode node;

		// Token: 0x040026A4 RID: 9892
		private TreeViewAction action;
	}
}
