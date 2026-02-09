using System;
using System.Collections;

namespace System.Data
{
	// Token: 0x020000C2 RID: 194
	public sealed class DataRowCollection : InternalDataCollectionBase
	{
		// Token: 0x06000B57 RID: 2903 RVA: 0x0006421C File Offset: 0x0006361C
		internal DataRowCollection(DataTable table)
		{
			this.table = table;
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x00064244 File Offset: 0x00063644
		public override int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x1700019F RID: 415
		public DataRow this[int index]
		{
			get
			{
				return this.list[index];
			}
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x00064278 File Offset: 0x00063678
		public void Add(DataRow row)
		{
			this.table.AddRow(row, -1);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00064294 File Offset: 0x00063694
		public void InsertAt(DataRow row, int pos)
		{
			if (pos < 0)
			{
				throw ExceptionBuilder.RowInsertOutOfRange(pos);
			}
			if (pos >= this.list.Count)
			{
				this.table.AddRow(row, -1);
				return;
			}
			this.table.InsertRow(row, -1, pos);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x000642D8 File Offset: 0x000636D8
		internal void DiffInsertAt(DataRow row, int pos)
		{
			if (pos < 0 || pos == this.list.Count)
			{
				this.table.AddRow(row, (pos > -1) ? (pos + 1) : -1);
				return;
			}
			if (this.table.NestedParentRelations.Length == 0)
			{
				this.table.InsertRow(row, pos + 1, (pos > this.list.Count) ? -1 : pos);
				return;
			}
			if (pos >= this.list.Count)
			{
				while (pos > this.list.Count)
				{
					this.list.Add(null);
					this.nullInList++;
				}
				this.table.AddRow(row, pos + 1);
				return;
			}
			if (this.list[pos] != null)
			{
				throw ExceptionBuilder.RowInsertTwice(pos, this.table.TableName);
			}
			this.list.RemoveAt(pos);
			this.nullInList--;
			this.table.InsertRow(row, pos + 1, pos);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x000643D4 File Offset: 0x000637D4
		public int IndexOf(DataRow row)
		{
			if (row == null || row.Table != this.table || (row.RBTreeNodeId == 0 && row.RowState == DataRowState.Detached))
			{
				return -1;
			}
			return this.list.IndexOf(row.RBTreeNodeId, row);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00064418 File Offset: 0x00063818
		internal DataRow AddWithColumnEvents(params object[] values)
		{
			DataRow dataRow = this.table.NewRow(-1);
			dataRow.ItemArray = values;
			this.table.AddRow(dataRow, -1);
			return dataRow;
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00064448 File Offset: 0x00063848
		public DataRow Add(params object[] values)
		{
			int record = this.table.NewRecordFromArray(values);
			DataRow dataRow = this.table.NewRow(record);
			this.table.AddRow(dataRow, -1);
			return dataRow;
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00064480 File Offset: 0x00063880
		internal void ArrayAdd(DataRow row)
		{
			row.RBTreeNodeId = this.list.Add(row);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x000644A0 File Offset: 0x000638A0
		internal void ArrayInsert(DataRow row, int pos)
		{
			row.RBTreeNodeId = this.list.Insert(pos, row);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x000644C0 File Offset: 0x000638C0
		internal void ArrayClear()
		{
			this.list.Clear();
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x000644D8 File Offset: 0x000638D8
		internal void ArrayRemove(DataRow row)
		{
			if (row.RBTreeNodeId == 0)
			{
				throw ExceptionBuilder.InternalRBTreeError(RBTreeError.AttachedNodeWithZerorbTreeNodeId);
			}
			this.list.RBDelete(row.RBTreeNodeId);
			row.RBTreeNodeId = 0;
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x00064510 File Offset: 0x00063910
		public DataRow Find(object key)
		{
			return this.table.FindByPrimaryKey(key);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0006452C File Offset: 0x0006392C
		public DataRow Find(object[] keys)
		{
			return this.table.FindByPrimaryKey(keys);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00064548 File Offset: 0x00063948
		public void Clear()
		{
			this.table.Clear(false);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00064564 File Offset: 0x00063964
		public bool Contains(object key)
		{
			return this.table.FindByPrimaryKey(key) != null;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x00064580 File Offset: 0x00063980
		public bool Contains(object[] keys)
		{
			return this.table.FindByPrimaryKey(keys) != null;
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0006459C File Offset: 0x0006399C
		public override void CopyTo(Array ar, int index)
		{
			this.list.CopyTo(ar, index);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x000645B8 File Offset: 0x000639B8
		public void CopyTo(DataRow[] array, int index)
		{
			this.list.CopyTo(array, index);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x000645D4 File Offset: 0x000639D4
		public override IEnumerator GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x000645EC File Offset: 0x000639EC
		public void Remove(DataRow row)
		{
			if (row == null || row.Table != this.table || -1L == row.rowID)
			{
				throw ExceptionBuilder.RowOutOfRange();
			}
			if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Detached)
			{
				row.Delete();
			}
			if (row.RowState != DataRowState.Detached)
			{
				row.AcceptChanges();
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00064644 File Offset: 0x00063A44
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x04000365 RID: 869
		private readonly DataTable table;

		// Token: 0x04000366 RID: 870
		private readonly DataRowCollection.DataRowTree list = new DataRowCollection.DataRowTree();

		// Token: 0x04000367 RID: 871
		internal int nullInList;

		// Token: 0x02000349 RID: 841
		private sealed class DataRowTree : RBTree<DataRow>
		{
			// Token: 0x06003401 RID: 13313 RVA: 0x00141068 File Offset: 0x00140468
			internal DataRowTree() : base(TreeAccessMethod.INDEX_ONLY)
			{
			}

			// Token: 0x06003402 RID: 13314 RVA: 0x0014107C File Offset: 0x0014047C
			protected override int CompareNode(DataRow record1, DataRow record2)
			{
				throw ExceptionBuilder.InternalRBTreeError(RBTreeError.CompareNodeInDataRowTree);
			}

			// Token: 0x06003403 RID: 13315 RVA: 0x00141090 File Offset: 0x00140490
			protected override int CompareSateliteTreeNode(DataRow record1, DataRow record2)
			{
				throw ExceptionBuilder.InternalRBTreeError(RBTreeError.CompareSateliteTreeNodeInDataRowTree);
			}
		}
	}
}
