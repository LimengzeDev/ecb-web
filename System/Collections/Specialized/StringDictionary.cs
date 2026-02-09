using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Globalization;

namespace System.Collections.Specialized
{
	// Token: 0x020003B6 RID: 950
	[DesignerSerializer("System.Diagnostics.Design.StringDictionaryCodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.CodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Serializable]
	public class StringDictionary : IEnumerable
	{
		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060023C3 RID: 9155 RVA: 0x000A855B File Offset: 0x000A675B
		public virtual int Count
		{
			get
			{
				return this.contents.Count;
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x060023C4 RID: 9156 RVA: 0x000A8568 File Offset: 0x000A6768
		public virtual bool IsSynchronized
		{
			get
			{
				return this.contents.IsSynchronized;
			}
		}

		// Token: 0x1700090D RID: 2317
		public virtual string this[string key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return (string)this.contents[key.ToLower(CultureInfo.InvariantCulture)];
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				this.contents[key.ToLower(CultureInfo.InvariantCulture)] = value;
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x060023C7 RID: 9159 RVA: 0x000A85C7 File Offset: 0x000A67C7
		public virtual ICollection Keys
		{
			get
			{
				return this.contents.Keys;
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x060023C8 RID: 9160 RVA: 0x000A85D4 File Offset: 0x000A67D4
		public virtual object SyncRoot
		{
			get
			{
				return this.contents.SyncRoot;
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x060023C9 RID: 9161 RVA: 0x000A85E1 File Offset: 0x000A67E1
		public virtual ICollection Values
		{
			get
			{
				return this.contents.Values;
			}
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x000A85EE File Offset: 0x000A67EE
		public virtual void Add(string key, string value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.contents.Add(key.ToLower(CultureInfo.InvariantCulture), value);
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x000A8615 File Offset: 0x000A6815
		public virtual void Clear()
		{
			this.contents.Clear();
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x000A8622 File Offset: 0x000A6822
		public virtual bool ContainsKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this.contents.ContainsKey(key.ToLower(CultureInfo.InvariantCulture));
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x000A8648 File Offset: 0x000A6848
		public virtual bool ContainsValue(string value)
		{
			return this.contents.ContainsValue(value);
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x000A8656 File Offset: 0x000A6856
		public virtual void CopyTo(Array array, int index)
		{
			this.contents.CopyTo(array, index);
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x000A8665 File Offset: 0x000A6865
		public virtual IEnumerator GetEnumerator()
		{
			return this.contents.GetEnumerator();
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x000A8672 File Offset: 0x000A6872
		public virtual void Remove(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.contents.Remove(key.ToLower(CultureInfo.InvariantCulture));
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000A8698 File Offset: 0x000A6898
		internal void ReplaceHashtable(Hashtable useThisHashtableInstead)
		{
			this.contents = useThisHashtableInstead;
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000A86A1 File Offset: 0x000A68A1
		internal IDictionary<string, string> AsGenericDictionary()
		{
			return new StringDictionary.GenericAdapter(this);
		}

		// Token: 0x04001FD6 RID: 8150
		internal Hashtable contents = new Hashtable();

		// Token: 0x020007EE RID: 2030
		private class GenericAdapter : IDictionary<string, string>, ICollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
		{
			// Token: 0x060043EF RID: 17391 RVA: 0x0011D2E6 File Offset: 0x0011B4E6
			internal GenericAdapter(StringDictionary stringDictionary)
			{
				this.m_stringDictionary = stringDictionary;
			}

			// Token: 0x060043F0 RID: 17392 RVA: 0x0011D2F5 File Offset: 0x0011B4F5
			public void Add(string key, string value)
			{
				this[key] = value;
			}

			// Token: 0x060043F1 RID: 17393 RVA: 0x0011D2FF File Offset: 0x0011B4FF
			public bool ContainsKey(string key)
			{
				return this.m_stringDictionary.ContainsKey(key);
			}

			// Token: 0x060043F2 RID: 17394 RVA: 0x0011D30D File Offset: 0x0011B50D
			public void Clear()
			{
				this.m_stringDictionary.Clear();
			}

			// Token: 0x17000F64 RID: 3940
			// (get) Token: 0x060043F3 RID: 17395 RVA: 0x0011D31A File Offset: 0x0011B51A
			public int Count
			{
				get
				{
					return this.m_stringDictionary.Count;
				}
			}

			// Token: 0x17000F65 RID: 3941
			public string this[string key]
			{
				get
				{
					if (key == null)
					{
						throw new ArgumentNullException("key");
					}
					if (!this.m_stringDictionary.ContainsKey(key))
					{
						throw new KeyNotFoundException();
					}
					return this.m_stringDictionary[key];
				}
				set
				{
					if (key == null)
					{
						throw new ArgumentNullException("key");
					}
					this.m_stringDictionary[key] = value;
				}
			}

			// Token: 0x17000F66 RID: 3942
			// (get) Token: 0x060043F6 RID: 17398 RVA: 0x0011D374 File Offset: 0x0011B574
			public ICollection<string> Keys
			{
				get
				{
					if (this._keys == null)
					{
						this._keys = new StringDictionary.GenericAdapter.ICollectionToGenericCollectionAdapter(this.m_stringDictionary, StringDictionary.GenericAdapter.KeyOrValue.Key);
					}
					return this._keys;
				}
			}

			// Token: 0x17000F67 RID: 3943
			// (get) Token: 0x060043F7 RID: 17399 RVA: 0x0011D396 File Offset: 0x0011B596
			public ICollection<string> Values
			{
				get
				{
					if (this._values == null)
					{
						this._values = new StringDictionary.GenericAdapter.ICollectionToGenericCollectionAdapter(this.m_stringDictionary, StringDictionary.GenericAdapter.KeyOrValue.Value);
					}
					return this._values;
				}
			}

			// Token: 0x060043F8 RID: 17400 RVA: 0x0011D3B8 File Offset: 0x0011B5B8
			public bool Remove(string key)
			{
				if (!this.m_stringDictionary.ContainsKey(key))
				{
					return false;
				}
				this.m_stringDictionary.Remove(key);
				return true;
			}

			// Token: 0x060043F9 RID: 17401 RVA: 0x0011D3D7 File Offset: 0x0011B5D7
			public bool TryGetValue(string key, out string value)
			{
				if (!this.m_stringDictionary.ContainsKey(key))
				{
					value = null;
					return false;
				}
				value = this.m_stringDictionary[key];
				return true;
			}

			// Token: 0x060043FA RID: 17402 RVA: 0x0011D3FB File Offset: 0x0011B5FB
			void ICollection<KeyValuePair<string, string>>.Add(KeyValuePair<string, string> item)
			{
				this.m_stringDictionary.Add(item.Key, item.Value);
			}

			// Token: 0x060043FB RID: 17403 RVA: 0x0011D418 File Offset: 0x0011B618
			bool ICollection<KeyValuePair<string, string>>.Contains(KeyValuePair<string, string> item)
			{
				string text;
				return this.TryGetValue(item.Key, out text) && text.Equals(item.Value);
			}

			// Token: 0x060043FC RID: 17404 RVA: 0x0011D448 File Offset: 0x0011B648
			void ICollection<KeyValuePair<string, string>>.CopyTo(KeyValuePair<string, string>[] array, int arrayIndex)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array", SR.GetString("ArgumentNull_Array"));
				}
				if (arrayIndex < 0)
				{
					throw new ArgumentOutOfRangeException("arrayIndex", SR.GetString("ArgumentOutOfRange_NeedNonNegNum"));
				}
				if (array.Length - arrayIndex < this.Count)
				{
					throw new ArgumentException(SR.GetString("Arg_ArrayPlusOffTooSmall"));
				}
				int num = arrayIndex;
				foreach (object obj in this.m_stringDictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					array[num++] = new KeyValuePair<string, string>((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
				}
			}

			// Token: 0x17000F68 RID: 3944
			// (get) Token: 0x060043FD RID: 17405 RVA: 0x0011D514 File Offset: 0x0011B714
			bool ICollection<KeyValuePair<string, string>>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x060043FE RID: 17406 RVA: 0x0011D518 File Offset: 0x0011B718
			bool ICollection<KeyValuePair<string, string>>.Remove(KeyValuePair<string, string> item)
			{
				if (!((ICollection<KeyValuePair<string, string>>)this).Contains(item))
				{
					return false;
				}
				this.m_stringDictionary.Remove(item.Key);
				return true;
			}

			// Token: 0x060043FF RID: 17407 RVA: 0x0011D545 File Offset: 0x0011B745
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06004400 RID: 17408 RVA: 0x0011D54D File Offset: 0x0011B74D
			public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
			{
				foreach (object obj in this.m_stringDictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					yield return new KeyValuePair<string, string>((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
				}
				IEnumerator enumerator = null;
				yield break;
				yield break;
			}

			// Token: 0x040034ED RID: 13549
			private StringDictionary m_stringDictionary;

			// Token: 0x040034EE RID: 13550
			private StringDictionary.GenericAdapter.ICollectionToGenericCollectionAdapter _values;

			// Token: 0x040034EF RID: 13551
			private StringDictionary.GenericAdapter.ICollectionToGenericCollectionAdapter _keys;

			// Token: 0x02000922 RID: 2338
			internal enum KeyOrValue
			{
				// Token: 0x04003DA3 RID: 15779
				Key,
				// Token: 0x04003DA4 RID: 15780
				Value
			}

			// Token: 0x02000923 RID: 2339
			private class ICollectionToGenericCollectionAdapter : ICollection<string>, IEnumerable<string>, IEnumerable
			{
				// Token: 0x06004653 RID: 18003 RVA: 0x00125803 File Offset: 0x00123A03
				public ICollectionToGenericCollectionAdapter(StringDictionary source, StringDictionary.GenericAdapter.KeyOrValue keyOrValue)
				{
					if (source == null)
					{
						throw new ArgumentNullException("source");
					}
					this._internal = source;
					this._keyOrValue = keyOrValue;
				}

				// Token: 0x06004654 RID: 18004 RVA: 0x00125827 File Offset: 0x00123A27
				public void Add(string item)
				{
					this.ThrowNotSupportedException();
				}

				// Token: 0x06004655 RID: 18005 RVA: 0x0012582F File Offset: 0x00123A2F
				public void Clear()
				{
					this.ThrowNotSupportedException();
				}

				// Token: 0x06004656 RID: 18006 RVA: 0x00125837 File Offset: 0x00123A37
				public void ThrowNotSupportedException()
				{
					if (this._keyOrValue == StringDictionary.GenericAdapter.KeyOrValue.Key)
					{
						throw new NotSupportedException(SR.GetString("NotSupported_KeyCollectionSet"));
					}
					throw new NotSupportedException(SR.GetString("NotSupported_ValueCollectionSet"));
				}

				// Token: 0x06004657 RID: 18007 RVA: 0x00125860 File Offset: 0x00123A60
				public bool Contains(string item)
				{
					if (this._keyOrValue == StringDictionary.GenericAdapter.KeyOrValue.Key)
					{
						return this._internal.ContainsKey(item);
					}
					return this._internal.ContainsValue(item);
				}

				// Token: 0x06004658 RID: 18008 RVA: 0x00125884 File Offset: 0x00123A84
				public void CopyTo(string[] array, int arrayIndex)
				{
					ICollection underlyingCollection = this.GetUnderlyingCollection();
					underlyingCollection.CopyTo(array, arrayIndex);
				}

				// Token: 0x17000FDC RID: 4060
				// (get) Token: 0x06004659 RID: 18009 RVA: 0x001258A0 File Offset: 0x00123AA0
				public int Count
				{
					get
					{
						return this._internal.Count;
					}
				}

				// Token: 0x17000FDD RID: 4061
				// (get) Token: 0x0600465A RID: 18010 RVA: 0x001258AD File Offset: 0x00123AAD
				public bool IsReadOnly
				{
					get
					{
						return true;
					}
				}

				// Token: 0x0600465B RID: 18011 RVA: 0x001258B0 File Offset: 0x00123AB0
				public bool Remove(string item)
				{
					this.ThrowNotSupportedException();
					return false;
				}

				// Token: 0x0600465C RID: 18012 RVA: 0x001258B9 File Offset: 0x00123AB9
				private ICollection GetUnderlyingCollection()
				{
					if (this._keyOrValue == StringDictionary.GenericAdapter.KeyOrValue.Key)
					{
						return this._internal.Keys;
					}
					return this._internal.Values;
				}

				// Token: 0x0600465D RID: 18013 RVA: 0x001258DA File Offset: 0x00123ADA
				public IEnumerator<string> GetEnumerator()
				{
					ICollection underlyingCollection = this.GetUnderlyingCollection();
					foreach (object obj in underlyingCollection)
					{
						string text = (string)obj;
						yield return text;
					}
					IEnumerator enumerator = null;
					yield break;
					yield break;
				}

				// Token: 0x0600465E RID: 18014 RVA: 0x001258E9 File Offset: 0x00123AE9
				IEnumerator IEnumerable.GetEnumerator()
				{
					return this.GetUnderlyingCollection().GetEnumerator();
				}

				// Token: 0x04003DA5 RID: 15781
				private StringDictionary _internal;

				// Token: 0x04003DA6 RID: 15782
				private StringDictionary.GenericAdapter.KeyOrValue _keyOrValue;
			}
		}
	}
}
