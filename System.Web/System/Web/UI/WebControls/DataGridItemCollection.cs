using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003BF RID: 959
	public class DataGridItemCollection : ICollection, IEnumerable
	{
		// Token: 0x06002E63 RID: 11875 RVA: 0x00098083 File Offset: 0x00096283
		public DataGridItemCollection(ArrayList items)
		{
			this.items = items;
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06002E64 RID: 11876 RVA: 0x00098092 File Offset: 0x00096292
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06002E65 RID: 11877 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06002E66 RID: 11878 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D3F RID: 3391
		public DataGridItem this[int index]
		{
			get
			{
				return (DataGridItem)this.items[index];
			}
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x000980B4 File Offset: 0x000962B4
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x000980E4 File Offset: 0x000962E4
		public IEnumerator GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x04001FED RID: 8173
		private ArrayList items;
	}
}
