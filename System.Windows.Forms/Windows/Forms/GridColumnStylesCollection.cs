using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000171 RID: 369
	[Editor("System.Windows.Forms.Design.DataGridColumnCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[ListBindable(false)]
	public class GridColumnStylesCollection : BaseCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x0600135C RID: 4956 RVA: 0x0004909F File Offset: 0x0004729F
		int IList.Add(object value)
		{
			return this.Add((DataGridColumnStyle)value);
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x000490AD File Offset: 0x000472AD
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x000490B5 File Offset: 0x000472B5
		bool IList.Contains(object value)
		{
			return this.items.Contains(value);
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x000490C3 File Offset: 0x000472C3
		int IList.IndexOf(object value)
		{
			return this.items.IndexOf(value);
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0000A2DB File Offset: 0x000084DB
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x000490D1 File Offset: 0x000472D1
		void IList.Remove(object value)
		{
			this.Remove((DataGridColumnStyle)value);
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x000490DF File Offset: 0x000472DF
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06001363 RID: 4963 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004AE RID: 1198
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

		// Token: 0x06001367 RID: 4967 RVA: 0x000490F6 File Offset: 0x000472F6
		void ICollection.CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001368 RID: 4968 RVA: 0x00049105 File Offset: 0x00047305
		int ICollection.Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001369 RID: 4969 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x0600136A RID: 4970 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x00049112 File Offset: 0x00047312
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x0004911F File Offset: 0x0004731F
		internal GridColumnStylesCollection(DataGridTableStyle table)
		{
			this.owner = table;
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x00049139 File Offset: 0x00047339
		internal GridColumnStylesCollection(DataGridTableStyle table, bool isDefault) : this(table)
		{
			this.isDefault = isDefault;
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x00049149 File Offset: 0x00047349
		protected override ArrayList List
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x170004B3 RID: 1203
		public DataGridColumnStyle this[int index]
		{
			get
			{
				return (DataGridColumnStyle)this.items[index];
			}
		}

		// Token: 0x170004B4 RID: 1204
		public DataGridColumnStyle this[string columnName]
		{
			get
			{
				int count = this.items.Count;
				for (int i = 0; i < count; i++)
				{
					DataGridColumnStyle dataGridColumnStyle = (DataGridColumnStyle)this.items[i];
					if (string.Equals(dataGridColumnStyle.MappingName, columnName, StringComparison.OrdinalIgnoreCase))
					{
						return dataGridColumnStyle;
					}
				}
				return null;
			}
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x000491B0 File Offset: 0x000473B0
		internal DataGridColumnStyle MapColumnStyleToPropertyName(string mappingName)
		{
			int count = this.items.Count;
			for (int i = 0; i < count; i++)
			{
				DataGridColumnStyle dataGridColumnStyle = (DataGridColumnStyle)this.items[i];
				if (string.Equals(dataGridColumnStyle.MappingName, mappingName, StringComparison.OrdinalIgnoreCase))
				{
					return dataGridColumnStyle;
				}
			}
			return null;
		}

		// Token: 0x170004B5 RID: 1205
		public DataGridColumnStyle this[PropertyDescriptor propertyDesciptor]
		{
			get
			{
				int count = this.items.Count;
				for (int i = 0; i < count; i++)
				{
					DataGridColumnStyle dataGridColumnStyle = (DataGridColumnStyle)this.items[i];
					if (propertyDesciptor.Equals(dataGridColumnStyle.PropertyDescriptor))
					{
						return dataGridColumnStyle;
					}
				}
				return null;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001373 RID: 4979 RVA: 0x00049244 File Offset: 0x00047444
		internal DataGridTableStyle DataGridTableStyle
		{
			get
			{
				return this.owner;
			}
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x0004924C File Offset: 0x0004744C
		internal void CheckForMappingNameDuplicates(DataGridColumnStyle column)
		{
			if (string.IsNullOrEmpty(column.MappingName))
			{
				return;
			}
			for (int i = 0; i < this.items.Count; i++)
			{
				if (((DataGridColumnStyle)this.items[i]).MappingName.Equals(column.MappingName) && column != this.items[i])
				{
					throw new ArgumentException(SR.GetString("DataGridColumnStyleDuplicateMappingName"), "column");
				}
			}
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x000492C4 File Offset: 0x000474C4
		private void ColumnStyleMappingNameChanged(object sender, EventArgs pcea)
		{
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null));
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x000492D3 File Offset: 0x000474D3
		private void ColumnStylePropDescChanged(object sender, EventArgs pcea)
		{
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, (DataGridColumnStyle)sender));
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x000492E8 File Offset: 0x000474E8
		public virtual int Add(DataGridColumnStyle column)
		{
			if (this.isDefault)
			{
				throw new ArgumentException(SR.GetString("DataGridDefaultColumnCollectionChanged"));
			}
			this.CheckForMappingNameDuplicates(column);
			column.SetDataGridTableInColumn(this.owner, true);
			column.MappingNameChanged += this.ColumnStyleMappingNameChanged;
			column.PropertyDescriptorChanged += this.ColumnStylePropDescChanged;
			if (this.DataGridTableStyle != null && column.Width == -1)
			{
				column.width = this.DataGridTableStyle.PreferredColumnWidth;
			}
			int result = this.items.Add(column);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, column));
			return result;
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x00049384 File Offset: 0x00047584
		public void AddRange(DataGridColumnStyle[] columns)
		{
			if (columns == null)
			{
				throw new ArgumentNullException("columns");
			}
			for (int i = 0; i < columns.Length; i++)
			{
				this.Add(columns[i]);
			}
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x000493B7 File Offset: 0x000475B7
		internal void AddDefaultColumn(DataGridColumnStyle column)
		{
			column.SetDataGridTableInColumn(this.owner, true);
			this.items.Add(column);
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x000493D4 File Offset: 0x000475D4
		internal void ResetDefaultColumnCollection()
		{
			for (int i = 0; i < this.Count; i++)
			{
				this[i].ReleaseHostedControl();
			}
			this.items.Clear();
		}

		// Token: 0x140000D4 RID: 212
		// (add) Token: 0x0600137B RID: 4987 RVA: 0x00049409 File Offset: 0x00047609
		// (remove) Token: 0x0600137C RID: 4988 RVA: 0x00049422 File Offset: 0x00047622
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

		// Token: 0x0600137D RID: 4989 RVA: 0x0004943C File Offset: 0x0004763C
		public void Clear()
		{
			for (int i = 0; i < this.Count; i++)
			{
				this[i].ReleaseHostedControl();
			}
			this.items.Clear();
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null));
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x0004947E File Offset: 0x0004767E
		public bool Contains(PropertyDescriptor propertyDescriptor)
		{
			return this[propertyDescriptor] != null;
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x0004948C File Offset: 0x0004768C
		public bool Contains(DataGridColumnStyle column)
		{
			int num = this.items.IndexOf(column);
			return num != -1;
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x000494B0 File Offset: 0x000476B0
		public bool Contains(string name)
		{
			foreach (object obj in this.items)
			{
				DataGridColumnStyle dataGridColumnStyle = (DataGridColumnStyle)obj;
				if (string.Compare(dataGridColumnStyle.MappingName, name, true, CultureInfo.InvariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x000494F8 File Offset: 0x000476F8
		public int IndexOf(DataGridColumnStyle element)
		{
			int count = this.items.Count;
			for (int i = 0; i < count; i++)
			{
				DataGridColumnStyle dataGridColumnStyle = (DataGridColumnStyle)this.items[i];
				if (element == dataGridColumnStyle)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x00049538 File Offset: 0x00047738
		protected void OnCollectionChanged(CollectionChangeEventArgs e)
		{
			if (this.onCollectionChanged != null)
			{
				this.onCollectionChanged(this, e);
			}
			DataGrid dataGrid = this.owner.DataGrid;
			if (dataGrid != null)
			{
				dataGrid.checkHierarchy = true;
			}
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x00049570 File Offset: 0x00047770
		public void Remove(DataGridColumnStyle column)
		{
			if (this.isDefault)
			{
				throw new ArgumentException(SR.GetString("DataGridDefaultColumnCollectionChanged"));
			}
			int num = -1;
			int count = this.items.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.items[i] == column)
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				throw new InvalidOperationException(SR.GetString("DataGridColumnCollectionMissing"));
			}
			this.RemoveAt(num);
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x000495E0 File Offset: 0x000477E0
		public void RemoveAt(int index)
		{
			if (this.isDefault)
			{
				throw new ArgumentException(SR.GetString("DataGridDefaultColumnCollectionChanged"));
			}
			DataGridColumnStyle dataGridColumnStyle = (DataGridColumnStyle)this.items[index];
			dataGridColumnStyle.SetDataGridTableInColumn(null, true);
			dataGridColumnStyle.MappingNameChanged -= this.ColumnStyleMappingNameChanged;
			dataGridColumnStyle.PropertyDescriptorChanged -= this.ColumnStylePropDescChanged;
			this.items.RemoveAt(index);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, dataGridColumnStyle));
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x0004965C File Offset: 0x0004785C
		public void ResetPropertyDescriptors()
		{
			for (int i = 0; i < this.Count; i++)
			{
				this[i].PropertyDescriptor = null;
			}
		}

		// Token: 0x0400099D RID: 2461
		private CollectionChangeEventHandler onCollectionChanged;

		// Token: 0x0400099E RID: 2462
		private ArrayList items = new ArrayList();

		// Token: 0x0400099F RID: 2463
		private DataGridTableStyle owner;

		// Token: 0x040009A0 RID: 2464
		private bool isDefault;
	}
}
