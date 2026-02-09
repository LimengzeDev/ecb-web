using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004B4 RID: 1204
	[ToolboxItem(false)]
	public class RepeaterItem : Control, IDataItemContainer, INamingContainer
	{
		// Token: 0x06003C48 RID: 15432 RVA: 0x000C36C9 File Offset: 0x000C18C9
		public RepeaterItem(int itemIndex, ListItemType itemType)
		{
			this.itemIndex = itemIndex;
			this.itemType = itemType;
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06003C49 RID: 15433 RVA: 0x000C36DF File Offset: 0x000C18DF
		// (set) Token: 0x06003C4A RID: 15434 RVA: 0x000C36E7 File Offset: 0x000C18E7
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

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x06003C4B RID: 15435 RVA: 0x000C36F0 File Offset: 0x000C18F0
		public virtual int ItemIndex
		{
			get
			{
				return this.itemIndex;
			}
		}

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06003C4C RID: 15436 RVA: 0x000C36F8 File Offset: 0x000C18F8
		public virtual ListItemType ItemType
		{
			get
			{
				return this.itemType;
			}
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x000C3700 File Offset: 0x000C1900
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				RepeaterCommandEventArgs args = new RepeaterCommandEventArgs(this, source, (CommandEventArgs)e);
				base.RaiseBubbleEvent(this, args);
				return true;
			}
			return false;
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06003C4E RID: 15438 RVA: 0x000C372E File Offset: 0x000C192E
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06003C4F RID: 15439 RVA: 0x000C372E File Offset: 0x000C192E
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return this.ItemIndex;
			}
		}

		// Token: 0x04002371 RID: 9073
		private int itemIndex;

		// Token: 0x04002372 RID: 9074
		private ListItemType itemType;

		// Token: 0x04002373 RID: 9075
		private object dataItem;
	}
}
