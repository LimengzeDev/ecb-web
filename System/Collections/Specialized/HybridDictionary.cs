using System;

namespace System.Collections.Specialized
{
	// Token: 0x020003A9 RID: 937
	[Serializable]
	public class HybridDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060022EF RID: 8943 RVA: 0x000A5E9C File Offset: 0x000A409C
		public HybridDictionary()
		{
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x000A5EA4 File Offset: 0x000A40A4
		public HybridDictionary(int initialSize) : this(initialSize, false)
		{
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x000A5EAE File Offset: 0x000A40AE
		public HybridDictionary(bool caseInsensitive)
		{
			this.caseInsensitive = caseInsensitive;
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x000A5EBD File Offset: 0x000A40BD
		public HybridDictionary(int initialSize, bool caseInsensitive)
		{
			this.caseInsensitive = caseInsensitive;
			if (initialSize >= 6)
			{
				if (caseInsensitive)
				{
					this.hashtable = new Hashtable(initialSize, StringComparer.OrdinalIgnoreCase);
					return;
				}
				this.hashtable = new Hashtable(initialSize);
			}
		}

		// Token: 0x170008D3 RID: 2259
		public object this[object key]
		{
			get
			{
				ListDictionary listDictionary = this.list;
				if (this.hashtable != null)
				{
					return this.hashtable[key];
				}
				if (listDictionary != null)
				{
					return listDictionary[key];
				}
				if (key == null)
				{
					throw new ArgumentNullException("key", SR.GetString("ArgumentNull_Key"));
				}
				return null;
			}
			set
			{
				if (this.hashtable != null)
				{
					this.hashtable[key] = value;
					return;
				}
				if (this.list == null)
				{
					this.list = new ListDictionary(this.caseInsensitive ? StringComparer.OrdinalIgnoreCase : null);
					this.list[key] = value;
					return;
				}
				if (this.list.Count >= 8)
				{
					this.ChangeOver();
					this.hashtable[key] = value;
					return;
				}
				this.list[key] = value;
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x060022F5 RID: 8949 RVA: 0x000A5FC7 File Offset: 0x000A41C7
		private ListDictionary List
		{
			get
			{
				if (this.list == null)
				{
					this.list = new ListDictionary(this.caseInsensitive ? StringComparer.OrdinalIgnoreCase : null);
				}
				return this.list;
			}
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x000A5FF4 File Offset: 0x000A41F4
		private void ChangeOver()
		{
			IDictionaryEnumerator enumerator = this.list.GetEnumerator();
			Hashtable hashtable;
			if (this.caseInsensitive)
			{
				hashtable = new Hashtable(13, StringComparer.OrdinalIgnoreCase);
			}
			else
			{
				hashtable = new Hashtable(13);
			}
			while (enumerator.MoveNext())
			{
				hashtable.Add(enumerator.Key, enumerator.Value);
			}
			this.hashtable = hashtable;
			this.list = null;
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x060022F7 RID: 8951 RVA: 0x000A6058 File Offset: 0x000A4258
		public int Count
		{
			get
			{
				ListDictionary listDictionary = this.list;
				if (this.hashtable != null)
				{
					return this.hashtable.Count;
				}
				if (listDictionary != null)
				{
					return listDictionary.Count;
				}
				return 0;
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x060022F8 RID: 8952 RVA: 0x000A608B File Offset: 0x000A428B
		public ICollection Keys
		{
			get
			{
				if (this.hashtable != null)
				{
					return this.hashtable.Keys;
				}
				return this.List.Keys;
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x060022F9 RID: 8953 RVA: 0x000A60AC File Offset: 0x000A42AC
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x060022FA RID: 8954 RVA: 0x000A60AF File Offset: 0x000A42AF
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x060022FB RID: 8955 RVA: 0x000A60B2 File Offset: 0x000A42B2
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x060022FC RID: 8956 RVA: 0x000A60B5 File Offset: 0x000A42B5
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x060022FD RID: 8957 RVA: 0x000A60B8 File Offset: 0x000A42B8
		public ICollection Values
		{
			get
			{
				if (this.hashtable != null)
				{
					return this.hashtable.Values;
				}
				return this.List.Values;
			}
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x000A60DC File Offset: 0x000A42DC
		public void Add(object key, object value)
		{
			if (this.hashtable != null)
			{
				this.hashtable.Add(key, value);
				return;
			}
			if (this.list == null)
			{
				this.list = new ListDictionary(this.caseInsensitive ? StringComparer.OrdinalIgnoreCase : null);
				this.list.Add(key, value);
				return;
			}
			if (this.list.Count + 1 >= 9)
			{
				this.ChangeOver();
				this.hashtable.Add(key, value);
				return;
			}
			this.list.Add(key, value);
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x000A6164 File Offset: 0x000A4364
		public void Clear()
		{
			if (this.hashtable != null)
			{
				Hashtable hashtable = this.hashtable;
				this.hashtable = null;
				hashtable.Clear();
			}
			if (this.list != null)
			{
				ListDictionary listDictionary = this.list;
				this.list = null;
				listDictionary.Clear();
			}
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x000A61AC File Offset: 0x000A43AC
		public bool Contains(object key)
		{
			ListDictionary listDictionary = this.list;
			if (this.hashtable != null)
			{
				return this.hashtable.Contains(key);
			}
			if (listDictionary != null)
			{
				return listDictionary.Contains(key);
			}
			if (key == null)
			{
				throw new ArgumentNullException("key", SR.GetString("ArgumentNull_Key"));
			}
			return false;
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x000A61F9 File Offset: 0x000A43F9
		public void CopyTo(Array array, int index)
		{
			if (this.hashtable != null)
			{
				this.hashtable.CopyTo(array, index);
				return;
			}
			this.List.CopyTo(array, index);
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x000A6220 File Offset: 0x000A4420
		public IDictionaryEnumerator GetEnumerator()
		{
			if (this.hashtable != null)
			{
				return this.hashtable.GetEnumerator();
			}
			if (this.list == null)
			{
				this.list = new ListDictionary(this.caseInsensitive ? StringComparer.OrdinalIgnoreCase : null);
			}
			return this.list.GetEnumerator();
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x000A6270 File Offset: 0x000A4470
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this.hashtable != null)
			{
				return this.hashtable.GetEnumerator();
			}
			if (this.list == null)
			{
				this.list = new ListDictionary(this.caseInsensitive ? StringComparer.OrdinalIgnoreCase : null);
			}
			return this.list.GetEnumerator();
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x000A62C0 File Offset: 0x000A44C0
		public void Remove(object key)
		{
			if (this.hashtable != null)
			{
				this.hashtable.Remove(key);
				return;
			}
			if (this.list != null)
			{
				this.list.Remove(key);
				return;
			}
			if (key == null)
			{
				throw new ArgumentNullException("key", SR.GetString("ArgumentNull_Key"));
			}
		}

		// Token: 0x04001F9A RID: 8090
		private const int CutoverPoint = 9;

		// Token: 0x04001F9B RID: 8091
		private const int InitialHashtableSize = 13;

		// Token: 0x04001F9C RID: 8092
		private const int FixedSizeCutoverPoint = 6;

		// Token: 0x04001F9D RID: 8093
		private ListDictionary list;

		// Token: 0x04001F9E RID: 8094
		private Hashtable hashtable;

		// Token: 0x04001F9F RID: 8095
		private bool caseInsensitive;
	}
}
