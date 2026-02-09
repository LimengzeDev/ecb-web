using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000195 RID: 405
	[ListBindable(false)]
	public class DataGridViewCellCollection : BaseCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x06001ABC RID: 6844 RVA: 0x00086786 File Offset: 0x00084986
		int IList.Add(object value)
		{
			return this.Add((DataGridViewCell)value);
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x00086794 File Offset: 0x00084994
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x0008679C File Offset: 0x0008499C
		bool IList.Contains(object value)
		{
			return this.items.Contains(value);
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x000867AA File Offset: 0x000849AA
		int IList.IndexOf(object value)
		{
			return this.items.IndexOf(value);
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x000867B8 File Offset: 0x000849B8
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (DataGridViewCell)value);
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x000867C7 File Offset: 0x000849C7
		void IList.Remove(object value)
		{
			this.Remove((DataGridViewCell)value);
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x000867D5 File Offset: 0x000849D5
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000612 RID: 1554
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (DataGridViewCell)value;
			}
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x000867F6 File Offset: 0x000849F6
		void ICollection.CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001AC8 RID: 6856 RVA: 0x00086805 File Offset: 0x00084A05
		int ICollection.Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001ACA RID: 6858 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x00086812 File Offset: 0x00084A12
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x0008681F File Offset: 0x00084A1F
		public DataGridViewCellCollection(DataGridViewRow dataGridViewRow)
		{
			this.owner = dataGridViewRow;
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x00086839 File Offset: 0x00084A39
		protected override ArrayList List
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x17000617 RID: 1559
		public DataGridViewCell this[int index]
		{
			get
			{
				return (DataGridViewCell)this.items[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.DataGridView != null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_CellAlreadyBelongsToDataGridView"));
				}
				if (value.OwningRow != null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_CellAlreadyBelongsToDataGridViewRow"));
				}
				if (this.owner.DataGridView != null)
				{
					this.owner.DataGridView.OnReplacingCell(this.owner, index);
				}
				DataGridViewCell dataGridViewCell = (DataGridViewCell)this.items[index];
				this.items[index] = value;
				value.OwningRowInternal = this.owner;
				value.StateInternal = dataGridViewCell.State;
				if (this.owner.DataGridView != null)
				{
					value.DataGridViewInternal = this.owner.DataGridView;
					value.OwningColumnInternal = this.owner.DataGridView.Columns[index];
					this.owner.DataGridView.OnReplacedCell(this.owner, index);
				}
				dataGridViewCell.DataGridViewInternal = null;
				dataGridViewCell.OwningRowInternal = null;
				dataGridViewCell.OwningColumnInternal = null;
				if (dataGridViewCell.ReadOnly)
				{
					dataGridViewCell.ReadOnlyInternal = false;
				}
				if (dataGridViewCell.Selected)
				{
					dataGridViewCell.SelectedInternal = false;
				}
			}
		}

		// Token: 0x17000618 RID: 1560
		public DataGridViewCell this[string columnName]
		{
			get
			{
				DataGridViewColumn dataGridViewColumn = null;
				if (this.owner.DataGridView != null)
				{
					dataGridViewColumn = this.owner.DataGridView.Columns[columnName];
				}
				if (dataGridViewColumn == null)
				{
					throw new ArgumentException(SR.GetString("DataGridViewColumnCollection_ColumnNotFound", new object[]
					{
						columnName
					}), "columnName");
				}
				return (DataGridViewCell)this.items[dataGridViewColumn.Index];
			}
			set
			{
				DataGridViewColumn dataGridViewColumn = null;
				if (this.owner.DataGridView != null)
				{
					dataGridViewColumn = this.owner.DataGridView.Columns[columnName];
				}
				if (dataGridViewColumn == null)
				{
					throw new ArgumentException(SR.GetString("DataGridViewColumnCollection_ColumnNotFound", new object[]
					{
						columnName
					}), "columnName");
				}
				this[dataGridViewColumn.Index] = value;
			}
		}

		// Token: 0x14000168 RID: 360
		// (add) Token: 0x06001AD2 RID: 6866 RVA: 0x00086A4E File Offset: 0x00084C4E
		// (remove) Token: 0x06001AD3 RID: 6867 RVA: 0x00086A67 File Offset: 0x00084C67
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

		// Token: 0x06001AD4 RID: 6868 RVA: 0x00086A80 File Offset: 0x00084C80
		public virtual int Add(DataGridViewCell dataGridViewCell)
		{
			if (this.owner.DataGridView != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_OwningRowAlreadyBelongsToDataGridView"));
			}
			if (dataGridViewCell.OwningRow != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_CellAlreadyBelongsToDataGridViewRow"));
			}
			return this.AddInternal(dataGridViewCell);
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00086AC0 File Offset: 0x00084CC0
		internal int AddInternal(DataGridViewCell dataGridViewCell)
		{
			int num = this.items.Add(dataGridViewCell);
			dataGridViewCell.OwningRowInternal = this.owner;
			DataGridView dataGridView = this.owner.DataGridView;
			if (dataGridView != null && dataGridView.Columns.Count > num)
			{
				dataGridViewCell.OwningColumnInternal = dataGridView.Columns[num];
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, dataGridViewCell));
			return num;
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x00086B24 File Offset: 0x00084D24
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual void AddRange(params DataGridViewCell[] dataGridViewCells)
		{
			if (dataGridViewCells == null)
			{
				throw new ArgumentNullException("dataGridViewCells");
			}
			if (this.owner.DataGridView != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_OwningRowAlreadyBelongsToDataGridView"));
			}
			foreach (DataGridViewCell dataGridViewCell in dataGridViewCells)
			{
				if (dataGridViewCell == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_AtLeastOneCellIsNull"));
				}
				if (dataGridViewCell.OwningRow != null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_CellAlreadyBelongsToDataGridViewRow"));
				}
			}
			int num = dataGridViewCells.Length;
			for (int j = 0; j < num - 1; j++)
			{
				for (int k = j + 1; k < num; k++)
				{
					if (dataGridViewCells[j] == dataGridViewCells[k])
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_CannotAddIdenticalCells"));
					}
				}
			}
			this.items.AddRange(dataGridViewCells);
			foreach (DataGridViewCell dataGridViewCell2 in dataGridViewCells)
			{
				dataGridViewCell2.OwningRowInternal = this.owner;
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null));
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x00086C24 File Offset: 0x00084E24
		public virtual void Clear()
		{
			if (this.owner.DataGridView != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_OwningRowAlreadyBelongsToDataGridView"));
			}
			foreach (object obj in this.items)
			{
				DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
				dataGridViewCell.OwningRowInternal = null;
			}
			this.items.Clear();
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null));
		}

		// Token: 0x06001AD8 RID: 6872 RVA: 0x000867F6 File Offset: 0x000849F6
		public void CopyTo(DataGridViewCell[] array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x06001AD9 RID: 6873 RVA: 0x00086CB4 File Offset: 0x00084EB4
		public virtual bool Contains(DataGridViewCell dataGridViewCell)
		{
			int num = this.items.IndexOf(dataGridViewCell);
			return num != -1;
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x000867AA File Offset: 0x000849AA
		public int IndexOf(DataGridViewCell dataGridViewCell)
		{
			return this.items.IndexOf(dataGridViewCell);
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x00086CD8 File Offset: 0x00084ED8
		public virtual void Insert(int index, DataGridViewCell dataGridViewCell)
		{
			if (this.owner.DataGridView != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_OwningRowAlreadyBelongsToDataGridView"));
			}
			if (dataGridViewCell.OwningRow != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_CellAlreadyBelongsToDataGridViewRow"));
			}
			this.items.Insert(index, dataGridViewCell);
			dataGridViewCell.OwningRowInternal = this.owner;
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, dataGridViewCell));
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x00086D40 File Offset: 0x00084F40
		internal void InsertInternal(int index, DataGridViewCell dataGridViewCell)
		{
			this.items.Insert(index, dataGridViewCell);
			dataGridViewCell.OwningRowInternal = this.owner;
			DataGridView dataGridView = this.owner.DataGridView;
			if (dataGridView != null && dataGridView.Columns.Count > index)
			{
				dataGridViewCell.OwningColumnInternal = dataGridView.Columns[index];
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, dataGridViewCell));
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x00086DA2 File Offset: 0x00084FA2
		protected void OnCollectionChanged(CollectionChangeEventArgs e)
		{
			if (this.onCollectionChanged != null)
			{
				this.onCollectionChanged(this, e);
			}
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x00086DBC File Offset: 0x00084FBC
		public virtual void Remove(DataGridViewCell cell)
		{
			if (this.owner.DataGridView != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_OwningRowAlreadyBelongsToDataGridView"));
			}
			int num = -1;
			int count = this.items.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.items[i] == cell)
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				throw new ArgumentException(SR.GetString("DataGridViewCellCollection_CellNotFound"));
			}
			this.RemoveAt(num);
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x00086E2E File Offset: 0x0008502E
		public virtual void RemoveAt(int index)
		{
			if (this.owner.DataGridView != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewCellCollection_OwningRowAlreadyBelongsToDataGridView"));
			}
			this.RemoveAtInternal(index);
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x00086E54 File Offset: 0x00085054
		internal void RemoveAtInternal(int index)
		{
			DataGridViewCell dataGridViewCell = (DataGridViewCell)this.items[index];
			this.items.RemoveAt(index);
			dataGridViewCell.DataGridViewInternal = null;
			dataGridViewCell.OwningRowInternal = null;
			if (dataGridViewCell.ReadOnly)
			{
				dataGridViewCell.ReadOnlyInternal = false;
			}
			if (dataGridViewCell.Selected)
			{
				dataGridViewCell.SelectedInternal = false;
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, dataGridViewCell));
		}

		// Token: 0x04000C06 RID: 3078
		private CollectionChangeEventHandler onCollectionChanged;

		// Token: 0x04000C07 RID: 3079
		private ArrayList items = new ArrayList();

		// Token: 0x04000C08 RID: 3080
		private DataGridViewRow owner;
	}
}
