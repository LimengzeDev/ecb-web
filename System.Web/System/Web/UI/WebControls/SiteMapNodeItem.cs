using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004C9 RID: 1225
	[ToolboxItem(false)]
	public class SiteMapNodeItem : WebControl, INamingContainer, IDataItemContainer
	{
		// Token: 0x06003CE5 RID: 15589 RVA: 0x000C4DA1 File Offset: 0x000C2FA1
		public SiteMapNodeItem(int itemIndex, SiteMapNodeItemType itemType)
		{
			this._itemIndex = itemIndex;
			this._itemType = itemType;
		}

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x06003CE6 RID: 15590 RVA: 0x000C4DB7 File Offset: 0x000C2FB7
		// (set) Token: 0x06003CE7 RID: 15591 RVA: 0x000C4DBF File Offset: 0x000C2FBF
		public virtual SiteMapNode SiteMapNode
		{
			get
			{
				return this._siteMapNode;
			}
			set
			{
				this._siteMapNode = value;
			}
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06003CE8 RID: 15592 RVA: 0x000C4DC8 File Offset: 0x000C2FC8
		public virtual int ItemIndex
		{
			get
			{
				return this._itemIndex;
			}
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06003CE9 RID: 15593 RVA: 0x000C4DD0 File Offset: 0x000C2FD0
		public virtual SiteMapNodeItemType ItemType
		{
			get
			{
				return this._itemType;
			}
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x000C4DD8 File Offset: 0x000C2FD8
		protected internal virtual void SetItemType(SiteMapNodeItemType itemType)
		{
			this._itemType = itemType;
		}

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06003CEB RID: 15595 RVA: 0x000C4DE1 File Offset: 0x000C2FE1
		object IDataItemContainer.DataItem
		{
			get
			{
				return this.SiteMapNode;
			}
		}

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x06003CEC RID: 15596 RVA: 0x000C4DE9 File Offset: 0x000C2FE9
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x06003CED RID: 15597 RVA: 0x000C4DE9 File Offset: 0x000C2FE9
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x04002399 RID: 9113
		private int _itemIndex;

		// Token: 0x0400239A RID: 9114
		private SiteMapNodeItemType _itemType;

		// Token: 0x0400239B RID: 9115
		private SiteMapNode _siteMapNode;
	}
}
