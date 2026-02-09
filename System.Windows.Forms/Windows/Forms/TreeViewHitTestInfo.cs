using System;

namespace System.Windows.Forms
{
	// Token: 0x0200040F RID: 1039
	public class TreeViewHitTestInfo
	{
		// Token: 0x0600475A RID: 18266 RVA: 0x00130BDC File Offset: 0x0012EDDC
		public TreeViewHitTestInfo(TreeNode hitNode, TreeViewHitTestLocations hitLocation)
		{
			this.node = hitNode;
			this.loc = hitLocation;
		}

		// Token: 0x170011D8 RID: 4568
		// (get) Token: 0x0600475B RID: 18267 RVA: 0x00130BF2 File Offset: 0x0012EDF2
		public TreeViewHitTestLocations Location
		{
			get
			{
				return this.loc;
			}
		}

		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x0600475C RID: 18268 RVA: 0x00130BFA File Offset: 0x0012EDFA
		public TreeNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x040026A5 RID: 9893
		private TreeViewHitTestLocations loc;

		// Token: 0x040026A6 RID: 9894
		private TreeNode node;
	}
}
