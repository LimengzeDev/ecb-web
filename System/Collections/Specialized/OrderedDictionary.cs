using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;

namespace System.Collections.Specialized
{
	// Token: 0x020003B3 RID: 947
	[Serializable]
	public class OrderedDictionary : IOrderedDictionary, IDictionary, ICollection, IEnumerable, ISerializable, IDeserializationCallback
	{
		// Token: 0x06002381 RID: 9089 RVA: 0x000A7D62 File Offset: 0x000A5F62
		public OrderedDictionary() : this(0)
		{
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x000A7D6B File Offset: 0x000A5F6B
		public OrderedDictionary(int capacity) : this(capacity, null)
		{
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x000A7D75 File Offset: 0x000A5F75
		public OrderedDictionary(IEqualityComparer comparer) : this(0, comparer)
		{
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x000A7D7F File Offset: 0x000A5F7F
		public OrderedDictionary(int capacity, IEqualityComparer comparer)
		{
			this._initialCapacity = capacity;
			this._comparer = comparer;
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x000A7D98 File Offset: 0x000A5F98
		private OrderedDictionary(OrderedDictionary dictionary)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this._readOnly = true;
			this._objectsArray = dictionary._objectsArray;
			this._objectsTable = dictionary._objectsTable;
			this._comparer = dictionary._comparer;
			this._initialCapacity = dictionary._initialCapacity;
		}

		// Token: 0x06002386 RID: 9094 RVA: 0x000A7DF0 File Offset: 0x000A5FF0
		protected OrderedDictionary(SerializationInfo info, StreamingContext context)
		{
			this._siInfo = info;
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06002387 RID: 9095 RVA: 0x000A7DFF File Offset: 0x000A5FFF
		public int Count
		{
			get
			{
				return this.objectsArray.Count;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06002388 RID: 9096 RVA: 0x000A7E0C File Offset: 0x000A600C
		bool IDictionary.IsFixedSize
		{
			get
			{
				return this._readOnly;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06002389 RID: 9097 RVA: 0x000A7E14 File Offset: 0x000A6014
		public bool IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x0600238A RID: 9098 RVA: 0x000A7E1C File Offset: 0x000A601C
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x0600238B RID: 9099 RVA: 0x000A7E1F File Offset: 0x000A601F
		public ICollection Keys
		{
			get
			{
				return new OrderedDictionary.OrderedDictionaryKeyValueCollection(this.objectsArray, true);
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x0600238C RID: 9100 RVA: 0x000A7E2D File Offset: 0x000A602D
		private ArrayList objectsArray
		{
			get
			{
				if (this._objectsArray == null)
				{
					this._objectsArray = new ArrayList(this._initialCapacity);
				}
				return this._objectsArray;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x0600238D RID: 9101 RVA: 0x000A7E4E File Offset: 0x000A604E
		private Hashtable objectsTable
		{
			get
			{
				if (this._objectsTable == null)
				{
					this._objectsTable = new Hashtable(this._initialCapacity, this._comparer);
				}
				return this._objectsTable;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600238E RID: 9102 RVA: 0x000A7E75 File Offset: 0x000A6075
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

		// Token: 0x170008FF RID: 2303
		public object this[int index]
		{
			get
			{
				return ((DictionaryEntry)this.objectsArray[index]).Value;
			}
			set
			{
				if (this._readOnly)
				{
					throw new NotSupportedException(SR.GetString("OrderedDictionary_ReadOnly"));
				}
				if (index < 0 || index >= this.objectsArray.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				object key = ((DictionaryEntry)this.objectsArray[index]).Key;
				this.objectsArray[index] = new DictionaryEntry(key, value);
				this.objectsTable[key] = value;
			}
		}

		// Token: 0x17000900 RID: 2304
		public object this[object key]
		{
			get
			{
				return this.objectsTable[key];
			}
			set
			{
				if (this._readOnly)
				{
					throw new NotSupportedException(SR.GetString("OrderedDictionary_ReadOnly"));
				}
				if (this.objectsTable.Contains(key))
				{
					this.objectsTable[key] = value;
					this.objectsArray[this.IndexOfKey(key)] = new DictionaryEntry(key, value);
					return;
				}
				this.Add(key, value);
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002393 RID: 9107 RVA: 0x000A7FB7 File Offset: 0x000A61B7
		public ICollection Values
		{
			get
			{
				return new OrderedDictionary.OrderedDictionaryKeyValueCollection(this.objectsArray, false);
			}
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x000A7FC5 File Offset: 0x000A61C5
		public void Add(object key, object value)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("OrderedDictionary_ReadOnly"));
			}
			this.objectsTable.Add(key, value);
			this.objectsArray.Add(new DictionaryEntry(key, value));
		}

		// Token: 0x06002395 RID: 9109 RVA: 0x000A8004 File Offset: 0x000A6204
		public void Clear()
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("OrderedDictionary_ReadOnly"));
			}
			this.objectsTable.Clear();
			this.objectsArray.Clear();
		}

		// Token: 0x06002396 RID: 9110 RVA: 0x000A8034 File Offset: 0x000A6234
		public OrderedDictionary AsReadOnly()
		{
			return new OrderedDictionary(this);
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x000A803C File Offset: 0x000A623C
		public bool Contains(object key)
		{
			return this.objectsTable.Contains(key);
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x000A804A File Offset: 0x000A624A
		public void CopyTo(Array array, int index)
		{
			this.objectsTable.CopyTo(array, index);
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x000A805C File Offset: 0x000A625C
		private int IndexOfKey(object key)
		{
			for (int i = 0; i < this.objectsArray.Count; i++)
			{
				object key2 = ((DictionaryEntry)this.objectsArray[i]).Key;
				if (this._comparer != null)
				{
					if (this._comparer.Equals(key2, key))
					{
						return i;
					}
				}
				else if (key2.Equals(key))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x000A80C0 File Offset: 0x000A62C0
		public void Insert(int index, object key, object value)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("OrderedDictionary_ReadOnly"));
			}
			if (index > this.Count || index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.objectsTable.Add(key, value);
			this.objectsArray.Insert(index, new DictionaryEntry(key, value));
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x000A8124 File Offset: 0x000A6324
		protected virtual void OnDeserialization(object sender)
		{
			if (this._siInfo == null)
			{
				throw new SerializationException(SR.GetString("Serialization_InvalidOnDeser"));
			}
			this._comparer = (IEqualityComparer)this._siInfo.GetValue("KeyComparer", typeof(IEqualityComparer));
			this._readOnly = this._siInfo.GetBoolean("ReadOnly");
			this._initialCapacity = this._siInfo.GetInt32("InitialCapacity");
			object[] array = (object[])this._siInfo.GetValue("ArrayList", typeof(object[]));
			if (array != null)
			{
				foreach (object obj in array)
				{
					DictionaryEntry dictionaryEntry;
					try
					{
						dictionaryEntry = (DictionaryEntry)obj;
					}
					catch
					{
						throw new SerializationException(SR.GetString("OrderedDictionary_SerializationMismatch"));
					}
					this.objectsArray.Add(dictionaryEntry);
					this.objectsTable.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				}
			}
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x000A8228 File Offset: 0x000A6428
		public void RemoveAt(int index)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("OrderedDictionary_ReadOnly"));
			}
			if (index >= this.Count || index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			object key = ((DictionaryEntry)this.objectsArray[index]).Key;
			this.objectsArray.RemoveAt(index);
			this.objectsTable.Remove(key);
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x000A8298 File Offset: 0x000A6498
		public void Remove(object key)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("OrderedDictionary_ReadOnly"));
			}
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			int num = this.IndexOfKey(key);
			if (num < 0)
			{
				return;
			}
			this.objectsTable.Remove(key);
			this.objectsArray.RemoveAt(num);
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x000A82F0 File Offset: 0x000A64F0
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return new OrderedDictionary.OrderedDictionaryEnumerator(this.objectsArray, 3);
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x000A82FE File Offset: 0x000A64FE
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new OrderedDictionary.OrderedDictionaryEnumerator(this.objectsArray, 3);
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x000A830C File Offset: 0x000A650C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("KeyComparer", this._comparer, typeof(IEqualityComparer));
			info.AddValue("ReadOnly", this._readOnly);
			info.AddValue("InitialCapacity", this._initialCapacity);
			object[] array = new object[this.Count];
			this._objectsArray.CopyTo(array);
			info.AddValue("ArrayList", array);
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x000A8388 File Offset: 0x000A6588
		void IDeserializationCallback.OnDeserialization(object sender)
		{
			this.OnDeserialization(sender);
		}

		// Token: 0x04001FC8 RID: 8136
		private ArrayList _objectsArray;

		// Token: 0x04001FC9 RID: 8137
		private Hashtable _objectsTable;

		// Token: 0x04001FCA RID: 8138
		private int _initialCapacity;

		// Token: 0x04001FCB RID: 8139
		private IEqualityComparer _comparer;

		// Token: 0x04001FCC RID: 8140
		private bool _readOnly;

		// Token: 0x04001FCD RID: 8141
		private object _syncRoot;

		// Token: 0x04001FCE RID: 8142
		private SerializationInfo _siInfo;

		// Token: 0x04001FCF RID: 8143
		private const string KeyComparerName = "KeyComparer";

		// Token: 0x04001FD0 RID: 8144
		private const string ArrayListName = "ArrayList";

		// Token: 0x04001FD1 RID: 8145
		private const string ReadOnlyName = "ReadOnly";

		// Token: 0x04001FD2 RID: 8146
		private const string InitCapacityName = "InitialCapacity";

		// Token: 0x020007EC RID: 2028
		private class OrderedDictionaryEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x060043E2 RID: 17378 RVA: 0x0011D0D6 File Offset: 0x0011B2D6
			internal OrderedDictionaryEnumerator(ArrayList array, int objectReturnType)
			{
				this.arrayEnumerator = array.GetEnumerator();
				this._objectReturnType = objectReturnType;
			}

			// Token: 0x17000F5D RID: 3933
			// (get) Token: 0x060043E3 RID: 17379 RVA: 0x0011D0F4 File Offset: 0x0011B2F4
			public object Current
			{
				get
				{
					if (this._objectReturnType == 1)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)this.arrayEnumerator.Current;
						return dictionaryEntry.Key;
					}
					if (this._objectReturnType == 2)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)this.arrayEnumerator.Current;
						return dictionaryEntry.Value;
					}
					return this.Entry;
				}
			}

			// Token: 0x17000F5E RID: 3934
			// (get) Token: 0x060043E4 RID: 17380 RVA: 0x0011D150 File Offset: 0x0011B350
			public DictionaryEntry Entry
			{
				get
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)this.arrayEnumerator.Current;
					object key = dictionaryEntry.Key;
					dictionaryEntry = (DictionaryEntry)this.arrayEnumerator.Current;
					return new DictionaryEntry(key, dictionaryEntry.Value);
				}
			}

			// Token: 0x17000F5F RID: 3935
			// (get) Token: 0x060043E5 RID: 17381 RVA: 0x0011D194 File Offset: 0x0011B394
			public object Key
			{
				get
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)this.arrayEnumerator.Current;
					return dictionaryEntry.Key;
				}
			}

			// Token: 0x17000F60 RID: 3936
			// (get) Token: 0x060043E6 RID: 17382 RVA: 0x0011D1BC File Offset: 0x0011B3BC
			public object Value
			{
				get
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)this.arrayEnumerator.Current;
					return dictionaryEntry.Value;
				}
			}

			// Token: 0x060043E7 RID: 17383 RVA: 0x0011D1E1 File Offset: 0x0011B3E1
			public bool MoveNext()
			{
				return this.arrayEnumerator.MoveNext();
			}

			// Token: 0x060043E8 RID: 17384 RVA: 0x0011D1EE File Offset: 0x0011B3EE
			public void Reset()
			{
				this.arrayEnumerator.Reset();
			}

			// Token: 0x040034E6 RID: 13542
			private int _objectReturnType;

			// Token: 0x040034E7 RID: 13543
			internal const int Keys = 1;

			// Token: 0x040034E8 RID: 13544
			internal const int Values = 2;

			// Token: 0x040034E9 RID: 13545
			internal const int DictionaryEntry = 3;

			// Token: 0x040034EA RID: 13546
			private IEnumerator arrayEnumerator;
		}

		// Token: 0x020007ED RID: 2029
		private class OrderedDictionaryKeyValueCollection : ICollection, IEnumerable
		{
			// Token: 0x060043E9 RID: 17385 RVA: 0x0011D1FB File Offset: 0x0011B3FB
			public OrderedDictionaryKeyValueCollection(ArrayList array, bool isKeys)
			{
				this._objects = array;
				this.isKeys = isKeys;
			}

			// Token: 0x060043EA RID: 17386 RVA: 0x0011D214 File Offset: 0x0011B414
			void ICollection.CopyTo(Array array, int index)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				foreach (object obj in this._objects)
				{
					array.SetValue(this.isKeys ? ((DictionaryEntry)obj).Key : ((DictionaryEntry)obj).Value, index);
					index++;
				}
			}

			// Token: 0x17000F61 RID: 3937
			// (get) Token: 0x060043EB RID: 17387 RVA: 0x0011D2B0 File Offset: 0x0011B4B0
			int ICollection.Count
			{
				get
				{
					return this._objects.Count;
				}
			}

			// Token: 0x17000F62 RID: 3938
			// (get) Token: 0x060043EC RID: 17388 RVA: 0x0011D2BD File Offset: 0x0011B4BD
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000F63 RID: 3939
			// (get) Token: 0x060043ED RID: 17389 RVA: 0x0011D2C0 File Offset: 0x0011B4C0
			object ICollection.SyncRoot
			{
				get
				{
					return this._objects.SyncRoot;
				}
			}

			// Token: 0x060043EE RID: 17390 RVA: 0x0011D2CD File Offset: 0x0011B4CD
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new OrderedDictionary.OrderedDictionaryEnumerator(this._objects, this.isKeys ? 1 : 2);
			}

			// Token: 0x040034EB RID: 13547
			private ArrayList _objects;

			// Token: 0x040034EC RID: 13548
			private bool isKeys;
		}
	}
}
