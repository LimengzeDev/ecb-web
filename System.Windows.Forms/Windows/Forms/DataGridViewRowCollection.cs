using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x020001F9 RID: 505
	[ListBindable(false)]
	[DesignerSerializer("System.Windows.Forms.Design.DataGridViewRowCollectionCodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.CodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class DataGridViewRowCollection : ICollection, IEnumerable, IList
	{
		// Token: 0x06001EC6 RID: 7878 RVA: 0x00099D3D File Offset: 0x00097F3D
		int IList.Add(object value)
		{
			return this.Add((DataGridViewRow)value);
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x00099D4B File Offset: 0x00097F4B
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x00099D53 File Offset: 0x00097F53
		bool IList.Contains(object value)
		{
			return this.items.Contains(value);
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x00099D61 File Offset: 0x00097F61
		int IList.IndexOf(object value)
		{
			return this.items.IndexOf(value);
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x00099D6F File Offset: 0x00097F6F
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (DataGridViewRow)value);
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x00099D7E File Offset: 0x00097F7E
		void IList.Remove(object value)
		{
			this.Remove((DataGridViewRow)value);
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x00099D8C File Offset: 0x00097F8C
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001ECD RID: 7885 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06001ECE RID: 7886 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000747 RID: 1863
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

		// Token: 0x06001ED1 RID: 7889 RVA: 0x00099D9E File Offset: 0x00097F9E
		void ICollection.CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x00099DAD File Offset: 0x00097FAD
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001ED4 RID: 7892 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x00099DB5 File Offset: 0x00097FB5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new DataGridViewRowCollection.UnsharingRowEnumerator(this);
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x00099DBD File Offset: 0x00097FBD
		public DataGridViewRowCollection(DataGridView dataGridView)
		{
			this.InvalidateCachedRowCounts();
			this.InvalidateCachedRowsHeights();
			this.dataGridView = dataGridView;
			this.rowStates = new List<DataGridViewElementStates>();
			this.items = new DataGridViewRowCollection.RowArrayList(this);
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x00099DEF File Offset: 0x00097FEF
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001ED8 RID: 7896 RVA: 0x00099DFC File Offset: 0x00097FFC
		internal bool IsCollectionChangedListenedTo
		{
			get
			{
				return this.onCollectionChanged != null;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x00099E08 File Offset: 0x00098008
		protected ArrayList List
		{
			get
			{
				int count = this.Count;
				for (int i = 0; i < count; i++)
				{
					DataGridViewRow dataGridViewRow = this[i];
				}
				return this.items;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001EDA RID: 7898 RVA: 0x00099E36 File Offset: 0x00098036
		internal ArrayList SharedList
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x00099E3E File Offset: 0x0009803E
		public DataGridViewRow SharedRow(int rowIndex)
		{
			return (DataGridViewRow)this.SharedList[rowIndex];
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001EDC RID: 7900 RVA: 0x00099E51 File Offset: 0x00098051
		protected DataGridView DataGridView
		{
			get
			{
				return this.dataGridView;
			}
		}

		// Token: 0x17000750 RID: 1872
		public DataGridViewRow this[int index]
		{
			get
			{
				DataGridViewRow dataGridViewRow = this.SharedRow(index);
				if (dataGridViewRow.Index != -1)
				{
					return dataGridViewRow;
				}
				if (index == 0 && this.items.Count == 1)
				{
					dataGridViewRow.IndexInternal = 0;
					dataGridViewRow.StateInternal = this.SharedRowState(0);
					if (this.DataGridView != null)
					{
						this.DataGridView.OnRowUnshared(dataGridViewRow);
					}
					return dataGridViewRow;
				}
				DataGridViewRow dataGridViewRow2 = (DataGridViewRow)dataGridViewRow.Clone();
				dataGridViewRow2.IndexInternal = index;
				dataGridViewRow2.DataGridViewInternal = dataGridViewRow.DataGridView;
				dataGridViewRow2.StateInternal = this.SharedRowState(index);
				this.SharedList[index] = dataGridViewRow2;
				int num = 0;
				foreach (object obj in dataGridViewRow2.Cells)
				{
					DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
					dataGridViewCell.DataGridViewInternal = dataGridViewRow.DataGridView;
					dataGridViewCell.OwningRowInternal = dataGridViewRow2;
					dataGridViewCell.OwningColumnInternal = this.DataGridView.Columns[num];
					num++;
				}
				if (dataGridViewRow2.HasHeaderCell)
				{
					dataGridViewRow2.HeaderCell.DataGridViewInternal = dataGridViewRow.DataGridView;
					dataGridViewRow2.HeaderCell.OwningRowInternal = dataGridViewRow2;
				}
				if (this.DataGridView != null)
				{
					this.DataGridView.OnRowUnshared(dataGridViewRow2);
				}
				return dataGridViewRow2;
			}
		}

		// Token: 0x1400016B RID: 363
		// (add) Token: 0x06001EDE RID: 7902 RVA: 0x00099FAC File Offset: 0x000981AC
		// (remove) Token: 0x06001EDF RID: 7903 RVA: 0x00099FC5 File Offset: 0x000981C5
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

		// Token: 0x06001EE0 RID: 7904 RVA: 0x00099FE0 File Offset: 0x000981E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int Add()
		{
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			return this.AddInternal(false, null);
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x0009A030 File Offset: 0x00098230
		internal int AddInternal(bool newRow, object[] values)
		{
			if (this.DataGridView.Columns.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoColumns"));
			}
			if (this.DataGridView.RowTemplate.Cells.Count > this.DataGridView.Columns.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_RowTemplateTooManyCells"));
			}
			DataGridViewRow rowTemplateClone = this.DataGridView.RowTemplateClone;
			if (newRow)
			{
				rowTemplateClone.StateInternal = (rowTemplateClone.State | DataGridViewElementStates.Visible);
				foreach (object obj in rowTemplateClone.Cells)
				{
					DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
					dataGridViewCell.Value = dataGridViewCell.DefaultNewRowValue;
				}
			}
			if (values != null)
			{
				rowTemplateClone.SetValuesInternal(values);
			}
			if (this.DataGridView.NewRowIndex != -1)
			{
				int num = this.Count - 1;
				this.Insert(num, rowTemplateClone);
				return num;
			}
			DataGridViewElementStates state = rowTemplateClone.State;
			this.DataGridView.OnAddingRow(rowTemplateClone, state, true);
			rowTemplateClone.DataGridViewInternal = this.dataGridView;
			int num2 = 0;
			foreach (object obj2 in rowTemplateClone.Cells)
			{
				DataGridViewCell dataGridViewCell2 = (DataGridViewCell)obj2;
				dataGridViewCell2.DataGridViewInternal = this.dataGridView;
				dataGridViewCell2.OwningColumnInternal = this.DataGridView.Columns[num2];
				num2++;
			}
			if (rowTemplateClone.HasHeaderCell)
			{
				rowTemplateClone.HeaderCell.DataGridViewInternal = this.DataGridView;
				rowTemplateClone.HeaderCell.OwningRowInternal = rowTemplateClone;
			}
			int num3 = this.SharedList.Add(rowTemplateClone);
			this.rowStates.Add(state);
			if (values != null || !this.RowIsSharable(num3) || DataGridViewRowCollection.RowHasValueOrToolTipText(rowTemplateClone) || this.IsCollectionChangedListenedTo)
			{
				rowTemplateClone.IndexInternal = num3;
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, rowTemplateClone), num3, 1);
			return num3;
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x0009A244 File Offset: 0x00098444
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int Add(params object[] values)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			if (this.DataGridView.VirtualMode)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_InvalidOperationInVirtualMode"));
			}
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			return this.AddInternal(false, values);
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x0009A2C0 File Offset: 0x000984C0
		public virtual int Add(DataGridViewRow dataGridViewRow)
		{
			if (this.DataGridView.Columns.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoColumns"));
			}
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			return this.AddInternal(dataGridViewRow);
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x0009A330 File Offset: 0x00098530
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int Add(int count)
		{
			if (count <= 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.GetString("DataGridViewRowCollection_CountOutOfRange"));
			}
			if (this.DataGridView.Columns.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoColumns"));
			}
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			if (this.DataGridView.RowTemplate.Cells.Count > this.DataGridView.Columns.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_RowTemplateTooManyCells"));
			}
			DataGridViewRow rowTemplateClone = this.DataGridView.RowTemplateClone;
			DataGridViewElementStates state = rowTemplateClone.State;
			rowTemplateClone.DataGridViewInternal = this.dataGridView;
			int num = 0;
			foreach (object obj in rowTemplateClone.Cells)
			{
				DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
				dataGridViewCell.DataGridViewInternal = this.dataGridView;
				dataGridViewCell.OwningColumnInternal = this.DataGridView.Columns[num];
				num++;
			}
			if (rowTemplateClone.HasHeaderCell)
			{
				rowTemplateClone.HeaderCell.DataGridViewInternal = this.dataGridView;
				rowTemplateClone.HeaderCell.OwningRowInternal = rowTemplateClone;
			}
			if (this.DataGridView.NewRowIndex != -1)
			{
				int num2 = this.Count - 1;
				this.InsertCopiesPrivate(rowTemplateClone, state, num2, count);
				return num2 + count - 1;
			}
			return this.AddCopiesPrivate(rowTemplateClone, state, count);
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x0009A4D4 File Offset: 0x000986D4
		internal int AddInternal(DataGridViewRow dataGridViewRow)
		{
			if (dataGridViewRow == null)
			{
				throw new ArgumentNullException("dataGridViewRow");
			}
			if (dataGridViewRow.DataGridView != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_RowAlreadyBelongsToDataGridView"));
			}
			if (this.DataGridView.Columns.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoColumns"));
			}
			if (dataGridViewRow.Cells.Count > this.DataGridView.Columns.Count)
			{
				throw new ArgumentException(SR.GetString("DataGridViewRowCollection_TooManyCells"), "dataGridViewRow");
			}
			if (dataGridViewRow.Selected)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_CannotAddOrInsertSelectedRow"));
			}
			if (this.DataGridView.NewRowIndex != -1)
			{
				int num = this.Count - 1;
				this.InsertInternal(num, dataGridViewRow);
				return num;
			}
			this.DataGridView.CompleteCellsCollection(dataGridViewRow);
			this.DataGridView.OnAddingRow(dataGridViewRow, dataGridViewRow.State, true);
			int num2 = 0;
			foreach (object obj in dataGridViewRow.Cells)
			{
				DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
				dataGridViewCell.DataGridViewInternal = this.dataGridView;
				if (dataGridViewCell.ColumnIndex == -1)
				{
					dataGridViewCell.OwningColumnInternal = this.DataGridView.Columns[num2];
				}
				num2++;
			}
			if (dataGridViewRow.HasHeaderCell)
			{
				dataGridViewRow.HeaderCell.DataGridViewInternal = this.DataGridView;
				dataGridViewRow.HeaderCell.OwningRowInternal = dataGridViewRow;
			}
			int num3 = this.SharedList.Add(dataGridViewRow);
			this.rowStates.Add(dataGridViewRow.State);
			dataGridViewRow.DataGridViewInternal = this.dataGridView;
			if (!this.RowIsSharable(num3) || DataGridViewRowCollection.RowHasValueOrToolTipText(dataGridViewRow) || this.IsCollectionChangedListenedTo)
			{
				dataGridViewRow.IndexInternal = num3;
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, dataGridViewRow), num3, 1);
			return num3;
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x0009A6B0 File Offset: 0x000988B0
		public virtual int AddCopy(int indexSource)
		{
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			return this.AddCopyInternal(indexSource, DataGridViewElementStates.None, DataGridViewElementStates.Displayed | DataGridViewElementStates.Selected, false);
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x0009A704 File Offset: 0x00098904
		internal int AddCopyInternal(int indexSource, DataGridViewElementStates dgvesAdd, DataGridViewElementStates dgvesRemove, bool newRow)
		{
			if (this.DataGridView.NewRowIndex != -1)
			{
				int num = this.Count - 1;
				this.InsertCopy(indexSource, num);
				return num;
			}
			if (indexSource < 0 || indexSource >= this.Count)
			{
				throw new ArgumentOutOfRangeException("indexSource", SR.GetString("DataGridViewRowCollection_IndexSourceOutOfRange"));
			}
			DataGridViewRow dataGridViewRow = this.SharedRow(indexSource);
			int num2;
			if (dataGridViewRow.Index == -1 && !this.IsCollectionChangedListenedTo && !newRow)
			{
				DataGridViewElementStates dataGridViewElementStates = this.rowStates[indexSource] & ~dgvesRemove;
				dataGridViewElementStates |= dgvesAdd;
				this.DataGridView.OnAddingRow(dataGridViewRow, dataGridViewElementStates, true);
				num2 = this.SharedList.Add(dataGridViewRow);
				this.rowStates.Add(dataGridViewElementStates);
				this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, dataGridViewRow), num2, 1);
				return num2;
			}
			num2 = this.AddDuplicateRow(dataGridViewRow, newRow);
			if (!this.RowIsSharable(num2) || DataGridViewRowCollection.RowHasValueOrToolTipText(this.SharedRow(num2)) || this.IsCollectionChangedListenedTo)
			{
				this.UnshareRow(num2);
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, this.SharedRow(num2)), num2, 1);
			return num2;
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x0009A804 File Offset: 0x00098A04
		public virtual int AddCopies(int indexSource, int count)
		{
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			return this.AddCopiesInternal(indexSource, count);
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x0009A854 File Offset: 0x00098A54
		internal int AddCopiesInternal(int indexSource, int count)
		{
			if (this.DataGridView.NewRowIndex != -1)
			{
				int num = this.Count - 1;
				this.InsertCopiesPrivate(indexSource, num, count);
				return num + count - 1;
			}
			return this.AddCopiesInternal(indexSource, count, DataGridViewElementStates.None, DataGridViewElementStates.Displayed | DataGridViewElementStates.Selected);
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x0009A894 File Offset: 0x00098A94
		internal int AddCopiesInternal(int indexSource, int count, DataGridViewElementStates dgvesAdd, DataGridViewElementStates dgvesRemove)
		{
			if (indexSource < 0 || this.Count <= indexSource)
			{
				throw new ArgumentOutOfRangeException("indexSource", SR.GetString("DataGridViewRowCollection_IndexSourceOutOfRange"));
			}
			if (count <= 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.GetString("DataGridViewRowCollection_CountOutOfRange"));
			}
			DataGridViewElementStates dataGridViewElementStates = this.rowStates[indexSource] & ~dgvesRemove;
			dataGridViewElementStates |= dgvesAdd;
			return this.AddCopiesPrivate(this.SharedRow(indexSource), dataGridViewElementStates, count);
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x0009A900 File Offset: 0x00098B00
		private int AddCopiesPrivate(DataGridViewRow rowTemplate, DataGridViewElementStates rowTemplateState, int count)
		{
			int count2 = this.items.Count;
			int num;
			if (rowTemplate.Index == -1)
			{
				this.DataGridView.OnAddingRow(rowTemplate, rowTemplateState, true);
				for (int i = 0; i < count - 1; i++)
				{
					this.SharedList.Add(rowTemplate);
					this.rowStates.Add(rowTemplateState);
				}
				num = this.SharedList.Add(rowTemplate);
				this.rowStates.Add(rowTemplateState);
				this.DataGridView.OnAddedRow_PreNotification(num);
				this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null), count2, count);
				for (int j = 0; j < count; j++)
				{
					this.DataGridView.OnAddedRow_PostNotification(num - (count - 1) + j);
				}
				return num;
			}
			num = this.AddDuplicateRow(rowTemplate, false);
			if (count > 1)
			{
				this.DataGridView.OnAddedRow_PreNotification(num);
				if (this.RowIsSharable(num))
				{
					DataGridViewRow dataGridViewRow = this.SharedRow(num);
					this.DataGridView.OnAddingRow(dataGridViewRow, rowTemplateState, true);
					for (int k = 1; k < count - 1; k++)
					{
						this.SharedList.Add(dataGridViewRow);
						this.rowStates.Add(rowTemplateState);
					}
					num = this.SharedList.Add(dataGridViewRow);
					this.rowStates.Add(rowTemplateState);
					this.DataGridView.OnAddedRow_PreNotification(num);
				}
				else
				{
					this.UnshareRow(num);
					for (int l = 1; l < count; l++)
					{
						num = this.AddDuplicateRow(rowTemplate, false);
						this.UnshareRow(num);
						this.DataGridView.OnAddedRow_PreNotification(num);
					}
				}
				this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null), count2, count);
				for (int m = 0; m < count; m++)
				{
					this.DataGridView.OnAddedRow_PostNotification(num - (count - 1) + m);
				}
				return num;
			}
			if (this.IsCollectionChangedListenedTo)
			{
				this.UnshareRow(num);
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, this.SharedRow(num)), num, 1);
			return num;
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x0009AACC File Offset: 0x00098CCC
		private int AddDuplicateRow(DataGridViewRow rowTemplate, bool newRow)
		{
			DataGridViewRow dataGridViewRow = (DataGridViewRow)rowTemplate.Clone();
			dataGridViewRow.StateInternal = DataGridViewElementStates.None;
			dataGridViewRow.DataGridViewInternal = this.dataGridView;
			DataGridViewCellCollection cells = dataGridViewRow.Cells;
			int num = 0;
			foreach (object obj in cells)
			{
				DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
				if (newRow)
				{
					dataGridViewCell.Value = dataGridViewCell.DefaultNewRowValue;
				}
				dataGridViewCell.DataGridViewInternal = this.dataGridView;
				dataGridViewCell.OwningColumnInternal = this.DataGridView.Columns[num];
				num++;
			}
			DataGridViewElementStates dataGridViewElementStates = rowTemplate.State & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Selected);
			if (dataGridViewRow.HasHeaderCell)
			{
				dataGridViewRow.HeaderCell.DataGridViewInternal = this.dataGridView;
				dataGridViewRow.HeaderCell.OwningRowInternal = dataGridViewRow;
			}
			this.DataGridView.OnAddingRow(dataGridViewRow, dataGridViewElementStates, true);
			this.rowStates.Add(dataGridViewElementStates);
			return this.SharedList.Add(dataGridViewRow);
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x0009ABD8 File Offset: 0x00098DD8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual void AddRange(params DataGridViewRow[] dataGridViewRows)
		{
			if (dataGridViewRows == null)
			{
				throw new ArgumentNullException("dataGridViewRows");
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (this.DataGridView.NewRowIndex != -1)
			{
				this.InsertRange(this.Count - 1, dataGridViewRows);
				return;
			}
			if (this.DataGridView.Columns.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoColumns"));
			}
			int count = this.items.Count;
			this.DataGridView.OnAddingRows(dataGridViewRows, true);
			foreach (DataGridViewRow dataGridViewRow in dataGridViewRows)
			{
				int num = 0;
				foreach (object obj in dataGridViewRow.Cells)
				{
					DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
					dataGridViewCell.DataGridViewInternal = this.dataGridView;
					dataGridViewCell.OwningColumnInternal = this.DataGridView.Columns[num];
					num++;
				}
				if (dataGridViewRow.HasHeaderCell)
				{
					dataGridViewRow.HeaderCell.DataGridViewInternal = this.dataGridView;
					dataGridViewRow.HeaderCell.OwningRowInternal = dataGridViewRow;
				}
				int indexInternal = this.SharedList.Add(dataGridViewRow);
				this.rowStates.Add(dataGridViewRow.State);
				dataGridViewRow.IndexInternal = indexInternal;
				dataGridViewRow.DataGridViewInternal = this.dataGridView;
			}
			this.DataGridView.OnAddedRows_PreNotification(dataGridViewRows);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null), count, dataGridViewRows.Length);
			this.DataGridView.OnAddedRows_PostNotification(dataGridViewRows);
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x0009ADA0 File Offset: 0x00098FA0
		public virtual void Clear()
		{
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			if (this.DataGridView.DataSource == null)
			{
				this.ClearInternal(true);
				return;
			}
			IBindingList bindingList = this.DataGridView.DataConnection.List as IBindingList;
			if (bindingList != null && bindingList.AllowRemove && bindingList.SupportsChangeNotification)
			{
				bindingList.Clear();
				return;
			}
			throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_CantClearRowCollectionWithWrongSource"));
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x0009AE20 File Offset: 0x00099020
		internal void ClearInternal(bool recreateNewRow)
		{
			int count = this.items.Count;
			if (count > 0)
			{
				this.DataGridView.OnClearingRows();
				for (int i = 0; i < count; i++)
				{
					this.SharedRow(i).DetachFromDataGridView();
				}
				this.SharedList.Clear();
				this.rowStates.Clear();
				this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null), 0, count, true, false, recreateNewRow, new Point(-1, -1));
				return;
			}
			if (recreateNewRow && this.DataGridView.Columns.Count != 0 && this.DataGridView.AllowUserToAddRowsInternal && this.items.Count == 0)
			{
				this.DataGridView.AddNewRow(false);
			}
		}

		// Token: 0x06001EF0 RID: 7920 RVA: 0x0009AECB File Offset: 0x000990CB
		public virtual bool Contains(DataGridViewRow dataGridViewRow)
		{
			return this.items.IndexOf(dataGridViewRow) != -1;
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x00099D9E File Offset: 0x00097F9E
		public void CopyTo(DataGridViewRow[] array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x0009AEE0 File Offset: 0x000990E0
		internal int DisplayIndexToRowIndex(int visibleRowIndex)
		{
			int num = -1;
			for (int i = 0; i < this.Count; i++)
			{
				if ((this.GetRowState(i) & DataGridViewElementStates.Visible) == DataGridViewElementStates.Visible)
				{
					num++;
				}
				if (num == visibleRowIndex)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001EF3 RID: 7923 RVA: 0x0009AF1C File Offset: 0x0009911C
		public int GetFirstRow(DataGridViewElementStates includeFilter)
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
				if (includeFilter != (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible))
				{
					if (includeFilter == (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible))
					{
						if (this.rowCountsVisibleSelected == 0)
						{
							return -1;
						}
					}
				}
				else if (this.rowCountsVisibleFrozen == 0)
				{
					return -1;
				}
			}
			else if (this.rowCountsVisible == 0)
			{
				return -1;
			}
			int num = 0;
			while (num < this.items.Count && (this.GetRowState(num) & includeFilter) != includeFilter)
			{
				num++;
			}
			if (num >= this.items.Count)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x0009AFB0 File Offset: 0x000991B0
		public int GetFirstRow(DataGridViewElementStates includeFilter, DataGridViewElementStates excludeFilter)
		{
			if (excludeFilter == DataGridViewElementStates.None)
			{
				return this.GetFirstRow(includeFilter);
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
			if (includeFilter != DataGridViewElementStates.Visible)
			{
				if (includeFilter != (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible))
				{
					if (includeFilter == (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible))
					{
						if (this.rowCountsVisibleSelected == 0)
						{
							return -1;
						}
					}
				}
				else if (this.rowCountsVisibleFrozen == 0)
				{
					return -1;
				}
			}
			else if (this.rowCountsVisible == 0)
			{
				return -1;
			}
			int num = 0;
			while (num < this.items.Count && ((this.GetRowState(num) & includeFilter) != includeFilter || (this.GetRowState(num) & excludeFilter) != DataGridViewElementStates.None))
			{
				num++;
			}
			if (num >= this.items.Count)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x0009B080 File Offset: 0x00099280
		public int GetLastRow(DataGridViewElementStates includeFilter)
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
				if (includeFilter != (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible))
				{
					if (includeFilter == (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible))
					{
						if (this.rowCountsVisibleSelected == 0)
						{
							return -1;
						}
					}
				}
				else if (this.rowCountsVisibleFrozen == 0)
				{
					return -1;
				}
			}
			else if (this.rowCountsVisible == 0)
			{
				return -1;
			}
			int num = this.items.Count - 1;
			while (num >= 0 && (this.GetRowState(num) & includeFilter) != includeFilter)
			{
				num--;
			}
			if (num < 0)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x0009B10C File Offset: 0x0009930C
		internal int GetNextRow(int indexStart, DataGridViewElementStates includeFilter, int skipRows)
		{
			int num = indexStart;
			do
			{
				num = this.GetNextRow(num, includeFilter);
				skipRows--;
			}
			while (skipRows >= 0 && num != -1);
			return num;
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x0009B134 File Offset: 0x00099334
		public int GetNextRow(int indexStart, DataGridViewElementStates includeFilter)
		{
			if ((includeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"includeFilter"
				}));
			}
			if (indexStart < -1)
			{
				throw new ArgumentOutOfRangeException("indexStart", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"indexStart",
					indexStart.ToString(CultureInfo.CurrentCulture),
					-1.ToString(CultureInfo.CurrentCulture)
				}));
			}
			int num = indexStart + 1;
			while (num < this.items.Count && (this.GetRowState(num) & includeFilter) != includeFilter)
			{
				num++;
			}
			if (num >= this.items.Count)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x0009B1E4 File Offset: 0x000993E4
		public int GetNextRow(int indexStart, DataGridViewElementStates includeFilter, DataGridViewElementStates excludeFilter)
		{
			if (excludeFilter == DataGridViewElementStates.None)
			{
				return this.GetNextRow(indexStart, includeFilter);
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
			if (indexStart < -1)
			{
				throw new ArgumentOutOfRangeException("indexStart", SR.GetString("InvalidLowBoundArgumentEx", new object[]
				{
					"indexStart",
					indexStart.ToString(CultureInfo.CurrentCulture),
					-1.ToString(CultureInfo.CurrentCulture)
				}));
			}
			int num = indexStart + 1;
			while (num < this.items.Count && ((this.GetRowState(num) & includeFilter) != includeFilter || (this.GetRowState(num) & excludeFilter) != DataGridViewElementStates.None))
			{
				num++;
			}
			if (num >= this.items.Count)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x0009B2CC File Offset: 0x000994CC
		public int GetPreviousRow(int indexStart, DataGridViewElementStates includeFilter)
		{
			if ((includeFilter & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen | DataGridViewElementStates.ReadOnly | DataGridViewElementStates.Resizable | DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) != DataGridViewElementStates.None)
			{
				throw new ArgumentException(SR.GetString("DataGridView_InvalidDataGridViewElementStateCombination", new object[]
				{
					"includeFilter"
				}));
			}
			if (indexStart > this.items.Count)
			{
				throw new ArgumentOutOfRangeException("indexStart", SR.GetString("InvalidHighBoundArgumentEx", new object[]
				{
					"indexStart",
					indexStart.ToString(CultureInfo.CurrentCulture),
					this.items.Count.ToString(CultureInfo.CurrentCulture)
				}));
			}
			int num = indexStart - 1;
			while (num >= 0 && (this.GetRowState(num) & includeFilter) != includeFilter)
			{
				num--;
			}
			if (num < 0)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x0009B37C File Offset: 0x0009957C
		public int GetPreviousRow(int indexStart, DataGridViewElementStates includeFilter, DataGridViewElementStates excludeFilter)
		{
			if (excludeFilter == DataGridViewElementStates.None)
			{
				return this.GetPreviousRow(indexStart, includeFilter);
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
			if (indexStart > this.items.Count)
			{
				throw new ArgumentOutOfRangeException("indexStart", SR.GetString("InvalidHighBoundArgumentEx", new object[]
				{
					"indexStart",
					indexStart.ToString(CultureInfo.CurrentCulture),
					this.items.Count.ToString(CultureInfo.CurrentCulture)
				}));
			}
			int num = indexStart - 1;
			while (num >= 0 && ((this.GetRowState(num) & includeFilter) != includeFilter || (this.GetRowState(num) & excludeFilter) != DataGridViewElementStates.None))
			{
				num--;
			}
			if (num < 0)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x0009B464 File Offset: 0x00099664
		public int GetRowCount(DataGridViewElementStates includeFilter)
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
				if (includeFilter != (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible))
				{
					if (includeFilter == (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible))
					{
						if (this.rowCountsVisibleSelected != -1)
						{
							return this.rowCountsVisibleSelected;
						}
					}
				}
				else if (this.rowCountsVisibleFrozen != -1)
				{
					return this.rowCountsVisibleFrozen;
				}
			}
			else if (this.rowCountsVisible != -1)
			{
				return this.rowCountsVisible;
			}
			int num = 0;
			for (int i = 0; i < this.items.Count; i++)
			{
				if ((this.GetRowState(i) & includeFilter) == includeFilter)
				{
					num++;
				}
			}
			if (includeFilter != DataGridViewElementStates.Visible)
			{
				if (includeFilter != (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible))
				{
					if (includeFilter == (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible))
					{
						this.rowCountsVisibleSelected = num;
					}
				}
				else
				{
					this.rowCountsVisibleFrozen = num;
				}
			}
			else
			{
				this.rowCountsVisible = num;
			}
			return num;
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x0009B52C File Offset: 0x0009972C
		internal int GetRowCount(DataGridViewElementStates includeFilter, int fromRowIndex, int toRowIndex)
		{
			int num = 0;
			for (int i = fromRowIndex + 1; i <= toRowIndex; i++)
			{
				if ((this.GetRowState(i) & includeFilter) == includeFilter)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x0009B55C File Offset: 0x0009975C
		public int GetRowsHeight(DataGridViewElementStates includeFilter)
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
					if (this.rowsHeightVisibleFrozen != -1)
					{
						return this.rowsHeightVisibleFrozen;
					}
				}
			}
			else if (this.rowsHeightVisible != -1)
			{
				return this.rowsHeightVisible;
			}
			int num = 0;
			for (int i = 0; i < this.items.Count; i++)
			{
				if ((this.GetRowState(i) & includeFilter) == includeFilter)
				{
					num += ((DataGridViewRow)this.items[i]).GetHeight(i);
				}
			}
			if (includeFilter != DataGridViewElementStates.Visible)
			{
				if (includeFilter == (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible))
				{
					this.rowsHeightVisibleFrozen = num;
				}
			}
			else
			{
				this.rowsHeightVisible = num;
			}
			return num;
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x0009B614 File Offset: 0x00099814
		internal int GetRowsHeight(DataGridViewElementStates includeFilter, int fromRowIndex, int toRowIndex)
		{
			int num = 0;
			for (int i = fromRowIndex; i < toRowIndex; i++)
			{
				if ((this.GetRowState(i) & includeFilter) == includeFilter)
				{
					num += ((DataGridViewRow)this.items[i]).GetHeight(i);
				}
			}
			return num;
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x0009B658 File Offset: 0x00099858
		private bool GetRowsHeightExceedLimit(DataGridViewElementStates includeFilter, int fromRowIndex, int toRowIndex, int heightLimit)
		{
			int num = 0;
			for (int i = fromRowIndex; i < toRowIndex; i++)
			{
				if ((this.GetRowState(i) & includeFilter) == includeFilter)
				{
					num += ((DataGridViewRow)this.items[i]).GetHeight(i);
					if (num > heightLimit)
					{
						return true;
					}
				}
			}
			return num > heightLimit;
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x0009B6A8 File Offset: 0x000998A8
		public virtual DataGridViewElementStates GetRowState(int rowIndex)
		{
			if (rowIndex < 0 || rowIndex >= this.items.Count)
			{
				throw new ArgumentOutOfRangeException("rowIndex", SR.GetString("DataGridViewRowCollection_RowIndexOutOfRange"));
			}
			DataGridViewRow dataGridViewRow = this.SharedRow(rowIndex);
			if (dataGridViewRow.Index == -1)
			{
				return this.SharedRowState(rowIndex);
			}
			return dataGridViewRow.GetState(rowIndex);
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x00099D61 File Offset: 0x00097F61
		public int IndexOf(DataGridViewRow dataGridViewRow)
		{
			return this.items.IndexOf(dataGridViewRow);
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x0009B6FC File Offset: 0x000998FC
		public virtual void Insert(int rowIndex, params object[] values)
		{
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			if (this.DataGridView.VirtualMode)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_InvalidOperationInVirtualMode"));
			}
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			DataGridViewRow rowTemplateClone = this.DataGridView.RowTemplateClone;
			rowTemplateClone.SetValuesInternal(values);
			this.Insert(rowIndex, rowTemplateClone);
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x0009B770 File Offset: 0x00099970
		public virtual void Insert(int rowIndex, DataGridViewRow dataGridViewRow)
		{
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			this.InsertInternal(rowIndex, dataGridViewRow);
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x0009B7C0 File Offset: 0x000999C0
		public virtual void Insert(int rowIndex, int count)
		{
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (rowIndex < 0 || this.Count < rowIndex)
			{
				throw new ArgumentOutOfRangeException("rowIndex", SR.GetString("DataGridViewRowCollection_IndexDestinationOutOfRange"));
			}
			if (count <= 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.GetString("DataGridViewRowCollection_CountOutOfRange"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			if (this.DataGridView.Columns.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoColumns"));
			}
			if (this.DataGridView.RowTemplate.Cells.Count > this.DataGridView.Columns.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_RowTemplateTooManyCells"));
			}
			if (this.DataGridView.NewRowIndex != -1 && rowIndex == this.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoInsertionAfterNewRow"));
			}
			DataGridViewRow rowTemplateClone = this.DataGridView.RowTemplateClone;
			DataGridViewElementStates state = rowTemplateClone.State;
			rowTemplateClone.DataGridViewInternal = this.dataGridView;
			int num = 0;
			foreach (object obj in rowTemplateClone.Cells)
			{
				DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
				dataGridViewCell.DataGridViewInternal = this.dataGridView;
				dataGridViewCell.OwningColumnInternal = this.DataGridView.Columns[num];
				num++;
			}
			if (rowTemplateClone.HasHeaderCell)
			{
				rowTemplateClone.HeaderCell.DataGridViewInternal = this.dataGridView;
				rowTemplateClone.HeaderCell.OwningRowInternal = rowTemplateClone;
			}
			this.InsertCopiesPrivate(rowTemplateClone, state, rowIndex, count);
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x0009B984 File Offset: 0x00099B84
		internal void InsertInternal(int rowIndex, DataGridViewRow dataGridViewRow)
		{
			if (rowIndex < 0 || this.Count < rowIndex)
			{
				throw new ArgumentOutOfRangeException("rowIndex", SR.GetString("DataGridViewRowCollection_RowIndexOutOfRange"));
			}
			if (dataGridViewRow == null)
			{
				throw new ArgumentNullException("dataGridViewRow");
			}
			if (dataGridViewRow.DataGridView != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_RowAlreadyBelongsToDataGridView"));
			}
			if (this.DataGridView.NewRowIndex != -1 && rowIndex == this.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoInsertionAfterNewRow"));
			}
			if (this.DataGridView.Columns.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoColumns"));
			}
			if (dataGridViewRow.Cells.Count > this.DataGridView.Columns.Count)
			{
				throw new ArgumentException(SR.GetString("DataGridViewRowCollection_TooManyCells"), "dataGridViewRow");
			}
			if (dataGridViewRow.Selected)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_CannotAddOrInsertSelectedRow"));
			}
			this.InsertInternal(rowIndex, dataGridViewRow, false);
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x0009BA78 File Offset: 0x00099C78
		internal void InsertInternal(int rowIndex, DataGridViewRow dataGridViewRow, bool force)
		{
			Point newCurrentCell = new Point(-1, -1);
			if (force)
			{
				if (this.DataGridView.Columns.Count == 0)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoColumns"));
				}
				if (dataGridViewRow.Cells.Count > this.DataGridView.Columns.Count)
				{
					throw new ArgumentException(SR.GetString("DataGridViewRowCollection_TooManyCells"), "dataGridViewRow");
				}
			}
			this.DataGridView.CompleteCellsCollection(dataGridViewRow);
			this.DataGridView.OnInsertingRow(rowIndex, dataGridViewRow, dataGridViewRow.State, ref newCurrentCell, true, 1, force);
			int num = 0;
			foreach (object obj in dataGridViewRow.Cells)
			{
				DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
				dataGridViewCell.DataGridViewInternal = this.dataGridView;
				if (dataGridViewCell.ColumnIndex == -1)
				{
					dataGridViewCell.OwningColumnInternal = this.DataGridView.Columns[num];
				}
				num++;
			}
			if (dataGridViewRow.HasHeaderCell)
			{
				dataGridViewRow.HeaderCell.DataGridViewInternal = this.DataGridView;
				dataGridViewRow.HeaderCell.OwningRowInternal = dataGridViewRow;
			}
			this.SharedList.Insert(rowIndex, dataGridViewRow);
			this.rowStates.Insert(rowIndex, dataGridViewRow.State);
			dataGridViewRow.DataGridViewInternal = this.dataGridView;
			if (!this.RowIsSharable(rowIndex) || DataGridViewRowCollection.RowHasValueOrToolTipText(dataGridViewRow) || this.IsCollectionChangedListenedTo)
			{
				dataGridViewRow.IndexInternal = rowIndex;
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, dataGridViewRow), rowIndex, 1, false, true, false, newCurrentCell);
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x0009BC08 File Offset: 0x00099E08
		public virtual void InsertCopy(int indexSource, int indexDestination)
		{
			this.InsertCopies(indexSource, indexDestination, 1);
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x0009BC14 File Offset: 0x00099E14
		public virtual void InsertCopies(int indexSource, int indexDestination, int count)
		{
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			this.InsertCopiesPrivate(indexSource, indexDestination, count);
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x0009BC64 File Offset: 0x00099E64
		private void InsertCopiesPrivate(int indexSource, int indexDestination, int count)
		{
			if (indexSource < 0 || this.Count <= indexSource)
			{
				throw new ArgumentOutOfRangeException("indexSource", SR.GetString("DataGridViewRowCollection_IndexSourceOutOfRange"));
			}
			if (indexDestination < 0 || this.Count < indexDestination)
			{
				throw new ArgumentOutOfRangeException("indexDestination", SR.GetString("DataGridViewRowCollection_IndexDestinationOutOfRange"));
			}
			if (count <= 0)
			{
				throw new ArgumentOutOfRangeException("count", SR.GetString("DataGridViewRowCollection_CountOutOfRange"));
			}
			if (this.DataGridView.NewRowIndex != -1 && indexDestination == this.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoInsertionAfterNewRow"));
			}
			DataGridViewElementStates rowTemplateState = this.GetRowState(indexSource) & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Selected);
			this.InsertCopiesPrivate(this.SharedRow(indexSource), rowTemplateState, indexDestination, count);
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x0009BD10 File Offset: 0x00099F10
		private void InsertCopiesPrivate(DataGridViewRow rowTemplate, DataGridViewElementStates rowTemplateState, int indexDestination, int count)
		{
			Point newCurrentCell = new Point(-1, -1);
			if (rowTemplate.Index == -1)
			{
				if (count > 1)
				{
					this.DataGridView.OnInsertingRow(indexDestination, rowTemplate, rowTemplateState, ref newCurrentCell, true, count, false);
					for (int i = 0; i < count; i++)
					{
						this.SharedList.Insert(indexDestination + i, rowTemplate);
						this.rowStates.Insert(indexDestination + i, rowTemplateState);
					}
					this.DataGridView.OnInsertedRow_PreNotification(indexDestination, count);
					this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null), indexDestination, count, false, true, false, newCurrentCell);
					for (int j = 0; j < count; j++)
					{
						this.DataGridView.OnInsertedRow_PostNotification(indexDestination + j, newCurrentCell, j == count - 1);
					}
					return;
				}
				this.DataGridView.OnInsertingRow(indexDestination, rowTemplate, rowTemplateState, ref newCurrentCell, true, 1, false);
				this.SharedList.Insert(indexDestination, rowTemplate);
				this.rowStates.Insert(indexDestination, rowTemplateState);
				this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, this.SharedRow(indexDestination)), indexDestination, count, false, true, false, newCurrentCell);
				return;
			}
			else
			{
				this.InsertDuplicateRow(indexDestination, rowTemplate, true, ref newCurrentCell);
				if (count > 1)
				{
					this.DataGridView.OnInsertedRow_PreNotification(indexDestination, 1);
					if (this.RowIsSharable(indexDestination))
					{
						DataGridViewRow dataGridViewRow = this.SharedRow(indexDestination);
						this.DataGridView.OnInsertingRow(indexDestination + 1, dataGridViewRow, rowTemplateState, ref newCurrentCell, false, count - 1, false);
						for (int k = 1; k < count; k++)
						{
							this.SharedList.Insert(indexDestination + k, dataGridViewRow);
							this.rowStates.Insert(indexDestination + k, rowTemplateState);
						}
						this.DataGridView.OnInsertedRow_PreNotification(indexDestination + 1, count - 1);
						this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null), indexDestination, count, false, true, false, newCurrentCell);
					}
					else
					{
						this.UnshareRow(indexDestination);
						for (int l = 1; l < count; l++)
						{
							this.InsertDuplicateRow(indexDestination + l, rowTemplate, false, ref newCurrentCell);
							this.UnshareRow(indexDestination + l);
							this.DataGridView.OnInsertedRow_PreNotification(indexDestination + l, 1);
						}
						this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null), indexDestination, count, false, true, false, newCurrentCell);
					}
					for (int m = 0; m < count; m++)
					{
						this.DataGridView.OnInsertedRow_PostNotification(indexDestination + m, newCurrentCell, m == count - 1);
					}
					return;
				}
				if (this.IsCollectionChangedListenedTo)
				{
					this.UnshareRow(indexDestination);
				}
				this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, this.SharedRow(indexDestination)), indexDestination, 1, false, true, false, newCurrentCell);
				return;
			}
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x0009BF50 File Offset: 0x0009A150
		private void InsertDuplicateRow(int indexDestination, DataGridViewRow rowTemplate, bool firstInsertion, ref Point newCurrentCell)
		{
			DataGridViewRow dataGridViewRow = (DataGridViewRow)rowTemplate.Clone();
			dataGridViewRow.StateInternal = DataGridViewElementStates.None;
			dataGridViewRow.DataGridViewInternal = this.dataGridView;
			DataGridViewCellCollection cells = dataGridViewRow.Cells;
			int num = 0;
			foreach (object obj in cells)
			{
				DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
				dataGridViewCell.DataGridViewInternal = this.dataGridView;
				dataGridViewCell.OwningColumnInternal = this.DataGridView.Columns[num];
				num++;
			}
			DataGridViewElementStates dataGridViewElementStates = rowTemplate.State & ~(DataGridViewElementStates.Displayed | DataGridViewElementStates.Selected);
			if (dataGridViewRow.HasHeaderCell)
			{
				dataGridViewRow.HeaderCell.DataGridViewInternal = this.dataGridView;
				dataGridViewRow.HeaderCell.OwningRowInternal = dataGridViewRow;
			}
			this.DataGridView.OnInsertingRow(indexDestination, dataGridViewRow, dataGridViewElementStates, ref newCurrentCell, firstInsertion, 1, false);
			this.SharedList.Insert(indexDestination, dataGridViewRow);
			this.rowStates.Insert(indexDestination, dataGridViewElementStates);
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x0009C054 File Offset: 0x0009A254
		public virtual void InsertRange(int rowIndex, params DataGridViewRow[] dataGridViewRows)
		{
			if (dataGridViewRows == null)
			{
				throw new ArgumentNullException("dataGridViewRows");
			}
			if (dataGridViewRows.Length == 1)
			{
				this.Insert(rowIndex, dataGridViewRows[0]);
				return;
			}
			if (rowIndex < 0 || rowIndex > this.Count)
			{
				throw new ArgumentOutOfRangeException("rowIndex", SR.GetString("DataGridViewRowCollection_IndexDestinationOutOfRange"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			if (this.DataGridView.NewRowIndex != -1 && rowIndex == this.Count)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoInsertionAfterNewRow"));
			}
			if (this.DataGridView.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_AddUnboundRow"));
			}
			if (this.DataGridView.Columns.Count == 0)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_NoColumns"));
			}
			Point newCurrentCell = new Point(-1, -1);
			this.DataGridView.OnInsertingRows(rowIndex, dataGridViewRows, ref newCurrentCell);
			int num = rowIndex;
			foreach (DataGridViewRow dataGridViewRow in dataGridViewRows)
			{
				int num2 = 0;
				foreach (object obj in dataGridViewRow.Cells)
				{
					DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
					dataGridViewCell.DataGridViewInternal = this.dataGridView;
					if (dataGridViewCell.ColumnIndex == -1)
					{
						dataGridViewCell.OwningColumnInternal = this.DataGridView.Columns[num2];
					}
					num2++;
				}
				if (dataGridViewRow.HasHeaderCell)
				{
					dataGridViewRow.HeaderCell.DataGridViewInternal = this.DataGridView;
					dataGridViewRow.HeaderCell.OwningRowInternal = dataGridViewRow;
				}
				this.SharedList.Insert(num, dataGridViewRow);
				this.rowStates.Insert(num, dataGridViewRow.State);
				dataGridViewRow.IndexInternal = num;
				dataGridViewRow.DataGridViewInternal = this.dataGridView;
				num++;
			}
			this.DataGridView.OnInsertedRows_PreNotification(rowIndex, dataGridViewRows);
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Refresh, null), rowIndex, dataGridViewRows.Length, false, true, false, newCurrentCell);
			this.DataGridView.OnInsertedRows_PostNotification(dataGridViewRows, newCurrentCell);
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x0009C274 File Offset: 0x0009A474
		internal void InvalidateCachedRowCount(DataGridViewElementStates includeFilter)
		{
			if (includeFilter == DataGridViewElementStates.Visible)
			{
				this.InvalidateCachedRowCounts();
				return;
			}
			if (includeFilter == DataGridViewElementStates.Frozen)
			{
				this.rowCountsVisibleFrozen = -1;
				return;
			}
			if (includeFilter == DataGridViewElementStates.Selected)
			{
				this.rowCountsVisibleSelected = -1;
			}
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x0009C29C File Offset: 0x0009A49C
		internal void InvalidateCachedRowCounts()
		{
			this.rowCountsVisible = (this.rowCountsVisibleFrozen = (this.rowCountsVisibleSelected = -1));
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x0009C2C2 File Offset: 0x0009A4C2
		internal void InvalidateCachedRowsHeight(DataGridViewElementStates includeFilter)
		{
			if (includeFilter == DataGridViewElementStates.Visible)
			{
				this.InvalidateCachedRowsHeights();
				return;
			}
			if (includeFilter == DataGridViewElementStates.Frozen)
			{
				this.rowsHeightVisibleFrozen = -1;
			}
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x0009C2DC File Offset: 0x0009A4DC
		internal void InvalidateCachedRowsHeights()
		{
			this.rowsHeightVisible = (this.rowsHeightVisibleFrozen = -1);
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x0009C2F9 File Offset: 0x0009A4F9
		protected virtual void OnCollectionChanged(CollectionChangeEventArgs e)
		{
			if (this.onCollectionChanged != null)
			{
				this.onCollectionChanged(this, e);
			}
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x0009C310 File Offset: 0x0009A510
		private void OnCollectionChanged(CollectionChangeEventArgs e, int rowIndex, int rowCount)
		{
			Point newCurrentCell = new Point(-1, -1);
			DataGridViewRow dataGridViewRow = (DataGridViewRow)e.Element;
			int num = 0;
			if (dataGridViewRow != null && e.Action == CollectionChangeAction.Add)
			{
				num = this.SharedRow(rowIndex).Index;
			}
			this.OnCollectionChanged_PreNotification(e.Action, rowIndex, rowCount, ref dataGridViewRow, false);
			if (num == -1 && this.SharedRow(rowIndex).Index != -1)
			{
				e = new CollectionChangeEventArgs(e.Action, dataGridViewRow);
			}
			this.OnCollectionChanged(e);
			this.OnCollectionChanged_PostNotification(e.Action, rowIndex, rowCount, dataGridViewRow, false, false, false, newCurrentCell);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x0009C39C File Offset: 0x0009A59C
		private void OnCollectionChanged(CollectionChangeEventArgs e, int rowIndex, int rowCount, bool changeIsDeletion, bool changeIsInsertion, bool recreateNewRow, Point newCurrentCell)
		{
			DataGridViewRow dataGridViewRow = (DataGridViewRow)e.Element;
			int num = 0;
			if (dataGridViewRow != null && e.Action == CollectionChangeAction.Add)
			{
				num = this.SharedRow(rowIndex).Index;
			}
			this.OnCollectionChanged_PreNotification(e.Action, rowIndex, rowCount, ref dataGridViewRow, changeIsInsertion);
			if (num == -1 && this.SharedRow(rowIndex).Index != -1)
			{
				e = new CollectionChangeEventArgs(e.Action, dataGridViewRow);
			}
			this.OnCollectionChanged(e);
			this.OnCollectionChanged_PostNotification(e.Action, rowIndex, rowCount, dataGridViewRow, changeIsDeletion, changeIsInsertion, recreateNewRow, newCurrentCell);
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x0009C424 File Offset: 0x0009A624
		private void OnCollectionChanged_PreNotification(CollectionChangeAction cca, int rowIndex, int rowCount, ref DataGridViewRow dataGridViewRow, bool changeIsInsertion)
		{
			bool flag = false;
			bool computeVisibleRows = false;
			switch (cca)
			{
			case CollectionChangeAction.Add:
			{
				int num = 0;
				this.UpdateRowCaches(rowIndex, ref dataGridViewRow, true);
				if ((this.GetRowState(rowIndex) & DataGridViewElementStates.Visible) == DataGridViewElementStates.None)
				{
					flag = true;
					computeVisibleRows = changeIsInsertion;
				}
				else
				{
					int firstDisplayedRowIndex = this.DataGridView.FirstDisplayedRowIndex;
					if (firstDisplayedRowIndex != -1)
					{
						num = this.SharedRow(firstDisplayedRowIndex).GetHeight(firstDisplayedRowIndex);
					}
				}
				if (changeIsInsertion)
				{
					this.DataGridView.OnInsertedRow_PreNotification(rowIndex, 1);
					if (!flag)
					{
						if ((this.GetRowState(rowIndex) & DataGridViewElementStates.Frozen) != DataGridViewElementStates.None)
						{
							flag = (this.DataGridView.FirstDisplayedScrollingRowIndex == -1 && this.GetRowsHeightExceedLimit(DataGridViewElementStates.Visible, 0, rowIndex, this.DataGridView.LayoutInfo.Data.Height));
						}
						else if (this.DataGridView.FirstDisplayedScrollingRowIndex != -1 && rowIndex > this.DataGridView.FirstDisplayedScrollingRowIndex)
						{
							flag = (this.GetRowsHeightExceedLimit(DataGridViewElementStates.Visible, 0, rowIndex, this.DataGridView.LayoutInfo.Data.Height + this.DataGridView.VerticalScrollingOffset) && num <= this.DataGridView.LayoutInfo.Data.Height);
						}
					}
				}
				else
				{
					this.DataGridView.OnAddedRow_PreNotification(rowIndex);
					if (!flag)
					{
						int num2 = this.GetRowsHeight(DataGridViewElementStates.Visible) - this.DataGridView.VerticalScrollingOffset - dataGridViewRow.GetHeight(rowIndex);
						dataGridViewRow = this.SharedRow(rowIndex);
						flag = (this.DataGridView.LayoutInfo.Data.Height < num2 && num <= this.DataGridView.LayoutInfo.Data.Height);
					}
				}
				break;
			}
			case CollectionChangeAction.Remove:
			{
				DataGridViewElementStates rowState = this.GetRowState(rowIndex);
				bool flag2 = (rowState & DataGridViewElementStates.Visible) > DataGridViewElementStates.None;
				bool flag3 = (rowState & DataGridViewElementStates.Frozen) > DataGridViewElementStates.None;
				this.rowStates.RemoveAt(rowIndex);
				this.SharedList.RemoveAt(rowIndex);
				this.DataGridView.OnRemovedRow_PreNotification(rowIndex);
				if (flag2)
				{
					if (flag3)
					{
						flag = (this.DataGridView.FirstDisplayedScrollingRowIndex == -1 && this.GetRowsHeightExceedLimit(DataGridViewElementStates.Visible, 0, rowIndex, this.DataGridView.LayoutInfo.Data.Height + SystemInformation.HorizontalScrollBarHeight));
					}
					else if (this.DataGridView.FirstDisplayedScrollingRowIndex != -1 && rowIndex > this.DataGridView.FirstDisplayedScrollingRowIndex)
					{
						int num3 = 0;
						int firstDisplayedRowIndex2 = this.DataGridView.FirstDisplayedRowIndex;
						if (firstDisplayedRowIndex2 != -1)
						{
							num3 = this.SharedRow(firstDisplayedRowIndex2).GetHeight(firstDisplayedRowIndex2);
						}
						flag = (this.GetRowsHeightExceedLimit(DataGridViewElementStates.Visible, 0, rowIndex, this.DataGridView.LayoutInfo.Data.Height + this.DataGridView.VerticalScrollingOffset + SystemInformation.HorizontalScrollBarHeight) && num3 <= this.DataGridView.LayoutInfo.Data.Height);
					}
				}
				else
				{
					flag = true;
				}
				break;
			}
			case CollectionChangeAction.Refresh:
				this.InvalidateCachedRowCounts();
				this.InvalidateCachedRowsHeights();
				break;
			}
			this.DataGridView.ResetUIState(flag, computeVisibleRows);
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x0009C714 File Offset: 0x0009A914
		private void OnCollectionChanged_PostNotification(CollectionChangeAction cca, int rowIndex, int rowCount, DataGridViewRow dataGridViewRow, bool changeIsDeletion, bool changeIsInsertion, bool recreateNewRow, Point newCurrentCell)
		{
			if (changeIsDeletion)
			{
				this.DataGridView.OnRowsRemovedInternal(rowIndex, rowCount);
			}
			else
			{
				this.DataGridView.OnRowsAddedInternal(rowIndex, rowCount);
			}
			switch (cca)
			{
			case CollectionChangeAction.Add:
				if (changeIsInsertion)
				{
					this.DataGridView.OnInsertedRow_PostNotification(rowIndex, newCurrentCell, true);
				}
				else
				{
					this.DataGridView.OnAddedRow_PostNotification(rowIndex);
				}
				break;
			case CollectionChangeAction.Remove:
				this.DataGridView.OnRemovedRow_PostNotification(dataGridViewRow, newCurrentCell);
				break;
			case CollectionChangeAction.Refresh:
				if (changeIsDeletion)
				{
					this.DataGridView.OnClearedRows();
				}
				break;
			}
			this.DataGridView.OnRowCollectionChanged_PostNotification(recreateNewRow, newCurrentCell.X == -1, cca, dataGridViewRow, rowIndex);
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x0009C7B8 File Offset: 0x0009A9B8
		public virtual void Remove(DataGridViewRow dataGridViewRow)
		{
			if (dataGridViewRow == null)
			{
				throw new ArgumentNullException("dataGridViewRow");
			}
			if (dataGridViewRow.DataGridView != this.DataGridView)
			{
				throw new ArgumentException(SR.GetString("DataGridView_RowDoesNotBelongToDataGridView"), "dataGridViewRow");
			}
			if (dataGridViewRow.Index == -1)
			{
				throw new ArgumentException(SR.GetString("DataGridView_RowMustBeUnshared"), "dataGridViewRow");
			}
			this.RemoveAt(dataGridViewRow.Index);
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x0009C820 File Offset: 0x0009AA20
		public virtual void RemoveAt(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("DataGridViewRowCollection_RowIndexOutOfRange"));
			}
			if (this.DataGridView.NewRowIndex == index)
			{
				throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_CannotDeleteNewRow"));
			}
			if (this.DataGridView.NoDimensionChangeAllowed)
			{
				throw new InvalidOperationException(SR.GetString("DataGridView_ForbiddenOperationInEventHandler"));
			}
			if (this.DataGridView.DataSource == null)
			{
				this.RemoveAtInternal(index, false);
				return;
			}
			IBindingList bindingList = this.DataGridView.DataConnection.List as IBindingList;
			if (bindingList != null && bindingList.AllowRemove && bindingList.SupportsChangeNotification)
			{
				bindingList.RemoveAt(index);
				return;
			}
			throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_CantRemoveRowsWithWrongSource"));
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x0009C8E0 File Offset: 0x0009AAE0
		internal void RemoveAtInternal(int index, bool force)
		{
			DataGridViewRow dataGridViewRow = this.SharedRow(index);
			Point newCurrentCell = new Point(-1, -1);
			if (this.IsCollectionChangedListenedTo || dataGridViewRow.GetDisplayed(index))
			{
				dataGridViewRow = this[index];
			}
			dataGridViewRow = this.SharedRow(index);
			this.DataGridView.OnRemovingRow(index, out newCurrentCell, force);
			this.UpdateRowCaches(index, ref dataGridViewRow, false);
			if (dataGridViewRow.Index != -1)
			{
				this.rowStates[index] = dataGridViewRow.State;
				dataGridViewRow.DetachFromDataGridView();
			}
			this.OnCollectionChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, dataGridViewRow), index, 1, true, false, false, newCurrentCell);
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x0009C96C File Offset: 0x0009AB6C
		private static bool RowHasValueOrToolTipText(DataGridViewRow dataGridViewRow)
		{
			DataGridViewCellCollection cells = dataGridViewRow.Cells;
			foreach (object obj in cells)
			{
				DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
				if (dataGridViewCell.HasValue || dataGridViewCell.HasToolTipText)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x0009C9DC File Offset: 0x0009ABDC
		internal bool RowIsSharable(int index)
		{
			DataGridViewRow dataGridViewRow = this.SharedRow(index);
			if (dataGridViewRow.Index != -1)
			{
				return false;
			}
			DataGridViewCellCollection cells = dataGridViewRow.Cells;
			foreach (object obj in cells)
			{
				DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
				if ((dataGridViewCell.State & ~(dataGridViewCell.CellStateFromColumnRowStates(this.rowStates[index]) != DataGridViewElementStates.None)) != DataGridViewElementStates.None)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x0009CA6C File Offset: 0x0009AC6C
		internal void SetRowState(int rowIndex, DataGridViewElementStates state, bool value)
		{
			DataGridViewRow dataGridViewRow = this.SharedRow(rowIndex);
			if (dataGridViewRow.Index == -1)
			{
				if ((this.rowStates[rowIndex] & state) > DataGridViewElementStates.None != value)
				{
					if (state == DataGridViewElementStates.Frozen || state == DataGridViewElementStates.Visible || state == DataGridViewElementStates.ReadOnly)
					{
						dataGridViewRow.OnSharedStateChanging(rowIndex, state);
					}
					if (value)
					{
						this.rowStates[rowIndex] = (this.rowStates[rowIndex] | state);
					}
					else
					{
						this.rowStates[rowIndex] = (this.rowStates[rowIndex] & ~state);
					}
					dataGridViewRow.OnSharedStateChanged(rowIndex, state);
					return;
				}
			}
			else if (state <= DataGridViewElementStates.Resizable)
			{
				switch (state)
				{
				case DataGridViewElementStates.Displayed:
					dataGridViewRow.DisplayedInternal = value;
					return;
				case DataGridViewElementStates.Frozen:
					dataGridViewRow.Frozen = value;
					return;
				case DataGridViewElementStates.Displayed | DataGridViewElementStates.Frozen:
					break;
				case DataGridViewElementStates.ReadOnly:
					dataGridViewRow.ReadOnlyInternal = value;
					return;
				default:
					if (state != DataGridViewElementStates.Resizable)
					{
						return;
					}
					dataGridViewRow.Resizable = (value ? DataGridViewTriState.True : DataGridViewTriState.False);
					break;
				}
			}
			else
			{
				if (state == DataGridViewElementStates.Selected)
				{
					dataGridViewRow.SelectedInternal = value;
					return;
				}
				if (state != DataGridViewElementStates.Visible)
				{
					return;
				}
				dataGridViewRow.Visible = value;
				return;
			}
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x0009CB5A File Offset: 0x0009AD5A
		internal DataGridViewElementStates SharedRowState(int rowIndex)
		{
			return this.rowStates[rowIndex];
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x0009CB68 File Offset: 0x0009AD68
		internal void Sort(IComparer customComparer, bool ascending)
		{
			if (this.items.Count > 0)
			{
				DataGridViewRowCollection.RowComparer rowComparer = new DataGridViewRowCollection.RowComparer(this, customComparer, ascending);
				this.items.CustomSort(rowComparer);
			}
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x0009CB98 File Offset: 0x0009AD98
		internal void SwapSortedRows(int rowIndex1, int rowIndex2)
		{
			this.DataGridView.SwapSortedRows(rowIndex1, rowIndex2);
			DataGridViewRow dataGridViewRow = this.SharedRow(rowIndex1);
			DataGridViewRow dataGridViewRow2 = this.SharedRow(rowIndex2);
			if (dataGridViewRow.Index != -1)
			{
				dataGridViewRow.IndexInternal = rowIndex2;
			}
			if (dataGridViewRow2.Index != -1)
			{
				dataGridViewRow2.IndexInternal = rowIndex1;
			}
			if (this.DataGridView.VirtualMode)
			{
				int count = this.DataGridView.Columns.Count;
				for (int i = 0; i < count; i++)
				{
					DataGridViewCell dataGridViewCell = dataGridViewRow.Cells[i];
					DataGridViewCell dataGridViewCell2 = dataGridViewRow2.Cells[i];
					object valueInternal = dataGridViewCell.GetValueInternal(rowIndex1);
					object valueInternal2 = dataGridViewCell2.GetValueInternal(rowIndex2);
					dataGridViewCell.SetValueInternal(rowIndex1, valueInternal2);
					dataGridViewCell2.SetValueInternal(rowIndex2, valueInternal);
				}
			}
			object value = this.items[rowIndex1];
			this.items[rowIndex1] = this.items[rowIndex2];
			this.items[rowIndex2] = value;
			DataGridViewElementStates value2 = this.rowStates[rowIndex1];
			this.rowStates[rowIndex1] = this.rowStates[rowIndex2];
			this.rowStates[rowIndex2] = value2;
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x0009CCBE File Offset: 0x0009AEBE
		private void UnshareRow(int rowIndex)
		{
			this.SharedRow(rowIndex).IndexInternal = rowIndex;
			this.SharedRow(rowIndex).StateInternal = this.SharedRowState(rowIndex);
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x0009CCE0 File Offset: 0x0009AEE0
		private void UpdateRowCaches(int rowIndex, ref DataGridViewRow dataGridViewRow, bool adding)
		{
			if (this.rowCountsVisible != -1 || this.rowCountsVisibleFrozen != -1 || this.rowCountsVisibleSelected != -1 || this.rowsHeightVisible != -1 || this.rowsHeightVisibleFrozen != -1)
			{
				DataGridViewElementStates rowState = this.GetRowState(rowIndex);
				if ((rowState & DataGridViewElementStates.Visible) != DataGridViewElementStates.None)
				{
					int num = adding ? 1 : -1;
					int num2 = 0;
					if (this.rowsHeightVisible != -1 || (this.rowsHeightVisibleFrozen != -1 && (rowState & (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible)) == (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible)))
					{
						num2 = (adding ? dataGridViewRow.GetHeight(rowIndex) : (-dataGridViewRow.GetHeight(rowIndex)));
						dataGridViewRow = this.SharedRow(rowIndex);
					}
					if (this.rowCountsVisible != -1)
					{
						this.rowCountsVisible += num;
					}
					if (this.rowsHeightVisible != -1)
					{
						this.rowsHeightVisible += num2;
					}
					if ((rowState & (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible)) == (DataGridViewElementStates.Frozen | DataGridViewElementStates.Visible))
					{
						if (this.rowCountsVisibleFrozen != -1)
						{
							this.rowCountsVisibleFrozen += num;
						}
						if (this.rowsHeightVisibleFrozen != -1)
						{
							this.rowsHeightVisibleFrozen += num2;
						}
					}
					if ((rowState & (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible)) == (DataGridViewElementStates.Selected | DataGridViewElementStates.Visible) && this.rowCountsVisibleSelected != -1)
					{
						this.rowCountsVisibleSelected += num;
					}
				}
			}
		}

		// Token: 0x04000D71 RID: 3441
		private CollectionChangeEventHandler onCollectionChanged;

		// Token: 0x04000D72 RID: 3442
		private DataGridViewRowCollection.RowArrayList items;

		// Token: 0x04000D73 RID: 3443
		private List<DataGridViewElementStates> rowStates;

		// Token: 0x04000D74 RID: 3444
		private int rowCountsVisible;

		// Token: 0x04000D75 RID: 3445
		private int rowCountsVisibleFrozen;

		// Token: 0x04000D76 RID: 3446
		private int rowCountsVisibleSelected;

		// Token: 0x04000D77 RID: 3447
		private int rowsHeightVisible;

		// Token: 0x04000D78 RID: 3448
		private int rowsHeightVisibleFrozen;

		// Token: 0x04000D79 RID: 3449
		private DataGridView dataGridView;

		// Token: 0x020005BA RID: 1466
		private class RowArrayList : ArrayList
		{
			// Token: 0x060059CA RID: 22986 RVA: 0x0017A3FF File Offset: 0x001785FF
			public RowArrayList(DataGridViewRowCollection owner)
			{
				this.owner = owner;
			}

			// Token: 0x060059CB RID: 22987 RVA: 0x0017A40E File Offset: 0x0017860E
			public void CustomSort(DataGridViewRowCollection.RowComparer rowComparer)
			{
				this.rowComparer = rowComparer;
				this.CustomQuickSort(0, this.Count - 1);
			}

			// Token: 0x060059CC RID: 22988 RVA: 0x0017A428 File Offset: 0x00178628
			private void CustomQuickSort(int left, int right)
			{
				while (right - left >= 2)
				{
					int num = left + right >> 1;
					object obj = this.Pivot(left, num, right);
					int num2 = left + 1;
					int num3 = right - 1;
					do
					{
						if (num != num2)
						{
							if (this.rowComparer.CompareObjects(this.rowComparer.GetComparedObject(num2), obj, num2, num) < 0)
							{
								num2++;
								continue;
							}
						}
						while (num != num3 && this.rowComparer.CompareObjects(obj, this.rowComparer.GetComparedObject(num3), num, num3) < 0)
						{
							num3--;
						}
						if (num2 > num3)
						{
							break;
						}
						if (num2 < num3)
						{
							this.owner.SwapSortedRows(num2, num3);
							if (num2 == num)
							{
								num = num3;
							}
							else if (num3 == num)
							{
								num = num2;
							}
						}
						num2++;
						num3--;
					}
					while (num2 <= num3);
					if (num3 - left <= right - num2)
					{
						if (left < num3)
						{
							this.CustomQuickSort(left, num3);
						}
						left = num2;
					}
					else
					{
						if (num2 < right)
						{
							this.CustomQuickSort(num2, right);
						}
						right = num3;
					}
					if (left >= right)
					{
						return;
					}
				}
				if (right - left > 0 && this.rowComparer.CompareObjects(this.rowComparer.GetComparedObject(left), this.rowComparer.GetComparedObject(right), left, right) > 0)
				{
					this.owner.SwapSortedRows(left, right);
				}
			}

			// Token: 0x060059CD RID: 22989 RVA: 0x0017A53C File Offset: 0x0017873C
			private object Pivot(int left, int center, int right)
			{
				if (this.rowComparer.CompareObjects(this.rowComparer.GetComparedObject(left), this.rowComparer.GetComparedObject(center), left, center) > 0)
				{
					this.owner.SwapSortedRows(left, center);
				}
				if (this.rowComparer.CompareObjects(this.rowComparer.GetComparedObject(left), this.rowComparer.GetComparedObject(right), left, right) > 0)
				{
					this.owner.SwapSortedRows(left, right);
				}
				if (this.rowComparer.CompareObjects(this.rowComparer.GetComparedObject(center), this.rowComparer.GetComparedObject(right), center, right) > 0)
				{
					this.owner.SwapSortedRows(center, right);
				}
				return this.rowComparer.GetComparedObject(center);
			}

			// Token: 0x0400393F RID: 14655
			private DataGridViewRowCollection owner;

			// Token: 0x04003940 RID: 14656
			private DataGridViewRowCollection.RowComparer rowComparer;
		}

		// Token: 0x020005BB RID: 1467
		private class RowComparer
		{
			// Token: 0x060059CE RID: 22990 RVA: 0x0017A5F4 File Offset: 0x001787F4
			public RowComparer(DataGridViewRowCollection dataGridViewRows, IComparer customComparer, bool ascending)
			{
				this.dataGridView = dataGridViewRows.DataGridView;
				this.dataGridViewRows = dataGridViewRows;
				this.dataGridViewSortedColumn = this.dataGridView.SortedColumn;
				if (this.dataGridViewSortedColumn == null)
				{
					this.sortedColumnIndex = -1;
				}
				else
				{
					this.sortedColumnIndex = this.dataGridViewSortedColumn.Index;
				}
				this.customComparer = customComparer;
				this.ascending = ascending;
			}

			// Token: 0x060059CF RID: 22991 RVA: 0x0017A65C File Offset: 0x0017885C
			internal object GetComparedObject(int rowIndex)
			{
				if (this.dataGridView.NewRowIndex != -1 && rowIndex == this.dataGridView.NewRowIndex)
				{
					return DataGridViewRowCollection.RowComparer.max;
				}
				if (this.customComparer == null)
				{
					DataGridViewRow dataGridViewRow = this.dataGridViewRows.SharedRow(rowIndex);
					return dataGridViewRow.Cells[this.sortedColumnIndex].GetValueInternal(rowIndex);
				}
				return this.dataGridViewRows[rowIndex];
			}

			// Token: 0x060059D0 RID: 22992 RVA: 0x0017A6C4 File Offset: 0x001788C4
			internal int CompareObjects(object value1, object value2, int rowIndex1, int rowIndex2)
			{
				if (value1 is DataGridViewRowCollection.RowComparer.ComparedObjectMax)
				{
					return 1;
				}
				if (value2 is DataGridViewRowCollection.RowComparer.ComparedObjectMax)
				{
					return -1;
				}
				int num = 0;
				if (this.customComparer == null)
				{
					if (!this.dataGridView.OnSortCompare(this.dataGridViewSortedColumn, value1, value2, rowIndex1, rowIndex2, out num))
					{
						if (!(value1 is IComparable) && !(value2 is IComparable))
						{
							if (value1 == null)
							{
								if (value2 == null)
								{
									num = 0;
								}
								else
								{
									num = 1;
								}
							}
							else if (value2 == null)
							{
								num = -1;
							}
							else
							{
								num = Comparer.Default.Compare(value1.ToString(), value2.ToString());
							}
						}
						else
						{
							num = Comparer.Default.Compare(value1, value2);
						}
						if (num == 0)
						{
							if (this.ascending)
							{
								num = rowIndex1 - rowIndex2;
							}
							else
							{
								num = rowIndex2 - rowIndex1;
							}
						}
					}
				}
				else
				{
					num = this.customComparer.Compare(value1, value2);
				}
				if (this.ascending)
				{
					return num;
				}
				return -num;
			}

			// Token: 0x04003941 RID: 14657
			private DataGridView dataGridView;

			// Token: 0x04003942 RID: 14658
			private DataGridViewRowCollection dataGridViewRows;

			// Token: 0x04003943 RID: 14659
			private DataGridViewColumn dataGridViewSortedColumn;

			// Token: 0x04003944 RID: 14660
			private int sortedColumnIndex;

			// Token: 0x04003945 RID: 14661
			private IComparer customComparer;

			// Token: 0x04003946 RID: 14662
			private bool ascending;

			// Token: 0x04003947 RID: 14663
			private static DataGridViewRowCollection.RowComparer.ComparedObjectMax max = new DataGridViewRowCollection.RowComparer.ComparedObjectMax();

			// Token: 0x0200088E RID: 2190
			private class ComparedObjectMax
			{
			}
		}

		// Token: 0x020005BC RID: 1468
		private class UnsharingRowEnumerator : IEnumerator
		{
			// Token: 0x060059D2 RID: 22994 RVA: 0x0017A793 File Offset: 0x00178993
			public UnsharingRowEnumerator(DataGridViewRowCollection owner)
			{
				this.owner = owner;
				this.current = -1;
			}

			// Token: 0x060059D3 RID: 22995 RVA: 0x0017A7A9 File Offset: 0x001789A9
			bool IEnumerator.MoveNext()
			{
				if (this.current < this.owner.Count - 1)
				{
					this.current++;
					return true;
				}
				this.current = this.owner.Count;
				return false;
			}

			// Token: 0x060059D4 RID: 22996 RVA: 0x0017A7E2 File Offset: 0x001789E2
			void IEnumerator.Reset()
			{
				this.current = -1;
			}

			// Token: 0x170015BE RID: 5566
			// (get) Token: 0x060059D5 RID: 22997 RVA: 0x0017A7EC File Offset: 0x001789EC
			object IEnumerator.Current
			{
				get
				{
					if (this.current == -1)
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_EnumNotStarted"));
					}
					if (this.current == this.owner.Count)
					{
						throw new InvalidOperationException(SR.GetString("DataGridViewRowCollection_EnumFinished"));
					}
					return this.owner[this.current];
				}
			}

			// Token: 0x04003948 RID: 14664
			private DataGridViewRowCollection owner;

			// Token: 0x04003949 RID: 14665
			private int current;
		}
	}
}
