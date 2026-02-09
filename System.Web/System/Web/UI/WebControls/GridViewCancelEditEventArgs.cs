using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000415 RID: 1045
	public class GridViewCancelEditEventArgs : CancelEventArgs
	{
		// Token: 0x06003360 RID: 13152 RVA: 0x000A8CB3 File Offset: 0x000A6EB3
		public GridViewCancelEditEventArgs(int rowIndex)
		{
			this._rowIndex = rowIndex;
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06003361 RID: 13153 RVA: 0x000A8CC2 File Offset: 0x000A6EC2
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x0400215C RID: 8540
		private int _rowIndex;
	}
}
