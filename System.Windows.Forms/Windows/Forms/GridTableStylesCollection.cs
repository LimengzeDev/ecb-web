using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x0200017A RID: 378
	[ListBindable(false)]
	public class GridTableStylesCollection : BaseCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x060014D3 RID: 5331 RVA: 0x0004EA81 File Offset: 0x0004CC81
		int IList.Add(object value)
		{
			return this.Add((DataGridTableStyle)value);
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x0004EA8F File Offset: 0x0004CC8F
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x0004EA97 File Offset: 0x0004CC97
		bool IList.Contains(object value)
		{
			return this.items.Contains(value);
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x0004EAA5 File Offset: 0x0004CCA5
		int IList.IndexOf(object value)
		{
			return this.items.IndexOf(value);
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x0000A2DB File Offset: 0x000084DB
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x0004EAB3 File Offset: 0x0004CCB3
		void IList.Remove(object value)
		{
			this.Remove((DataGridTableStyle)value);
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x0004EAC1 File Offset: 0x0004CCC1
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004FD RID: 1277
		object IList.this[int index]
		{
			get
			{
				return this.items[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x0004EAD8 File Offset: 0x0004CCD8
		void ICollection.CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x0004EAE7 File Offset: 0x0004CCE7
		int ICollection.Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x0004EAF4 File Offset: 0x0004CCF4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x0004EB01 File Offset: 0x0004CD01
		internal GridTableStylesCollection(DataGrid grid)
		{
			this.owner = grid;
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x0004EB1B File Offset: 0x0004CD1B
		protected override ArrayList List
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x17000502 RID: 1282
		public DataGridTableStyle this[int index]
		{
			get
			{
				return (DataGridTableStyle)this.items[index];
			}
		}

		// Token: 0x17000503 RID: 1283
		public DataGridTableStyle this[string tableName]
		{
			get
			{
				if (tableName == null)
				{
					throw new ArgumentNullException("tableName");
				}
				int count = this.items.Count;
				for (int i = 0; i < count; i++)
				{
					DataGridTableStyle dataGridTableStyle = (DataGridTableStyle)this.items[i];
					if (string.Equals(dataGridTableStyle.MappingName, tableName, StringComparison.OrdinalIgnoreCase))
					{
						return dataGridTableStyle;
					}
				}
				return null;
			}
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x0004EB90 File Offset: 0x0004CD90
		internal void CheckForMappingNameDuplicates(DataGridTableStyle table)
		{
			if (string.IsNullOrEmpty(table.MappingName))
			{
				return;
			}
			for (int i = 0; i < this.items.Count; i++)
			{
				if (((DataGridTableStyle)this.items[i]).MappingName.Equals(table.MappingName) && table != this.items[i])
				{
					throw new ArgumentException(SR.GetString("DataGridTableStyleDuplicateMappingName"), "table");
				}
			}
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x0004EC08 File Offset: 0x0004CE08
		public virtual int Add(DataGridTableStyle table)
		{
			if (this.owner != null && this.owner.MinimumRowHeaderWidth() > table.RowHeaderWidth)
			{
				table.RowHeaderWidth = this.owner.MinimumRowHeaderWidth();
			}
			if (table.DataGrid != this.owner && table.DataGrid != null)
			{
				throw new ArgumentException(SR.GetString("DataGridTableStyleCollectionAddedParentedTableStyle"), "table");
			}
			table.DataGrid = this.owner;
			this.CheckForMappingNameDuplicates(table);
			table.MappingNameChanged += this.TableStyleMappingNameChanged;
			int result = this.items.Add(table);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, table));
			return result;
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x0004ECAC File Offset: 0x0004CEAC
		private void TableStyleMappingNameChanged(object sender, EventArgs pcea)
		{
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null));
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x0004ECBC File Offset: 0x0004CEBC
		public virtual void AddRange(DataGridTableStyle[] tables)
		{
			if (tables == null)
			{
				throw new ArgumentNullException("tables");
			}
			foreach (DataGridTableStyle dataGridTableStyle in tables)
			{
				dataGridTableStyle.DataGrid = this.owner;
				dataGridTableStyle.MappingNameChanged += this.TableStyleMappingNameChanged;
				this.items.Add(dataGridTableStyle);
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null));
		}

		// Token: 0x140000E9 RID: 233
		// (add) Token: 0x060014EB RID: 5355 RVA: 0x0004ED23 File Offset: 0x0004CF23
		// (remove) Token: 0x060014EC RID: 5356 RVA: 0x0004ED3C File Offset: 0x0004CF3C
		public event CollectionChangeEventHandler CollectionChanged
		{
			add
			{
				this.onCollectionChanged = (CollectionChangeEventHandler)Delegate.Combine(this.onCollectionChanged, value);
			}
			remove
			{
				this.onCollectionChanged = (CollectionChangeEventHandler)Delegate.Remove(this.onCollectionChanged, value);
			}
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x0004ED58 File Offset: 0x0004CF58
		public void Clear()
		{
			for (int i = 0; i < this.items.Count; i++)
			{
				DataGridTableStyle dataGridTableStyle = (DataGridTableStyle)this.items[i];
				dataGridTableStyle.MappingNameChanged -= this.TableStyleMappingNameChanged;
			}
			this.items.Clear();
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null));
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x0004EDB8 File Offset: 0x0004CFB8
		public bool Contains(DataGridTableStyle table)
		{
			int num = this.items.IndexOf(table);
			return num != -1;
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x0004EDDC File Offset: 0x0004CFDC
		public bool Contains(string name)
		{
			int count = this.items.Count;
			for (int i = 0; i < count; i++)
			{
				DataGridTableStyle dataGridTableStyle = (DataGridTableStyle)this.items[i];
				if (string.Compare(dataGridTableStyle.MappingName, name, true, CultureInfo.InvariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x0004EE2C File Offset: 0x0004D02C
		protected void OnCollectionChanged(CollectionChangeEventArgs e)
		{
			if (this.onCollectionChanged != null)
			{
				this.onCollectionChanged(this, e);
			}
			DataGrid dataGrid = this.owner;
			if (dataGrid != null)
			{
				dataGrid.checkHierarchy = true;
			}
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x0004EE60 File Offset: 0x0004D060
		public void Remove(DataGridTableStyle table)
		{
			int num = -1;
			int count = this.items.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.items[i] == table)
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				throw new ArgumentException(SR.GetString("DataGridTableCollectionMissingTable"), "table");
			}
			this.RemoveAt(num);
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x0004EEBC File Offset: 0x0004D0BC
		public void RemoveAt(int index)
		{
			DataGridTableStyle dataGridTableStyle = (DataGridTableStyle)this.items[index];
			dataGridTableStyle.MappingNameChanged -= this.TableStyleMappingNameChanged;
			this.items.RemoveAt(index);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, dataGridTableStyle));
		}

		// Token: 0x04000A15 RID: 2581
		private CollectionChangeEventHandler onCollectionChanged;

		// Token: 0x04000A16 RID: 2582
		private ArrayList items = new ArrayList();

		// Token: 0x04000A17 RID: 2583
		private DataGrid owner;
	}
}
