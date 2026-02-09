using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003C6 RID: 966
	[DebuggerTypeProxy(typeof(System_DictionaryDebugView<, >))]
	[DebuggerDisplay("Count = {Count}")]
	[__DynamicallyInvokable]
	[Serializable]
	public class SortedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<!0, !1>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
	{
		// Token: 0x060024A0 RID: 9376 RVA: 0x000AAD6C File Offset: 0x000A8F6C
		[__DynamicallyInvokable]
		public SortedDictionary() : this(null)
		{
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x000AAD75 File Offset: 0x000A8F75
		[__DynamicallyInvokable]
		public SortedDictionary(IDictionary<TKey, TValue> dictionary) : this(dictionary, null)
		{
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x000AAD80 File Offset: 0x000A8F80
		[__DynamicallyInvokable]
		public SortedDictionary(IDictionary<TKey, TValue> dictionary, IComparer<TKey> comparer)
		{
			if (dictionary == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.dictionary);
			}
			this._set = new TreeSet<KeyValuePair<TKey, TValue>>(new SortedDictionary<TKey, TValue>.KeyValuePairComparer(comparer));
			foreach (KeyValuePair<TKey, TValue> item in dictionary)
			{
				this._set.Add(item);
			}
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x000AADF0 File Offset: 0x000A8FF0
		[__DynamicallyInvokable]
		public SortedDictionary(IComparer<TKey> comparer)
		{
			this._set = new TreeSet<KeyValuePair<TKey, TValue>>(new SortedDictionary<TKey, TValue>.KeyValuePairComparer(comparer));
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x000AAE09 File Offset: 0x000A9009
		[__DynamicallyInvokable]
		void ICollection<KeyValuePair<!0, !1>>.Add(KeyValuePair<TKey, TValue> keyValuePair)
		{
			this._set.Add(keyValuePair);
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x000AAE18 File Offset: 0x000A9018
		[__DynamicallyInvokable]
		bool ICollection<KeyValuePair<!0, !1>>.Contains(KeyValuePair<TKey, TValue> keyValuePair)
		{
			SortedSet<KeyValuePair<TKey, TValue>>.Node node = this._set.FindNode(keyValuePair);
			if (node == null)
			{
				return false;
			}
			if (keyValuePair.Value == null)
			{
				return node.Item.Value == null;
			}
			return EqualityComparer<TValue>.Default.Equals(node.Item.Value, keyValuePair.Value);
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x000AAE78 File Offset: 0x000A9078
		[__DynamicallyInvokable]
		bool ICollection<KeyValuePair<!0, !1>>.Remove(KeyValuePair<TKey, TValue> keyValuePair)
		{
			SortedSet<KeyValuePair<TKey, TValue>>.Node node = this._set.FindNode(keyValuePair);
			if (node == null)
			{
				return false;
			}
			if (EqualityComparer<TValue>.Default.Equals(node.Item.Value, keyValuePair.Value))
			{
				this._set.Remove(keyValuePair);
				return true;
			}
			return false;
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x060024A7 RID: 9383 RVA: 0x000AAEC5 File Offset: 0x000A90C5
		[__DynamicallyInvokable]
		bool ICollection<KeyValuePair<!0, !1>>.IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x1700093B RID: 2363
		[__DynamicallyInvokable]
		public TValue this[TKey key]
		{
			[__DynamicallyInvokable]
			get
			{
				if (key == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
				}
				SortedSet<KeyValuePair<TKey, TValue>>.Node node = this._set.FindNode(new KeyValuePair<TKey, TValue>(key, default(TValue)));
				if (node == null)
				{
					ThrowHelper.ThrowKeyNotFoundException();
				}
				return node.Item.Value;
			}
			[__DynamicallyInvokable]
			set
			{
				if (key == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
				}
				SortedSet<KeyValuePair<TKey, TValue>>.Node node = this._set.FindNode(new KeyValuePair<TKey, TValue>(key, default(TValue)));
				if (node == null)
				{
					this._set.Add(new KeyValuePair<TKey, TValue>(key, value));
					return;
				}
				node.Item = new KeyValuePair<TKey, TValue>(node.Item.Key, value);
				this._set.UpdateVersion();
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x060024AA RID: 9386 RVA: 0x000AAF83 File Offset: 0x000A9183
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this._set.Count;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x060024AB RID: 9387 RVA: 0x000AAF90 File Offset: 0x000A9190
		[__DynamicallyInvokable]
		public IComparer<TKey> Comparer
		{
			[__DynamicallyInvokable]
			get
			{
				return ((SortedDictionary<TKey, TValue>.KeyValuePairComparer)this._set.Comparer).keyComparer;
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x060024AC RID: 9388 RVA: 0x000AAFA7 File Offset: 0x000A91A7
		[__DynamicallyInvokable]
		public SortedDictionary<TKey, TValue>.KeyCollection Keys
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.keys == null)
				{
					this.keys = new SortedDictionary<TKey, TValue>.KeyCollection(this);
				}
				return this.keys;
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x060024AD RID: 9389 RVA: 0x000AAFC3 File Offset: 0x000A91C3
		[__DynamicallyInvokable]
		ICollection<TKey> IDictionary<!0, !1>.Keys
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Keys;
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x060024AE RID: 9390 RVA: 0x000AAFCB File Offset: 0x000A91CB
		[__DynamicallyInvokable]
		IEnumerable<TKey> IReadOnlyDictionary<!0, !1>.Keys
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Keys;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x060024AF RID: 9391 RVA: 0x000AAFD3 File Offset: 0x000A91D3
		[__DynamicallyInvokable]
		public SortedDictionary<TKey, TValue>.ValueCollection Values
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.values == null)
				{
					this.values = new SortedDictionary<TKey, TValue>.ValueCollection(this);
				}
				return this.values;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x060024B0 RID: 9392 RVA: 0x000AAFEF File Offset: 0x000A91EF
		[__DynamicallyInvokable]
		ICollection<TValue> IDictionary<!0, !1>.Values
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Values;
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x060024B1 RID: 9393 RVA: 0x000AAFF7 File Offset: 0x000A91F7
		[__DynamicallyInvokable]
		IEnumerable<TValue> IReadOnlyDictionary<!0, !1>.Values
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Values;
			}
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000AAFFF File Offset: 0x000A91FF
		[__DynamicallyInvokable]
		public void Add(TKey key, TValue value)
		{
			if (key == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
			}
			this._set.Add(new KeyValuePair<TKey, TValue>(key, value));
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000AB022 File Offset: 0x000A9222
		[__DynamicallyInvokable]
		public void Clear()
		{
			this._set.Clear();
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x000AB030 File Offset: 0x000A9230
		[__DynamicallyInvokable]
		public bool ContainsKey(TKey key)
		{
			if (key == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
			}
			return this._set.Contains(new KeyValuePair<TKey, TValue>(key, default(TValue)));
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x000AB068 File Offset: 0x000A9268
		[__DynamicallyInvokable]
		public bool ContainsValue(TValue value)
		{
			bool found = false;
			if (value == null)
			{
				this._set.InOrderTreeWalk(delegate(SortedSet<KeyValuePair<TKey, TValue>>.Node node)
				{
					if (node.Item.Value == null)
					{
						found = true;
						return false;
					}
					return true;
				});
			}
			else
			{
				EqualityComparer<TValue> valueComparer = EqualityComparer<TValue>.Default;
				this._set.InOrderTreeWalk(delegate(SortedSet<KeyValuePair<TKey, TValue>>.Node node)
				{
					if (valueComparer.Equals(node.Item.Value, value))
					{
						found = true;
						return false;
					}
					return true;
				});
			}
			return found;
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x000AB0E6 File Offset: 0x000A92E6
		[__DynamicallyInvokable]
		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
		{
			this._set.CopyTo(array, index);
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x000AB0F5 File Offset: 0x000A92F5
		[__DynamicallyInvokable]
		public SortedDictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			return new SortedDictionary<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x000AB0FE File Offset: 0x000A92FE
		[__DynamicallyInvokable]
		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<!0, !1>>.GetEnumerator()
		{
			return new SortedDictionary<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x000AB10C File Offset: 0x000A930C
		[__DynamicallyInvokable]
		public bool Remove(TKey key)
		{
			if (key == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
			}
			return this._set.Remove(new KeyValuePair<TKey, TValue>(key, default(TValue)));
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x000AB144 File Offset: 0x000A9344
		[__DynamicallyInvokable]
		public bool TryGetValue(TKey key, out TValue value)
		{
			if (key == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
			}
			SortedSet<KeyValuePair<TKey, TValue>>.Node node = this._set.FindNode(new KeyValuePair<TKey, TValue>(key, default(TValue)));
			if (node == null)
			{
				value = default(TValue);
				return false;
			}
			value = node.Item.Value;
			return true;
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x000AB198 File Offset: 0x000A9398
		[__DynamicallyInvokable]
		void ICollection.CopyTo(Array array, int index)
		{
			((ICollection)this._set).CopyTo(array, index);
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x060024BC RID: 9404 RVA: 0x000AB1A7 File Offset: 0x000A93A7
		[__DynamicallyInvokable]
		bool IDictionary.IsFixedSize
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x060024BD RID: 9405 RVA: 0x000AB1AA File Offset: 0x000A93AA
		[__DynamicallyInvokable]
		bool IDictionary.IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x060024BE RID: 9406 RVA: 0x000AB1AD File Offset: 0x000A93AD
		[__DynamicallyInvokable]
		ICollection IDictionary.Keys
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Keys;
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x060024BF RID: 9407 RVA: 0x000AB1B5 File Offset: 0x000A93B5
		[__DynamicallyInvokable]
		ICollection IDictionary.Values
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Values;
			}
		}

		// Token: 0x17000948 RID: 2376
		[__DynamicallyInvokable]
		object IDictionary.this[object key]
		{
			[__DynamicallyInvokable]
			get
			{
				TValue tvalue;
				if (SortedDictionary<TKey, TValue>.IsCompatibleKey(key) && this.TryGetValue((TKey)((object)key), out tvalue))
				{
					return tvalue;
				}
				return null;
			}
			[__DynamicallyInvokable]
			set
			{
				if (key == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
				}
				ThrowHelper.IfNullAndNullsAreIllegalThenThrow<TValue>(value, ExceptionArgument.value);
				try
				{
					TKey key2 = (TKey)((object)key);
					try
					{
						this[key2] = (TValue)((object)value);
					}
					catch (InvalidCastException)
					{
						ThrowHelper.ThrowWrongValueTypeArgumentException(value, typeof(TValue));
					}
				}
				catch (InvalidCastException)
				{
					ThrowHelper.ThrowWrongKeyTypeArgumentException(key, typeof(TKey));
				}
			}
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x000AB268 File Offset: 0x000A9468
		[__DynamicallyInvokable]
		void IDictionary.Add(object key, object value)
		{
			if (key == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
			}
			ThrowHelper.IfNullAndNullsAreIllegalThenThrow<TValue>(value, ExceptionArgument.value);
			try
			{
				TKey key2 = (TKey)((object)key);
				try
				{
					this.Add(key2, (TValue)((object)value));
				}
				catch (InvalidCastException)
				{
					ThrowHelper.ThrowWrongValueTypeArgumentException(value, typeof(TValue));
				}
			}
			catch (InvalidCastException)
			{
				ThrowHelper.ThrowWrongKeyTypeArgumentException(key, typeof(TKey));
			}
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x000AB2E0 File Offset: 0x000A94E0
		[__DynamicallyInvokable]
		bool IDictionary.Contains(object key)
		{
			return SortedDictionary<TKey, TValue>.IsCompatibleKey(key) && this.ContainsKey((TKey)((object)key));
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x000AB2F8 File Offset: 0x000A94F8
		private static bool IsCompatibleKey(object key)
		{
			if (key == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
			}
			return key is TKey;
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x000AB30C File Offset: 0x000A950C
		[__DynamicallyInvokable]
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new SortedDictionary<TKey, TValue>.Enumerator(this, 2);
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x000AB31A File Offset: 0x000A951A
		[__DynamicallyInvokable]
		void IDictionary.Remove(object key)
		{
			if (SortedDictionary<TKey, TValue>.IsCompatibleKey(key))
			{
				this.Remove((TKey)((object)key));
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x060024C7 RID: 9415 RVA: 0x000AB331 File Offset: 0x000A9531
		[__DynamicallyInvokable]
		bool ICollection.IsSynchronized
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x060024C8 RID: 9416 RVA: 0x000AB334 File Offset: 0x000A9534
		[__DynamicallyInvokable]
		object ICollection.SyncRoot
		{
			[__DynamicallyInvokable]
			get
			{
				return ((ICollection)this._set).SyncRoot;
			}
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x000AB341 File Offset: 0x000A9541
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SortedDictionary<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x0400200E RID: 8206
		[NonSerialized]
		private SortedDictionary<TKey, TValue>.KeyCollection keys;

		// Token: 0x0400200F RID: 8207
		[NonSerialized]
		private SortedDictionary<TKey, TValue>.ValueCollection values;

		// Token: 0x04002010 RID: 8208
		private TreeSet<KeyValuePair<TKey, TValue>> _set;

		// Token: 0x020007F8 RID: 2040
		[__DynamicallyInvokable]
		public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator
		{
			// Token: 0x06004453 RID: 17491 RVA: 0x0011E2FA File Offset: 0x0011C4FA
			internal Enumerator(SortedDictionary<TKey, TValue> dictionary, int getEnumeratorRetType)
			{
				this.treeEnum = dictionary._set.GetEnumerator();
				this.getEnumeratorRetType = getEnumeratorRetType;
			}

			// Token: 0x06004454 RID: 17492 RVA: 0x0011E314 File Offset: 0x0011C514
			[__DynamicallyInvokable]
			public bool MoveNext()
			{
				return this.treeEnum.MoveNext();
			}

			// Token: 0x06004455 RID: 17493 RVA: 0x0011E321 File Offset: 0x0011C521
			[__DynamicallyInvokable]
			public void Dispose()
			{
				this.treeEnum.Dispose();
			}

			// Token: 0x17000F83 RID: 3971
			// (get) Token: 0x06004456 RID: 17494 RVA: 0x0011E32E File Offset: 0x0011C52E
			[__DynamicallyInvokable]
			public KeyValuePair<TKey, TValue> Current
			{
				[__DynamicallyInvokable]
				get
				{
					return this.treeEnum.Current;
				}
			}

			// Token: 0x17000F84 RID: 3972
			// (get) Token: 0x06004457 RID: 17495 RVA: 0x0011E33B File Offset: 0x0011C53B
			internal bool NotStartedOrEnded
			{
				get
				{
					return this.treeEnum.NotStartedOrEnded;
				}
			}

			// Token: 0x06004458 RID: 17496 RVA: 0x0011E348 File Offset: 0x0011C548
			internal void Reset()
			{
				this.treeEnum.Reset();
			}

			// Token: 0x06004459 RID: 17497 RVA: 0x0011E355 File Offset: 0x0011C555
			[__DynamicallyInvokable]
			void IEnumerator.Reset()
			{
				this.treeEnum.Reset();
			}

			// Token: 0x17000F85 RID: 3973
			// (get) Token: 0x0600445A RID: 17498 RVA: 0x0011E364 File Offset: 0x0011C564
			[__DynamicallyInvokable]
			object IEnumerator.Current
			{
				[__DynamicallyInvokable]
				get
				{
					if (this.NotStartedOrEnded)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					KeyValuePair<TKey, TValue> keyValuePair;
					if (this.getEnumeratorRetType == 2)
					{
						keyValuePair = this.Current;
						object key = keyValuePair.Key;
						keyValuePair = this.Current;
						return new DictionaryEntry(key, keyValuePair.Value);
					}
					keyValuePair = this.Current;
					TKey key2 = keyValuePair.Key;
					keyValuePair = this.Current;
					return new KeyValuePair<TKey, TValue>(key2, keyValuePair.Value);
				}
			}

			// Token: 0x17000F86 RID: 3974
			// (get) Token: 0x0600445B RID: 17499 RVA: 0x0011E3E0 File Offset: 0x0011C5E0
			[__DynamicallyInvokable]
			object IDictionaryEnumerator.Key
			{
				[__DynamicallyInvokable]
				get
				{
					if (this.NotStartedOrEnded)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					KeyValuePair<TKey, TValue> keyValuePair = this.Current;
					return keyValuePair.Key;
				}
			}

			// Token: 0x17000F87 RID: 3975
			// (get) Token: 0x0600445C RID: 17500 RVA: 0x0011E410 File Offset: 0x0011C610
			[__DynamicallyInvokable]
			object IDictionaryEnumerator.Value
			{
				[__DynamicallyInvokable]
				get
				{
					if (this.NotStartedOrEnded)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					KeyValuePair<TKey, TValue> keyValuePair = this.Current;
					return keyValuePair.Value;
				}
			}

			// Token: 0x17000F88 RID: 3976
			// (get) Token: 0x0600445D RID: 17501 RVA: 0x0011E440 File Offset: 0x0011C640
			[__DynamicallyInvokable]
			DictionaryEntry IDictionaryEnumerator.Entry
			{
				[__DynamicallyInvokable]
				get
				{
					if (this.NotStartedOrEnded)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					KeyValuePair<TKey, TValue> keyValuePair = this.Current;
					object key = keyValuePair.Key;
					keyValuePair = this.Current;
					return new DictionaryEntry(key, keyValuePair.Value);
				}
			}

			// Token: 0x04003515 RID: 13589
			private SortedSet<KeyValuePair<TKey, TValue>>.Enumerator treeEnum;

			// Token: 0x04003516 RID: 13590
			private int getEnumeratorRetType;

			// Token: 0x04003517 RID: 13591
			internal const int KeyValuePair = 1;

			// Token: 0x04003518 RID: 13592
			internal const int DictEntry = 2;
		}

		// Token: 0x020007F9 RID: 2041
		[DebuggerTypeProxy(typeof(System_DictionaryKeyCollectionDebugView<, >))]
		[DebuggerDisplay("Count = {Count}")]
		[__DynamicallyInvokable]
		[Serializable]
		public sealed class KeyCollection : ICollection<!0>, IEnumerable<!0>, IEnumerable, ICollection, IReadOnlyCollection<TKey>
		{
			// Token: 0x0600445E RID: 17502 RVA: 0x0011E487 File Offset: 0x0011C687
			[__DynamicallyInvokable]
			public KeyCollection(SortedDictionary<TKey, TValue> dictionary)
			{
				if (dictionary == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.dictionary);
				}
				this.dictionary = dictionary;
			}

			// Token: 0x0600445F RID: 17503 RVA: 0x0011E49F File Offset: 0x0011C69F
			[__DynamicallyInvokable]
			public SortedDictionary<TKey, TValue>.KeyCollection.Enumerator GetEnumerator()
			{
				return new SortedDictionary<TKey, TValue>.KeyCollection.Enumerator(this.dictionary);
			}

			// Token: 0x06004460 RID: 17504 RVA: 0x0011E4AC File Offset: 0x0011C6AC
			[__DynamicallyInvokable]
			IEnumerator<TKey> IEnumerable<!0>.GetEnumerator()
			{
				return new SortedDictionary<TKey, TValue>.KeyCollection.Enumerator(this.dictionary);
			}

			// Token: 0x06004461 RID: 17505 RVA: 0x0011E4BE File Offset: 0x0011C6BE
			[__DynamicallyInvokable]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new SortedDictionary<TKey, TValue>.KeyCollection.Enumerator(this.dictionary);
			}

			// Token: 0x06004462 RID: 17506 RVA: 0x0011E4D0 File Offset: 0x0011C6D0
			[__DynamicallyInvokable]
			public void CopyTo(TKey[] array, int index)
			{
				if (array == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
				}
				if (index < 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index);
				}
				if (array.Length - index < this.Count)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_ArrayPlusOffTooSmall);
				}
				this.dictionary._set.InOrderTreeWalk(delegate(SortedSet<KeyValuePair<TKey, TValue>>.Node node)
				{
					TKey[] array2 = array;
					int index2 = index;
					index = index2 + 1;
					array2[index2] = node.Item.Key;
					return true;
				});
			}

			// Token: 0x06004463 RID: 17507 RVA: 0x0011E54C File Offset: 0x0011C74C
			[__DynamicallyInvokable]
			void ICollection.CopyTo(Array array, int index)
			{
				SortedDictionary<TKey, TValue>.KeyCollection.<>c__DisplayClass6_1 CS$<>8__locals1 = new SortedDictionary<TKey, TValue>.KeyCollection.<>c__DisplayClass6_1();
				CS$<>8__locals1.index = index;
				if (array == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
				}
				if (array.Rank != 1)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_RankMultiDimNotSupported);
				}
				if (array.GetLowerBound(0) != 0)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_NonZeroLowerBound);
				}
				if (CS$<>8__locals1.index < 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.arrayIndex, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
				}
				if (array.Length - CS$<>8__locals1.index < this.dictionary.Count)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_ArrayPlusOffTooSmall);
				}
				TKey[] array2 = array as TKey[];
				if (array2 != null)
				{
					this.CopyTo(array2, CS$<>8__locals1.index);
					return;
				}
				object[] objects = (object[])array;
				if (objects == null)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
				}
				try
				{
					this.dictionary._set.InOrderTreeWalk(delegate(SortedSet<KeyValuePair<TKey, TValue>>.Node node)
					{
						object[] objects = objects;
						int index2 = CS$<>8__locals1.index;
						CS$<>8__locals1.index = index2 + 1;
						objects[index2] = node.Item.Key;
						return true;
					});
				}
				catch (ArrayTypeMismatchException)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
				}
			}

			// Token: 0x17000F89 RID: 3977
			// (get) Token: 0x06004464 RID: 17508 RVA: 0x0011E63C File Offset: 0x0011C83C
			[__DynamicallyInvokable]
			public int Count
			{
				[__DynamicallyInvokable]
				get
				{
					return this.dictionary.Count;
				}
			}

			// Token: 0x17000F8A RID: 3978
			// (get) Token: 0x06004465 RID: 17509 RVA: 0x0011E649 File Offset: 0x0011C849
			[__DynamicallyInvokable]
			bool ICollection<!0>.IsReadOnly
			{
				[__DynamicallyInvokable]
				get
				{
					return true;
				}
			}

			// Token: 0x06004466 RID: 17510 RVA: 0x0011E64C File Offset: 0x0011C84C
			[__DynamicallyInvokable]
			void ICollection<!0>.Add(TKey item)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_KeyCollectionSet);
			}

			// Token: 0x06004467 RID: 17511 RVA: 0x0011E655 File Offset: 0x0011C855
			[__DynamicallyInvokable]
			void ICollection<!0>.Clear()
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_KeyCollectionSet);
			}

			// Token: 0x06004468 RID: 17512 RVA: 0x0011E65E File Offset: 0x0011C85E
			[__DynamicallyInvokable]
			bool ICollection<!0>.Contains(TKey item)
			{
				return this.dictionary.ContainsKey(item);
			}

			// Token: 0x06004469 RID: 17513 RVA: 0x0011E66C File Offset: 0x0011C86C
			[__DynamicallyInvokable]
			bool ICollection<!0>.Remove(TKey item)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_KeyCollectionSet);
				return false;
			}

			// Token: 0x17000F8B RID: 3979
			// (get) Token: 0x0600446A RID: 17514 RVA: 0x0011E676 File Offset: 0x0011C876
			[__DynamicallyInvokable]
			bool ICollection.IsSynchronized
			{
				[__DynamicallyInvokable]
				get
				{
					return false;
				}
			}

			// Token: 0x17000F8C RID: 3980
			// (get) Token: 0x0600446B RID: 17515 RVA: 0x0011E679 File Offset: 0x0011C879
			[__DynamicallyInvokable]
			object ICollection.SyncRoot
			{
				[__DynamicallyInvokable]
				get
				{
					return ((ICollection)this.dictionary).SyncRoot;
				}
			}

			// Token: 0x04003519 RID: 13593
			private SortedDictionary<TKey, TValue> dictionary;

			// Token: 0x02000925 RID: 2341
			[__DynamicallyInvokable]
			public struct Enumerator : IEnumerator<TKey>, IDisposable, IEnumerator
			{
				// Token: 0x06004666 RID: 18022 RVA: 0x00125A4D File Offset: 0x00123C4D
				internal Enumerator(SortedDictionary<TKey, TValue> dictionary)
				{
					this.dictEnum = dictionary.GetEnumerator();
				}

				// Token: 0x06004667 RID: 18023 RVA: 0x00125A5B File Offset: 0x00123C5B
				[__DynamicallyInvokable]
				public void Dispose()
				{
					this.dictEnum.Dispose();
				}

				// Token: 0x06004668 RID: 18024 RVA: 0x00125A68 File Offset: 0x00123C68
				[__DynamicallyInvokable]
				public bool MoveNext()
				{
					return this.dictEnum.MoveNext();
				}

				// Token: 0x17000FE0 RID: 4064
				// (get) Token: 0x06004669 RID: 18025 RVA: 0x00125A78 File Offset: 0x00123C78
				[__DynamicallyInvokable]
				public TKey Current
				{
					[__DynamicallyInvokable]
					get
					{
						KeyValuePair<TKey, TValue> keyValuePair = this.dictEnum.Current;
						return keyValuePair.Key;
					}
				}

				// Token: 0x17000FE1 RID: 4065
				// (get) Token: 0x0600466A RID: 18026 RVA: 0x00125A98 File Offset: 0x00123C98
				[__DynamicallyInvokable]
				object IEnumerator.Current
				{
					[__DynamicallyInvokable]
					get
					{
						if (this.dictEnum.NotStartedOrEnded)
						{
							ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
						}
						return this.Current;
					}
				}

				// Token: 0x0600466B RID: 18027 RVA: 0x00125AB9 File Offset: 0x00123CB9
				[__DynamicallyInvokable]
				void IEnumerator.Reset()
				{
					this.dictEnum.Reset();
				}

				// Token: 0x04003DAB RID: 15787
				private SortedDictionary<TKey, TValue>.Enumerator dictEnum;
			}
		}

		// Token: 0x020007FA RID: 2042
		[DebuggerTypeProxy(typeof(System_DictionaryValueCollectionDebugView<, >))]
		[DebuggerDisplay("Count = {Count}")]
		[__DynamicallyInvokable]
		[Serializable]
		public sealed class ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection, IReadOnlyCollection<TValue>
		{
			// Token: 0x0600446C RID: 17516 RVA: 0x0011E686 File Offset: 0x0011C886
			[__DynamicallyInvokable]
			public ValueCollection(SortedDictionary<TKey, TValue> dictionary)
			{
				if (dictionary == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.dictionary);
				}
				this.dictionary = dictionary;
			}

			// Token: 0x0600446D RID: 17517 RVA: 0x0011E69E File Offset: 0x0011C89E
			[__DynamicallyInvokable]
			public SortedDictionary<TKey, TValue>.ValueCollection.Enumerator GetEnumerator()
			{
				return new SortedDictionary<TKey, TValue>.ValueCollection.Enumerator(this.dictionary);
			}

			// Token: 0x0600446E RID: 17518 RVA: 0x0011E6AB File Offset: 0x0011C8AB
			[__DynamicallyInvokable]
			IEnumerator<TValue> IEnumerable<!1>.GetEnumerator()
			{
				return new SortedDictionary<TKey, TValue>.ValueCollection.Enumerator(this.dictionary);
			}

			// Token: 0x0600446F RID: 17519 RVA: 0x0011E6BD File Offset: 0x0011C8BD
			[__DynamicallyInvokable]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new SortedDictionary<TKey, TValue>.ValueCollection.Enumerator(this.dictionary);
			}

			// Token: 0x06004470 RID: 17520 RVA: 0x0011E6D0 File Offset: 0x0011C8D0
			[__DynamicallyInvokable]
			public void CopyTo(TValue[] array, int index)
			{
				if (array == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
				}
				if (index < 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index);
				}
				if (array.Length - index < this.Count)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_ArrayPlusOffTooSmall);
				}
				this.dictionary._set.InOrderTreeWalk(delegate(SortedSet<KeyValuePair<TKey, TValue>>.Node node)
				{
					TValue[] array2 = array;
					int index2 = index;
					index = index2 + 1;
					array2[index2] = node.Item.Value;
					return true;
				});
			}

			// Token: 0x06004471 RID: 17521 RVA: 0x0011E74C File Offset: 0x0011C94C
			[__DynamicallyInvokable]
			void ICollection.CopyTo(Array array, int index)
			{
				SortedDictionary<TKey, TValue>.ValueCollection.<>c__DisplayClass6_1 CS$<>8__locals1 = new SortedDictionary<TKey, TValue>.ValueCollection.<>c__DisplayClass6_1();
				CS$<>8__locals1.index = index;
				if (array == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
				}
				if (array.Rank != 1)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_RankMultiDimNotSupported);
				}
				if (array.GetLowerBound(0) != 0)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_NonZeroLowerBound);
				}
				if (CS$<>8__locals1.index < 0)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.arrayIndex, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
				}
				if (array.Length - CS$<>8__locals1.index < this.dictionary.Count)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_ArrayPlusOffTooSmall);
				}
				TValue[] array2 = array as TValue[];
				if (array2 != null)
				{
					this.CopyTo(array2, CS$<>8__locals1.index);
					return;
				}
				object[] objects = (object[])array;
				if (objects == null)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
				}
				try
				{
					this.dictionary._set.InOrderTreeWalk(delegate(SortedSet<KeyValuePair<TKey, TValue>>.Node node)
					{
						object[] objects = objects;
						int index2 = CS$<>8__locals1.index;
						CS$<>8__locals1.index = index2 + 1;
						objects[index2] = node.Item.Value;
						return true;
					});
				}
				catch (ArrayTypeMismatchException)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
				}
			}

			// Token: 0x17000F8D RID: 3981
			// (get) Token: 0x06004472 RID: 17522 RVA: 0x0011E83C File Offset: 0x0011CA3C
			[__DynamicallyInvokable]
			public int Count
			{
				[__DynamicallyInvokable]
				get
				{
					return this.dictionary.Count;
				}
			}

			// Token: 0x17000F8E RID: 3982
			// (get) Token: 0x06004473 RID: 17523 RVA: 0x0011E849 File Offset: 0x0011CA49
			[__DynamicallyInvokable]
			bool ICollection<!1>.IsReadOnly
			{
				[__DynamicallyInvokable]
				get
				{
					return true;
				}
			}

			// Token: 0x06004474 RID: 17524 RVA: 0x0011E84C File Offset: 0x0011CA4C
			[__DynamicallyInvokable]
			void ICollection<!1>.Add(TValue item)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ValueCollectionSet);
			}

			// Token: 0x06004475 RID: 17525 RVA: 0x0011E855 File Offset: 0x0011CA55
			[__DynamicallyInvokable]
			void ICollection<!1>.Clear()
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ValueCollectionSet);
			}

			// Token: 0x06004476 RID: 17526 RVA: 0x0011E85E File Offset: 0x0011CA5E
			[__DynamicallyInvokable]
			bool ICollection<!1>.Contains(TValue item)
			{
				return this.dictionary.ContainsValue(item);
			}

			// Token: 0x06004477 RID: 17527 RVA: 0x0011E86C File Offset: 0x0011CA6C
			[__DynamicallyInvokable]
			bool ICollection<!1>.Remove(TValue item)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_ValueCollectionSet);
				return false;
			}

			// Token: 0x17000F8F RID: 3983
			// (get) Token: 0x06004478 RID: 17528 RVA: 0x0011E876 File Offset: 0x0011CA76
			[__DynamicallyInvokable]
			bool ICollection.IsSynchronized
			{
				[__DynamicallyInvokable]
				get
				{
					return false;
				}
			}

			// Token: 0x17000F90 RID: 3984
			// (get) Token: 0x06004479 RID: 17529 RVA: 0x0011E879 File Offset: 0x0011CA79
			[__DynamicallyInvokable]
			object ICollection.SyncRoot
			{
				[__DynamicallyInvokable]
				get
				{
					return ((ICollection)this.dictionary).SyncRoot;
				}
			}

			// Token: 0x0400351A RID: 13594
			private SortedDictionary<TKey, TValue> dictionary;

			// Token: 0x02000929 RID: 2345
			[__DynamicallyInvokable]
			public struct Enumerator : IEnumerator<TValue>, IDisposable, IEnumerator
			{
				// Token: 0x06004671 RID: 18033 RVA: 0x00125B58 File Offset: 0x00123D58
				internal Enumerator(SortedDictionary<TKey, TValue> dictionary)
				{
					this.dictEnum = dictionary.GetEnumerator();
				}

				// Token: 0x06004672 RID: 18034 RVA: 0x00125B66 File Offset: 0x00123D66
				[__DynamicallyInvokable]
				public void Dispose()
				{
					this.dictEnum.Dispose();
				}

				// Token: 0x06004673 RID: 18035 RVA: 0x00125B73 File Offset: 0x00123D73
				[__DynamicallyInvokable]
				public bool MoveNext()
				{
					return this.dictEnum.MoveNext();
				}

				// Token: 0x17000FE2 RID: 4066
				// (get) Token: 0x06004674 RID: 18036 RVA: 0x00125B80 File Offset: 0x00123D80
				[__DynamicallyInvokable]
				public TValue Current
				{
					[__DynamicallyInvokable]
					get
					{
						KeyValuePair<TKey, TValue> keyValuePair = this.dictEnum.Current;
						return keyValuePair.Value;
					}
				}

				// Token: 0x17000FE3 RID: 4067
				// (get) Token: 0x06004675 RID: 18037 RVA: 0x00125BA0 File Offset: 0x00123DA0
				[__DynamicallyInvokable]
				object IEnumerator.Current
				{
					[__DynamicallyInvokable]
					get
					{
						if (this.dictEnum.NotStartedOrEnded)
						{
							ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
						}
						return this.Current;
					}
				}

				// Token: 0x06004676 RID: 18038 RVA: 0x00125BC1 File Offset: 0x00123DC1
				[__DynamicallyInvokable]
				void IEnumerator.Reset()
				{
					this.dictEnum.Reset();
				}

				// Token: 0x04003DB1 RID: 15793
				private SortedDictionary<TKey, TValue>.Enumerator dictEnum;
			}
		}

		// Token: 0x020007FB RID: 2043
		[Serializable]
		internal class KeyValuePairComparer : Comparer<KeyValuePair<TKey, TValue>>
		{
			// Token: 0x0600447A RID: 17530 RVA: 0x0011E886 File Offset: 0x0011CA86
			public KeyValuePairComparer(IComparer<TKey> keyComparer)
			{
				if (keyComparer == null)
				{
					this.keyComparer = Comparer<TKey>.Default;
					return;
				}
				this.keyComparer = keyComparer;
			}

			// Token: 0x0600447B RID: 17531 RVA: 0x0011E8A4 File Offset: 0x0011CAA4
			public override int Compare(KeyValuePair<TKey, TValue> x, KeyValuePair<TKey, TValue> y)
			{
				return this.keyComparer.Compare(x.Key, y.Key);
			}

			// Token: 0x0400351B RID: 13595
			internal IComparer<TKey> keyComparer;
		}
	}
}
