using System;
using System.ComponentModel;
using System.Drawing.Design;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000029 RID: 41
	[Editor(typeof(TabItemCollectionEditor), typeof(UITypeEditor))]
	public class TabItemCollection : BaseChildNodeCollection
	{
		// Token: 0x0600027D RID: 637 RVA: 0x0000C290 File Offset: 0x0000B290
		public TabItemCollection()
		{
			this._Parent = null;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000C2B4 File Offset: 0x0000B2B4
		public TabItemCollection(TabStrip parent)
		{
			this._Parent = parent;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000C2D8 File Offset: 0x0000B2D8
		public override object Clone()
		{
			TabItemCollection tabItemCollection = (TabItemCollection)base.Clone();
			tabItemCollection._Parent = this._Parent;
			tabItemCollection._NumTabs = this._NumTabs;
			return tabItemCollection;
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000C30C File Offset: 0x0000B30C
		private TabStrip ParentTabStrip
		{
			get
			{
				return this._Parent;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0000C320 File Offset: 0x0000B320
		// (set) Token: 0x06000282 RID: 642 RVA: 0x0000C334 File Offset: 0x0000B334
		public int NumTabs
		{
			get
			{
				return this._NumTabs;
			}
			set
			{
				this._NumTabs = value;
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000C348 File Offset: 0x0000B348
		protected override void OnClear()
		{
			base.OnClear();
			this.NumTabs = 0;
			if (!base.Reloading && this.ParentTabStrip != null)
			{
				this.ParentTabStrip.ResetSelectedIndex();
			}
			foreach (object obj in base.List)
			{
				TabItem tabItem = (TabItem)obj;
				tabItem.SetParentTabStrip(null);
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000C3D8 File Offset: 0x0000B3D8
		protected override void OnRemove(int index, object value)
		{
			if (value is Tab)
			{
				if (!base.Reloading && this.ParentTabStrip != null)
				{
					int selectedIndex = this.ParentTabStrip.SelectedIndex;
					int num = this.ToTabIndex(index);
					if (num < selectedIndex || (num == selectedIndex && num == this.NumTabs - 1 && this.NumTabs > 1))
					{
						this.ParentTabStrip.SelectedIndex = selectedIndex - 1;
					}
				}
				this.NumTabs--;
			}
			base.OnRemove(index, value);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000C454 File Offset: 0x0000B454
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			((TabItem)value).SetParentTabStrip(null);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000C478 File Offset: 0x0000B478
		protected override void OnInsert(int index, object value)
		{
			TabItem tabItem = (TabItem)value;
			if (tabItem.ParentTabStrip != null)
			{
				tabItem.ParentTabStrip.Items.Remove(tabItem);
			}
			this.SetItemProperties(tabItem);
			if (tabItem is Tab)
			{
				this.NumTabs++;
			}
			base.OnInsert(index, tabItem);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000C4CC File Offset: 0x0000B4CC
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			if (!base.Reloading && this.ParentTabStrip != null && this.NumTabs > 1 && value is Tab && this.ToTabIndex(index) <= this.ParentTabStrip.SelectedIndex)
			{
				this.ParentTabStrip.SelectedIndex++;
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000C52C File Offset: 0x0000B52C
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.SetItemProperties((TabItem)newValue);
			base.OnSet(index, oldValue, newValue);
			if (oldValue is Tab)
			{
				this.NumTabs--;
			}
			if (newValue is Tab)
			{
				this.NumTabs++;
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000C57C File Offset: 0x0000B57C
		public int ToArrayIndex(int tabIndex)
		{
			if (tabIndex >= 0 && base.List.Count > 0)
			{
				int num = 0;
				foreach (object obj in base.List)
				{
					TabItem tabItem = (TabItem)obj;
					if (tabItem is Tab)
					{
						tabIndex--;
					}
					if (tabIndex < 0)
					{
						return num;
					}
					num++;
				}
				return -1;
			}
			return -1;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000C610 File Offset: 0x0000B610
		public int ToTabIndex(int arrayIndex)
		{
			int num = -1;
			foreach (object obj in base.List)
			{
				TabItem tabItem = (TabItem)obj;
				if (tabItem is Tab)
				{
					num++;
				}
				arrayIndex--;
				if (arrayIndex < 0)
				{
					if (tabItem is Tab)
					{
						return num;
					}
					break;
				}
			}
			return -1;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000C698 File Offset: 0x0000B698
		private void SetItemProperties(TabItem item)
		{
			item.SetParentTabStrip(this.ParentTabStrip);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000C6B4 File Offset: 0x0000B6B4
		public void Add(TabItem item)
		{
			if (!this.Contains(item))
			{
				base.List.Add(item);
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000C6D8 File Offset: 0x0000B6D8
		public void AddAt(int index, TabItem item)
		{
			if (!this.Contains(item))
			{
				base.List.Insert(index, item);
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000C6FC File Offset: 0x0000B6FC
		public bool Contains(TabItem item)
		{
			return base.List.Contains(item);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000C718 File Offset: 0x0000B718
		public int IndexOf(TabItem item)
		{
			return base.List.IndexOf(item);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000C734 File Offset: 0x0000B734
		public int TabIndexOf(Tab tab)
		{
			return this.ToTabIndex(this.IndexOf(tab));
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000C750 File Offset: 0x0000B750
		public void Remove(TabItem item)
		{
			base.List.Remove(item);
		}

		// Token: 0x17000097 RID: 151
		public TabItem this[int index]
		{
			get
			{
				return (TabItem)base.List[index];
			}
		}

		// Token: 0x04000071 RID: 113
		private TabStrip _Parent;

		// Token: 0x04000072 RID: 114
		private int _NumTabs = 0;
	}
}
