using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000471 RID: 1137
	public sealed class MenuItemCollection : ICollection, IEnumerable, IStateManager
	{
		// Token: 0x0600382A RID: 14378 RVA: 0x000B6D3E File Offset: 0x000B4F3E
		public MenuItemCollection() : this(null)
		{
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x000B6D47 File Offset: 0x000B4F47
		public MenuItemCollection(MenuItem owner)
		{
			this._owner = owner;
			this._list = new List<MenuItem>();
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x0600382C RID: 14380 RVA: 0x000B6D61 File Offset: 0x000B4F61
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x0600382D RID: 14381 RVA: 0x000B6D6E File Offset: 0x000B4F6E
		public bool IsSynchronized
		{
			get
			{
				return ((ICollection)this._list).IsSynchronized;
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x0600382E RID: 14382 RVA: 0x000B6D7B File Offset: 0x000B4F7B
		private List<MenuItemCollection.LogItem> Log
		{
			get
			{
				if (this._log == null)
				{
					this._log = new List<MenuItemCollection.LogItem>();
				}
				return this._log;
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x0600382F RID: 14383 RVA: 0x000B6D96 File Offset: 0x000B4F96
		public object SyncRoot
		{
			get
			{
				return ((ICollection)this._list).SyncRoot;
			}
		}

		// Token: 0x1700107C RID: 4220
		public MenuItem this[int index]
		{
			get
			{
				return this._list[index];
			}
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x000B6DB1 File Offset: 0x000B4FB1
		public void Add(MenuItem child)
		{
			this.AddAt(this._list.Count, child);
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x000B6DC8 File Offset: 0x000B4FC8
		public void AddAt(int index, MenuItem child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (child.Owner != null && child.Parent == null)
			{
				child.Owner.Items.Remove(child);
			}
			if (child.Parent != null)
			{
				child.Parent.ChildItems.Remove(child);
			}
			if (this._owner != null)
			{
				child.SetParent(this._owner);
				child.SetOwner(this._owner.Owner);
			}
			this._list.Insert(index, child);
			this._version++;
			if (this._isTrackingViewState)
			{
				((IStateManager)child).TrackViewState();
				child.SetDirty();
			}
			this.Log.Add(new MenuItemCollection.LogItem(MenuItemCollection.LogItemType.Insert, index, this._isTrackingViewState));
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x000B6E8C File Offset: 0x000B508C
		public void Clear()
		{
			if (this.Count == 0)
			{
				return;
			}
			if (this._owner != null)
			{
				Menu owner = this._owner.Owner;
				if (owner != null)
				{
					for (MenuItem menuItem = owner.SelectedItem; menuItem != null; menuItem = menuItem.Parent)
					{
						if (this.Contains(menuItem))
						{
							owner.SetSelectedItem(null);
							break;
						}
					}
				}
			}
			foreach (MenuItem menuItem2 in this._list)
			{
				menuItem2.SetParent(null);
			}
			this._list.Clear();
			this._version++;
			if (this._isTrackingViewState)
			{
				this.Log.Clear();
			}
			this.Log.Add(new MenuItemCollection.LogItem(MenuItemCollection.LogItemType.Clear, 0, this._isTrackingViewState));
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x000B6F68 File Offset: 0x000B5168
		public void CopyTo(Array array, int index)
		{
			if (!(array is MenuItem[]))
			{
				throw new ArgumentException(SR.GetString("MenuItemCollection_InvalidArrayType"), "array");
			}
			this._list.CopyTo((MenuItem[])array, index);
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x000B6F99 File Offset: 0x000B5199
		public void CopyTo(MenuItem[] array, int index)
		{
			this._list.CopyTo(array, index);
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x000B6FA8 File Offset: 0x000B51A8
		public bool Contains(MenuItem c)
		{
			return this._list.Contains(c);
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x000B6FB8 File Offset: 0x000B51B8
		internal MenuItem FindItem(string[] path, int pos)
		{
			if (pos == path.Length)
			{
				return this._owner;
			}
			string b = TreeView.UnEscape(path[pos]);
			for (int i = 0; i < this.Count; i++)
			{
				MenuItem menuItem = this._list[i];
				if (menuItem.Value == b)
				{
					return menuItem.ChildItems.FindItem(path, pos + 1);
				}
			}
			return null;
		}

		// Token: 0x06003838 RID: 14392 RVA: 0x000B7018 File Offset: 0x000B5218
		public IEnumerator GetEnumerator()
		{
			return new MenuItemCollection.MenuItemCollectionEnumerator(this);
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x000B7020 File Offset: 0x000B5220
		public int IndexOf(MenuItem value)
		{
			return this._list.IndexOf(value);
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x000B7030 File Offset: 0x000B5230
		public void Remove(MenuItem value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int num = this._list.IndexOf(value);
			if (num != -1)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x0600383B RID: 14395 RVA: 0x000B7064 File Offset: 0x000B5264
		public void RemoveAt(int index)
		{
			MenuItem menuItem = this._list[index];
			Menu owner = menuItem.Owner;
			if (owner != null)
			{
				for (MenuItem menuItem2 = owner.SelectedItem; menuItem2 != null; menuItem2 = menuItem2.Parent)
				{
					if (menuItem2 == menuItem)
					{
						owner.SetSelectedItem(null);
						break;
					}
				}
			}
			menuItem.SetParent(null);
			this._list.RemoveAt(index);
			this._version++;
			this.Log.Add(new MenuItemCollection.LogItem(MenuItemCollection.LogItemType.Remove, index, this._isTrackingViewState));
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x000B70E4 File Offset: 0x000B52E4
		internal void SetDirty()
		{
			foreach (MenuItemCollection.LogItem logItem in this.Log)
			{
				logItem.Tracked = true;
			}
			for (int i = 0; i < this.Count; i++)
			{
				this[i].SetDirty();
			}
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x0600383D RID: 14397 RVA: 0x000B7154 File Offset: 0x000B5354
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x000B715C File Offset: 0x000B535C
		void IStateManager.LoadViewState(object state)
		{
			object[] array = (object[])state;
			if (array != null)
			{
				if (array[0] != null)
				{
					string text = (string)array[0];
					string[] array2 = text.Split(new char[]
					{
						','
					});
					for (int i = 0; i < array2.Length; i++)
					{
						string[] array3 = array2[i].Split(new char[]
						{
							':'
						});
						MenuItemCollection.LogItemType logItemType = (MenuItemCollection.LogItemType)int.Parse(array3[0], CultureInfo.InvariantCulture);
						int index = int.Parse(array3[1], CultureInfo.InvariantCulture);
						if (logItemType == MenuItemCollection.LogItemType.Insert)
						{
							this.AddAt(index, new MenuItem());
						}
						else if (logItemType == MenuItemCollection.LogItemType.Remove)
						{
							this.RemoveAt(index);
						}
						else if (logItemType == MenuItemCollection.LogItemType.Clear)
						{
							this.Clear();
						}
					}
				}
				for (int j = 0; j < array.Length - 1; j++)
				{
					if (array[j + 1] != null && this[j] != null)
					{
						((IStateManager)this[j]).LoadViewState(array[j + 1]);
					}
				}
			}
		}

		// Token: 0x0600383F RID: 14399 RVA: 0x000B7244 File Offset: 0x000B5444
		object IStateManager.SaveViewState()
		{
			object[] array = new object[this.Count + 1];
			bool flag = false;
			if (this._log != null && this._log.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				for (int i = 0; i < this._log.Count; i++)
				{
					MenuItemCollection.LogItem logItem = this._log[i];
					if (logItem.Tracked)
					{
						stringBuilder.Append((int)logItem.Type);
						stringBuilder.Append(":");
						stringBuilder.Append(logItem.Index);
						if (i < this._log.Count - 1)
						{
							stringBuilder.Append(",");
						}
						num++;
					}
				}
				if (num > 0)
				{
					array[0] = stringBuilder.ToString();
					flag = true;
				}
			}
			for (int j = 0; j < this.Count; j++)
			{
				array[j + 1] = ((IStateManager)this[j]).SaveViewState();
				if (array[j + 1] != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return null;
			}
			return array;
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x000B7348 File Offset: 0x000B5548
		void IStateManager.TrackViewState()
		{
			this._isTrackingViewState = true;
			for (int i = 0; i < this.Count; i++)
			{
				((IStateManager)this[i]).TrackViewState();
			}
		}

		// Token: 0x04002272 RID: 8818
		private List<MenuItem> _list;

		// Token: 0x04002273 RID: 8819
		private MenuItem _owner;

		// Token: 0x04002274 RID: 8820
		private int _version;

		// Token: 0x04002275 RID: 8821
		private bool _isTrackingViewState;

		// Token: 0x04002276 RID: 8822
		private List<MenuItemCollection.LogItem> _log;

		// Token: 0x020009AF RID: 2479
		private class LogItem
		{
			// Token: 0x06006BE1 RID: 27617 RVA: 0x00181F01 File Offset: 0x00180101
			public LogItem(MenuItemCollection.LogItemType type, int index, bool tracked)
			{
				this._type = type;
				this._index = index;
				this._tracked = tracked;
			}

			// Token: 0x17001DBA RID: 7610
			// (get) Token: 0x06006BE2 RID: 27618 RVA: 0x00181F1E File Offset: 0x0018011E
			public int Index
			{
				get
				{
					return this._index;
				}
			}

			// Token: 0x17001DBB RID: 7611
			// (get) Token: 0x06006BE3 RID: 27619 RVA: 0x00181F26 File Offset: 0x00180126
			// (set) Token: 0x06006BE4 RID: 27620 RVA: 0x00181F2E File Offset: 0x0018012E
			public bool Tracked
			{
				get
				{
					return this._tracked;
				}
				set
				{
					this._tracked = value;
				}
			}

			// Token: 0x17001DBC RID: 7612
			// (get) Token: 0x06006BE5 RID: 27621 RVA: 0x00181F37 File Offset: 0x00180137
			public MenuItemCollection.LogItemType Type
			{
				get
				{
					return this._type;
				}
			}

			// Token: 0x04003956 RID: 14678
			private MenuItemCollection.LogItemType _type;

			// Token: 0x04003957 RID: 14679
			private int _index;

			// Token: 0x04003958 RID: 14680
			private bool _tracked;
		}

		// Token: 0x020009B0 RID: 2480
		private enum LogItemType
		{
			// Token: 0x0400395A RID: 14682
			Insert,
			// Token: 0x0400395B RID: 14683
			Remove,
			// Token: 0x0400395C RID: 14684
			Clear
		}

		// Token: 0x020009B1 RID: 2481
		private class MenuItemCollectionEnumerator : IEnumerator
		{
			// Token: 0x06006BE6 RID: 27622 RVA: 0x00181F3F File Offset: 0x0018013F
			internal MenuItemCollectionEnumerator(MenuItemCollection list)
			{
				this.list = list;
				this.index = -1;
				this.version = list._version;
			}

			// Token: 0x06006BE7 RID: 27623 RVA: 0x00181F64 File Offset: 0x00180164
			public bool MoveNext()
			{
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				if (this.index < this.list.Count - 1)
				{
					this.index++;
					this.currentElement = this.list[this.index];
					return true;
				}
				this.index = this.list.Count;
				return false;
			}

			// Token: 0x17001DBD RID: 7613
			// (get) Token: 0x06006BE8 RID: 27624 RVA: 0x00181FE2 File Offset: 0x001801E2
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17001DBE RID: 7614
			// (get) Token: 0x06006BE9 RID: 27625 RVA: 0x00181FEC File Offset: 0x001801EC
			public MenuItem Current
			{
				get
				{
					if (this.index == -1)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
					}
					if (this.index >= this.list.Count)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
					}
					return this.currentElement;
				}
			}

			// Token: 0x06006BEA RID: 27626 RVA: 0x0018203B File Offset: 0x0018023B
			public void Reset()
			{
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				this.currentElement = null;
				this.index = -1;
			}

			// Token: 0x0400395D RID: 14685
			private MenuItemCollection list;

			// Token: 0x0400395E RID: 14686
			private int index;

			// Token: 0x0400395F RID: 14687
			private int version;

			// Token: 0x04003960 RID: 14688
			private MenuItem currentElement;
		}
	}
}
