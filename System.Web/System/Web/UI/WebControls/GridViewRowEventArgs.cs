using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000423 RID: 1059
	public class GridViewRowEventArgs : EventArgs
	{
		// Token: 0x060033A9 RID: 13225 RVA: 0x000A8F55 File Offset: 0x000A7155
		public GridViewRowEventArgs(GridViewRow row)
		{
			this._row = row;
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x060033AA RID: 13226 RVA: 0x000A8F64 File Offset: 0x000A7164
		public GridViewRow Row
		{
			get
			{
				return this._row;
			}
		}

		// Token: 0x04002170 RID: 8560
		private GridViewRow _row;
	}
}
