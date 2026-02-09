using System;
using System.Threading;

namespace System.Collections.Specialized
{
	// Token: 0x020003AC RID: 940
	[Serializable]
	public class ListDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x0600230C RID: 8972 RVA: 0x000A630F File Offset: 0x000A450F
		public ListDictionary()
		{
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x000A6317 File Offset: 0x000A4517
		public ListDictionary(IComparer comparer)
		{
			this.comparer = comparer;
		}

		// Token: 0x170008DD RID: 2269
		public object this[object key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key", SR.GetString("ArgumentNull_Key"));
				}
				ListDictionary.DictionaryNode next = this.head;
				if (this.comparer == null)
				{
					while (next != null)
					{
						object key2 = next.key;
						if (key2 != null && key2.Equals(key))
						{
							return next.value;
						}
						next = next.next;
					}
				}
				else
				{
					while (next != null)
					{
						object key3 = next.key;
						if (key3 != null && this.comparer.Compare(key3, key) == 0)
						{
							return next.value;
						}
						next = next.next;
					}
				}
				return null;
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key", SR.GetString("ArgumentNull_Key"));
				}
				this.version++;
				ListDictionary.DictionaryNode dictionaryNode = null;
				ListDictionary.DictionaryNode next;
				for (next = this.head; next != null; next = next.next)
				{
					object key2 = next.key;
					if ((this.comparer == null) ? key2.Equals(key) : (this.comparer.Compare(key2, key) == 0))
					{
						break;
					}
					dictionaryNode = next;
				}
				if (next != null)
				{
					next.value = value;
					return;
				}
				ListDictionary.DictionaryNode dictionaryNode2 = new ListDictionary.DictionaryNode();
				dictionaryNode2.key = key;
				dictionaryNode2.value = value;
				if (dictionaryNode != null)
				{
					dictionaryNode.next = dictionaryNode2;
				}
				else
				{
					this.head = dictionaryNode2;
				}
				this.count++;
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06002310 RID: 8976 RVA: 0x000A6464 File Offset: 0x000A4664
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06002311 RID: 8977 RVA: 0x000A646C File Offset: 0x000A466C
		public ICollection Keys
		{
			get
			{
				return new ListDictionary.NodeKeyValueCollection(this, true);
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06002312 RID: 8978 RVA: 0x000A6475 File Offset: 0x000A4675
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06002313 RID: 8979 RVA: 0x000A6478 File Offset: 0x000A4678
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06002314 RID: 8980 RVA: 0x000A647B File Offset: 0x000A467B
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06002315 RID: 8981 RVA: 0x000A647E File Offset: 0x000A467E
		public object SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06002316 RID: 8982 RVA: 0x000A64A0 File Offset: 0x000A46A0
		public ICollection Values
		{
			get
			{
				return new ListDictionary.NodeKeyValueCollection(this, false);
			}
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x000A64AC File Offset: 0x000A46AC
		public void Add(object key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key", SR.GetString("ArgumentNull_Key"));
			}
			this.version++;
			ListDictionary.DictionaryNode dictionaryNode = null;
			for (ListDictionary.DictionaryNode next = this.head; next != null; next = next.next)
			{
				object key2 = next.key;
				if ((this.comparer == null) ? key2.Equals(key) : (this.comparer.Compare(key2, key) == 0))
				{
					throw new ArgumentException(SR.GetString("Argument_AddingDuplicate"));
				}
				dictionaryNode = next;
			}
			ListDictionary.DictionaryNode dictionaryNode2 = new ListDictionary.DictionaryNode();
			dictionaryNode2.key = key;
			dictionaryNode2.value = value;
			if (dictionaryNode != null)
			{
				dictionaryNode.next = dictionaryNode2;
			}
			else
			{
				this.head = dictionaryNode2;
			}
			this.count++;
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x000A6565 File Offset: 0x000A4765
		public void Clear()
		{
			this.count = 0;
			this.head = null;
			this.version++;
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x000A6584 File Offset: 0x000A4784
		public bool Contains(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key", SR.GetString("ArgumentNull_Key"));
			}
			for (ListDictionary.DictionaryNode next = this.head; next != null; next = next.next)
			{
				object key2 = next.key;
				if ((this.comparer == null) ? key2.Equals(key) : (this.comparer.Compare(key2, key) == 0))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x000A65EC File Offset: 0x000A47EC
		public void CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (array.Length - index < this.count)
			{
				throw new ArgumentException(SR.GetString("Arg_InsufficientSpace"));
			}
			for (ListDictionary.DictionaryNode next = this.head; next != null; next = next.next)
			{
				array.SetValue(new DictionaryEntry(next.key, next.value), index);
				index++;
			}
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x000A6675 File Offset: 0x000A4875
		public IDictionaryEnumerator GetEnumerator()
		{
			return new ListDictionary.NodeEnumerator(this);
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x000A667D File Offset: 0x000A487D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new ListDictionary.NodeEnumerator(this);
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x000A6688 File Offset: 0x000A4888
		public void Remove(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key", SR.GetString("ArgumentNull_Key"));
			}
			this.version++;
			ListDictionary.DictionaryNode dictionaryNode = null;
			ListDictionary.DictionaryNode next;
			for (next = this.head; next != null; next = next.next)
			{
				object key2 = next.key;
				if ((this.comparer == null) ? key2.Equals(key) : (this.comparer.Compare(key2, key) == 0))
				{
					break;
				}
				dictionaryNode = next;
			}
			if (next == null)
			{
				return;
			}
			if (next == this.head)
			{
				this.head = next.next;
			}
			else
			{
				dictionaryNode.next = next.next;
			}
			this.count--;
		}

		// Token: 0x04001FA0 RID: 8096
		private ListDictionary.DictionaryNode head;

		// Token: 0x04001FA1 RID: 8097
		private int version;

		// Token: 0x04001FA2 RID: 8098
		private int count;

		// Token: 0x04001FA3 RID: 8099
		private IComparer comparer;

		// Token: 0x04001FA4 RID: 8100
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x020007E6 RID: 2022
		private class NodeEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x060043C7 RID: 17351 RVA: 0x0011CC8F File Offset: 0x0011AE8F
			public NodeEnumerator(ListDictionary list)
			{
				this.list = list;
				this.version = list.version;
				this.start = true;
				this.current = null;
			}

			// Token: 0x17000F51 RID: 3921
			// (get) Token: 0x060043C8 RID: 17352 RVA: 0x0011CCB8 File Offset: 0x0011AEB8
			public object Current
			{
				get
				{
					return this.Entry;
				}
			}

			// Token: 0x17000F52 RID: 3922
			// (get) Token: 0x060043C9 RID: 17353 RVA: 0x0011CCC5 File Offset: 0x0011AEC5
			public DictionaryEntry Entry
			{
				get
				{
					if (this.current == null)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumOpCantHappen"));
					}
					return new DictionaryEntry(this.current.key, this.current.value);
				}
			}

			// Token: 0x17000F53 RID: 3923
			// (get) Token: 0x060043CA RID: 17354 RVA: 0x0011CCFA File Offset: 0x0011AEFA
			public object Key
			{
				get
				{
					if (this.current == null)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumOpCantHappen"));
					}
					return this.current.key;
				}
			}

			// Token: 0x17000F54 RID: 3924
			// (get) Token: 0x060043CB RID: 17355 RVA: 0x0011CD1F File Offset: 0x0011AF1F
			public object Value
			{
				get
				{
					if (this.current == null)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumOpCantHappen"));
					}
					return this.current.value;
				}
			}

			// Token: 0x060043CC RID: 17356 RVA: 0x0011CD44 File Offset: 0x0011AF44
			public bool MoveNext()
			{
				if (this.version != this.list.version)
				{
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
				}
				if (this.start)
				{
					this.current = this.list.head;
					this.start = false;
				}
				else if (this.current != null)
				{
					this.current = this.current.next;
				}
				return this.current != null;
			}

			// Token: 0x060043CD RID: 17357 RVA: 0x0011CDB8 File Offset: 0x0011AFB8
			public void Reset()
			{
				if (this.version != this.list.version)
				{
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
				}
				this.start = true;
				this.current = null;
			}

			// Token: 0x040034D7 RID: 13527
			private ListDictionary list;

			// Token: 0x040034D8 RID: 13528
			private ListDictionary.DictionaryNode current;

			// Token: 0x040034D9 RID: 13529
			private int version;

			// Token: 0x040034DA RID: 13530
			private bool start;
		}

		// Token: 0x020007E7 RID: 2023
		private class NodeKeyValueCollection : ICollection, IEnumerable
		{
			// Token: 0x060043CE RID: 17358 RVA: 0x0011CDEB File Offset: 0x0011AFEB
			public NodeKeyValueCollection(ListDictionary list, bool isKeys)
			{
				this.list = list;
				this.isKeys = isKeys;
			}

			// Token: 0x060043CF RID: 17359 RVA: 0x0011CE04 File Offset: 0x0011B004
			void ICollection.CopyTo(Array array, int index)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("ArgumentOutOfRange_NeedNonNegNum"));
				}
				for (ListDictionary.DictionaryNode dictionaryNode = this.list.head; dictionaryNode != null; dictionaryNode = dictionaryNode.next)
				{
					array.SetValue(this.isKeys ? dictionaryNode.key : dictionaryNode.value, index);
					index++;
				}
			}

			// Token: 0x17000F55 RID: 3925
			// (get) Token: 0x060043D0 RID: 17360 RVA: 0x0011CE74 File Offset: 0x0011B074
			int ICollection.Count
			{
				get
				{
					int num = 0;
					for (ListDictionary.DictionaryNode dictionaryNode = this.list.head; dictionaryNode != null; dictionaryNode = dictionaryNode.next)
					{
						num++;
					}
					return num;
				}
			}

			// Token: 0x17000F56 RID: 3926
			// (get) Token: 0x060043D1 RID: 17361 RVA: 0x0011CEA0 File Offset: 0x0011B0A0
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000F57 RID: 3927
			// (get) Token: 0x060043D2 RID: 17362 RVA: 0x0011CEA3 File Offset: 0x0011B0A3
			object ICollection.SyncRoot
			{
				get
				{
					return this.list.SyncRoot;
				}
			}

			// Token: 0x060043D3 RID: 17363 RVA: 0x0011CEB0 File Offset: 0x0011B0B0
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new ListDictionary.NodeKeyValueCollection.NodeKeyValueEnumerator(this.list, this.isKeys);
			}

			// Token: 0x040034DB RID: 13531
			private ListDictionary list;

			// Token: 0x040034DC RID: 13532
			private bool isKeys;

			// Token: 0x02000921 RID: 2337
			private class NodeKeyValueEnumerator : IEnumerator
			{
				// Token: 0x0600464F RID: 17999 RVA: 0x001256F1 File Offset: 0x001238F1
				public NodeKeyValueEnumerator(ListDictionary list, bool isKeys)
				{
					this.list = list;
					this.isKeys = isKeys;
					this.version = list.version;
					this.start = true;
					this.current = null;
				}

				// Token: 0x17000FDB RID: 4059
				// (get) Token: 0x06004650 RID: 18000 RVA: 0x00125721 File Offset: 0x00123921
				public object Current
				{
					get
					{
						if (this.current == null)
						{
							throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumOpCantHappen"));
						}
						if (!this.isKeys)
						{
							return this.current.value;
						}
						return this.current.key;
					}
				}

				// Token: 0x06004651 RID: 18001 RVA: 0x0012575C File Offset: 0x0012395C
				public bool MoveNext()
				{
					if (this.version != this.list.version)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
					}
					if (this.start)
					{
						this.current = this.list.head;
						this.start = false;
					}
					else if (this.current != null)
					{
						this.current = this.current.next;
					}
					return this.current != null;
				}

				// Token: 0x06004652 RID: 18002 RVA: 0x001257D0 File Offset: 0x001239D0
				public void Reset()
				{
					if (this.version != this.list.version)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
					}
					this.start = true;
					this.current = null;
				}

				// Token: 0x04003D9D RID: 15773
				private ListDictionary list;

				// Token: 0x04003D9E RID: 15774
				private ListDictionary.DictionaryNode current;

				// Token: 0x04003D9F RID: 15775
				private int version;

				// Token: 0x04003DA0 RID: 15776
				private bool isKeys;

				// Token: 0x04003DA1 RID: 15777
				private bool start;
			}
		}

		// Token: 0x020007E8 RID: 2024
		[Serializable]
		private class DictionaryNode
		{
			// Token: 0x040034DD RID: 13533
			public object key;

			// Token: 0x040034DE RID: 13534
			public object value;

			// Token: 0x040034DF RID: 13535
			public ListDictionary.DictionaryNode next;
		}
	}
}
