using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000208 RID: 520
	[ListBindable(false)]
	public class DataGridViewSelectedColumnCollection : BaseCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x06001FA2 RID: 8098 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		int IList.Add(object value)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.Clear()
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x0009F0BC File Offset: 0x0009D2BC
		bool IList.Contains(object value)
		{
			return this.items.Contains(value);
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x0009F0CA File Offset: 0x0009D2CA
		int IList.IndexOf(object value)
		{
			return this.items.IndexOf(value);
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.Remove(object value)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001FA9 RID: 8105 RVA: 0x0000E244 File Offset: 0x0000C444
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001FAA RID: 8106 RVA: 0x0000E244 File Offset: 0x0000C444
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000787 RID: 1927
		object IList.this[int index]
		{
			get
			{
				return this.items[index];
			}
			set
			{
				throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
			}
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x0009F0E6 File Offset: 0x0009D2E6
		void ICollection.CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001FAE RID: 8110 RVA: 0x0009F0F5 File Offset: 0x0009D2F5
		int ICollection.Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001FAF RID: 8111 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x0009F102 File Offset: 0x0009D302
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x0009F10F File Offset: 0x0009D30F
		internal DataGridViewSelectedColumnCollection()
		{
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x0009F122 File Offset: 0x0009D322
		protected override ArrayList List
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x1700078C RID: 1932
		public DataGridViewColumn this[int index]
		{
			get
			{
				return (DataGridViewColumn)this.items[index];
			}
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x0009F13D File Offset: 0x0009D33D
		internal int Add(DataGridViewColumn dataGridViewColumn)
		{
			return this.items.Add(dataGridViewColumn);
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Clear()
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x0009F14B File Offset: 0x0009D34B
		public bool Contains(DataGridViewColumn dataGridViewColumn)
		{
			return this.items.IndexOf(dataGridViewColumn) != -1;
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x0009F0E6 File Offset: 0x0009D2E6
		public void CopyTo(DataGridViewColumn[] array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Insert(int index, DataGridViewColumn dataGridViewColumn)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x04000DB2 RID: 3506
		private ArrayList items = new ArrayList();
	}
}
