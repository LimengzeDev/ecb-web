using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000427 RID: 1063
	public class GridViewSortEventArgs : CancelEventArgs
	{
		// Token: 0x060033B6 RID: 13238 RVA: 0x000A8F8C File Offset: 0x000A718C
		public GridViewSortEventArgs(string sortExpression, SortDirection sortDirection)
		{
			this._sortExpression = sortExpression;
			this._sortDirection = sortDirection;
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x060033B7 RID: 13239 RVA: 0x000A8FA2 File Offset: 0x000A71A2
		// (set) Token: 0x060033B8 RID: 13240 RVA: 0x000A8FAA File Offset: 0x000A71AA
		public SortDirection SortDirection
		{
			get
			{
				return this._sortDirection;
			}
			set
			{
				this._sortDirection = value;
			}
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x060033B9 RID: 13241 RVA: 0x000A8FB3 File Offset: 0x000A71B3
		// (set) Token: 0x060033BA RID: 13242 RVA: 0x000A8FBB File Offset: 0x000A71BB
		public string SortExpression
		{
			get
			{
				return this._sortExpression;
			}
			set
			{
				this._sortExpression = value;
			}
		}

		// Token: 0x04002172 RID: 8562
		private string _sortExpression;

		// Token: 0x04002173 RID: 8563
		private SortDirection _sortDirection;
	}
}
