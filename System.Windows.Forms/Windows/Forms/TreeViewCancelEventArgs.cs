using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x0200040A RID: 1034
	public class TreeViewCancelEventArgs : CancelEventArgs
	{
		// Token: 0x0600474B RID: 18251 RVA: 0x00130B80 File Offset: 0x0012ED80
		public TreeViewCancelEventArgs(TreeNode node, bool cancel, TreeViewAction action) : base(cancel)
		{
			this.node = node;
			this.action = action;
		}

		// Token: 0x170011D4 RID: 4564
		// (get) Token: 0x0600474C RID: 18252 RVA: 0x00130B97 File Offset: 0x0012ED97
		public TreeNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x170011D5 RID: 4565
		// (get) Token: 0x0600474D RID: 18253 RVA: 0x00130B9F File Offset: 0x0012ED9F
		public TreeViewAction Action
		{
			get
			{
				return this.action;
			}
		}

		// Token: 0x0400269D RID: 9885
		private TreeNode node;

		// Token: 0x0400269E RID: 9886
		private TreeViewAction action;
	}
}
