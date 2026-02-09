using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000405 RID: 1029
	[ComVisible(true)]
	public class TreeNodeMouseHoverEventArgs : EventArgs
	{
		// Token: 0x0600467C RID: 18044 RVA: 0x0012CFEA File Offset: 0x0012B1EA
		public TreeNodeMouseHoverEventArgs(TreeNode node)
		{
			this.node = node;
		}

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x0600467D RID: 18045 RVA: 0x0012CFF9 File Offset: 0x0012B1F9
		public TreeNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x0400264B RID: 9803
		private readonly TreeNode node;
	}
}
