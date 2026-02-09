using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200040E RID: 1038
	public class FormViewRow : TableRow
	{
		// Token: 0x06003233 RID: 12851 RVA: 0x000A3706 File Offset: 0x000A1906
		public FormViewRow(int itemIndex, DataControlRowType rowType, DataControlRowState rowState)
		{
			this._itemIndex = itemIndex;
			this._rowType = rowType;
			this._rowState = rowState;
			this.RenderTemplateContainer = true;
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06003234 RID: 12852 RVA: 0x000A372A File Offset: 0x000A192A
		public virtual int ItemIndex
		{
			get
			{
				return this._itemIndex;
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06003235 RID: 12853 RVA: 0x000A3732 File Offset: 0x000A1932
		public virtual DataControlRowState RowState
		{
			get
			{
				return this._rowState;
			}
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06003236 RID: 12854 RVA: 0x000A373A File Offset: 0x000A193A
		public virtual DataControlRowType RowType
		{
			get
			{
				return this._rowType;
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06003237 RID: 12855 RVA: 0x000A3742 File Offset: 0x000A1942
		// (set) Token: 0x06003238 RID: 12856 RVA: 0x000A374A File Offset: 0x000A194A
		internal bool RenderTemplateContainer { get; set; }

		// Token: 0x06003239 RID: 12857 RVA: 0x000A3754 File Offset: 0x000A1954
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.RenderTemplateContainer)
			{
				base.Render(writer);
				return;
			}
			foreach (object obj in this.Cells)
			{
				TableCell tableCell = (TableCell)obj;
				tableCell.RenderContents(writer);
			}
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x000A37C0 File Offset: 0x000A19C0
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				FormViewCommandEventArgs args = new FormViewCommandEventArgs(source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, args);
				return true;
			}
			return false;
		}

		// Token: 0x04002104 RID: 8452
		private int _itemIndex;

		// Token: 0x04002105 RID: 8453
		private DataControlRowType _rowType;

		// Token: 0x04002106 RID: 8454
		private DataControlRowState _rowState;
	}
}
