using System;

namespace System.Windows.Forms
{
	// Token: 0x020002F9 RID: 761
	public class NodeLabelEditEventArgs : EventArgs
	{
		// Token: 0x06002E10 RID: 11792 RVA: 0x000D723A File Offset: 0x000D543A
		public NodeLabelEditEventArgs(TreeNode node)
		{
			this.node = node;
			this.label = null;
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x000D7250 File Offset: 0x000D5450
		public NodeLabelEditEventArgs(TreeNode node, string label)
		{
			this.node = node;
			this.label = label;
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06002E12 RID: 11794 RVA: 0x000D7266 File Offset: 0x000D5466
		// (set) Token: 0x06002E13 RID: 11795 RVA: 0x000D726E File Offset: 0x000D546E
		public bool CancelEdit
		{
			get
			{
				return this.cancelEdit;
			}
			set
			{
				this.cancelEdit = value;
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06002E14 RID: 11796 RVA: 0x000D7277 File Offset: 0x000D5477
		public string Label
		{
			get
			{
				return this.label;
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06002E15 RID: 11797 RVA: 0x000D727F File Offset: 0x000D547F
		public TreeNode Node
		{
			get
			{
				return this.node;
			}
		}

		// Token: 0x04001D0B RID: 7435
		private readonly string label;

		// Token: 0x04001D0C RID: 7436
		private readonly TreeNode node;

		// Token: 0x04001D0D RID: 7437
		private bool cancelEdit;
	}
}
