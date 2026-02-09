using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003E6 RID: 998
	public class DetailsViewRow : TableRow
	{
		// Token: 0x06003059 RID: 12377 RVA: 0x0009E406 File Offset: 0x0009C606
		public DetailsViewRow(int rowIndex, DataControlRowType rowType, DataControlRowState rowState)
		{
			this._rowIndex = rowIndex;
			this._rowType = rowType;
			this._rowState = rowState;
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x0009E423 File Offset: 0x0009C623
		public virtual int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x0009E42B File Offset: 0x0009C62B
		public virtual DataControlRowState RowState
		{
			get
			{
				return this._rowState;
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x0009E433 File Offset: 0x0009C633
		public virtual DataControlRowType RowType
		{
			get
			{
				return this._rowType;
			}
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x0009E43C File Offset: 0x0009C63C
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				DetailsViewCommandEventArgs args = new DetailsViewCommandEventArgs(source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, args);
				return true;
			}
			return false;
		}

		// Token: 0x04002082 RID: 8322
		private int _rowIndex;

		// Token: 0x04002083 RID: 8323
		private DataControlRowType _rowType;

		// Token: 0x04002084 RID: 8324
		private DataControlRowState _rowState;
	}
}
