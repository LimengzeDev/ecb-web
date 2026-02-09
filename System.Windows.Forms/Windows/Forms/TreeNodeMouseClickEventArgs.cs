using System;

namespace System.Windows.Forms
{
	// Token: 0x02000401 RID: 1025
	public class TreeNodeMouseClickEventArgs : MouseEventArgs
	{
		// Token: 0x06004644 RID: 17988 RVA: 0x0012C4F1 File Offset: 0x0012A6F1
		public TreeNodeMouseClickEventArgs(TreeNode node, MouseButtons button, int clicks, int x, int y) : base(button, clicks, x, y, 0)
		{
			this.node = node;
		}

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x06004645 RID: 17989 RVA: 0x0012C507 File Offset: 0x0012A707
		public TreeNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x04002647 RID: 9799
		private TreeNode node;
	}
}
