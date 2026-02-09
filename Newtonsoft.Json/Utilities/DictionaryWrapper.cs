using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000CB RID: 203
	internal class DictionaryWrapper<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IWrappedDictionary, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06000973 RID: 2419 RVA: 0x00022C6A File Offset: 0x00020E6A
		public DictionaryWrapper(IDictionary dictionary)
		{
			ValidationUtils.ArgumentNotNull(dictionary, "dictionary");
			this._dictionary = dictionary;
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00022C84 File Offset: 0x00020E84
		public DictionaryWrapper(IDictionary<TKey, TValue> dictionary)
		{
			ValidationUtils.ArgumentNotNull(dictionary, "dictionary");
			this._genericDictionary = dictionary;
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00022C9E File Offset: 0x00020E9E
		public void Add(TKey key, TValue value)
		{
			if (this._dictionary != null)
			{
				this._dictionary.Add(key, value);
				return;
			}
			this._genericDictionary.Add(key, value);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00022CCD File Offset: 0x00020ECD
		public bool ContainsKey(TKey key)
		{
			if (this._dictionary != null)
			{
				return this._dictionary.Contains(key);
			}
			return this._genericDictionary.ContainsKey(key);
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x00022CF5 File Offset: 0x00020EF5
		public ICollection<TKey> Keys
		{
			get
			{
				if (this._dictionary != null)
				{
					return this._dictionary.Keys.Cast<TKey>().ToList<TKey>();
				}
				return this._genericDictionary.Keys;
			}
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00022D20 File Offset: 0x00020F20
		public bool Remove(TKey key)
		{
			if (this._dictionary == null)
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

		// Token: 0x06000979 RID: 2425 RVA: 0x00022D60 File Offset: 0x00020F60
		public bool TryGetValue(TKey key, out TValue value)
		{
			if (this._dictionary == null)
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

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x00022DBC File Offset: 0x00020FBC
		public ICollection<TValue> Values
		{
			get
			{
				if (this._dictionary != null)
				{
					return this._dictionary.Values.Cast<TValue>().ToList<TValue>();
				}
				return this._genericDictionary.Values;
			}
		}

		// Token: 0x170001E6 RID: 486
		public TValue this[TKey key]
		{
			get
			{
				if (this._dictionary != null)
				{
					return (TValue)((object)this._dictionary[key]);
				}
				return this._genericDictionary[key];
			}
			set
			{
				if (this._dictionary != null)
				{
					this._dictionary[key] = value;
					return;
				}
				this._genericDictionary[key] = value;
			}
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00022E43 File Offset: 0x00021043
		public void Add(KeyValuePair<TKey, TValue> item)
		{
			if (this._dictionary != null)
			{
				((IList)this._dictionary).Add(item);
				return;
			}
			this._genericDictionary.Add(item);
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00022E71 File Offset: 0x00021071
		public void Clear()
		{
			if (this._dictionary != null)
			{
				this._dictionary.Clear();
				return;
			}
			this._genericDictionary.Clear();
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00022E92 File Offset: 0x00021092
		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			if (this._dictionary != null)
			{
				return ((IList)this._dictionary).Contains(item);
			}
			return this._genericDictionary.Contains(item);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00022EC0 File Offset: 0x000210C0
		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			if (this._dictionary != null)
			{
				using (IDictionaryEnumerator enumerator = this._dictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						array[arrayIndex++] = new KeyValuePair<TKey, TValue>((TKey)((object)dictionaryEntry.Key), (TValue)((object)dictionaryEntry.Value));
					}
					return;
				}
			}
			this._genericDictionary.CopyTo(array, arrayIndex);
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x00022F58 File Offset: 0x00021158
		public int Count
		{
			get
			{
				if (this._dictionary != null)
				{
					return this._dictionary.Count;
				}
				return this._genericDictionary.Count;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x00022F79 File Offset: 0x00021179
		public bool IsReadOnly
		{
			get
			{
				if (this._dictionary != null)
				{
					return this._dictionary.IsReadOnly;
				}
				return this._genericDictionary.IsReadOnly;
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00022F9C File Offset: 0x0002119C
		public bool Remove(KeyValuePair<TKey, TValue> item)
		{
			if (this._dictionary == null)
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

		// Token: 0x06000984 RID: 2436 RVA: 0x00023040 File Offset: 0x00021240
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			if (this._dictionary != null)
			{
				return (from DictionaryEntry de in this._dictionary
				select new KeyValuePair<TKey, TValue>((TKey)((object)de.Key), (TValue)((object)de.Value))).GetEnumerator();
			}
			return this._genericDictionary.GetEnumerator();
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00023093 File Offset: 0x00021293
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0002309B File Offset: 0x0002129B
		void IDictionary.Add(object key, object value)
		{
			if (this._dictionary != null)
			{
				this._dictionary.Add(key, value);
				return;
			}
			this._genericDictionary.Add((TKey)((object)key), (TValue)((object)value));
		}

		// Token: 0x170001E9 RID: 489
		object IDictionary.this[object key]
		{
			get
			{
				if (this._dictionary != null)
				{
					return this._dictionary[key];
				}
				return this._genericDictionary[(TKey)((object)key)];
			}
			set
			{
				if (this._dictionary != null)
				{
					this._dictionary[key] = value;
					return;
				}
				this._genericDictionary[(TKey)((object)key)] = (TValue)((object)value);
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00023126 File Offset: 0x00021326
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			if (this._dictionary != null)
			{
				return this._dictionary.GetEnumerator();
			}
			return new DictionaryWrapper<TKey, TValue>.DictionaryEnumerator<TKey, TValue>(this._genericDictionary.GetEnumerator());
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00023151 File Offset: 0x00021351
		bool IDictionary.Contains(object key)
		{
			if (this._genericDictionary != null)
			{
				return this._genericDictionary.ContainsKey((TKey)((object)key));
			}
			return this._dictionary.Contains(key);
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x00023179 File Offset: 0x00021379
		bool IDictionary.IsFixedSize
		{
			get
			{
				return this._genericDictionary == null && this._dictionary.IsFixedSize;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x00023190 File Offset: 0x00021390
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

		// Token: 0x0600098D RID: 2445 RVA: 0x000231B6 File Offset: 0x000213B6
		public void Remove(object key)
		{
			if (this._dictionary != null)
			{
				this._dictionary.Remove(key);
				return;
			}
			this._genericDictionary.Remove((TKey)((object)key));
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x000231DF File Offset: 0x000213DF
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

		// Token: 0x0600098F RID: 2447 RVA: 0x00023205 File Offset: 0x00021405
		void ICollection.CopyTo(Array array, int index)
		{
			if (this._dictionary != null)
			{
				this._dictionary.CopyTo(array, index);
				return;
			}
			this._genericDictionary.CopyTo((KeyValuePair<TKey, TValue>[])array, index);
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0002322F File Offset: 0x0002142F
		bool ICollection.IsSynchronized
		{
			get
			{
				return this._dictionary != null && this._dictionary.IsSynchronized;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x00023246 File Offset: 0x00021446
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

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x00023268 File Offset: 0x00021468
		public object UnderlyingDictionary
		{
			get
			{
				if (this._dictionary != null)
				{
					return this._dictionary;
				}
				return this._genericDictionary;
			}
		}

		// Token: 0x04000308 RID: 776
		private readonly IDictionary _dictionary;

		// Token: 0x04000309 RID: 777
		private readonly IDictionary<TKey, TValue> _genericDictionary;

		// Token: 0x0400030A RID: 778
		private object _syncRoot;

		// Token: 0x020000CC RID: 204
		private struct DictionaryEnumerator<TEnumeratorKey, TEnumeratorValue> : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06000994 RID: 2452 RVA: 0x0002327F File Offset: 0x0002147F
			public DictionaryEnumerator(IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> e)
			{
				ValidationUtils.ArgumentNotNull(e, "e");
				this._e = e;
			}

			// Token: 0x170001F0 RID: 496
			// (get) Token: 0x06000995 RID: 2453 RVA: 0x00023293 File Offset: 0x00021493
			public DictionaryEntry Entry
			{
				get
				{
					return (DictionaryEntry)this.Current;
				}
			}

			// Token: 0x170001F1 RID: 497
			// (get) Token: 0x06000996 RID: 2454 RVA: 0x000232A0 File Offset: 0x000214A0
			public object Key
			{
				get
				{
					return this.Entry.Key;
				}
			}

			// Token: 0x170001F2 RID: 498
			// (get) Token: 0x06000997 RID: 2455 RVA: 0x000232BC File Offset: 0x000214BC
			public object Value
			{
				get
				{
					return this.Entry.Value;
				}
			}

			// Token: 0x170001F3 RID: 499
			// (get) Token: 0x06000998 RID: 2456 RVA: 0x000232D8 File Offset: 0x000214D8
			public object Current
			{
				get
				{
					KeyValuePair<TEnumeratorKey, TEnumeratorValue> keyValuePair = this._e.Current;
					object key = keyValuePair.Key;
					KeyValuePair<TEnumeratorKey, TEnumeratorValue> keyValuePair2 = this._e.Current;
					return new DictionaryEntry(key, keyValuePair2.Value);
				}
			}

			// Token: 0x06000999 RID: 2457 RVA: 0x0002331F File Offset: 0x0002151F
			public bool MoveNext()
			{
				return this._e.MoveNext();
			}

			// Token: 0x0600099A RID: 2458 RVA: 0x0002332C File Offset: 0x0002152C
			public void Reset()
			{
				this._e.Reset();
			}

			// Token: 0x0400030C RID: 780
			private readonly IEnumerator<KeyValuePair<TEnumeratorKey, TEnumeratorValue>> _e;
		}
	}
}
