using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200007A RID: 122
	internal class DictionaryWrapper<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IWrappedDictionary, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060005CB RID: 1483 RVA: 0x0001792C File Offset: 0x00015B2C
		public DictionaryWrapper(IDictionary dictionary)
		{
			ValidationUtils.ArgumentNotNull(dictionary, "dictionary");
			this._dictionary = dictionary;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00017948 File Offset: 0x00015B48
		public DictionaryWrapper(IDictionary<TKey, TValue> dictionary)
		{
			ValidationUtils.ArgumentNotNull(dictionary, "dictionary");
			this._genericDictionary = dictionary;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00017964 File Offset: 0x00015B64
		public void Add(TKey key, TValue value)
		{
			if (this._genericDictionary != null)
			{
				this._genericDictionary.Add(key, value);
				return;
			}
			this._dictionary.Add(key, value);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00017998 File Offset: 0x00015B98
		public bool ContainsKey(TKey key)
		{
			if (this._genericDictionary != null)
			{
				return this._genericDictionary.ContainsKey(key);
			}
			return this._dictionary.Contains(key);
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x000179C4 File Offset: 0x00015BC4
		public ICollection<TKey> Keys
		{
			get
			{
				if (this._genericDictionary != null)
				{
					return this._genericDictionary.Keys;
				}
				return this._dictionary.Keys.Cast<TKey>().ToList<TKey>();
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x000179F4 File Offset: 0x00015BF4
		public bool Remove(TKey key)
		{
			if (this._genericDictionary != null)
			{
				return this._genericDictionary.Remove(key);
			}
			if (this._dictionary.Contains(key))
			{
				this._dictionary.Remove(key);
				return true;
			}
			return false;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00017A48 File Offset: 0x00015C48
		public bool TryGetValue(TKey key, out TValue value)
		{
			if (this._genericDictionary != null)
			{
				return this._genericDictionary.TryGetValue(key, out value);
			}
			if (!this._dictionary.Contains(key))
			{
				value = default(TValue);
				return false;
			}
			value = (TValue)((object)this._dictionary[key]);
			return true;
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00017AB0 File Offset: 0x00015CB0
		public ICollection<TValue> Values
		{
			get
			{
				if (this._genericDictionary != null)
				{
					return this._genericDictionary.Values;
				}
				return this._dictionary.Values.Cast<TValue>().ToList<TValue>();
			}
		}

		// Token: 0x17000110 RID: 272
		public TValue this[TKey key]
		{
			get
			{
				if (this._genericDictionary != null)
				{
					return this._genericDictionary[key];
				}
				return (TValue)((object)this._dictionary[key]);
			}
			set
			{
				if (this._genericDictionary != null)
				{
					this._genericDictionary[key] = value;
					return;
				}
				this._dictionary[key] = value;
			}
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00017B44 File Offset: 0x00015D44
		public void Add(KeyValuePair<TKey, TValue> item)
		{
			if (this._genericDictionary != null)
			{
				this._genericDictionary.Add(item);
				return;
			}
			((IList)this._dictionary).Add(item);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00017B78 File Offset: 0x00015D78
		public void Clear()
		{
			if (this._genericDictionary != null)
			{
				this._genericDictionary.Clear();
				return;
			}
			this._dictionary.Clear();
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00017B9C File Offset: 0x00015D9C
		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			if (this._genericDictionary != null)
			{
				return this._genericDictionary.Contains(item);
			}
			return ((IList)this._dictionary).Contains(item);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00017BCC File Offset: 0x00015DCC
		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			if (this._genericDictionary != null)
			{
				this._genericDictionary.CopyTo(array, arrayIndex);
				return;
			}
			foreach (object obj in this._dictionary)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				array[arrayIndex++] = new KeyValuePair<TKey, TValue>((TKey)((object)dictionaryEntry.Key), (TValue)((object)dictionaryEntry.Value));
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00017C70 File Offset: 0x00015E70
		public int Count
		{
			get
			{
				if (this._genericDictionary != null)
				{
					return this._genericDictionary.Count;
				}
				return this._dictionary.Count;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00017C94 File Offset: 0x00015E94
		public bool IsReadOnly
		{
			get
			{
				if (this._genericDictionary != null)
				{
					return this._genericDictionary.IsReadOnly;
				}
				return this._dictionary.IsReadOnly;
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00017CB8 File Offset: 0x00015EB8
		public bool Remove(KeyValuePair<TKey, TValue> item)
		{
			if (this._genericDictionary != null)
			{
				return this._genericDictionary.Remove(item);
			}
			if (!this._dictionary.Contains(item.Key))
			{
				return true;
			}
			object objA = this._dictionary[item.Key];
			if (object.Equals(objA, item.Value))
			{
				this._dictionary.Remove(item.Key);
				return true;
			}
			return false;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00017D48 File Offset: 0x00015F48
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			if (this._genericDictionary != null)
			{
				return this._genericDictionary.GetEnumerator();
			}
			return (from DictionaryEntry de in this._dictionary
			select new KeyValuePair<TKey, TValue>((TKey)((object)de.Key), (TValue)((object)de.Value))).GetEnumerator();
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00017DA8 File Offset: 0x00015FA8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00017DB0 File Offset: 0x00015FB0
		void IDictionary.Add(object key, object value)
		{
			if (this._genericDictionary != null)
			{
				this._genericDictionary.Add((TKey)((object)key), (TValue)((object)value));
				return;
			}
			this._dictionary.Add(key, value);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00017DE4 File Offset: 0x00015FE4
		bool IDictionary.Contains(object key)
		{
			if (this._genericDictionary != null)
			{
				return this._genericDictionary.ContainsKey((TKey)((object)key));
			}
			return this._dictionary.Contains(key);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00017E10 File Offset: 0x00016010
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			if (this._genericDictionary != null)
			{
				return new DictionaryWrapper<TKey, TValue>.DictionaryEnumerator(this._genericDictionary.GetEnumerator());
			}
			return this._dictionary.GetEnumerator();
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00017E40 File Offset: 0x00016040
		bool IDictionary.IsFixedSize
		{
			get
			{
				return this._genericDictionary == null && this._dictionary.IsFixedSize;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00017E5C File Offset: 0x0001605C
		ICollection IDictionary.Keys
		{
			get
			{
				if (this._genericDictionary != null)
				{
					return this._genericDictionary.Keys.ToList<TKey>();
				}
				return this._dictionary.Keys;
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00017E88 File Offset: 0x00016088
		public void Remove(object key)
		{
			if (this._genericDictionary != null)
			{
				this._genericDictionary.Remove((TKey)((object)key));
				return;
			}
			this._dictionary.Remove(key);
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00017EB4 File Offset: 0x000160B4
		ICollection IDictionary.Values
		{
			get
			{
				if (this._genericDictionary != null)
				{
					return this._genericDictionary.Values.ToList<TValue>();
				}
				return this._dictionary.Values;
			}
		}

		// Token: 0x17000116 RID: 278
		object IDictionary.this[object key]
		{
			get
			{
				if (this._genericDictionary != null)
				{
					return this._genericDictionary[(TKey)((object)key)];
				}
				return this._dictionary[key];
			}
			set
			{
				if (this._genericDictionary != null)
				{
					this._genericDictionary[(TKey)((object)key)] = (TValue)((object)value);
					return;
				}
				this._dictionary[key] = value;
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00017F44 File Offset: 0x00016144
		void ICollection.CopyTo(Array array, int index)
		{
			if (this._genericDictionary != null)
			{
				this._genericDictionary.CopyTo((KeyValuePair<TKey, TValue>[])array, index);
				return;
			}
			this._dictionary.CopyTo(array, index);
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00017F74 File Offset: 0x00016174
		bool ICollection.IsSynchronized
		{
			get
			{
				return this._genericDictionary == null && this._dictionary.IsSynchronized;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00017F90 File Offset: 0x00016190
		object ICollection.SyncRoot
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

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00017FB8 File Offset: 0x000161B8
		public object UnderlyingDictionary
		{
			get
			{
				if (this._genericDictionary != null)
				{
					return this._genericDictionary;
				}
				return this._dictionary;
			}
		}

		// Token: 0x040001D2 RID: 466
		private readonly IDictionary _dictionary;

		// Token: 0x040001D3 RID: 467
		private readonly IDictionary<TKey, TValue> _genericDictionary;

		// Token: 0x040001D4 RID: 468
		private object _syncRoot;

		// Token: 0x020000BE RID: 190
		private struct DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x0600081F RID: 2079 RVA: 0x0001FCE0 File Offset: 0x0001DEE0
			public DictionaryEnumerator(IEnumerator e)
			{
				ValidationUtils.ArgumentNotNull(e, "e");
				this._e = e;
			}

			// Token: 0x1700014B RID: 331
			// (get) Token: 0x06000820 RID: 2080 RVA: 0x0001FCF4 File Offset: 0x0001DEF4
			public DictionaryEntry Entry
			{
				get
				{
					return (DictionaryEntry)this.Current;
				}
			}

			// Token: 0x1700014C RID: 332
			// (get) Token: 0x06000821 RID: 2081 RVA: 0x0001FD04 File Offset: 0x0001DF04
			public object Key
			{
				get
				{
					return this.Entry.Key;
				}
			}

			// Token: 0x1700014D RID: 333
			// (get) Token: 0x06000822 RID: 2082 RVA: 0x0001FD24 File Offset: 0x0001DF24
			public object Value
			{
				get
				{
					return this.Entry.Value;
				}
			}

			// Token: 0x1700014E RID: 334
			// (get) Token: 0x06000823 RID: 2083 RVA: 0x0001FD44 File Offset: 0x0001DF44
			public object Current
			{
				get
				{
					return this._e.Current;
				}
			}

			// Token: 0x06000824 RID: 2084 RVA: 0x0001FD54 File Offset: 0x0001DF54
			public bool MoveNext()
			{
				return this._e.MoveNext();
			}

			// Token: 0x06000825 RID: 2085 RVA: 0x0001FD64 File Offset: 0x0001DF64
			public void Reset()
			{
				this._e.Reset();
			}

			// Token: 0x040002A1 RID: 673
			private IEnumerator _e;
		}
	}
}
