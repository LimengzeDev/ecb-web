using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003CF RID: 975
	public sealed class DataListItemCollection : ICollection, IEnumerable
	{
		// Token: 0x06002F27 RID: 12071 RVA: 0x0009A142 File Offset: 0x00098342
		public DataListItemCollection(ArrayList items)
		{
			this.items = items;
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06002F28 RID: 12072 RVA: 0x0009A151 File Offset: 0x00098351
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06002F29 RID: 12073 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06002F2A RID: 12074 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06002F2B RID: 12075 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D8B RID: 3467
		public DataListItem this[int index]
		{
			get
			{
				return (DataListItem)this.items[index];
			}
		}

		// Token: 0x06002F2D RID: 12077 RVA: 0x0009A174 File Offset: 0x00098374
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06002F2E RID: 12078 RVA: 0x0009A1A4 File Offset: 0x000983A4
		public IEnumerator GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x04002025 RID: 8229
		private ArrayList items;
	}
}
