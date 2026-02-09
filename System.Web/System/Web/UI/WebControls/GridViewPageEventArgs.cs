using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200041F RID: 1055
	public class GridViewPageEventArgs : CancelEventArgs
	{
		// Token: 0x0600338C RID: 13196 RVA: 0x000A8E06 File Offset: 0x000A7006
		public GridViewPageEventArgs(int newPageIndex)
		{
			this._newPageIndex = newPageIndex;
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x0600338D RID: 13197 RVA: 0x000A8E15 File Offset: 0x000A7015
		// (set) Token: 0x0600338E RID: 13198 RVA: 0x000A8E1D File Offset: 0x000A701D
		public int NewPageIndex
		{
			get
			{
				return this._newPageIndex;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._newPageIndex = value;
			}
		}

		// Token: 0x04002169 RID: 8553
		private int _newPageIndex;
	}
}
