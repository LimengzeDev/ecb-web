using System;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200002E RID: 46
	public class TreeViewClickEventArgs : EventArgs
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000D990 File Offset: 0x0000C990
		public string Node
		{
			get
			{
				return this._nodeid;
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000D9A4 File Offset: 0x0000C9A4
		public TreeViewClickEventArgs(string node)
		{
			this._nodeid = node;
		}

		// Token: 0x04000079 RID: 121
		private string _nodeid;
	}
}
