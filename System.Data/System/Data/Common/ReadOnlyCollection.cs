using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Data.Common
{
	// Token: 0x020002E9 RID: 745
	[Serializable]
	internal sealed class ReadOnlyCollection<T> : ICollection, IEnumerable, ICollection<T>, IEnumerable<T>
	{
		// Token: 0x06002F37 RID: 12087 RVA: 0x0012B9BC File Offset: 0x0012ADBC
		internal ReadOnlyCollection(T[] items)
		{
			this._items = items;
		}

		// Token: 0x06002F38 RID: 12088 RVA: 0x0012B9D8 File Offset: 0x0012ADD8
		public void CopyTo(T[] array, int arrayIndex)
		{
			Array.Copy(this._items, 0, array, arrayIndex, this._items.Length);
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x0012B9FC File Offset: 0x0012ADFC
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
			Array.Copy(this._items, 0, array, arrayIndex, this._items.Length);
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x0012BA20 File Offset: 0x0012AE20
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return new ReadOnlyCollection<T>.Enumerator<T>(this._items);
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x0012BA40 File Offset: 0x0012AE40
		public IEnumerator GetEnumerator()
		{
			return new ReadOnlyCollection<T>.Enumerator<T>(this._items);
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002F3C RID: 12092 RVA: 0x0012BA60 File Offset: 0x0012AE60
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002F3D RID: 12093 RVA: 0x0012BA70 File Offset: 0x0012AE70
		object ICollection.SyncRoot
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002F3E RID: 12094 RVA: 0x0012BA84 File Offset: 0x0012AE84
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x0012BA94 File Offset: 0x0012AE94
		void ICollection<!0>.Add(T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x0012BAA8 File Offset: 0x0012AEA8
		void ICollection<!0>.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x0012BABC File Offset: 0x0012AEBC
		bool ICollection<!0>.Contains(T value)
		{
			return Array.IndexOf<T>(this._items, value) >= 0;
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x0012BADC File Offset: 0x0012AEDC
		bool ICollection<!0>.Remove(T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002F43 RID: 12099 RVA: 0x0012BAF0 File Offset: 0x0012AEF0
		public int Count
		{
			get
			{
				return this._items.Length;
			}
		}

		// Token: 0x04001CDB RID: 7387
		private T[] _items;

		// Token: 0x02000440 RID: 1088
		[Serializable]
		internal struct Enumerator<K> : IEnumerator<K>, IDisposable, IEnumerator
		{
			// Token: 0x0600363D RID: 13885 RVA: 0x0014A900 File Offset: 0x00149D00
			internal Enumerator(K[] items)
			{
				this._items = items;
				this._index = -1;
			}

			// Token: 0x0600363E RID: 13886 RVA: 0x0014A91C File Offset: 0x00149D1C
			public void Dispose()
			{
			}

			// Token: 0x0600363F RID: 13887 RVA: 0x0014A92C File Offset: 0x00149D2C
			public bool MoveNext()
			{
				int num = this._index + 1;
				this._index = num;
				return num < this._items.Length;
			}

			// Token: 0x17000877 RID: 2167
			// (get) Token: 0x06003640 RID: 13888 RVA: 0x0014A954 File Offset: 0x00149D54
			public K Current
			{
				get
				{
					return this._items[this._index];
				}
			}

			// Token: 0x17000878 RID: 2168
			// (get) Token: 0x06003641 RID: 13889 RVA: 0x0014A974 File Offset: 0x00149D74
			object IEnumerator.Current
			{
				get
				{
					return this._items[this._index];
				}
			}

			// Token: 0x06003642 RID: 13890 RVA: 0x0014A998 File Offset: 0x00149D98
			void IEnumerator.Reset()
			{
				this._index = -1;
			}

			// Token: 0x04002347 RID: 9031
			private K[] _items;

			// Token: 0x04002348 RID: 9032
			private int _index;
		}
	}
}
