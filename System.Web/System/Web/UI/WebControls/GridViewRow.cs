using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000421 RID: 1057
	public class GridViewRow : TableRow, IDataItemContainer, INamingContainer
	{
		// Token: 0x06003393 RID: 13203 RVA: 0x000A8E35 File Offset: 0x000A7035
		public GridViewRow(int rowIndex, int dataItemIndex, DataControlRowType rowType, DataControlRowState rowState)
		{
			this._rowIndex = rowIndex;
			this._dataItemIndex = dataItemIndex;
			this._rowType = rowType;
			this._rowState = rowState;
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06003394 RID: 13204 RVA: 0x000A8E5A File Offset: 0x000A705A
		// (set) Token: 0x06003395 RID: 13205 RVA: 0x000A8E62 File Offset: 0x000A7062
		public virtual object DataItem
		{
			get
			{
				return this._dataItem;
			}
			set
			{
				this._dataItem = value;
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06003396 RID: 13206 RVA: 0x000A8E6B File Offset: 0x000A706B
		public virtual int DataItemIndex
		{
			get
			{
				return this._dataItemIndex;
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06003397 RID: 13207 RVA: 0x000A8E73 File Offset: 0x000A7073
		public virtual int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06003398 RID: 13208 RVA: 0x000A8E7B File Offset: 0x000A707B
		// (set) Token: 0x06003399 RID: 13209 RVA: 0x000A8E83 File Offset: 0x000A7083
		public virtual DataControlRowState RowState
		{
			get
			{
				return this._rowState;
			}
			set
			{
				this._rowState = value;
			}
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x0600339A RID: 13210 RVA: 0x000A8E8C File Offset: 0x000A708C
		// (set) Token: 0x0600339B RID: 13211 RVA: 0x000A8E94 File Offset: 0x000A7094
		public virtual DataControlRowType RowType
		{
			get
			{
				return this._rowType;
			}
			set
			{
				this._rowType = value;
			}
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x000A8EA0 File Offset: 0x000A70A0
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				GridViewCommandEventArgs args = new GridViewCommandEventArgs(this, source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, args);
				return true;
			}
			return false;
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x0600339D RID: 13213 RVA: 0x000A8ECE File Offset: 0x000A70CE
		object IDataItemContainer.DataItem
		{
			get
			{
				return this.DataItem;
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x0600339E RID: 13214 RVA: 0x000A8ED6 File Offset: 0x000A70D6
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.DataItemIndex;
			}
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x0600339F RID: 13215 RVA: 0x000A8EDE File Offset: 0x000A70DE
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.RowIndex;
			}
		}

		// Token: 0x0400216A RID: 8554
		private int _rowIndex;

		// Token: 0x0400216B RID: 8555
		private int _dataItemIndex;

		// Token: 0x0400216C RID: 8556
		private DataControlRowType _rowType;

		// Token: 0x0400216D RID: 8557
		private DataControlRowState _rowState;

		// Token: 0x0400216E RID: 8558
		private object _dataItem;
	}
}
