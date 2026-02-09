using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000422 RID: 1058
	public class GridViewRowCollection : ICollection, IEnumerable
	{
		// Token: 0x060033A0 RID: 13216 RVA: 0x000A8EE6 File Offset: 0x000A70E6
		public GridViewRowCollection(ArrayList rows)
		{
			this._rows = rows;
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x060033A1 RID: 13217 RVA: 0x000A8EF5 File Offset: 0x000A70F5
		public int Count
		{
			get
			{
				return this._rows.Count;
			}
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x060033A2 RID: 13218 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x060033A3 RID: 13219 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x060033A4 RID: 13220 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000EF7 RID: 3831
		public GridViewRow this[int index]
		{
			get
			{
				return (GridViewRow)this._rows[index];
			}
		}

		// Token: 0x060033A6 RID: 13222 RVA: 0x00095C0D File Offset: 0x00093E0D
		public void CopyTo(GridViewRow[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x060033A7 RID: 13223 RVA: 0x000A8F18 File Offset: 0x000A7118
		void ICollection.CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x000A8F48 File Offset: 0x000A7148
		public IEnumerator GetEnumerator()
		{
			return this._rows.GetEnumerator();
		}

		// Token: 0x0400216F RID: 8559
		private ArrayList _rows;
	}
}
