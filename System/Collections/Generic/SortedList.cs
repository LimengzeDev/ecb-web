using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Collections.Generic
{
	// Token: 0x020003C4 RID: 964
	[DebuggerTypeProxy(typeof(System_DictionaryDebugView<, >))]
	[DebuggerDisplay("Count = {Count}")]
	[ComVisible(false)]
	[__DynamicallyInvokable]
	[Serializable]
	public class SortedList<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
	{
		// Token: 0x06002454 RID: 9300 RVA: 0x000A9E94 File Offset: 0x000A8094
		[__DynamicallyInvokable]
		public SortedList()
		{
			this.keys = SortedList<TKey, TValue>.emptyKeys;
			this.values = SortedList<TKey, TValue>.emptyValues;
			this._size = 0;
			this.comparer = Comparer<TKey>.Default;
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x000A9EC4 File Offset: 0x000A80C4
		[__DynamicallyInvokable]
		public SortedList(int capacity)
		{
			if (capacity < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.capacity, ExceptionResource.ArgumentOutOfRange_NeedNonNegNumRequired);
			}
			this.keys = new TKey[capacity];
			this.values = new TValue[capacity];
			this.comparer = Comparer<TKey>.Default;
		}

		// Token: 0x06002456 RID: 9302 RVA: 0x000A9EFB File Offset: 0x000A80FB
		[__DynamicallyInvokable]
		public SortedList(IComparer<TKey> comparer) : this()
		{
			if (comparer != null)
			{
				this.comparer = comparer;
			}
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x000A9F0D File Offset: 0x000A810D
		[__DynamicallyInvokable]
		public SortedList(int capacity, IComparer<TKey> comparer) : this(comparer)
		{
			this.Capacity = capacity;
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x000A9F1D File Offset: 0x000A811D
		[__DynamicallyInvokable]
		public SortedList(IDictionary<TKey, TValue> dictionary) : this(dictionary, null)
		{
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x000A9F28 File Offset: 0x000A8128
		[__DynamicallyInvokable]
		public SortedList(IDictionary<TKey, TValue> dictionary, IComparer<TKey> comparer) : this((dictionary != null) ? dictionary.Count : 0, comparer)
		{
			if (dictionary == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.dictionary);
			}
			dictionary.Keys.CopyTo(this.keys, 0);
			dictionary.Values.CopyTo(this.values, 0);
			Array.Sort<TKey, TValue>(this.keys, this.values, comparer);
			this._size = dictionary.Count;
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x000A9F94 File Offset: 0x000A8194
		[__DynamicallyInvokable]
		public void Add(TKey key, TValue value)
		{
			if (key == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
			}
			int num = Array.BinarySearch<TKey>(this.keys, 0, this._size, key, this.comparer);
			if (num >= 0)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_AddingDuplicate);
			}
			this.Insert(~num, key, value);
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x000A9FDD File Offset: 0x000A81DD
		[__DynamicallyInvokable]
		void ICollection<KeyValuePair<!0, !1>>.Add(KeyValuePair<TKey, TValue> keyValuePair)
		{
			this.Add(keyValuePair.Key, keyValuePair.Value);
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x000A9FF4 File Offset: 0x000A81F4
		[__DynamicallyInvokable]
		bool ICollection<KeyValuePair<!0, !1>>.Contains(KeyValuePair<TKey, TValue> keyValuePair)
		{
			int num = this.IndexOfKey(keyValuePair.Key);
			return num >= 0 && EqualityComparer<TValue>.Default.Equals(this.values[num], keyValuePair.Value);
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x000AA038 File Offset: 0x000A8238
		[__DynamicallyInvokable]
		bool ICollection<KeyValuePair<!0, !1>>.Remove(KeyValuePair<TKey, TValue> keyValuePair)
		{
			int num = this.IndexOfKey(keyValuePair.Key);
			if (num >= 0 && EqualityComparer<TValue>.Default.Equals(this.values[num], keyValuePair.Value))
			{
				this.RemoveAt(num);
				return true;
			}
			return false;
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x0600245E RID: 9310 RVA: 0x000AA080 File Offset: 0x000A8280
		// (set) Token: 0x0600245F RID: 9311 RVA: 0x000AA08C File Offset: 0x000A828C
		[__DynamicallyInvokable]
		public int Capacity
		{
			[__DynamicallyInvokable]
			get
			{
				return this.keys.Length;
			}
			[__DynamicallyInvokable]
			set
			{
				if (value != this.keys.Length)
				{
					if (value < this._size)
					{
						ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.value, ExceptionResource.ArgumentOutOfRange_SmallCapacity);
					}
					if (value > 0)
					{
						TKey[] destinationArray = new TKey[value];
						TValue[] destinationArray2 = new TValue[value];
						if (this._size > 0)
						{
							Array.Copy(this.keys, 0, destinationArray, 0, this._size);
							Array.Copy(this.values, 0, destinationArray2, 0, this._size);
						}
						this.keys = destinationArray;
						this.values = destinationArray2;
						return;
					}
					this.keys = SortedList<TKey, TValue>.emptyKeys;
					this.values = SortedList<TKey, TValue>.emptyValues;
				}
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06002460 RID: 9312 RVA: 0x000AA11E File Offset: 0x000A831E
		[__DynamicallyInvokable]
		public IComparer<TKey> Comparer
		{
			[__DynamicallyInvokable]
			get
			{
				return this.comparer;
			}
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x000AA128 File Offset: 0x000A8328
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

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06002462 RID: 9314 RVA: 0x000AA1A0 File Offset: 0x000A83A0
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x000AA1A8 File Offset: 0x000A83A8
		[__DynamicallyInvokable]
		public IList<TKey> Keys
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetKeyListHelper();
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06002464 RID: 9316 RVA: 0x000AA1B0 File Offset: 0x000A83B0
		[__DynamicallyInvokable]
		ICollection<TKey> IDictionary<!0, !1>.Keys
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetKeyListHelper();
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06002465 RID: 9317 RVA: 0x000AA1B8 File Offset: 0x000A83B8
		[__DynamicallyInvokable]
		ICollection IDictionary.Keys
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetKeyListHelper();
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06002466 RID: 9318 RVA: 0x000AA1C0 File Offset: 0x000A83C0
		[__DynamicallyInvokable]
		IEnumerable<TKey> IReadOnlyDictionary<!0, !1>.Keys
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetKeyListHelper();
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06002467 RID: 9319 RVA: 0x000AA1C8 File Offset: 0x000A83C8
		[__DynamicallyInvokable]
		public IList<TValue> Values
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetValueListHelper();
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06002468 RID: 9320 RVA: 0x000AA1D0 File Offset: 0x000A83D0
		[__DynamicallyInvokable]
		ICollection<TValue> IDictionary<!0, !1>.Values
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetValueListHelper();
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06002469 RID: 9321 RVA: 0x000AA1D8 File Offset: 0x000A83D8
		[__DynamicallyInvokable]
		ICollection IDictionary.Values
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetValueListHelper();
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x0600246A RID: 9322 RVA: 0x000AA1E0 File Offset: 0x000A83E0
		[__DynamicallyInvokable]
		IEnumerable<TValue> IReadOnlyDictionary<!0, !1>.Values
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetValueListHelper();
			}
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x000AA1E8 File Offset: 0x000A83E8
		private SortedList<TKey, TValue>.KeyList GetKeyListHelper()
		{
			if (this.keyList == null)
			{
				this.keyList = new SortedList<TKey, TValue>.KeyList(this);
			}
			return this.keyList;
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x000AA204 File Offset: 0x000A8404
		private SortedList<TKey, TValue>.ValueList GetValueListHelper()
		{
			if (this.valueList == null)
			{
				this.valueList = new SortedList<TKey, TValue>.ValueList(this);
			}
			return this.valueList;
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x0600246D RID: 9325 RVA: 0x000AA220 File Offset: 0x000A8420
		[__DynamicallyInvokable]
		bool ICollection<KeyValuePair<!0, !1>>.IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x0600246E RID: 9326 RVA: 0x000AA223 File Offset: 0x000A8423
		[__DynamicallyInvokable]
		bool IDictionary.IsReadOnly
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x0600246F RID: 9327 RVA: 0x000AA226 File Offset: 0x000A8426
		[__DynamicallyInvokable]
		bool IDictionary.IsFixedSize
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x000AA229 File Offset: 0x000A8429
		[__DynamicallyInvokable]
		bool ICollection.IsSynchronized
		{
			[__DynamicallyInvokable]
			get
			{
				return false;
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06002471 RID: 9329 RVA: 0x000AA22C File Offset: 0x000A842C
		[__DynamicallyInvokable]
		object ICollection.SyncRoot
		{
			[__DynamicallyInvokable]
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x000AA24E File Offset: 0x000A844E
		[__DynamicallyInvokable]
		public void Clear()
		{
			this.version++;
			Array.Clear(this.keys, 0, this._size);
			Array.Clear(this.values, 0, this._size);
			this._size = 0;
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x000AA289 File Offset: 0x000A8489
		[__DynamicallyInvokable]
		bool IDictionary.Contains(object key)
		{
			return SortedList<TKey, TValue>.IsCompatibleKey(key) && this.ContainsKey((TKey)((object)key));
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x000AA2A1 File Offset: 0x000A84A1
		[__DynamicallyInvokable]
		public bool ContainsKey(TKey key)
		{
			return this.IndexOfKey(key) >= 0;
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x000AA2B0 File Offset: 0x000A84B0
		[__DynamicallyInvokable]
		public bool ContainsValue(TValue value)
		{
			return this.IndexOfValue(value) >= 0;
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x000AA2C0 File Offset: 0x000A84C0
		[__DynamicallyInvokable]
		void ICollection<KeyValuePair<!0, !1>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			if (array == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.array);
			}
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.arrayIndex, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (array.Length - arrayIndex < this.Count)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_ArrayPlusOffTooSmall);
			}
			for (int i = 0; i < this.Count; i++)
			{
				KeyValuePair<TKey, TValue> keyValuePair = new KeyValuePair<TKey, TValue>(this.keys[i], this.values[i]);
				array[arrayIndex + i] = keyValuePair;
			}
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x000AA338 File Offset: 0x000A8538
		[__DynamicallyInvokable]
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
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
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.arrayIndex, ExceptionResource.ArgumentOutOfRange_NeedNonNegNum);
			}
			if (array.Length - arrayIndex < this.Count)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_ArrayPlusOffTooSmall);
			}
			KeyValuePair<TKey, TValue>[] array2 = array as KeyValuePair<TKey, TValue>[];
			if (array2 != null)
			{
				for (int i = 0; i < this.Count; i++)
				{
					array2[i + arrayIndex] = new KeyValuePair<TKey, TValue>(this.keys[i], this.values[i]);
				}
				return;
			}
			object[] array3 = array as object[];
			if (array3 == null)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
			}
			try
			{
				for (int j = 0; j < this.Count; j++)
				{
					array3[j + arrayIndex] = new KeyValuePair<TKey, TValue>(this.keys[j], this.values[j]);
				}
			}
			catch (ArrayTypeMismatchException)
			{
				ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
			}
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x000AA440 File Offset: 0x000A8640
		private void EnsureCapacity(int min)
		{
			int num = (this.keys.Length == 0) ? 4 : (this.keys.Length * 2);
			if (num > 2146435071)
			{
				num = 2146435071;
			}
			if (num < min)
			{
				num = min;
			}
			this.Capacity = num;
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x000AA47F File Offset: 0x000A867F
		private TValue GetByIndex(int index)
		{
			if (index < 0 || index >= this._size)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_Index);
			}
			return this.values[index];
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x000AA4A3 File Offset: 0x000A86A3
		[__DynamicallyInvokable]
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return new SortedList<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x0600247B RID: 9339 RVA: 0x000AA4B1 File Offset: 0x000A86B1
		[__DynamicallyInvokable]
		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<!0, !1>>.GetEnumerator()
		{
			return new SortedList<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x000AA4BF File Offset: 0x000A86BF
		[__DynamicallyInvokable]
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new SortedList<TKey, TValue>.Enumerator(this, 2);
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x000AA4CD File Offset: 0x000A86CD
		[__DynamicallyInvokable]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new SortedList<TKey, TValue>.Enumerator(this, 1);
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x000AA4DB File Offset: 0x000A86DB
		private TKey GetKey(int index)
		{
			if (index < 0 || index >= this._size)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_Index);
			}
			return this.keys[index];
		}

		// Token: 0x17000935 RID: 2357
		[__DynamicallyInvokable]
		public TValue this[TKey key]
		{
			[__DynamicallyInvokable]
			get
			{
				int num = this.IndexOfKey(key);
				if (num >= 0)
				{
					return this.values[num];
				}
				ThrowHelper.ThrowKeyNotFoundException();
				return default(TValue);
			}
			[__DynamicallyInvokable]
			set
			{
				if (key == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
				}
				int num = Array.BinarySearch<TKey>(this.keys, 0, this._size, key, this.comparer);
				if (num >= 0)
				{
					this.values[num] = value;
					this.version++;
					return;
				}
				this.Insert(~num, key, value);
			}
		}

		// Token: 0x17000936 RID: 2358
		[__DynamicallyInvokable]
		object IDictionary.this[object key]
		{
			[__DynamicallyInvokable]
			get
			{
				if (SortedList<TKey, TValue>.IsCompatibleKey(key))
				{
					int num = this.IndexOfKey((TKey)((object)key));
					if (num >= 0)
					{
						return this.values[num];
					}
				}
				return null;
			}
			[__DynamicallyInvokable]
			set
			{
				if (!SortedList<TKey, TValue>.IsCompatibleKey(key))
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

		// Token: 0x06002483 RID: 9347 RVA: 0x000AA650 File Offset: 0x000A8850
		[__DynamicallyInvokable]
		public int IndexOfKey(TKey key)
		{
			if (key == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
			}
			int num = Array.BinarySearch<TKey>(this.keys, 0, this._size, key, this.comparer);
			if (num < 0)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x000AA68C File Offset: 0x000A888C
		[__DynamicallyInvokable]
		public int IndexOfValue(TValue value)
		{
			return Array.IndexOf<TValue>(this.values, value, 0, this._size);
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x000AA6A4 File Offset: 0x000A88A4
		private void Insert(int index, TKey key, TValue value)
		{
			if (this._size == this.keys.Length)
			{
				this.EnsureCapacity(this._size + 1);
			}
			if (index < this._size)
			{
				Array.Copy(this.keys, index, this.keys, index + 1, this._size - index);
				Array.Copy(this.values, index, this.values, index + 1, this._size - index);
			}
			this.keys[index] = key;
			this.values[index] = value;
			this._size++;
			this.version++;
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x000AA748 File Offset: 0x000A8948
		[__DynamicallyInvokable]
		public bool TryGetValue(TKey key, out TValue value)
		{
			int num = this.IndexOfKey(key);
			if (num >= 0)
			{
				value = this.values[num];
				return true;
			}
			value = default(TValue);
			return false;
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x000AA780 File Offset: 0x000A8980
		[__DynamicallyInvokable]
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this._size)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException(ExceptionArgument.index, ExceptionResource.ArgumentOutOfRange_Index);
			}
			this._size--;
			if (index < this._size)
			{
				Array.Copy(this.keys, index + 1, this.keys, index, this._size - index);
				Array.Copy(this.values, index + 1, this.values, index, this._size - index);
			}
			this.keys[this._size] = default(TKey);
			this.values[this._size] = default(TValue);
			this.version++;
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x000AA838 File Offset: 0x000A8A38
		[__DynamicallyInvokable]
		public bool Remove(TKey key)
		{
			int num = this.IndexOfKey(key);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
			return num >= 0;
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x000AA85F File Offset: 0x000A8A5F
		[__DynamicallyInvokable]
		void IDictionary.Remove(object key)
		{
			if (SortedList<TKey, TValue>.IsCompatibleKey(key))
			{
				this.Remove((TKey)((object)key));
			}
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x000AA878 File Offset: 0x000A8A78
		[__DynamicallyInvokable]
		public void TrimExcess()
		{
			int num = (int)((double)this.keys.Length * 0.9);
			if (this._size < num)
			{
				this.Capacity = this._size;
			}
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x000AA8AF File Offset: 0x000A8AAF
		private static bool IsCompatibleKey(object key)
		{
			if (key == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
			}
			return key is TKey;
		}

		// Token: 0x04001FFC RID: 8188
		private TKey[] keys;

		// Token: 0x04001FFD RID: 8189
		private TValue[] values;

		// Token: 0x04001FFE RID: 8190
		private int _size;

		// Token: 0x04001FFF RID: 8191
		private int version;

		// Token: 0x04002000 RID: 8192
		private IComparer<TKey> comparer;

		// Token: 0x04002001 RID: 8193
		private SortedList<TKey, TValue>.KeyList keyList;

		// Token: 0x04002002 RID: 8194
		private SortedList<TKey, TValue>.ValueList valueList;

		// Token: 0x04002003 RID: 8195
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04002004 RID: 8196
		private static TKey[] emptyKeys = new TKey[0];

		// Token: 0x04002005 RID: 8197
		private static TValue[] emptyValues = new TValue[0];

		// Token: 0x04002006 RID: 8198
		private const int _defaultCapacity = 4;

		// Token: 0x04002007 RID: 8199
		private const int MaxArrayLength = 2146435071;

		// Token: 0x020007F2 RID: 2034
		[Serializable]
		private struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator, IDictionaryEnumerator
		{
			// Token: 0x06004414 RID: 17428 RVA: 0x0011DA16 File Offset: 0x0011BC16
			internal Enumerator(SortedList<TKey, TValue> sortedList, int getEnumeratorRetType)
			{
				this._sortedList = sortedList;
				this.index = 0;
				this.version = this._sortedList.version;
				this.getEnumeratorRetType = getEnumeratorRetType;
				this.key = default(TKey);
				this.value = default(TValue);
			}

			// Token: 0x06004415 RID: 17429 RVA: 0x0011DA56 File Offset: 0x0011BC56
			public void Dispose()
			{
				this.index = 0;
				this.key = default(TKey);
				this.value = default(TValue);
			}

			// Token: 0x17000F6E RID: 3950
			// (get) Token: 0x06004416 RID: 17430 RVA: 0x0011DA77 File Offset: 0x0011BC77
			object IDictionaryEnumerator.Key
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return this.key;
				}
			}

			// Token: 0x06004417 RID: 17431 RVA: 0x0011DAA8 File Offset: 0x0011BCA8
			public bool MoveNext()
			{
				if (this.version != this._sortedList.version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				if (this.index < this._sortedList.Count)
				{
					this.key = this._sortedList.keys[this.index];
					this.value = this._sortedList.values[this.index];
					this.index++;
					return true;
				}
				this.index = this._sortedList.Count + 1;
				this.key = default(TKey);
				this.value = default(TValue);
				return false;
			}

			// Token: 0x17000F6F RID: 3951
			// (get) Token: 0x06004418 RID: 17432 RVA: 0x0011DB58 File Offset: 0x0011BD58
			DictionaryEntry IDictionaryEnumerator.Entry
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return new DictionaryEntry(this.key, this.value);
				}
			}

			// Token: 0x17000F70 RID: 3952
			// (get) Token: 0x06004419 RID: 17433 RVA: 0x0011DBA4 File Offset: 0x0011BDA4
			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					return new KeyValuePair<TKey, TValue>(this.key, this.value);
				}
			}

			// Token: 0x17000F71 RID: 3953
			// (get) Token: 0x0600441A RID: 17434 RVA: 0x0011DBB8 File Offset: 0x0011BDB8
			object IEnumerator.Current
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					if (this.getEnumeratorRetType == 2)
					{
						return new DictionaryEntry(this.key, this.value);
					}
					return new KeyValuePair<TKey, TValue>(this.key, this.value);
				}
			}

			// Token: 0x17000F72 RID: 3954
			// (get) Token: 0x0600441B RID: 17435 RVA: 0x0011DC29 File Offset: 0x0011BE29
			object IDictionaryEnumerator.Value
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return this.value;
				}
			}

			// Token: 0x0600441C RID: 17436 RVA: 0x0011DC5A File Offset: 0x0011BE5A
			void IEnumerator.Reset()
			{
				if (this.version != this._sortedList.version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				this.index = 0;
				this.key = default(TKey);
				this.value = default(TValue);
			}

			// Token: 0x040034FF RID: 13567
			private SortedList<TKey, TValue> _sortedList;

			// Token: 0x04003500 RID: 13568
			private TKey key;

			// Token: 0x04003501 RID: 13569
			private TValue value;

			// Token: 0x04003502 RID: 13570
			private int index;

			// Token: 0x04003503 RID: 13571
			private int version;

			// Token: 0x04003504 RID: 13572
			private int getEnumeratorRetType;

			// Token: 0x04003505 RID: 13573
			internal const int KeyValuePair = 1;

			// Token: 0x04003506 RID: 13574
			internal const int DictEntry = 2;
		}

		// Token: 0x020007F3 RID: 2035
		[Serializable]
		private sealed class SortedListKeyEnumerator : IEnumerator<TKey>, IDisposable, IEnumerator
		{
			// Token: 0x0600441D RID: 17437 RVA: 0x0011DC95 File Offset: 0x0011BE95
			internal SortedListKeyEnumerator(SortedList<TKey, TValue> sortedList)
			{
				this._sortedList = sortedList;
				this.version = sortedList.version;
			}

			// Token: 0x0600441E RID: 17438 RVA: 0x0011DCB0 File Offset: 0x0011BEB0
			public void Dispose()
			{
				this.index = 0;
				this.currentKey = default(TKey);
			}

			// Token: 0x0600441F RID: 17439 RVA: 0x0011DCC8 File Offset: 0x0011BEC8
			public bool MoveNext()
			{
				if (this.version != this._sortedList.version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				if (this.index < this._sortedList.Count)
				{
					this.currentKey = this._sortedList.keys[this.index];
					this.index++;
					return true;
				}
				this.index = this._sortedList.Count + 1;
				this.currentKey = default(TKey);
				return false;
			}

			// Token: 0x17000F73 RID: 3955
			// (get) Token: 0x06004420 RID: 17440 RVA: 0x0011DD4E File Offset: 0x0011BF4E
			public TKey Current
			{
				get
				{
					return this.currentKey;
				}
			}

			// Token: 0x17000F74 RID: 3956
			// (get) Token: 0x06004421 RID: 17441 RVA: 0x0011DD56 File Offset: 0x0011BF56
			object IEnumerator.Current
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return this.currentKey;
				}
			}

			// Token: 0x06004422 RID: 17442 RVA: 0x0011DD87 File Offset: 0x0011BF87
			void IEnumerator.Reset()
			{
				if (this.version != this._sortedList.version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				this.index = 0;
				this.currentKey = default(TKey);
			}

			// Token: 0x04003507 RID: 13575
			private SortedList<TKey, TValue> _sortedList;

			// Token: 0x04003508 RID: 13576
			private int index;

			// Token: 0x04003509 RID: 13577
			private int version;

			// Token: 0x0400350A RID: 13578
			private TKey currentKey;
		}

		// Token: 0x020007F4 RID: 2036
		[Serializable]
		private sealed class SortedListValueEnumerator : IEnumerator<TValue>, IDisposable, IEnumerator
		{
			// Token: 0x06004423 RID: 17443 RVA: 0x0011DDB6 File Offset: 0x0011BFB6
			internal SortedListValueEnumerator(SortedList<TKey, TValue> sortedList)
			{
				this._sortedList = sortedList;
				this.version = sortedList.version;
			}

			// Token: 0x06004424 RID: 17444 RVA: 0x0011DDD1 File Offset: 0x0011BFD1
			public void Dispose()
			{
				this.index = 0;
				this.currentValue = default(TValue);
			}

			// Token: 0x06004425 RID: 17445 RVA: 0x0011DDE8 File Offset: 0x0011BFE8
			public bool MoveNext()
			{
				if (this.version != this._sortedList.version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				if (this.index < this._sortedList.Count)
				{
					this.currentValue = this._sortedList.values[this.index];
					this.index++;
					return true;
				}
				this.index = this._sortedList.Count + 1;
				this.currentValue = default(TValue);
				return false;
			}

			// Token: 0x17000F75 RID: 3957
			// (get) Token: 0x06004426 RID: 17446 RVA: 0x0011DE6E File Offset: 0x0011C06E
			public TValue Current
			{
				get
				{
					return this.currentValue;
				}
			}

			// Token: 0x17000F76 RID: 3958
			// (get) Token: 0x06004427 RID: 17447 RVA: 0x0011DE76 File Offset: 0x0011C076
			object IEnumerator.Current
			{
				get
				{
					if (this.index == 0 || this.index == this._sortedList.Count + 1)
					{
						ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumOpCantHappen);
					}
					return this.currentValue;
				}
			}

			// Token: 0x06004428 RID: 17448 RVA: 0x0011DEA7 File Offset: 0x0011C0A7
			void IEnumerator.Reset()
			{
				if (this.version != this._sortedList.version)
				{
					ThrowHelper.ThrowInvalidOperationException(ExceptionResource.InvalidOperation_EnumFailedVersion);
				}
				this.index = 0;
				this.currentValue = default(TValue);
			}

			// Token: 0x0400350B RID: 13579
			private SortedList<TKey, TValue> _sortedList;

			// Token: 0x0400350C RID: 13580
			private int index;

			// Token: 0x0400350D RID: 13581
			private int version;

			// Token: 0x0400350E RID: 13582
			private TValue currentValue;
		}

		// Token: 0x020007F5 RID: 2037
		[DebuggerTypeProxy(typeof(System_DictionaryKeyCollectionDebugView<, >))]
		[DebuggerDisplay("Count = {Count}")]
		[Serializable]
		private sealed class KeyList : IList<TKey>, ICollection<!0>, IEnumerable<!0>, IEnumerable, ICollection
		{
			// Token: 0x06004429 RID: 17449 RVA: 0x0011DED6 File Offset: 0x0011C0D6
			internal KeyList(SortedList<TKey, TValue> dictionary)
			{
				this._dict = dictionary;
			}

			// Token: 0x17000F77 RID: 3959
			// (get) Token: 0x0600442A RID: 17450 RVA: 0x0011DEE5 File Offset: 0x0011C0E5
			public int Count
			{
				get
				{
					return this._dict._size;
				}
			}

			// Token: 0x17000F78 RID: 3960
			// (get) Token: 0x0600442B RID: 17451 RVA: 0x0011DEF2 File Offset: 0x0011C0F2
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000F79 RID: 3961
			// (get) Token: 0x0600442C RID: 17452 RVA: 0x0011DEF5 File Offset: 0x0011C0F5
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000F7A RID: 3962
			// (get) Token: 0x0600442D RID: 17453 RVA: 0x0011DEF8 File Offset: 0x0011C0F8
			object ICollection.SyncRoot
			{
				get
				{
					return ((ICollection)this._dict).SyncRoot;
				}
			}

			// Token: 0x0600442E RID: 17454 RVA: 0x0011DF05 File Offset: 0x0011C105
			public void Add(TKey key)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x0600442F RID: 17455 RVA: 0x0011DF0E File Offset: 0x0011C10E
			public void Clear()
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x06004430 RID: 17456 RVA: 0x0011DF17 File Offset: 0x0011C117
			public bool Contains(TKey key)
			{
				return this._dict.ContainsKey(key);
			}

			// Token: 0x06004431 RID: 17457 RVA: 0x0011DF25 File Offset: 0x0011C125
			public void CopyTo(TKey[] array, int arrayIndex)
			{
				Array.Copy(this._dict.keys, 0, array, arrayIndex, this._dict.Count);
			}

			// Token: 0x06004432 RID: 17458 RVA: 0x0011DF48 File Offset: 0x0011C148
			void ICollection.CopyTo(Array array, int arrayIndex)
			{
				if (array != null && array.Rank != 1)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_RankMultiDimNotSupported);
				}
				try
				{
					Array.Copy(this._dict.keys, 0, array, arrayIndex, this._dict.Count);
				}
				catch (ArrayTypeMismatchException)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
				}
			}

			// Token: 0x06004433 RID: 17459 RVA: 0x0011DFA4 File Offset: 0x0011C1A4
			public void Insert(int index, TKey value)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x17000F7B RID: 3963
			public TKey this[int index]
			{
				get
				{
					return this._dict.GetKey(index);
				}
				set
				{
					ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_KeyCollectionSet);
				}
			}

			// Token: 0x06004436 RID: 17462 RVA: 0x0011DFC4 File Offset: 0x0011C1C4
			public IEnumerator<TKey> GetEnumerator()
			{
				return new SortedList<TKey, TValue>.SortedListKeyEnumerator(this._dict);
			}

			// Token: 0x06004437 RID: 17463 RVA: 0x0011DFD1 File Offset: 0x0011C1D1
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new SortedList<TKey, TValue>.SortedListKeyEnumerator(this._dict);
			}

			// Token: 0x06004438 RID: 17464 RVA: 0x0011DFE0 File Offset: 0x0011C1E0
			public int IndexOf(TKey key)
			{
				if (key == null)
				{
					ThrowHelper.ThrowArgumentNullException(ExceptionArgument.key);
				}
				int num = Array.BinarySearch<TKey>(this._dict.keys, 0, this._dict.Count, key, this._dict.comparer);
				if (num >= 0)
				{
					return num;
				}
				return -1;
			}

			// Token: 0x06004439 RID: 17465 RVA: 0x0011E02B File Offset: 0x0011C22B
			public bool Remove(TKey key)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
				return false;
			}

			// Token: 0x0600443A RID: 17466 RVA: 0x0011E035 File Offset: 0x0011C235
			public void RemoveAt(int index)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x0400350F RID: 13583
			private SortedList<TKey, TValue> _dict;
		}

		// Token: 0x020007F6 RID: 2038
		[DebuggerTypeProxy(typeof(System_DictionaryValueCollectionDebugView<, >))]
		[DebuggerDisplay("Count = {Count}")]
		[Serializable]
		private sealed class ValueList : IList<TValue>, ICollection<TValue>, IEnumerable<TValue>, IEnumerable, ICollection
		{
			// Token: 0x0600443B RID: 17467 RVA: 0x0011E03E File Offset: 0x0011C23E
			internal ValueList(SortedList<TKey, TValue> dictionary)
			{
				this._dict = dictionary;
			}

			// Token: 0x17000F7C RID: 3964
			// (get) Token: 0x0600443C RID: 17468 RVA: 0x0011E04D File Offset: 0x0011C24D
			public int Count
			{
				get
				{
					return this._dict._size;
				}
			}

			// Token: 0x17000F7D RID: 3965
			// (get) Token: 0x0600443D RID: 17469 RVA: 0x0011E05A File Offset: 0x0011C25A
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000F7E RID: 3966
			// (get) Token: 0x0600443E RID: 17470 RVA: 0x0011E05D File Offset: 0x0011C25D
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000F7F RID: 3967
			// (get) Token: 0x0600443F RID: 17471 RVA: 0x0011E060 File Offset: 0x0011C260
			object ICollection.SyncRoot
			{
				get
				{
					return ((ICollection)this._dict).SyncRoot;
				}
			}

			// Token: 0x06004440 RID: 17472 RVA: 0x0011E06D File Offset: 0x0011C26D
			public void Add(TValue key)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x06004441 RID: 17473 RVA: 0x0011E076 File Offset: 0x0011C276
			public void Clear()
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x06004442 RID: 17474 RVA: 0x0011E07F File Offset: 0x0011C27F
			public bool Contains(TValue value)
			{
				return this._dict.ContainsValue(value);
			}

			// Token: 0x06004443 RID: 17475 RVA: 0x0011E08D File Offset: 0x0011C28D
			public void CopyTo(TValue[] array, int arrayIndex)
			{
				Array.Copy(this._dict.values, 0, array, arrayIndex, this._dict.Count);
			}

			// Token: 0x06004444 RID: 17476 RVA: 0x0011E0B0 File Offset: 0x0011C2B0
			void ICollection.CopyTo(Array array, int arrayIndex)
			{
				if (array != null && array.Rank != 1)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Arg_RankMultiDimNotSupported);
				}
				try
				{
					Array.Copy(this._dict.values, 0, array, arrayIndex, this._dict.Count);
				}
				catch (ArrayTypeMismatchException)
				{
					ThrowHelper.ThrowArgumentException(ExceptionResource.Argument_InvalidArrayType);
				}
			}

			// Token: 0x06004445 RID: 17477 RVA: 0x0011E10C File Offset: 0x0011C30C
			public void Insert(int index, TValue value)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x17000F80 RID: 3968
			public TValue this[int index]
			{
				get
				{
					return this._dict.GetByIndex(index);
				}
				set
				{
					ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
				}
			}

			// Token: 0x06004448 RID: 17480 RVA: 0x0011E12C File Offset: 0x0011C32C
			public IEnumerator<TValue> GetEnumerator()
			{
				return new SortedList<TKey, TValue>.SortedListValueEnumerator(this._dict);
			}

			// Token: 0x06004449 RID: 17481 RVA: 0x0011E139 File Offset: 0x0011C339
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new SortedList<TKey, TValue>.SortedListValueEnumerator(this._dict);
			}

			// Token: 0x0600444A RID: 17482 RVA: 0x0011E146 File Offset: 0x0011C346
			public int IndexOf(TValue value)
			{
				return Array.IndexOf<TValue>(this._dict.values, value, 0, this._dict.Count);
			}

			// Token: 0x0600444B RID: 17483 RVA: 0x0011E165 File Offset: 0x0011C365
			public bool Remove(TValue value)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
				return false;
			}

			// Token: 0x0600444C RID: 17484 RVA: 0x0011E16F File Offset: 0x0011C36F
			public void RemoveAt(int index)
			{
				ThrowHelper.ThrowNotSupportedException(ExceptionResource.NotSupported_SortedListNestedWrite);
			}

			// Token: 0x04003510 RID: 13584
			private SortedList<TKey, TValue> _dict;
		}
	}
}
