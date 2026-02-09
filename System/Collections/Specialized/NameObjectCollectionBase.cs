using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;

namespace System.Collections.Specialized
{
	// Token: 0x020003AD RID: 941
	[Serializable]
	public abstract class NameObjectCollectionBase : ICollection, IEnumerable, ISerializable, IDeserializationCallback
	{
		// Token: 0x0600231E RID: 8990 RVA: 0x000A6731 File Offset: 0x000A4931
		protected NameObjectCollectionBase() : this(NameObjectCollectionBase.defaultComparer)
		{
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x000A6740 File Offset: 0x000A4940
		protected NameObjectCollectionBase(IEqualityComparer equalityComparer)
		{
			IEqualityComparer keyComparer;
			if (equalityComparer != null)
			{
				keyComparer = equalityComparer;
			}
			else
			{
				IEqualityComparer equalityComparer2 = NameObjectCollectionBase.defaultComparer;
				keyComparer = equalityComparer2;
			}
			this._keyComparer = keyComparer;
			this.Reset();
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x000A676C File Offset: 0x000A496C
		protected NameObjectCollectionBase(int capacity, IEqualityComparer equalityComparer) : this(equalityComparer)
		{
			this.Reset(capacity);
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x000A677C File Offset: 0x000A497C
		[Obsolete("Please use NameObjectCollectionBase(IEqualityComparer) instead.")]
		protected NameObjectCollectionBase(IHashCodeProvider hashProvider, IComparer comparer)
		{
			this._keyComparer = new CompatibleComparer(comparer, hashProvider);
			this.Reset();
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x000A6797 File Offset: 0x000A4997
		[Obsolete("Please use NameObjectCollectionBase(Int32, IEqualityComparer) instead.")]
		protected NameObjectCollectionBase(int capacity, IHashCodeProvider hashProvider, IComparer comparer)
		{
			this._keyComparer = new CompatibleComparer(comparer, hashProvider);
			this.Reset(capacity);
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x000A67B3 File Offset: 0x000A49B3
		protected NameObjectCollectionBase(int capacity)
		{
			this._keyComparer = StringComparer.InvariantCultureIgnoreCase;
			this.Reset(capacity);
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x000A67CD File Offset: 0x000A49CD
		internal NameObjectCollectionBase(DBNull dummy)
		{
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x000A67D5 File Offset: 0x000A49D5
		protected NameObjectCollectionBase(SerializationInfo info, StreamingContext context)
		{
			this._serializationInfo = info;
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x000A67E4 File Offset: 0x000A49E4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("ReadOnly", this._readOnly);
			if (this._keyComparer == NameObjectCollectionBase.defaultComparer)
			{
				info.AddValue("HashProvider", CompatibleComparer.DefaultHashCodeProvider, typeof(IHashCodeProvider));
				info.AddValue("Comparer", CompatibleComparer.DefaultComparer, typeof(IComparer));
			}
			else if (this._keyComparer == null)
			{
				info.AddValue("HashProvider", null, typeof(IHashCodeProvider));
				info.AddValue("Comparer", null, typeof(IComparer));
			}
			else if (this._keyComparer is CompatibleComparer)
			{
				CompatibleComparer compatibleComparer = (CompatibleComparer)this._keyComparer;
				info.AddValue("HashProvider", compatibleComparer.HashCodeProvider, typeof(IHashCodeProvider));
				info.AddValue("Comparer", compatibleComparer.Comparer, typeof(IComparer));
			}
			else
			{
				info.AddValue("KeyComparer", this._keyComparer, typeof(IEqualityComparer));
			}
			int count = this._entriesArray.Count;
			info.AddValue("Count", count);
			string[] array = new string[count];
			object[] array2 = new object[count];
			for (int i = 0; i < count; i++)
			{
				NameObjectCollectionBase.NameObjectEntry nameObjectEntry = (NameObjectCollectionBase.NameObjectEntry)this._entriesArray[i];
				array[i] = nameObjectEntry.Key;
				array2[i] = nameObjectEntry.Value;
			}
			info.AddValue("Keys", array, typeof(string[]));
			info.AddValue("Values", array2, typeof(object[]));
			info.AddValue("Version", this._version);
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x000A6998 File Offset: 0x000A4B98
		public virtual void OnDeserialization(object sender)
		{
			if (this._keyComparer != null)
			{
				return;
			}
			if (this._serializationInfo == null)
			{
				throw new SerializationException();
			}
			SerializationInfo serializationInfo = this._serializationInfo;
			this._serializationInfo = null;
			bool readOnly = false;
			int num = 0;
			string[] array = null;
			object[] array2 = null;
			IHashCodeProvider hashCodeProvider = null;
			IComparer comparer = null;
			bool flag = false;
			int version = 0;
			SerializationInfoEnumerator enumerator = serializationInfo.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string name = enumerator.Name;
				uint num2 = <PrivateImplementationDetails>.ComputeStringHash(name);
				if (num2 <= 1573770551U)
				{
					if (num2 <= 1202781175U)
					{
						if (num2 != 891156946U)
						{
							if (num2 == 1202781175U)
							{
								if (name == "ReadOnly")
								{
									readOnly = serializationInfo.GetBoolean("ReadOnly");
								}
							}
						}
						else if (name == "Comparer")
						{
							comparer = (IComparer)serializationInfo.GetValue("Comparer", typeof(IComparer));
						}
					}
					else if (num2 != 1228509323U)
					{
						if (num2 == 1573770551U)
						{
							if (name == "Version")
							{
								flag = true;
								version = serializationInfo.GetInt32("Version");
							}
						}
					}
					else if (name == "KeyComparer")
					{
						this._keyComparer = (IEqualityComparer)serializationInfo.GetValue("KeyComparer", typeof(IEqualityComparer));
					}
				}
				else if (num2 <= 1944240600U)
				{
					if (num2 != 1613443821U)
					{
						if (num2 == 1944240600U)
						{
							if (name == "HashProvider")
							{
								hashCodeProvider = (IHashCodeProvider)serializationInfo.GetValue("HashProvider", typeof(IHashCodeProvider));
							}
						}
					}
					else if (name == "Keys")
					{
						array = (string[])serializationInfo.GetValue("Keys", typeof(string[]));
					}
				}
				else if (num2 != 2370642523U)
				{
					if (num2 == 3790059668U)
					{
						if (name == "Count")
						{
							num = serializationInfo.GetInt32("Count");
						}
					}
				}
				else if (name == "Values")
				{
					array2 = (object[])serializationInfo.GetValue("Values", typeof(object[]));
				}
			}
			if (this._keyComparer == null)
			{
				if (comparer == null || hashCodeProvider == null)
				{
					throw new SerializationException();
				}
				this._keyComparer = new CompatibleComparer(comparer, hashCodeProvider);
			}
			if (array == null || array2 == null)
			{
				throw new SerializationException();
			}
			this.Reset(num);
			for (int i = 0; i < num; i++)
			{
				this.BaseAdd(array[i], array2[i]);
			}
			this._readOnly = readOnly;
			if (flag)
			{
				this._version = version;
			}
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x000A6C76 File Offset: 0x000A4E76
		private void Reset()
		{
			this._entriesArray = new ArrayList();
			this._entriesTable = new Hashtable(this._keyComparer);
			this._nullKeyEntry = null;
			this._version++;
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x000A6CAD File Offset: 0x000A4EAD
		private void Reset(int capacity)
		{
			this._entriesArray = new ArrayList(capacity);
			this._entriesTable = new Hashtable(capacity, this._keyComparer);
			this._nullKeyEntry = null;
			this._version++;
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x000A6CE6 File Offset: 0x000A4EE6
		private NameObjectCollectionBase.NameObjectEntry FindEntry(string key)
		{
			if (key != null)
			{
				return (NameObjectCollectionBase.NameObjectEntry)this._entriesTable[key];
			}
			return this._nullKeyEntry;
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x0600232B RID: 9003 RVA: 0x000A6D07 File Offset: 0x000A4F07
		// (set) Token: 0x0600232C RID: 9004 RVA: 0x000A6D0F File Offset: 0x000A4F0F
		internal IEqualityComparer Comparer
		{
			get
			{
				return this._keyComparer;
			}
			set
			{
				this._keyComparer = value;
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x0600232D RID: 9005 RVA: 0x000A6D18 File Offset: 0x000A4F18
		// (set) Token: 0x0600232E RID: 9006 RVA: 0x000A6D20 File Offset: 0x000A4F20
		protected bool IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
			set
			{
				this._readOnly = value;
			}
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x000A6D29 File Offset: 0x000A4F29
		protected bool BaseHasKeys()
		{
			return this._entriesTable.Count > 0;
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x000A6D3C File Offset: 0x000A4F3C
		protected void BaseAdd(string name, object value)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			NameObjectCollectionBase.NameObjectEntry nameObjectEntry = new NameObjectCollectionBase.NameObjectEntry(name, value);
			if (name != null)
			{
				if (this._entriesTable[name] == null)
				{
					this._entriesTable.Add(name, nameObjectEntry);
				}
			}
			else if (this._nullKeyEntry == null)
			{
				this._nullKeyEntry = nameObjectEntry;
			}
			this._entriesArray.Add(nameObjectEntry);
			this._version++;
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x000A6DBC File Offset: 0x000A4FBC
		protected void BaseRemove(string name)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			if (name != null)
			{
				this._entriesTable.Remove(name);
				for (int i = this._entriesArray.Count - 1; i >= 0; i--)
				{
					if (this._keyComparer.Equals(name, this.BaseGetKey(i)))
					{
						this._entriesArray.RemoveAt(i);
					}
				}
			}
			else
			{
				this._nullKeyEntry = null;
				for (int j = this._entriesArray.Count - 1; j >= 0; j--)
				{
					if (this.BaseGetKey(j) == null)
					{
						this._entriesArray.RemoveAt(j);
					}
				}
			}
			this._version++;
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000A6E74 File Offset: 0x000A5074
		protected void BaseRemoveAt(int index)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			string text = this.BaseGetKey(index);
			if (text != null)
			{
				this._entriesTable.Remove(text);
			}
			else
			{
				this._nullKeyEntry = null;
			}
			this._entriesArray.RemoveAt(index);
			this._version++;
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000A6ED7 File Offset: 0x000A50D7
		protected void BaseClear()
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			this.Reset();
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x000A6EF8 File Offset: 0x000A50F8
		protected object BaseGet(string name)
		{
			NameObjectCollectionBase.NameObjectEntry nameObjectEntry = this.FindEntry(name);
			if (nameObjectEntry == null)
			{
				return null;
			}
			return nameObjectEntry.Value;
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x000A6F18 File Offset: 0x000A5118
		protected void BaseSet(string name, object value)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			NameObjectCollectionBase.NameObjectEntry nameObjectEntry = this.FindEntry(name);
			if (nameObjectEntry != null)
			{
				nameObjectEntry.Value = value;
				this._version++;
				return;
			}
			this.BaseAdd(name, value);
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x000A6F68 File Offset: 0x000A5168
		protected object BaseGet(int index)
		{
			NameObjectCollectionBase.NameObjectEntry nameObjectEntry = (NameObjectCollectionBase.NameObjectEntry)this._entriesArray[index];
			return nameObjectEntry.Value;
		}

		// Token: 0x06002337 RID: 9015 RVA: 0x000A6F90 File Offset: 0x000A5190
		protected string BaseGetKey(int index)
		{
			NameObjectCollectionBase.NameObjectEntry nameObjectEntry = (NameObjectCollectionBase.NameObjectEntry)this._entriesArray[index];
			return nameObjectEntry.Key;
		}

		// Token: 0x06002338 RID: 9016 RVA: 0x000A6FB8 File Offset: 0x000A51B8
		protected void BaseSet(int index, object value)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			NameObjectCollectionBase.NameObjectEntry nameObjectEntry = (NameObjectCollectionBase.NameObjectEntry)this._entriesArray[index];
			nameObjectEntry.Value = value;
			this._version++;
		}

		// Token: 0x06002339 RID: 9017 RVA: 0x000A7004 File Offset: 0x000A5204
		public virtual IEnumerator GetEnumerator()
		{
			return new NameObjectCollectionBase.NameObjectKeysEnumerator(this);
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x0600233A RID: 9018 RVA: 0x000A700C File Offset: 0x000A520C
		public virtual int Count
		{
			get
			{
				return this._entriesArray.Count;
			}
		}

		// Token: 0x0600233B RID: 9019 RVA: 0x000A701C File Offset: 0x000A521C
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.GetString("Arg_MultiRank"));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("IndexOutOfRange", new object[]
				{
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (array.Length - index < this._entriesArray.Count)
			{
				throw new ArgumentException(SR.GetString("Arg_InsufficientSpace"));
			}
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x0600233C RID: 9020 RVA: 0x000A70C6 File Offset: 0x000A52C6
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

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x0600233D RID: 9021 RVA: 0x000A70E8 File Offset: 0x000A52E8
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x000A70EC File Offset: 0x000A52EC
		protected string[] BaseGetAllKeys()
		{
			int count = this._entriesArray.Count;
			string[] array = new string[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = this.BaseGetKey(i);
			}
			return array;
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x000A7124 File Offset: 0x000A5324
		protected object[] BaseGetAllValues()
		{
			int count = this._entriesArray.Count;
			object[] array = new object[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = this.BaseGet(i);
			}
			return array;
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x000A715C File Offset: 0x000A535C
		protected object[] BaseGetAllValues(Type type)
		{
			int count = this._entriesArray.Count;
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			object[] array = (object[])SecurityUtils.ArrayCreateInstance(type, count);
			for (int i = 0; i < count; i++)
			{
				array[i] = this.BaseGet(i);
			}
			return array;
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06002341 RID: 9025 RVA: 0x000A71AD File Offset: 0x000A53AD
		public virtual NameObjectCollectionBase.KeysCollection Keys
		{
			get
			{
				if (this._keys == null)
				{
					this._keys = new NameObjectCollectionBase.KeysCollection(this);
				}
				return this._keys;
			}
		}

		// Token: 0x04001FA5 RID: 8101
		private const string ReadOnlyName = "ReadOnly";

		// Token: 0x04001FA6 RID: 8102
		private const string CountName = "Count";

		// Token: 0x04001FA7 RID: 8103
		private const string ComparerName = "Comparer";

		// Token: 0x04001FA8 RID: 8104
		private const string HashCodeProviderName = "HashProvider";

		// Token: 0x04001FA9 RID: 8105
		private const string KeysName = "Keys";

		// Token: 0x04001FAA RID: 8106
		private const string ValuesName = "Values";

		// Token: 0x04001FAB RID: 8107
		private const string KeyComparerName = "KeyComparer";

		// Token: 0x04001FAC RID: 8108
		private const string VersionName = "Version";

		// Token: 0x04001FAD RID: 8109
		private bool _readOnly;

		// Token: 0x04001FAE RID: 8110
		private ArrayList _entriesArray;

		// Token: 0x04001FAF RID: 8111
		private IEqualityComparer _keyComparer;

		// Token: 0x04001FB0 RID: 8112
		private volatile Hashtable _entriesTable;

		// Token: 0x04001FB1 RID: 8113
		private volatile NameObjectCollectionBase.NameObjectEntry _nullKeyEntry;

		// Token: 0x04001FB2 RID: 8114
		private NameObjectCollectionBase.KeysCollection _keys;

		// Token: 0x04001FB3 RID: 8115
		private SerializationInfo _serializationInfo;

		// Token: 0x04001FB4 RID: 8116
		private int _version;

		// Token: 0x04001FB5 RID: 8117
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04001FB6 RID: 8118
		private static StringComparer defaultComparer = StringComparer.InvariantCultureIgnoreCase;

		// Token: 0x020007E9 RID: 2025
		internal class NameObjectEntry
		{
			// Token: 0x060043D5 RID: 17365 RVA: 0x0011CECB File Offset: 0x0011B0CB
			internal NameObjectEntry(string name, object value)
			{
				this.Key = name;
				this.Value = value;
			}

			// Token: 0x040034E0 RID: 13536
			internal string Key;

			// Token: 0x040034E1 RID: 13537
			internal object Value;
		}

		// Token: 0x020007EA RID: 2026
		[Serializable]
		internal class NameObjectKeysEnumerator : IEnumerator
		{
			// Token: 0x060043D6 RID: 17366 RVA: 0x0011CEE1 File Offset: 0x0011B0E1
			internal NameObjectKeysEnumerator(NameObjectCollectionBase coll)
			{
				this._coll = coll;
				this._version = this._coll._version;
				this._pos = -1;
			}

			// Token: 0x060043D7 RID: 17367 RVA: 0x0011CF08 File Offset: 0x0011B108
			public bool MoveNext()
			{
				if (this._version != this._coll._version)
				{
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
				}
				if (this._pos < this._coll.Count - 1)
				{
					this._pos++;
					return true;
				}
				this._pos = this._coll.Count;
				return false;
			}

			// Token: 0x060043D8 RID: 17368 RVA: 0x0011CF6F File Offset: 0x0011B16F
			public void Reset()
			{
				if (this._version != this._coll._version)
				{
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
				}
				this._pos = -1;
			}

			// Token: 0x17000F58 RID: 3928
			// (get) Token: 0x060043D9 RID: 17369 RVA: 0x0011CF9B File Offset: 0x0011B19B
			public object Current
			{
				get
				{
					if (this._pos >= 0 && this._pos < this._coll.Count)
					{
						return this._coll.BaseGetKey(this._pos);
					}
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumOpCantHappen"));
				}
			}

			// Token: 0x040034E2 RID: 13538
			private int _pos;

			// Token: 0x040034E3 RID: 13539
			private NameObjectCollectionBase _coll;

			// Token: 0x040034E4 RID: 13540
			private int _version;
		}

		// Token: 0x020007EB RID: 2027
		[Serializable]
		public class KeysCollection : ICollection, IEnumerable
		{
			// Token: 0x060043DA RID: 17370 RVA: 0x0011CFDA File Offset: 0x0011B1DA
			internal KeysCollection(NameObjectCollectionBase coll)
			{
				this._coll = coll;
			}

			// Token: 0x060043DB RID: 17371 RVA: 0x0011CFE9 File Offset: 0x0011B1E9
			public virtual string Get(int index)
			{
				return this._coll.BaseGetKey(index);
			}

			// Token: 0x17000F59 RID: 3929
			public string this[int index]
			{
				get
				{
					return this.Get(index);
				}
			}

			// Token: 0x060043DD RID: 17373 RVA: 0x0011D000 File Offset: 0x0011B200
			public IEnumerator GetEnumerator()
			{
				return new NameObjectCollectionBase.NameObjectKeysEnumerator(this._coll);
			}

			// Token: 0x17000F5A RID: 3930
			// (get) Token: 0x060043DE RID: 17374 RVA: 0x0011D00D File Offset: 0x0011B20D
			public int Count
			{
				get
				{
					return this._coll.Count;
				}
			}

			// Token: 0x060043DF RID: 17375 RVA: 0x0011D01C File Offset: 0x0011B21C
			void ICollection.CopyTo(Array array, int index)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (array.Rank != 1)
				{
					throw new ArgumentException(SR.GetString("Arg_MultiRank"));
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("IndexOutOfRange", new object[]
					{
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (array.Length - index < this._coll.Count)
				{
					throw new ArgumentException(SR.GetString("Arg_InsufficientSpace"));
				}
				foreach (object value in this)
				{
					array.SetValue(value, index++);
				}
			}

			// Token: 0x17000F5B RID: 3931
			// (get) Token: 0x060043E0 RID: 17376 RVA: 0x0011D0C6 File Offset: 0x0011B2C6
			object ICollection.SyncRoot
			{
				get
				{
					return ((ICollection)this._coll).SyncRoot;
				}
			}

			// Token: 0x17000F5C RID: 3932
			// (get) Token: 0x060043E1 RID: 17377 RVA: 0x0011D0D3 File Offset: 0x0011B2D3
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x040034E5 RID: 13541
			private NameObjectCollectionBase _coll;
		}
	}
}
