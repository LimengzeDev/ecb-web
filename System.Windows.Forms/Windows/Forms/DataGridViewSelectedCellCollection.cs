using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000207 RID: 519
	[ListBindable(false)]
	public class DataGridViewSelectedCellCollection : BaseCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x06001F89 RID: 8073 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		int IList.Add(object value)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.Clear()
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x0009EFBA File Offset: 0x0009D1BA
		bool IList.Contains(object value)
		{
			return this.items.Contains(value);
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x0009EFC8 File Offset: 0x0009D1C8
		int IList.IndexOf(object value)
		{
			return this.items.IndexOf(value);
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.Remove(object value)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001F90 RID: 8080 RVA: 0x0000E244 File Offset: 0x0000C444
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001F91 RID: 8081 RVA: 0x0000E244 File Offset: 0x0000C444
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700077F RID: 1919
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

		// Token: 0x06001F94 RID: 8084 RVA: 0x0009EFE4 File Offset: 0x0009D1E4
		void ICollection.CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001F95 RID: 8085 RVA: 0x0009EFF3 File Offset: 0x0009D1F3
		int ICollection.Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001F96 RID: 8086 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001F97 RID: 8087 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x0009F000 File Offset: 0x0009D200
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x0009F00D File Offset: 0x0009D20D
		internal DataGridViewSelectedCellCollection()
		{
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001F9A RID: 8090 RVA: 0x0009F020 File Offset: 0x0009D220
		protected override ArrayList List
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x17000784 RID: 1924
		public DataGridViewCell this[int index]
		{
			get
			{
				return (DataGridViewCell)this.items[index];
			}
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x0009F03B File Offset: 0x0009D23B
		internal int Add(DataGridViewCell dataGridViewCell)
		{
			return this.items.Add(dataGridViewCell);
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x0009F04C File Offset: 0x0009D24C
		internal void AddCellLinkedList(DataGridViewCellLinkedList dataGridViewCells)
		{
			foreach (object obj in ((IEnumerable)dataGridViewCells))
			{
				DataGridViewCell value = (DataGridViewCell)obj;
				this.items.Add(value);
			}
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Clear()
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x0009F0A8 File Offset: 0x0009D2A8
		public bool Contains(DataGridViewCell dataGridViewCell)
		{
			return this.items.IndexOf(dataGridViewCell) != -1;
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x0009EFE4 File Offset: 0x0009D1E4
		public void CopyTo(DataGridViewCell[] array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x0009EFA9 File Offset: 0x0009D1A9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Insert(int index, DataGridViewCell dataGridViewCell)
		{
			throw new NotSupportedException(SR.GetString("DataGridView_ReadOnlyCollection"));
		}

		// Token: 0x04000DB1 RID: 3505
		private ArrayList items = new ArrayList();
	}
}
