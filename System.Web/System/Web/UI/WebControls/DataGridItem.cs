using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003BE RID: 958
	public class DataGridItem : TableRow, IDataItemContainer, INamingContainer
	{
		// Token: 0x06002E58 RID: 11864 RVA: 0x00097FEE File Offset: 0x000961EE
		public DataGridItem(int itemIndex, int dataSetIndex, ListItemType itemType)
		{
			this.itemIndex = itemIndex;
			this.dataSetIndex = dataSetIndex;
			this.itemType = itemType;
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06002E59 RID: 11865 RVA: 0x0009800B File Offset: 0x0009620B
		// (set) Token: 0x06002E5A RID: 11866 RVA: 0x00098013 File Offset: 0x00096213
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

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06002E5B RID: 11867 RVA: 0x0009801C File Offset: 0x0009621C
		public virtual int DataSetIndex
		{
			get
			{
				return this.dataSetIndex;
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06002E5C RID: 11868 RVA: 0x00098024 File Offset: 0x00096224
		public virtual int ItemIndex
		{
			get
			{
				return this.itemIndex;
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06002E5D RID: 11869 RVA: 0x0009802C File Offset: 0x0009622C
		public virtual ListItemType ItemType
		{
			get
			{
				return this.itemType;
			}
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x00098034 File Offset: 0x00096234
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				DataGridCommandEventArgs args = new DataGridCommandEventArgs(this, source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, args);
				return true;
			}
			return false;
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x00098062 File Offset: 0x00096262
		protected internal virtual void SetItemType(ListItemType itemType)
		{
			this.itemType = itemType;
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06002E60 RID: 11872 RVA: 0x0009806B File Offset: 0x0009626B
		object IDataItemContainer.DataItem
		{
			get
			{
				return this.DataItem;
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x00098073 File Offset: 0x00096273
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.DataSetIndex;
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06002E62 RID: 11874 RVA: 0x0009807B File Offset: 0x0009627B
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x04001FE9 RID: 8169
		private int itemIndex;

		// Token: 0x04001FEA RID: 8170
		private int dataSetIndex;

		// Token: 0x04001FEB RID: 8171
		private ListItemType itemType;

		// Token: 0x04001FEC RID: 8172
		private object dataItem;
	}
}
