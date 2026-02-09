using System;
using System.Collections;

namespace System.Data.Odbc
{
	// Token: 0x0200029C RID: 668
	[Serializable]
	public sealed class OdbcErrorCollection : ICollection, IEnumerable
	{
		// Token: 0x060028DD RID: 10461 RVA: 0x00111D88 File Offset: 0x00111188
		internal OdbcErrorCollection()
		{
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060028DE RID: 10462 RVA: 0x00111DA8 File Offset: 0x001111A8
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060028DF RID: 10463 RVA: 0x00111DB8 File Offset: 0x001111B8
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x060028E0 RID: 10464 RVA: 0x00111DC8 File Offset: 0x001111C8
		public int Count
		{
			get
			{
				return this._items.Count;
			}
		}

		// Token: 0x170006A9 RID: 1705
		public OdbcError this[int i]
		{
			get
			{
				return (OdbcError)this._items[i];
			}
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x00111E00 File Offset: 0x00111200
		internal void Add(OdbcError error)
		{
			this._items.Add(error);
		}

		// Token: 0x060028E3 RID: 10467 RVA: 0x00111E1C File Offset: 0x0011121C
		public void CopyTo(Array array, int i)
		{
			this._items.CopyTo(array, i);
		}

		// Token: 0x060028E4 RID: 10468 RVA: 0x00111E38 File Offset: 0x00111238
		public void CopyTo(OdbcError[] array, int i)
		{
			this._items.CopyTo(array, i);
		}

		// Token: 0x060028E5 RID: 10469 RVA: 0x00111E54 File Offset: 0x00111254
		public IEnumerator GetEnumerator()
		{
			return this._items.GetEnumerator();
		}

		// Token: 0x060028E6 RID: 10470 RVA: 0x00111E6C File Offset: 0x0011126C
		internal void SetSource(string Source)
		{
			foreach (object obj in this._items)
			{
				((OdbcError)obj).SetSource(Source);
			}
		}

		// Token: 0x04001A9E RID: 6814
		private ArrayList _items = new ArrayList();
	}
}
