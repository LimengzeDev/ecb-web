using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x020002C6 RID: 710
	[ListBindable(false)]
	public class ListViewGroupCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06002A9F RID: 10911 RVA: 0x000C8C57 File Offset: 0x000C6E57
		internal ListViewGroupCollection(ListView listView)
		{
			this.listView = listView;
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x000C8C66 File Offset: 0x000C6E66
		public int Count
		{
			get
			{
				return this.List.Count;
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06002AA1 RID: 10913 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06002AA2 RID: 10914 RVA: 0x0000E244 File Offset: 0x0000C444
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06002AA3 RID: 10915 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06002AA4 RID: 10916 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06002AA5 RID: 10917 RVA: 0x000C8C73 File Offset: 0x000C6E73
		private ArrayList List
		{
			get
			{
				if (this.list == null)
				{
					this.list = new ArrayList();
				}
				return this.list;
			}
		}

		// Token: 0x17000A4A RID: 2634
		public ListViewGroup this[int index]
		{
			get
			{
				return (ListViewGroup)this.List[index];
			}
			set
			{
				if (this.List.Contains(value))
				{
					return;
				}
				this.List[index] = value;
			}
		}

		// Token: 0x17000A4B RID: 2635
		public ListViewGroup this[string key]
		{
			get
			{
				if (this.list == null)
				{
					return null;
				}
				for (int i = 0; i < this.list.Count; i++)
				{
					if (string.Compare(key, this[i].Name, false, CultureInfo.CurrentCulture) == 0)
					{
						return this[i];
					}
				}
				return null;
			}
			set
			{
				int num = -1;
				if (this.list == null)
				{
					return;
				}
				for (int i = 0; i < this.list.Count; i++)
				{
					if (string.Compare(key, this[i].Name, false, CultureInfo.CurrentCulture) == 0)
					{
						num = i;
						break;
					}
				}
				if (num != -1)
				{
					this.list[num] = value;
				}
			}
		}

		// Token: 0x17000A4C RID: 2636
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				if (value is ListViewGroup)
				{
					this[index] = (ListViewGroup)value;
				}
			}
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x000C8D90 File Offset: 0x000C6F90
		public int Add(ListViewGroup group)
		{
			if (this.Contains(group))
			{
				return -1;
			}
			this.CheckListViewItems(group);
			group.ListViewInternal = this.listView;
			int result = this.List.Add(group);
			if (this.listView.IsHandleCreated)
			{
				this.listView.InsertGroupInListView(this.List.Count, group);
				this.MoveGroupItems(group);
			}
			return result;
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x000C8DF4 File Offset: 0x000C6FF4
		public ListViewGroup Add(string key, string headerText)
		{
			ListViewGroup listViewGroup = new ListViewGroup(key, headerText);
			this.Add(listViewGroup);
			return listViewGroup;
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x000C8E12 File Offset: 0x000C7012
		int IList.Add(object value)
		{
			if (value is ListViewGroup)
			{
				return this.Add((ListViewGroup)value);
			}
			throw new ArgumentException("value");
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x000C8E34 File Offset: 0x000C7034
		public void AddRange(ListViewGroup[] groups)
		{
			for (int i = 0; i < groups.Length; i++)
			{
				this.Add(groups[i]);
			}
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x000C8E5C File Offset: 0x000C705C
		public void AddRange(ListViewGroupCollection groups)
		{
			for (int i = 0; i < groups.Count; i++)
			{
				this.Add(groups[i]);
			}
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x000C8E88 File Offset: 0x000C7088
		private void CheckListViewItems(ListViewGroup group)
		{
			for (int i = 0; i < group.Items.Count; i++)
			{
				ListViewItem listViewItem = group.Items[i];
				if (listViewItem.ListView != null && listViewItem.ListView != this.listView)
				{
					throw new ArgumentException(SR.GetString("OnlyOneControl", new object[]
					{
						listViewItem.Text
					}));
				}
			}
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x000C8EF0 File Offset: 0x000C70F0
		public void Clear()
		{
			if (this.listView.IsHandleCreated)
			{
				for (int i = 0; i < this.Count; i++)
				{
					this.listView.RemoveGroupFromListView(this[i]);
				}
			}
			for (int j = 0; j < this.Count; j++)
			{
				this[j].ListViewInternal = null;
			}
			this.List.Clear();
			this.listView.UpdateGroupView();
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000C8F61 File Offset: 0x000C7161
		public bool Contains(ListViewGroup value)
		{
			return this.List.Contains(value);
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x000C8F6F File Offset: 0x000C716F
		bool IList.Contains(object value)
		{
			return value is ListViewGroup && this.Contains((ListViewGroup)value);
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x000C8F87 File Offset: 0x000C7187
		public void CopyTo(Array array, int index)
		{
			this.List.CopyTo(array, index);
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x000C8F96 File Offset: 0x000C7196
		public IEnumerator GetEnumerator()
		{
			return this.List.GetEnumerator();
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x000C8FA3 File Offset: 0x000C71A3
		public int IndexOf(ListViewGroup value)
		{
			return this.List.IndexOf(value);
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x000C8FB1 File Offset: 0x000C71B1
		int IList.IndexOf(object value)
		{
			if (value is ListViewGroup)
			{
				return this.IndexOf((ListViewGroup)value);
			}
			return -1;
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x000C8FCC File Offset: 0x000C71CC
		public void Insert(int index, ListViewGroup group)
		{
			if (this.Contains(group))
			{
				return;
			}
			group.ListViewInternal = this.listView;
			this.List.Insert(index, group);
			if (this.listView.IsHandleCreated)
			{
				this.listView.InsertGroupInListView(index, group);
				this.MoveGroupItems(group);
			}
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x000C901D File Offset: 0x000C721D
		void IList.Insert(int index, object value)
		{
			if (value is ListViewGroup)
			{
				this.Insert(index, (ListViewGroup)value);
			}
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x000C9034 File Offset: 0x000C7234
		private void MoveGroupItems(ListViewGroup group)
		{
			foreach (object obj in group.Items)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				if (listViewItem.ListView == this.listView)
				{
					listViewItem.UpdateStateToListView(listViewItem.Index);
				}
			}
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x000C90A0 File Offset: 0x000C72A0
		public void Remove(ListViewGroup group)
		{
			group.ListViewInternal = null;
			this.List.Remove(group);
			if (this.listView.IsHandleCreated)
			{
				this.listView.RemoveGroupFromListView(group);
			}
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x000C90CE File Offset: 0x000C72CE
		void IList.Remove(object value)
		{
			if (value is ListViewGroup)
			{
				this.Remove((ListViewGroup)value);
			}
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x000C90E4 File Offset: 0x000C72E4
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x0400125E RID: 4702
		private ListView listView;

		// Token: 0x0400125F RID: 4703
		private ArrayList list;
	}
}
