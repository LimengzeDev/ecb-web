using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000209 RID: 521
	[ListBindable(false)]
	public class DataGridViewSelectedRowCollection : BaseCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x06001FBA RID: 8122 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		int IList.Add(object value)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.Clear()
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x0009F15F File Offset: 0x0009D35F
		bool IList.Contains(object value)
		{
			return this.items.Contains(value);
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x0009F16D File Offset: 0x0009D36D
		int IList.IndexOf(object value)
		{
			return this.items.IndexOf(value);
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.Remove(object value)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001FC1 RID: 8129 RVA: 0x0000E244 File Offset: 0x0000C444
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001FC2 RID: 8130 RVA: 0x0000E244 File Offset: 0x0000C444
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700078F RID: 1935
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

		// Token: 0x06001FC5 RID: 8133 RVA: 0x0009F189 File Offset: 0x0009D389
		void ICollection.CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x0009F198 File Offset: 0x0009D398
		int ICollection.Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x0009F1A5 File Offset: 0x0009D3A5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x0009F1B2 File Offset: 0x0009D3B2
		internal DataGridViewSelectedRowCollection()
		{
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x0009F1C5 File Offset: 0x0009D3C5
		protected override ArrayList List
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x17000794 RID: 1940
		public DataGridViewRow this[int index]
		{
			get
			{
				return (DataGridViewRow)this.items[index];
			}
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x0009F1E0 File Offset: 0x0009D3E0
		internal int Add(DataGridViewRow dataGridViewRow)
		{
			return this.items.Add(dataGridViewRow);
		}

		// Token: 0x06001FCE RID: 8142 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Clear()
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x0009F1EE File Offset: 0x0009D3EE
		public bool Contains(DataGridViewRow dataGridViewRow)
		{
			return this.items.IndexOf(dataGridViewRow) != -1;
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x0009F189 File Offset: 0x0009D389
		public void CopyTo(DataGridViewRow[] array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Insert(int index, DataGridViewRow dataGridViewRow)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x04000DB3 RID: 3507
		private ArrayList items = new ArrayList();
	}
}
