using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003E7 RID: 999
	public class DetailsViewRowCollection : ICollection, IEnumerable
	{
		// Token: 0x0600305E RID: 12382 RVA: 0x0009E469 File Offset: 0x0009C669
		public DetailsViewRowCollection(ArrayList rows)
		{
			this._rows = rows;
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x0600305F RID: 12383 RVA: 0x0009E478 File Offset: 0x0009C678
		public int Count
		{
			get
			{
				return this._rows.Count;
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06003060 RID: 12384 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06003061 RID: 12385 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06003062 RID: 12386 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000DF1 RID: 3569
		public DetailsViewRow this[int index]
		{
			get
			{
				return (DetailsViewRow)this._rows[index];
			}
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x00095C0D File Offset: 0x00093E0D
		public void CopyTo(DetailsViewRow[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x06003065 RID: 12389 RVA: 0x0009E498 File Offset: 0x0009C698
		void ICollection.CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06003066 RID: 12390 RVA: 0x0009E4C8 File Offset: 0x0009C6C8
		public IEnumerator GetEnumerator()
		{
			return this._rows.GetEnumerator();
		}

		// Token: 0x04002085 RID: 8325
		private ArrayList _rows;
	}
}
