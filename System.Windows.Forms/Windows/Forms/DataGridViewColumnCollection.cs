using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x020001AF RID: 431
	[ListBindable(false)]
	public class DataGridViewColumnCollection : BaseCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001C16 RID: 7190 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001C17 RID: 7191 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000698 RID: 1688
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x0008C4FF File Offset: 0x0008A6FF
		int IList.Add(object value)
		{
			return this.Add((DataGridViewColumn)value);
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x0008C50D File Offset: 0x0008A70D
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x0008C515 File Offset: 0x0008A715
		bool IList.Contains(object value)
		{
			return this.items.Contains(value);
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x0008C523 File Offset: 0x0008A723
		int IList.IndexOf(object value)
		{
			return this.items.IndexOf(value);
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x0008C531 File Offset: 0x0008A731
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (DataGridViewColumn)value);
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x0008C540 File Offset: 0x0008A740
		void IList.Remove(object value)
		{
			this.Remove((DataGridViewColumn)value);
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x0008C54E File Offset: 0x0008A74E
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001C21 RID: 7201 RVA: 0x0008C557 File Offset: 0x0008A757
		int ICollection.Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001C22 RID: 7202 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x0008C564 File Offset: 0x0008A764
		void ICollection.CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x0008C573 File Offset: 0x0008A773
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x0008C580 File Offset: 0x0008A780
		public DataGridViewColumnCollection(DataGridView dataGridView)
		{
			this.InvalidateCachedColumnCounts();
			this.InvalidateCachedColumnsWidths();
			this.dataGridView = dataGridView;
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001C27 RID: 7207 RVA: 0x0008C5AD File Offset: 0x0008A7AD
		internal static IComparer ColumnCollectionOrderComparer
		{
			get
			{
				return DataGridViewColumnCollection.columnOrderComparer;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001C28 RID: 7208 RVA: 0x0008C5B4 File Offset: 0x0008A7B4
		protected override ArrayList List
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001C29 RID: 7209 RVA: 0x0008C5BC File Offset: 0x0008A7BC
		protected DataGridView DataGridView
		{
			get
			{
				return this.dataGridView;
			}
		}

		// Token: 0x1700069F RID: 1695
		public DataGridViewColumn this[int index]
		{
			get
			{
				return (DataGridViewColumn)this.items[index];
			}
		}

		// Token: 0x170006A0 RID: 1696
		public DataGridViewColumn this[string columnName]
		{
			get
			{
				if (columnName == null)
				{
					throw new ArgumentNullException("columnName");
				}
				int count = this.items.Count;
				for (int i = 0; i < count; i++)
				{
					DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.items[i];
					if (string.Equals(dataGridViewColumn.Name, columnName, StringComparison.OrdinalIgnoreCase))
					{
						return dataGridViewColumn;
					}
				}
				return null;
			}
		}

		// Token: 0x1400016A RID: 362
		// (add) Token: 0x06001C2C RID: 7212 RVA: 0x0008C62F File Offset: 0x0008A82F
		// (remove) Token: 0x06001C2D RID: 7213 RVA: 0x0008C648 File Offset: 0x0008A848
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

		// Token: 0x06001C2E RID: 7214 RVA: 0x0008C664 File Offset: 0x0008A864
		internal int ActualDisplayIndexToColumnIndex(int actualDisplayIndex, DataGridViewElementStates includeFilter)
		{
			DataGridViewColumn dataGridViewColumn = this.GetFirstColumn(includeFilter);
			for (int i = 0; i < actualDisplayIndex; i++)
			{
				dataGridViewColumn = this.GetNextColumn(dataGridViewColumn, includeFilter, DataGridViewElementStates.None);
			}
			return dataGridViewColumn.Index;
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x0008C698 File Offset: 0x0008A898
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int Add(string columnName, string headerText)
		{
			return this.Add(new DataGridViewTextBoxColumn
			{
				Name = columnName,
				HeaderText = headerText
			});
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x0008C6C0 File Offset: 0x0008A8C0
		public virtual int Add(DataGridViewColumn dataGridViewColumn)
		{
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			if (this.DataGridView.InDisplayIndexAdjustments)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_CannotAlterDisplayIndexWithinAdjustments"));
			}
			this.DataGridView.OnAddingColumn(dataGridViewColumn);
			this.InvalidateCachedColumnsOrder();
			int num = this.items.Add(dataGridViewColumn);
			dataGridViewColumn.IndexInternal = num;
			dataGridViewColumn.DataGridViewInternal = this.dataGridView;
			this.UpdateColumnCaches(dataGridViewColumn, true);
			this.DataGridView.OnAddedColumn(dataGridViewColumn);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, dataGridViewColumn), false, new Point(-1, -1));
			return num;
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x0008C764 File Offset: 0x0008A964
		public virtual void AddRange(params DataGridViewColumn[] dataGridViewColumns)
		{
			if (dataGridViewColumns == null)
			{
				throw new ArgumentNullException("dataGridViewColumns");
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			if (this.DataGridView.InDisplayIndexAdjustments)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_CannotAlterDisplayIndexWithinAdjustments"));
			}
			ArrayList arrayList = new ArrayList(dataGridViewColumns.Length);
			ArrayList arrayList2 = new ArrayList(dataGridViewColumns.Length);
			foreach (DataGridViewColumn dataGridViewColumn in dataGridViewColumns)
			{
				if (dataGridViewColumn.DisplayIndex != -1)
				{
					arrayList.Add(dataGridViewColumn);
				}
			}
			int j;
			while (arrayList.Count > 0)
			{
				int num = int.MaxValue;
				int index = -1;
				for (j = 0; j < arrayList.Count; j++)
				{
					DataGridViewColumn dataGridViewColumn2 = (DataGridViewColumn)arrayList[j];
					if (dataGridViewColumn2.DisplayIndex < num)
					{
						num = dataGridViewColumn2.DisplayIndex;
						index = j;
					}
				}
				arrayList2.Add(arrayList[index]);
				arrayList.RemoveAt(index);
			}
			foreach (DataGridViewColumn dataGridViewColumn3 in dataGridViewColumns)
			{
				if (dataGridViewColumn3.DisplayIndex == -1)
				{
					arrayList2.Add(dataGridViewColumn3);
				}
			}
			j = 0;
			foreach (object obj in arrayList2)
			{
				DataGridViewColumn dataGridViewColumn4 = (DataGridViewColumn)obj;
				dataGridViewColumns[j] = dataGridViewColumn4;
				j++;
			}
			this.DataGridView.OnAddingColumns(dataGridViewColumns);
			foreach (DataGridViewColumn dataGridViewColumn5 in dataGridViewColumns)
			{
				this.InvalidateCachedColumnsOrder();
				j = this.items.Add(dataGridViewColumn5);
				dataGridViewColumn5.IndexInternal = j;
				dataGridViewColumn5.DataGridViewInternal = this.dataGridView;
				this.UpdateColumnCaches(dataGridViewColumn5, true);
				this.DataGridView.OnAddedColumn(dataGridViewColumn5);
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null), false, new Point(-1, -1));
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x0008C964 File Offset: 0x0008AB64
		public virtual void Clear()
		{
			if (this.Count > 0)
			{
				if (this.DataGridView.NoDimensionChangeAllowed)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
				}
				if (this.DataGridView.InDisplayIndexAdjustments)
				{
					throw new InvalidOperationException(SR.GetString("DataGridView_CannotAlterDisplayIndexWithinAdjustments"));
				}
				for (int i = 0; i < this.Count; i++)
				{
					DataGridViewColumn dataGridViewColumn = this[i];
					dataGridViewColumn.DataGridViewInternal = null;
					if (dataGridViewColumn.HasHeaderCell)
					{
						dataGridViewColumn.HeaderCell.DataGridViewInternal = null;
					}
				}
				DataGridViewColumn[] array = new DataGridViewColumn[this.items.Count];
				this.CopyTo(array, 0);
				this.DataGridView.OnClearingColumns();
				this.InvalidateCachedColumnsOrder();
				this.items.Clear();
				this.InvalidateCachedColumnCounts();
				this.InvalidateCachedColumnsWidths();
				foreach (DataGridViewColumn dataGridViewColumn2 in array)
				{
					this.DataGridView.OnColumnRemoved(dataGridViewColumn2);
					this.DataGridView.OnColumnHidden(dataGridViewColumn2);
				}
				this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null), false, new Point(-1, -1));
			}
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x0008CA78 File Offset: 0x0008AC78
		internal int ColumnIndexToActualDisplayIndex(int columnIndex, DataGridViewElementStates includeFilter)
		{
			DataGridViewColumn dataGridViewColumn = this.GetFirstColumn(includeFilter);
			int num = 0;
			while (dataGridViewColumn != null && dataGridViewColumn.Index != columnIndex)
			{
				dataGridViewColumn = this.GetNextColumn(dataGridViewColumn, includeFilter, DataGridViewElementStates.None);
				num++;
			}
			return num;
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x0008CAAC File Offset: 0x0008ACAC
		public virtual bool Contains(DataGridViewColumn dataGridViewColumn)
		{
			return this.items.IndexOf(dataGridViewColumn) != -1;
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x0008CAC0 File Offset: 0x0008ACC0
		public virtual bool Contains(string columnName)
		{
			if (columnName == null)
			{
				throw new ArgumentNullException("columnName");
			}
			int count = this.items.Count;
			for (int i = 0; i < count; i++)
			{
				DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.items[i];
				if (string.Compare(dataGridViewColumn.Name, columnName, true, CultureInfo.InvariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x0008C564 File Offset: 0x0008A764
		public void CopyTo(DataGridViewColumn[] array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x0008CB1C File Offset: 0x0008AD1C
		internal bool DisplayInOrder(int columnIndex1, int columnIndex2)
		{
			int displayIndex = ((DataGridViewColumn)this.items[columnIndex1]).DisplayIndex;
			int displayIndex2 = ((DataGridViewColumn)this.items[columnIndex2]).DisplayIndex;
			return displayIndex < displayIndex2;
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x0008CB5C File Offset: 0x0008AD5C
		internal DataGridViewColumn GetColumnAtDisplayIndex(int displayIndex)
		{
			if (displayIndex < 0 || displayIndex >= this.items.Count)
			{
				return null;
			}
			DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.items[displayIndex];
			if (dataGridViewColumn.DisplayIndex == displayIndex)
			{
				return dataGridViewColumn;
			}
			for (int i = 0; i < this.items.Count; i++)
			{
				dataGridViewColumn = (DataGridViewColumn)this.items[i];
				if (dataGridViewColumn.DisplayIndex == displayIndex)
				{
					return dataGridViewColumn;
				}
			}
			return null;
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x0008CBD0 File Offset: 0x0008ADD0
		public int GetColumnCount(DataGridViewElementStates includeFilter)
		{
			if ((includeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"includeFilter"
				}));
			}
			if (includeFilter != DataGridViewElementStates.Visible)
			{
				if (includeFilter == (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible))
				{
					if (this.columnCountsVisibleSelected != -1)
					{
						return this.columnCountsVisibleSelected;
					}
				}
			}
			else if (this.columnCountsVisible != -1)
			{
				return this.columnCountsVisible;
			}
			int num = 0;
			if ((includeFilter & DataGridViewElementStates.Resizable) == DataGridViewElementStates.None)
			{
				for (int i = 0; i < this.items.Count; i++)
				{
					if (((DataGridViewColumn)this.items[i]).StateIncludes(includeFilter))
					{
						num++;
					}
				}
				if (includeFilter != DataGridViewElementStates.Visible)
				{
					if (includeFilter == (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible))
					{
						this.columnCountsVisibleSelected = num;
					}
				}
				else
				{
					this.columnCountsVisible = num;
				}
			}
			else
			{
				DataGridViewElementStates elementState = includeFilter & ~DataGridViewElementStates.Resizable;
				for (int j = 0; j < this.items.Count; j++)
				{
					if (((DataGridViewColumn)this.items[j]).StateIncludes(elementState) && ((DataGridViewColumn)this.items[j]).Resizable == DataGridViewTriState.True)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x0008CCD8 File Offset: 0x0008AED8
		internal int GetColumnCount(DataGridViewElementStates includeFilter, int fromColumnIndex, int toColumnIndex)
		{
			int num = 0;
			DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.items[fromColumnIndex];
			while (dataGridViewColumn != (DataGridViewColumn)this.items[toColumnIndex])
			{
				dataGridViewColumn = this.GetNextColumn(dataGridViewColumn, includeFilter, DataGridViewElementStates.None);
				if (dataGridViewColumn.StateIncludes(includeFilter))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x0008CD28 File Offset: 0x0008AF28
		private int GetColumnSortedIndex(DataGridViewColumn dataGridViewColumn)
		{
			if (this.lastAccessedSortedIndex != -1 && this.itemsSorted[this.lastAccessedSortedIndex] == dataGridViewColumn)
			{
				return this.lastAccessedSortedIndex;
			}
			for (int i = 0; i < this.itemsSorted.Count; i++)
			{
				if (dataGridViewColumn.Index == ((DataGridViewColumn)this.itemsSorted[i]).Index)
				{
					this.lastAccessedSortedIndex = i;
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x0008CD98 File Offset: 0x0008AF98
		internal float GetColumnsFillWeight(DataGridViewElementStates includeFilter)
		{
			float num = 0f;
			for (int i = 0; i < this.items.Count; i++)
			{
				if (((DataGridViewColumn)this.items[i]).StateIncludes(includeFilter))
				{
					num += ((DataGridViewColumn)this.items[i]).FillWeight;
				}
			}
			return num;
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x0008CDF4 File Offset: 0x0008AFF4
		public int GetColumnsWidth(DataGridViewElementStates includeFilter)
		{
			if ((includeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"includeFilter"
				}));
			}
			if (includeFilter != DataGridViewElementStates.Visible)
			{
				if (includeFilter == (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible))
				{
					if (this.columnsWidthVisibleFrozen != -1)
					{
						return this.columnsWidthVisibleFrozen;
					}
				}
			}
			else if (this.columnsWidthVisible != -1)
			{
				return this.columnsWidthVisible;
			}
			int num = 0;
			for (int i = 0; i < this.items.Count; i++)
			{
				if (((DataGridViewColumn)this.items[i]).StateIncludes(includeFilter))
				{
					num += ((DataGridViewColumn)this.items[i]).Thickness;
				}
			}
			if (includeFilter != DataGridViewElementStates.Visible)
			{
				if (includeFilter == (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible))
				{
					this.columnsWidthVisibleFrozen = num;
				}
			}
			else
			{
				this.columnsWidthVisible = num;
			}
			return num;
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x0008CEB8 File Offset: 0x0008B0B8
		public DataGridViewColumn GetFirstColumn(DataGridViewElementStates includeFilter)
		{
			if ((includeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"includeFilter"
				}));
			}
			if (this.itemsSorted == null)
			{
				this.UpdateColumnOrderCache();
			}
			for (int i = 0; i < this.itemsSorted.Count; i++)
			{
				DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.itemsSorted[i];
				if (dataGridViewColumn.StateIncludes(includeFilter))
				{
					this.lastAccessedSortedIndex = i;
					return dataGridViewColumn;
				}
			}
			return null;
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x0008CF34 File Offset: 0x0008B134
		public DataGridViewColumn GetFirstColumn(DataGridViewElementStates includeFilter, DataGridViewElementStates excludeFilter)
		{
			if (excludeFilter == DataGridViewElementStates.None)
			{
				return this.GetFirstColumn(includeFilter);
			}
			if ((includeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"includeFilter"
				}));
			}
			if ((excludeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"excludeFilter"
				}));
			}
			if (this.itemsSorted == null)
			{
				this.UpdateColumnOrderCache();
			}
			for (int i = 0; i < this.itemsSorted.Count; i++)
			{
				DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.itemsSorted[i];
				if (dataGridViewColumn.StateIncludes(includeFilter) && dataGridViewColumn.StateExcludes(excludeFilter))
				{
					this.lastAccessedSortedIndex = i;
					return dataGridViewColumn;
				}
			}
			return null;
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x0008CFE8 File Offset: 0x0008B1E8
		public DataGridViewColumn GetLastColumn(DataGridViewElementStates includeFilter, DataGridViewElementStates excludeFilter)
		{
			if ((includeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"includeFilter"
				}));
			}
			if ((excludeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"excludeFilter"
				}));
			}
			if (this.itemsSorted == null)
			{
				this.UpdateColumnOrderCache();
			}
			for (int i = this.itemsSorted.Count - 1; i >= 0; i--)
			{
				DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.itemsSorted[i];
				if (dataGridViewColumn.StateIncludes(includeFilter) && dataGridViewColumn.StateExcludes(excludeFilter))
				{
					this.lastAccessedSortedIndex = i;
					return dataGridViewColumn;
				}
			}
			return null;
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x0008D094 File Offset: 0x0008B294
		public DataGridViewColumn GetNextColumn(DataGridViewColumn dataGridViewColumnStart, DataGridViewElementStates includeFilter, DataGridViewElementStates excludeFilter)
		{
			if (dataGridViewColumnStart == null)
			{
				throw new ArgumentNullException("dataGridViewColumnStart");
			}
			if ((includeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"includeFilter"
				}));
			}
			if ((excludeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"excludeFilter"
				}));
			}
			if (this.itemsSorted == null)
			{
				this.UpdateColumnOrderCache();
			}
			int i = this.GetColumnSortedIndex(dataGridViewColumnStart);
			if (i != -1)
			{
				for (i++; i < this.itemsSorted.Count; i++)
				{
					DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.itemsSorted[i];
					if (dataGridViewColumn.StateIncludes(includeFilter) && dataGridViewColumn.StateExcludes(excludeFilter))
					{
						this.lastAccessedSortedIndex = i;
						return dataGridViewColumn;
					}
				}
				return null;
			}
			bool flag = false;
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			for (i = 0; i < this.items.Count; i++)
			{
				DataGridViewColumn dataGridViewColumn2 = (DataGridViewColumn)this.items[i];
				if (dataGridViewColumn2.StateIncludes(includeFilter) && dataGridViewColumn2.StateExcludes(excludeFilter) && (dataGridViewColumn2.DisplayIndex > dataGridViewColumnStart.DisplayIndex || (dataGridViewColumn2.DisplayIndex == dataGridViewColumnStart.DisplayIndex && dataGridViewColumn2.Index > dataGridViewColumnStart.Index)) && (dataGridViewColumn2.DisplayIndex < num2 || (dataGridViewColumn2.DisplayIndex == num2 && dataGridViewColumn2.Index < num)))
				{
					num = i;
					num2 = dataGridViewColumn2.DisplayIndex;
					flag = true;
				}
			}
			if (!flag)
			{
				return null;
			}
			return (DataGridViewColumn)this.items[num];
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x0008D220 File Offset: 0x0008B420
		public DataGridViewColumn GetPreviousColumn(DataGridViewColumn dataGridViewColumnStart, DataGridViewElementStates includeFilter, DataGridViewElementStates excludeFilter)
		{
			if (dataGridViewColumnStart == null)
			{
				throw new ArgumentNullException("dataGridViewColumnStart");
			}
			if ((includeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"includeFilter"
				}));
			}
			if ((excludeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"excludeFilter"
				}));
			}
			if (this.itemsSorted == null)
			{
				this.UpdateColumnOrderCache();
			}
			int i = this.GetColumnSortedIndex(dataGridViewColumnStart);
			if (i != -1)
			{
				for (i--; i >= 0; i--)
				{
					DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.itemsSorted[i];
					if (dataGridViewColumn.StateIncludes(includeFilter) && dataGridViewColumn.StateExcludes(excludeFilter))
					{
						this.lastAccessedSortedIndex = i;
						return dataGridViewColumn;
					}
				}
				return null;
			}
			bool flag = false;
			int num = -1;
			int num2 = -1;
			for (i = 0; i < this.items.Count; i++)
			{
				DataGridViewColumn dataGridViewColumn2 = (DataGridViewColumn)this.items[i];
				if (dataGridViewColumn2.StateIncludes(includeFilter) && dataGridViewColumn2.StateExcludes(excludeFilter) && (dataGridViewColumn2.DisplayIndex < dataGridViewColumnStart.DisplayIndex || (dataGridViewColumn2.DisplayIndex == dataGridViewColumnStart.DisplayIndex && dataGridViewColumn2.Index < dataGridViewColumnStart.Index)) && (dataGridViewColumn2.DisplayIndex > num2 || (dataGridViewColumn2.DisplayIndex == num2 && dataGridViewColumn2.Index > num)))
				{
					num = i;
					num2 = dataGridViewColumn2.DisplayIndex;
					flag = true;
				}
			}
			if (!flag)
			{
				return null;
			}
			return (DataGridViewColumn)this.items[num];
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x0008C523 File Offset: 0x0008A723
		public int IndexOf(DataGridViewColumn dataGridViewColumn)
		{
			return this.items.IndexOf(dataGridViewColumn);
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x0008D398 File Offset: 0x0008B598
		public virtual void Insert(int columnIndex, DataGridViewColumn dataGridViewColumn)
		{
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			if (this.DataGridView.InDisplayIndexAdjustments)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_CannotAlterDisplayIndexWithinAdjustments"));
			}
			if (dataGridViewColumn == null)
			{
				throw new ArgumentNullException("dataGridViewColumn");
			}
			int displayIndex = dataGridViewColumn.DisplayIndex;
			if (displayIndex == -1)
			{
				dataGridViewColumn.DisplayIndex = columnIndex;
			}
			Point newCurrentCell;
			try
			{
				this.DataGridView.OnInsertingColumn(columnIndex, dataGridViewColumn, out newCurrentCell);
			}
			finally
			{
				dataGridViewColumn.DisplayIndexInternal = displayIndex;
			}
			this.InvalidateCachedColumnsOrder();
			this.items.Insert(columnIndex, dataGridViewColumn);
			dataGridViewColumn.IndexInternal = columnIndex;
			dataGridViewColumn.DataGridViewInternal = this.dataGridView;
			this.UpdateColumnCaches(dataGridViewColumn, true);
			this.DataGridView.OnInsertedColumn_PreNotification(dataGridViewColumn);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, dataGridViewColumn), true, newCurrentCell);
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x0008D474 File Offset: 0x0008B674
		internal void InvalidateCachedColumnCount(DataGridViewElementStates includeFilter)
		{
			if (includeFilter == DataGridViewElementStates.Visible)
			{
				this.InvalidateCachedColumnCounts();
				return;
			}
			if (includeFilter == DataGridViewElementStates.Selected)
			{
				this.columnCountsVisibleSelected = -1;
			}
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x0008D490 File Offset: 0x0008B690
		internal void InvalidateCachedColumnCounts()
		{
			this.columnCountsVisible = (this.columnCountsVisibleSelected = -1);
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x0008D4AD File Offset: 0x0008B6AD
		internal void InvalidateCachedColumnsOrder()
		{
			this.itemsSorted = null;
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x0008D4B6 File Offset: 0x0008B6B6
		internal void InvalidateCachedColumnsWidth(DataGridViewElementStates includeFilter)
		{
			if (includeFilter == DataGridViewElementStates.Visible)
			{
				this.InvalidateCachedColumnsWidths();
				return;
			}
			if (includeFilter == DataGridViewElementStates.Frozen)
			{
				this.columnsWidthVisibleFrozen = -1;
			}
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x0008D4D0 File Offset: 0x0008B6D0
		internal void InvalidateCachedColumnsWidths()
		{
			this.columnsWidthVisible = (this.columnsWidthVisibleFrozen = -1);
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x0008D4ED File Offset: 0x0008B6ED
		protected virtual void OnCollectionChanged(CollectionChangeEventArgs e)
		{
			if (this.onCollectionChanged != null)
			{
				this.onCollectionChanged(this, e);
			}
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x0008D504 File Offset: 0x0008B704
		private void OnCollectionChanged(CollectionChangeEventArgs ccea, bool changeIsInsertion, Point newCurrentCell)
		{
			this.OnCollectionChanged_PreNotification(ccea);
			this.OnCollectionChanged(ccea);
			this.OnCollectionChanged_PostNotification(ccea, changeIsInsertion, newCurrentCell);
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x0008D51D File Offset: 0x0008B71D
		private void OnCollectionChanged_PreNotification(CollectionChangeEventArgs ccea)
		{
			this.DataGridView.OnColumnCollectionChanged_PreNotification(ccea);
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x0008D52C File Offset: 0x0008B72C
		private void OnCollectionChanged_PostNotification(CollectionChangeEventArgs ccea, bool changeIsInsertion, Point newCurrentCell)
		{
			DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)ccea.Element;
			if (ccea.Action == CollectionChangeAction.Add && changeIsInsertion)
			{
				this.DataGridView.OnInsertedColumn_PostNotification(newCurrentCell);
			}
			else if (ccea.Action == CollectionChangeAction.Remove)
			{
				this.DataGridView.OnRemovedColumn_PostNotification(dataGridViewColumn, newCurrentCell);
			}
			this.DataGridView.OnColumnCollectionChanged_PostNotification(dataGridViewColumn);
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x0008D584 File Offset: 0x0008B784
		public virtual void Remove(DataGridViewColumn dataGridViewColumn)
		{
			if (dataGridViewColumn == null)
			{
				throw new ArgumentNullException("dataGridViewColumn");
			}
			if (dataGridViewColumn.DataGridView != this.DataGridView)
			{
				throw new ArgumentException(SR.GetString("DataGridView_ColumnDoesNotBelongToDataGridView"), "dataGridViewColumn");
			}
			int count = this.items.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.items[i] == dataGridViewColumn)
				{
					this.RemoveAt(i);
					return;
				}
			}
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x0008D5F4 File Offset: 0x0008B7F4
		public virtual void Remove(string columnName)
		{
			if (columnName == null)
			{
				throw new ArgumentNullException("columnName");
			}
			int count = this.items.Count;
			for (int i = 0; i < count; i++)
			{
				DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.items[i];
				if (string.Compare(dataGridViewColumn.Name, columnName, true, CultureInfo.InvariantCulture) == 0)
				{
					this.RemoveAt(i);
					return;
				}
			}
			throw new ArgumentException(SR.GetString("DataGridViewColumnCollection_ColumnNotFound", new object[]
			{
				columnName
			}), "columnName");
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x0008D674 File Offset: 0x0008B874
		public virtual void RemoveAt(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			if (this.DataGridView.InDisplayIndexAdjustments)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_CannotAlterDisplayIndexWithinAdjustments"));
			}
			this.RemoveAtInternal(index, false);
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x0008D704 File Offset: 0x0008B904
		internal void RemoveAtInternal(int index, bool force)
		{
			DataGridViewColumn dataGridViewColumn = (DataGridViewColumn)this.items[index];
			Point newCurrentCell;
			this.DataGridView.OnRemovingColumn(dataGridViewColumn, out newCurrentCell, force);
			this.InvalidateCachedColumnsOrder();
			this.items.RemoveAt(index);
			dataGridViewColumn.DataGridViewInternal = null;
			this.UpdateColumnCaches(dataGridViewColumn, false);
			this.DataGridView.OnRemovedColumn_PreNotification(dataGridViewColumn);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, dataGridViewColumn), false, newCurrentCell);
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x0008D770 File Offset: 0x0008B970
		private void UpdateColumnCaches(DataGridViewColumn dataGridViewColumn, bool adding)
		{
			if (this.columnCountsVisible != -1 || this.columnCountsVisibleSelected != -1 || this.columnsWidthVisible != -1 || this.columnsWidthVisibleFrozen != -1)
			{
				DataGridViewElementStates state = dataGridViewColumn.State;
				if ((state & DataGridViewElementStates.Visible) != DataGridViewElementStates.None)
				{
					int num = adding ? 1 : -1;
					int num2 = 0;
					if (this.columnsWidthVisible != -1 || (this.columnsWidthVisibleFrozen != -1 && (state & (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible)) == (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible)))
					{
						num2 = (adding ? dataGridViewColumn.Width : (-dataGridViewColumn.Width));
					}
					if (this.columnCountsVisible != -1)
					{
						this.columnCountsVisible += num;
					}
					if (this.columnsWidthVisible != -1)
					{
						this.columnsWidthVisible += num2;
					}
					if ((state & (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible)) == (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible) && this.columnsWidthVisibleFrozen != -1)
					{
						this.columnsWidthVisibleFrozen += num2;
					}
					if ((state & (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) == (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible) && this.columnCountsVisibleSelected != -1)
					{
						this.columnCountsVisibleSelected += num;
					}
				}
			}
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x0008D857 File Offset: 0x0008BA57
		private void UpdateColumnOrderCache()
		{
			this.itemsSorted = (ArrayList)this.items.Clone();
			this.itemsSorted.Sort(DataGridViewColumnCollection.columnOrderComparer);
			this.lastAccessedSortedIndex = -1;
		}

		// Token: 0x04000C8A RID: 3210
		private CollectionChangeEventHandler onCollectionChanged;

		// Token: 0x04000C8B RID: 3211
		private ArrayList items = new ArrayList();

		// Token: 0x04000C8C RID: 3212
		private ArrayList itemsSorted;

		// Token: 0x04000C8D RID: 3213
		private int lastAccessedSortedIndex = -1;

		// Token: 0x04000C8E RID: 3214
		private int columnCountsVisible;

		// Token: 0x04000C8F RID: 3215
		private int columnCountsVisibleSelected;

		// Token: 0x04000C90 RID: 3216
		private int columnsWidthVisible;

		// Token: 0x04000C91 RID: 3217
		private int columnsWidthVisibleFrozen;

		// Token: 0x04000C92 RID: 3218
		private static DataGridViewColumnCollection.ColumnOrderComparer columnOrderComparer = new DataGridViewColumnCollection.ColumnOrderComparer();

		// Token: 0x04000C93 RID: 3219
		private DataGridView dataGridView;

		// Token: 0x020005AE RID: 1454
		private class ColumnOrderComparer : IComparer
		{
			// Token: 0x06005958 RID: 22872 RVA: 0x0017889C File Offset: 0x00176A9C
			public int Compare(object x, object y)
			{
				DataGridViewColumn dataGridViewColumn = x as DataGridViewColumn;
				DataGridViewColumn dataGridViewColumn2 = y as DataGridViewColumn;
				return dataGridViewColumn.DisplayIndex - dataGridViewColumn2.DisplayIndex;
			}
		}
	}
}
