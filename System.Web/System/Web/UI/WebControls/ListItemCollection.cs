using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000456 RID: 1110
	[Editor("System.Web.UI.Design.WebControls.ListItemsCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public sealed class ListItemCollection : ICollection, IEnumerable, IList, IStateManager
	{
		// Token: 0x060035CB RID: 13771 RVA: 0x000AE26C File Offset: 0x000AC46C
		public ListItemCollection()
		{
			this.listItems = new ArrayList();
			this.marked = false;
			this.saveAll = false;
		}

		// Token: 0x17000F9F RID: 3999
		public ListItem this[int index]
		{
			get
			{
				return (ListItem)this.listItems[index];
			}
		}

		// Token: 0x17000FA0 RID: 4000
		object IList.this[int index]
		{
			get
			{
				return this.listItems[index];
			}
			set
			{
				this.listItems[index] = (ListItem)value;
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x060035CF RID: 13775 RVA: 0x000AE2C2 File Offset: 0x000AC4C2
		// (set) Token: 0x060035D0 RID: 13776 RVA: 0x000AE2CF File Offset: 0x000AC4CF
		public int Capacity
		{
			get
			{
				return this.listItems.Capacity;
			}
			set
			{
				this.listItems.Capacity = value;
			}
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x060035D1 RID: 13777 RVA: 0x000AE2DD File Offset: 0x000AC4DD
		public int Count
		{
			get
			{
				return this.listItems.Count;
			}
		}

		// Token: 0x060035D2 RID: 13778 RVA: 0x000AE2EA File Offset: 0x000AC4EA
		public void Add(string item)
		{
			this.Add(new ListItem(item));
		}

		// Token: 0x060035D3 RID: 13779 RVA: 0x000AE2F8 File Offset: 0x000AC4F8
		public void Add(ListItem item)
		{
			this.listItems.Add(item);
			if (this.marked)
			{
				item.Dirty = true;
			}
		}

		// Token: 0x060035D4 RID: 13780 RVA: 0x000AE318 File Offset: 0x000AC518
		int IList.Add(object item)
		{
			ListItem listItem = (ListItem)item;
			int result = this.listItems.Add(listItem);
			if (this.marked)
			{
				listItem.Dirty = true;
			}
			return result;
		}

		// Token: 0x060035D5 RID: 13781 RVA: 0x000AE34C File Offset: 0x000AC54C
		public void AddRange(ListItem[] items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			foreach (ListItem item in items)
			{
				this.Add(item);
			}
		}

		// Token: 0x060035D6 RID: 13782 RVA: 0x000AE382 File Offset: 0x000AC582
		public void Clear()
		{
			this.listItems.Clear();
			if (this.marked)
			{
				this.saveAll = true;
			}
		}

		// Token: 0x060035D7 RID: 13783 RVA: 0x000AE39E File Offset: 0x000AC59E
		public bool Contains(ListItem item)
		{
			return this.listItems.Contains(item);
		}

		// Token: 0x060035D8 RID: 13784 RVA: 0x000AE3AC File Offset: 0x000AC5AC
		bool IList.Contains(object item)
		{
			return this.Contains((ListItem)item);
		}

		// Token: 0x060035D9 RID: 13785 RVA: 0x000AE3BA File Offset: 0x000AC5BA
		public void CopyTo(Array array, int index)
		{
			this.listItems.CopyTo(array, index);
		}

		// Token: 0x060035DA RID: 13786 RVA: 0x000AE3CC File Offset: 0x000AC5CC
		public ListItem FindByText(string text)
		{
			int num = this.FindByTextInternal(text, true);
			if (num != -1)
			{
				return (ListItem)this.listItems[num];
			}
			return null;
		}

		// Token: 0x060035DB RID: 13787 RVA: 0x000AE3FC File Offset: 0x000AC5FC
		internal int FindByTextInternal(string text, bool includeDisabled)
		{
			int num = 0;
			foreach (object obj in this.listItems)
			{
				ListItem listItem = (ListItem)obj;
				if (listItem.Text.Equals(text) && (includeDisabled || listItem.Enabled))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x060035DC RID: 13788 RVA: 0x000AE478 File Offset: 0x000AC678
		public ListItem FindByValue(string value)
		{
			int num = this.FindByValueInternal(value, true);
			if (num != -1)
			{
				return (ListItem)this.listItems[num];
			}
			return null;
		}

		// Token: 0x060035DD RID: 13789 RVA: 0x000AE4A8 File Offset: 0x000AC6A8
		internal int FindByValueInternal(string value, bool includeDisabled)
		{
			int num = 0;
			foreach (object obj in this.listItems)
			{
				ListItem listItem = (ListItem)obj;
				if (listItem.Value.Equals(value) && (includeDisabled || listItem.Enabled))
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x060035DE RID: 13790 RVA: 0x000AE524 File Offset: 0x000AC724
		public IEnumerator GetEnumerator()
		{
			return this.listItems.GetEnumerator();
		}

		// Token: 0x060035DF RID: 13791 RVA: 0x000AE531 File Offset: 0x000AC731
		public int IndexOf(ListItem item)
		{
			return this.listItems.IndexOf(item);
		}

		// Token: 0x060035E0 RID: 13792 RVA: 0x000AE53F File Offset: 0x000AC73F
		int IList.IndexOf(object item)
		{
			return this.IndexOf((ListItem)item);
		}

		// Token: 0x060035E1 RID: 13793 RVA: 0x000AE54D File Offset: 0x000AC74D
		public void Insert(int index, string item)
		{
			this.Insert(index, new ListItem(item));
		}

		// Token: 0x060035E2 RID: 13794 RVA: 0x000AE55C File Offset: 0x000AC75C
		public void Insert(int index, ListItem item)
		{
			this.listItems.Insert(index, item);
			if (this.marked)
			{
				this.saveAll = true;
			}
		}

		// Token: 0x060035E3 RID: 13795 RVA: 0x000AE57A File Offset: 0x000AC77A
		void IList.Insert(int index, object item)
		{
			this.Insert(index, (ListItem)item);
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x060035E4 RID: 13796 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x060035E5 RID: 13797 RVA: 0x000AE589 File Offset: 0x000AC789
		public bool IsReadOnly
		{
			get
			{
				return this.listItems.IsReadOnly;
			}
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x060035E6 RID: 13798 RVA: 0x000AE596 File Offset: 0x000AC796
		public bool IsSynchronized
		{
			get
			{
				return this.listItems.IsSynchronized;
			}
		}

		// Token: 0x060035E7 RID: 13799 RVA: 0x000AE5A3 File Offset: 0x000AC7A3
		public void RemoveAt(int index)
		{
			this.listItems.RemoveAt(index);
			if (this.marked)
			{
				this.saveAll = true;
			}
		}

		// Token: 0x060035E8 RID: 13800 RVA: 0x000AE5C0 File Offset: 0x000AC7C0
		public void Remove(string item)
		{
			int num = this.IndexOf(new ListItem(item));
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x060035E9 RID: 13801 RVA: 0x000AE5E8 File Offset: 0x000AC7E8
		public void Remove(ListItem item)
		{
			int num = this.IndexOf(item);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x060035EA RID: 13802 RVA: 0x000AE608 File Offset: 0x000AC808
		void IList.Remove(object item)
		{
			this.Remove((ListItem)item);
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x060035EB RID: 13803 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x060035EC RID: 13804 RVA: 0x000AE616 File Offset: 0x000AC816
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.marked;
			}
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x000AE61E File Offset: 0x000AC81E
		void IStateManager.LoadViewState(object state)
		{
			this.LoadViewState(state);
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x000AE628 File Offset: 0x000AC828
		internal void LoadViewState(object state)
		{
			if (state != null)
			{
				if (state is Pair)
				{
					Pair pair = (Pair)state;
					ArrayList arrayList = (ArrayList)pair.First;
					ArrayList arrayList2 = (ArrayList)pair.Second;
					for (int i = 0; i < arrayList.Count; i++)
					{
						int num = (int)arrayList[i];
						if (num < this.Count)
						{
							this[num].LoadViewState(arrayList2[i]);
						}
						else
						{
							ListItem listItem = new ListItem();
							listItem.LoadViewState(arrayList2[i]);
							this.Add(listItem);
						}
					}
					return;
				}
				Triplet triplet = (Triplet)state;
				this.listItems = new ArrayList();
				this.saveAll = true;
				string[] array = (string[])triplet.First;
				string[] array2 = (string[])triplet.Second;
				bool[] array3 = (bool[])triplet.Third;
				for (int j = 0; j < array.Length; j++)
				{
					this.Add(new ListItem(array[j], array2[j], array3[j]));
				}
			}
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x000AE730 File Offset: 0x000AC930
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x000AE738 File Offset: 0x000AC938
		internal void TrackViewState()
		{
			this.marked = true;
			for (int i = 0; i < this.Count; i++)
			{
				this[i].TrackViewState();
			}
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x000AE769 File Offset: 0x000AC969
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x000AE774 File Offset: 0x000AC974
		internal object SaveViewState()
		{
			if (this.saveAll)
			{
				int count = this.Count;
				object[] array = new string[count];
				object[] array2 = new string[count];
				bool[] array3 = new bool[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = this[i].Text;
					array2[i] = this[i].Value;
					array3[i] = this[i].Enabled;
				}
				return new Triplet(array, array2, array3);
			}
			ArrayList arrayList = new ArrayList(4);
			ArrayList arrayList2 = new ArrayList(4);
			for (int j = 0; j < this.Count; j++)
			{
				object obj = this[j].SaveViewState();
				if (obj != null)
				{
					arrayList.Add(j);
					arrayList2.Add(obj);
				}
			}
			if (arrayList.Count > 0)
			{
				return new Pair(arrayList, arrayList2);
			}
			return null;
		}

		// Token: 0x040021CE RID: 8654
		private ArrayList listItems;

		// Token: 0x040021CF RID: 8655
		private bool marked;

		// Token: 0x040021D0 RID: 8656
		private bool saveAll;
	}
}
