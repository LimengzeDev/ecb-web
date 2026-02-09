using System;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200002D RID: 45
	public class TreeViewSelectEventArgs : EventArgs
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000D944 File Offset: 0x0000C944
		public string OldNode
		{
			get
			{
				return this._oldnodeindex;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000D958 File Offset: 0x0000C958
		public string NewNode
		{
			get
			{
				return this._newnodeindex;
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000D96C File Offset: 0x0000C96C
		public TreeViewSelectEventArgs(string strOldNodeIndex, string strNewNodeIndex)
		{
			this._oldnodeindex = strOldNodeIndex;
			this._newnodeindex = strNewNodeIndex;
		}

		// Token: 0x04000077 RID: 119
		private string _oldnodeindex;

		// Token: 0x04000078 RID: 120
		private string _newnodeindex;
	}
}
