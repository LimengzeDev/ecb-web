using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x02000220 RID: 544
	internal class SingleObjectCollection : ICollection, IEnumerable
	{
		// Token: 0x06001A1E RID: 6686 RVA: 0x00051C20 File Offset: 0x0004FE20
		public SingleObjectCollection(object o)
		{
			this._object = o;
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x00051C2F File Offset: 0x0004FE2F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SingleObjectCollection.SingleObjectEnumerator(this._object);
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001A20 RID: 6688 RVA: 0x000098C3 File Offset: 0x00007AC3
		public int Count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001A21 RID: 6689 RVA: 0x000098C3 File Offset: 0x00007AC3
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001A22 RID: 6690 RVA: 0x00004441 File Offset: 0x00002641
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x00051C3C File Offset: 0x0004FE3C
		public void CopyTo(Array array, int index)
		{
			array.SetValue(this._object, index);
		}

		// Token: 0x04001814 RID: 6164
		private object _object;

		// Token: 0x0200094D RID: 2381
		private class SingleObjectEnumerator : IEnumerator
		{
			// Token: 0x0600699A RID: 27034 RVA: 0x00177658 File Offset: 0x00175858
			public SingleObjectEnumerator(object o)
			{
				this._object = o;
			}

			// Token: 0x17001D22 RID: 7458
			// (get) Token: 0x0600699B RID: 27035 RVA: 0x00177667 File Offset: 0x00175867
			public object Current
			{
				get
				{
					return this._object;
				}
			}

			// Token: 0x0600699C RID: 27036 RVA: 0x0017766F File Offset: 0x0017586F
			public bool MoveNext()
			{
				if (!this.done)
				{
					this.done = true;
					return true;
				}
				return false;
			}

			// Token: 0x0600699D RID: 27037 RVA: 0x00177683 File Offset: 0x00175883
			public void Reset()
			{
				this.done = false;
			}

			// Token: 0x040037CF RID: 14287
			private object _object;

			// Token: 0x040037D0 RID: 14288
			private bool done;
		}
	}
}
