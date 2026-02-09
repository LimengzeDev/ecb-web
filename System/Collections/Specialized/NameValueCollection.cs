using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;

namespace System.Collections.Specialized
{
	// Token: 0x020003AF RID: 943
	[__DynamicallyInvokable]
	[Serializable]
	public class NameValueCollection : NameObjectCollectionBase
	{
		// Token: 0x0600234A RID: 9034 RVA: 0x000A72DD File Offset: 0x000A54DD
		public NameValueCollection()
		{
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x000A72E5 File Offset: 0x000A54E5
		public NameValueCollection(NameValueCollection col) : base((col != null) ? col.Comparer : null)
		{
			this.Add(col);
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x000A7300 File Offset: 0x000A5500
		[Obsolete("Please use NameValueCollection(IEqualityComparer) instead.")]
		public NameValueCollection(IHashCodeProvider hashProvider, IComparer comparer) : base(hashProvider, comparer)
		{
		}

		// Token: 0x0600234D RID: 9037 RVA: 0x000A730A File Offset: 0x000A550A
		public NameValueCollection(int capacity) : base(capacity)
		{
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x000A7313 File Offset: 0x000A5513
		public NameValueCollection(IEqualityComparer equalityComparer) : base(equalityComparer)
		{
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x000A731C File Offset: 0x000A551C
		public NameValueCollection(int capacity, IEqualityComparer equalityComparer) : base(capacity, equalityComparer)
		{
		}

		// Token: 0x06002350 RID: 9040 RVA: 0x000A7326 File Offset: 0x000A5526
		public NameValueCollection(int capacity, NameValueCollection col) : base(capacity, (col != null) ? col.Comparer : null)
		{
			if (col == null)
			{
				throw new ArgumentNullException("col");
			}
			base.Comparer = col.Comparer;
			this.Add(col);
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x000A735C File Offset: 0x000A555C
		[Obsolete("Please use NameValueCollection(Int32, IEqualityComparer) instead.")]
		public NameValueCollection(int capacity, IHashCodeProvider hashProvider, IComparer comparer) : base(capacity, hashProvider, comparer)
		{
		}

		// Token: 0x06002352 RID: 9042 RVA: 0x000A7367 File Offset: 0x000A5567
		internal NameValueCollection(DBNull dummy) : base(dummy)
		{
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x000A7370 File Offset: 0x000A5570
		protected NameValueCollection(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06002354 RID: 9044 RVA: 0x000A737A File Offset: 0x000A557A
		protected void InvalidateCachedArrays()
		{
			this._all = null;
			this._allKeys = null;
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x000A738C File Offset: 0x000A558C
		private static string GetAsOneString(ArrayList list)
		{
			int num = (list != null) ? list.Count : 0;
			if (num == 1)
			{
				return (string)list[0];
			}
			if (num > 1)
			{
				StringBuilder stringBuilder = new StringBuilder((string)list[0]);
				for (int i = 1; i < num; i++)
				{
					stringBuilder.Append(',');
					stringBuilder.Append((string)list[i]);
				}
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x000A7400 File Offset: 0x000A5600
		private static string[] GetAsStringArray(ArrayList list)
		{
			int num = (list != null) ? list.Count : 0;
			if (num == 0)
			{
				return null;
			}
			string[] array = new string[num];
			list.CopyTo(0, array, 0, num);
			return array;
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x000A7434 File Offset: 0x000A5634
		public void Add(NameValueCollection c)
		{
			if (c == null)
			{
				throw new ArgumentNullException("c");
			}
			this.InvalidateCachedArrays();
			int count = c.Count;
			for (int i = 0; i < count; i++)
			{
				string key = c.GetKey(i);
				string[] values = c.GetValues(i);
				if (values != null)
				{
					for (int j = 0; j < values.Length; j++)
					{
						this.Add(key, values[j]);
					}
				}
				else
				{
					this.Add(key, null);
				}
			}
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x000A74A2 File Offset: 0x000A56A2
		public virtual void Clear()
		{
			if (base.IsReadOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			this.InvalidateCachedArrays();
			base.BaseClear();
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x000A74C8 File Offset: 0x000A56C8
		public void CopyTo(Array dest, int index)
		{
			if (dest == null)
			{
				throw new ArgumentNullException("dest");
			}
			if (dest.Rank != 1)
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
			if (dest.Length - index < this.Count)
			{
				throw new ArgumentException(SR.GetString("Arg_InsufficientSpace"));
			}
			int count = this.Count;
			if (this._all == null)
			{
				string[] array = new string[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = this.Get(i);
					dest.SetValue(array[i], i + index);
				}
				this._all = array;
				return;
			}
			for (int j = 0; j < count; j++)
			{
				dest.SetValue(this._all[j], j + index);
			}
		}

		// Token: 0x0600235A RID: 9050 RVA: 0x000A75A7 File Offset: 0x000A57A7
		public bool HasKeys()
		{
			return this.InternalHasKeys();
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x000A75AF File Offset: 0x000A57AF
		internal virtual bool InternalHasKeys()
		{
			return base.BaseHasKeys();
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x000A75B8 File Offset: 0x000A57B8
		public virtual void Add(string name, string value)
		{
			if (base.IsReadOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			this.InvalidateCachedArrays();
			ArrayList arrayList = (ArrayList)base.BaseGet(name);
			if (arrayList == null)
			{
				arrayList = new ArrayList(1);
				if (value != null)
				{
					arrayList.Add(value);
				}
				base.BaseAdd(name, arrayList);
				return;
			}
			if (value != null)
			{
				arrayList.Add(value);
			}
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x000A761C File Offset: 0x000A581C
		public virtual string Get(string name)
		{
			ArrayList list = (ArrayList)base.BaseGet(name);
			return NameValueCollection.GetAsOneString(list);
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x000A763C File Offset: 0x000A583C
		public virtual string[] GetValues(string name)
		{
			ArrayList list = (ArrayList)base.BaseGet(name);
			return NameValueCollection.GetAsStringArray(list);
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x000A765C File Offset: 0x000A585C
		public virtual void Set(string name, string value)
		{
			if (base.IsReadOnly)
			{
				throw new NotSupportedException(SR.GetString("CollectionReadOnly"));
			}
			this.InvalidateCachedArrays();
			base.BaseSet(name, new ArrayList(1)
			{
				value
			});
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x000A769E File Offset: 0x000A589E
		public virtual void Remove(string name)
		{
			this.InvalidateCachedArrays();
			base.BaseRemove(name);
		}

		// Token: 0x170008EF RID: 2287
		public string this[string name]
		{
			[__DynamicallyInvokable]
			get
			{
				return this.Get(name);
			}
			[__DynamicallyInvokable]
			set
			{
				this.Set(name, value);
			}
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x000A76C0 File Offset: 0x000A58C0
		public virtual string Get(int index)
		{
			ArrayList list = (ArrayList)base.BaseGet(index);
			return NameValueCollection.GetAsOneString(list);
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x000A76E0 File Offset: 0x000A58E0
		public virtual string[] GetValues(int index)
		{
			ArrayList list = (ArrayList)base.BaseGet(index);
			return NameValueCollection.GetAsStringArray(list);
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x000A7700 File Offset: 0x000A5900
		public virtual string GetKey(int index)
		{
			return base.BaseGetKey(index);
		}

		// Token: 0x170008F0 RID: 2288
		public string this[int index]
		{
			get
			{
				return this.Get(index);
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x000A7712 File Offset: 0x000A5912
		public virtual string[] AllKeys
		{
			get
			{
				if (this._allKeys == null)
				{
					this._allKeys = base.BaseGetAllKeys();
				}
				return this._allKeys;
			}
		}

		// Token: 0x04001FBB RID: 8123
		private string[] _all;

		// Token: 0x04001FBC RID: 8124
		private string[] _allKeys;
	}
}
