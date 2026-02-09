using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200046E RID: 1134
	public sealed class MenuItemTemplateContainer : Control, IDataItemContainer, INamingContainer
	{
		// Token: 0x060037D5 RID: 14293 RVA: 0x000B62AD File Offset: 0x000B44AD
		public MenuItemTemplateContainer(int itemIndex, MenuItem dataItem)
		{
			this._itemIndex = itemIndex;
			this._dataItem = dataItem;
		}

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x060037D6 RID: 14294 RVA: 0x000B62C3 File Offset: 0x000B44C3
		// (set) Token: 0x060037D7 RID: 14295 RVA: 0x000B62CB File Offset: 0x000B44CB
		public object DataItem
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

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x060037D8 RID: 14296 RVA: 0x000B62D4 File Offset: 0x000B44D4
		public int ItemIndex
		{
			get
			{
				return this._itemIndex;
			}
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x000B62DC File Offset: 0x000B44DC
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			CommandEventArgs commandEventArgs = e as CommandEventArgs;
			if (commandEventArgs != null)
			{
				if (commandEventArgs is MenuEventArgs)
				{
					base.RaiseBubbleEvent(this, commandEventArgs);
				}
				else
				{
					MenuEventArgs args = new MenuEventArgs((MenuItem)this._dataItem, source, commandEventArgs);
					base.RaiseBubbleEvent(this, args);
				}
				return true;
			}
			return false;
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x060037DA RID: 14298 RVA: 0x000B62C3 File Offset: 0x000B44C3
		object IDataItemContainer.DataItem
		{
			get
			{
				return this._dataItem;
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x060037DB RID: 14299 RVA: 0x000B6323 File Offset: 0x000B4523
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x060037DC RID: 14300 RVA: 0x000B6323 File Offset: 0x000B4523
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x0400226B RID: 8811
		private int _itemIndex;

		// Token: 0x0400226C RID: 8812
		private object _dataItem;
	}
}
