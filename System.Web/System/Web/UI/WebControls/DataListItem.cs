using System;
using System.Collections;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003CE RID: 974
	[ToolboxItem(false)]
	public class DataListItem : WebControl, IDataItemContainer, INamingContainer
	{
		// Token: 0x06002F19 RID: 12057 RVA: 0x00099F90 File Offset: 0x00098190
		public DataListItem(int itemIndex, ListItemType itemType)
		{
			this.itemIndex = itemIndex;
			this.itemType = itemType;
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06002F1A RID: 12058 RVA: 0x00099FA6 File Offset: 0x000981A6
		// (set) Token: 0x06002F1B RID: 12059 RVA: 0x00099FAE File Offset: 0x000981AE
		public virtual object DataItem
		{
			get
			{
				return this.dataItem;
			}
			set
			{
				this.dataItem = value;
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06002F1C RID: 12060 RVA: 0x00099FB7 File Offset: 0x000981B7
		public virtual int ItemIndex
		{
			get
			{
				return this.itemIndex;
			}
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06002F1D RID: 12061 RVA: 0x00099FBF File Offset: 0x000981BF
		public virtual ListItemType ItemType
		{
			get
			{
				return this.itemType;
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06002F1E RID: 12062 RVA: 0x000851EC File Offset: 0x000833EC
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x00099FC7 File Offset: 0x000981C7
		protected override Style CreateControlStyle()
		{
			return new TableItemStyle();
		}

		// Token: 0x06002F20 RID: 12064 RVA: 0x00099FD0 File Offset: 0x000981D0
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				DataListCommandEventArgs args = new DataListCommandEventArgs(this, source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, args);
				return true;
			}
			return false;
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x0009A000 File Offset: 0x00098200
		public virtual void RenderItem(HtmlTextWriter writer, bool extractRows, bool tableLayout)
		{
			HttpContext context = this.Context;
			if (context != null && context.TraceIsEnabled)
			{
				int bufferedLength = context.Response.GetBufferedLength();
				this.RenderItemInternal(writer, extractRows, tableLayout);
				int bufferedLength2 = context.Response.GetBufferedLength();
				context.Trace.AddControlSize(this.UniqueID, bufferedLength2 - bufferedLength);
				return;
			}
			this.RenderItemInternal(writer, extractRows, tableLayout);
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x0009A060 File Offset: 0x00098260
		private void RenderItemInternal(HtmlTextWriter writer, bool extractRows, bool tableLayout)
		{
			if (!extractRows)
			{
				if (tableLayout)
				{
					this.RenderContents(writer);
					return;
				}
				this.RenderControl(writer);
				return;
			}
			else
			{
				IEnumerator enumerator = this.Controls.GetEnumerator();
				Table table = null;
				bool flag = false;
				while (enumerator.MoveNext())
				{
					flag = true;
					Control control = (Control)enumerator.Current;
					if (control is Table)
					{
						table = (Table)control;
						break;
					}
				}
				if (table != null)
				{
					foreach (object obj in table.Rows)
					{
						TableRow tableRow = (TableRow)obj;
						tableRow.RenderControl(writer);
					}
					return;
				}
				if (flag)
				{
					throw new HttpException(SR.GetString("DataList_TemplateTableNotFound", new object[]
					{
						this.Parent.ID,
						this.itemType.ToString()
					}));
				}
				return;
			}
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x0009A129 File Offset: 0x00098329
		protected internal virtual void SetItemType(ListItemType itemType)
		{
			this.itemType = itemType;
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06002F24 RID: 12068 RVA: 0x0009A132 File Offset: 0x00098332
		object IDataItemContainer.DataItem
		{
			get
			{
				return this.DataItem;
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06002F25 RID: 12069 RVA: 0x0009A13A File Offset: 0x0009833A
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06002F26 RID: 12070 RVA: 0x0009A13A File Offset: 0x0009833A
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x04002022 RID: 8226
		private int itemIndex;

		// Token: 0x04002023 RID: 8227
		private ListItemType itemType;

		// Token: 0x04002024 RID: 8228
		private object dataItem;
	}
}
