using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020002C8 RID: 712
	internal class ListViewGroupItemCollection : ListView.ListViewItemCollection.IInnerList
	{
		// Token: 0x06002AC7 RID: 10951 RVA: 0x000C93A8 File Offset: 0x000C75A8
		public ListViewGroupItemCollection(ListViewGroup group)
		{
			this.group = group;
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06002AC8 RID: 10952 RVA: 0x000C93B7 File Offset: 0x000C75B7
		public int Count
		{
			get
			{
				return this.Items.Count;
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06002AC9 RID: 10953 RVA: 0x000C93C4 File Offset: 0x000C75C4
		private ArrayList Items
		{
			get
			{
				if (this.items == null)
				{
					this.items = new ArrayList();
				}
				return this.items;
			}
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06002ACA RID: 10954 RVA: 0x000C93DF File Offset: 0x000C75DF
		public bool OwnerIsVirtualListView
		{
			get
			{
				return this.group.ListView != null && this.group.ListView.VirtualMode;
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06002ACB RID: 10955 RVA: 0x000C9400 File Offset: 0x000C7600
		public bool OwnerIsDesignMode
		{
			get
			{
				if (this.group.ListView != null)
				{
					ISite site = this.group.ListView.Site;
					return site != null && site.DesignMode;
				}
				return false;
			}
		}

		// Token: 0x17000A51 RID: 2641
		public ListViewItem this[int index]
		{
			get
			{
				return (ListViewItem)this.Items[index];
			}
			set
			{
				if (value != this.Items[index])
				{
					this.MoveToGroup((ListViewItem)this.Items[index], null);
					this.Items[index] = value;
					this.MoveToGroup((ListViewItem)this.Items[index], this.group);
				}
			}
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000C94AA File Offset: 0x000C76AA
		public ListViewItem Add(ListViewItem value)
		{
			this.CheckListViewItem(value);
			this.MoveToGroup(value, this.group);
			this.Items.Add(value);
			return value;
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x000C94D0 File Offset: 0x000C76D0
		public void AddRange(ListViewItem[] items)
		{
			for (int i = 0; i < items.Length; i++)
			{
				this.CheckListViewItem(items[i]);
			}
			this.Items.AddRange(items);
			for (int j = 0; j < items.Length; j++)
			{
				this.MoveToGroup(items[j], this.group);
			}
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x000C9520 File Offset: 0x000C7720
		private void CheckListViewItem(ListViewItem item)
		{
			if (item.ListView != null && item.ListView != this.group.ListView)
			{
				throw new ArgumentException(SR.GetString("OnlyOneControl", new object[]
				{
					item.Text
				}), "item");
			}
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x000C956C File Offset: 0x000C776C
		public void Clear()
		{
			for (int i = 0; i < this.Count; i++)
			{
				this.MoveToGroup(this[i], null);
			}
			this.Items.Clear();
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x000C95A3 File Offset: 0x000C77A3
		public bool Contains(ListViewItem item)
		{
			return this.Items.Contains(item);
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x000C95B1 File Offset: 0x000C77B1
		public void CopyTo(Array dest, int index)
		{
			this.Items.CopyTo(dest, index);
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x000C95C0 File Offset: 0x000C77C0
		public IEnumerator GetEnumerator()
		{
			return this.Items.GetEnumerator();
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x000C95CD File Offset: 0x000C77CD
		public int IndexOf(ListViewItem item)
		{
			return this.Items.IndexOf(item);
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x000C95DB File Offset: 0x000C77DB
		public ListViewItem Insert(int index, ListViewItem item)
		{
			this.CheckListViewItem(item);
			this.MoveToGroup(item, this.group);
			this.Items.Insert(index, item);
			return item;
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x000C9600 File Offset: 0x000C7800
		private void MoveToGroup(ListViewItem item, ListViewGroup newGroup)
		{
			ListViewGroup listViewGroup = item.Group;
			if (listViewGroup != newGroup)
			{
				item.group = newGroup;
				if (listViewGroup != null)
				{
					listViewGroup.Items.Remove(item);
				}
				this.UpdateNativeListViewItem(item);
			}
		}

		// Token: 0x06002AD8 RID: 10968 RVA: 0x000C9635 File Offset: 0x000C7835
		public void Remove(ListViewItem item)
		{
			this.Items.Remove(item);
			if (item.group == this.group)
			{
				item.group = null;
				this.UpdateNativeListViewItem(item);
			}
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x000C965F File Offset: 0x000C785F
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x000C966E File Offset: 0x000C786E
		private void UpdateNativeListViewItem(ListViewItem item)
		{
			if (item.ListView != null && item.ListView.IsHandleCreated && !item.ListView.InsertingItemsNatively)
			{
				item.UpdateStateToListView(item.Index);
			}
		}

		// Token: 0x04001260 RID: 4704
		private ListViewGroup group;

		// Token: 0x04001261 RID: 4705
		private ArrayList items;
	}
}
