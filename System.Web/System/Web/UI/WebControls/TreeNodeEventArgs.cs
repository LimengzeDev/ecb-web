using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004FD RID: 1277
	public sealed class TreeNodeEventArgs : EventArgs
	{
		// Token: 0x06004014 RID: 16404 RVA: 0x000CEFE1 File Offset: 0x000CD1E1
		public TreeNodeEventArgs(TreeNode node)
		{
			this._node = node;
		}

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x06004015 RID: 16405 RVA: 0x000CEFF0 File Offset: 0x000CD1F0
		public TreeNode Node
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x04002468 RID: 9320
		private TreeNode _node;
	}
}
