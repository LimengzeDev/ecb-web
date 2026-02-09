using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000396 RID: 918
	public sealed class DataGridColumnCollection : ICollection, IEnumerable, IStateManager
	{
		// Token: 0x06002BDE RID: 11230 RVA: 0x0008F264 File Offset: 0x0008D464
		public DataGridColumnCollection(DataGrid owner, ArrayList columns)
		{
			this.owner = owner;
			this.columns = columns;
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06002BDF RID: 11231 RVA: 0x0008F27A File Offset: 0x0008D47A
		[Browsable(false)]
		public int Count
		{
			get
			{
				return this.columns.Count;
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06002BE0 RID: 11232 RVA: 0x0000782E File Offset: 0x00005A2E
		[Browsable(false)]
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06002BE1 RID: 11233 RVA: 0x0000782E File Offset: 0x00005A2E
		[Browsable(false)]
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06002BE2 RID: 11234 RVA: 0x00004441 File Offset: 0x00002641
		[Browsable(false)]
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000C6B RID: 3179
		[Browsable(false)]
		public DataGridColumn this[int index]
		{
			get
			{
				return (DataGridColumn)this.columns[index];
			}
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x0008F29A File Offset: 0x0008D49A
		public void Add(DataGridColumn column)
		{
			this.AddAt(-1, column);
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x0008F2A4 File Offset: 0x0008D4A4
		public void AddAt(int index, DataGridColumn column)
		{
			if (column == null)
			{
				throw new ArgumentNullException("column");
			}
			if (index == -1)
			{
				this.columns.Add(column);
			}
			else
			{
				this.columns.Insert(index, column);
			}
			column.SetOwner(this.owner);
			if (this.marked)
			{
				((IStateManager)column).TrackViewState();
			}
			this.OnColumnsChanged();
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x0008F2FF File Offset: 0x0008D4FF
		public void Clear()
		{
			this.columns.Clear();
			this.OnColumnsChanged();
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x0008F314 File Offset: 0x0008D514
		public void CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x0008F352 File Offset: 0x0008D552
		public IEnumerator GetEnumerator()
		{
			return this.columns.GetEnumerator();
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x0008F35F File Offset: 0x0008D55F
		public int IndexOf(DataGridColumn column)
		{
			if (column != null)
			{
				return this.columns.IndexOf(column);
			}
			return -1;
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x0008F372 File Offset: 0x0008D572
		private void OnColumnsChanged()
		{
			if (this.owner != null)
			{
				this.owner.OnColumnsChanged();
			}
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x0008F387 File Offset: 0x0008D587
		public void RemoveAt(int index)
		{
			if (index >= 0 && index < this.Count)
			{
				this.columns.RemoveAt(index);
				this.OnColumnsChanged();
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x0008F3B4 File Offset: 0x0008D5B4
		public void Remove(DataGridColumn column)
		{
			int num = this.IndexOf(column);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06002BED RID: 11245 RVA: 0x0008F3D4 File Offset: 0x0008D5D4
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.marked;
			}
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x0008F3DC File Offset: 0x0008D5DC
		void IStateManager.LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				if (array.Length == this.columns.Count)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != null)
						{
							((IStateManager)this.columns[i]).LoadViewState(array[i]);
						}
					}
				}
			}
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x0008F430 File Offset: 0x0008D630
		void IStateManager.TrackViewState()
		{
			this.marked = true;
			int count = this.columns.Count;
			for (int i = 0; i < count; i++)
			{
				((IStateManager)this.columns[i]).TrackViewState();
			}
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x0008F474 File Offset: 0x0008D674
		object IStateManager.SaveViewState()
		{
			int count = this.columns.Count;
			object[] array = new object[count];
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				array[i] = ((IStateManager)this.columns[i]).SaveViewState();
				if (array[i] != null)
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

		// Token: 0x04001F23 RID: 7971
		private DataGrid owner;

		// Token: 0x04001F24 RID: 7972
		private ArrayList columns;

		// Token: 0x04001F25 RID: 7973
		private bool marked;
	}
}
