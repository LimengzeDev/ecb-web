using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000557 RID: 1367
	public class PersonalizationDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06004587 RID: 17799 RVA: 0x000E55CE File Offset: 0x000E37CE
		public PersonalizationDictionary()
		{
			this._dictionary = new HybridDictionary(true);
		}

		// Token: 0x06004588 RID: 17800 RVA: 0x000E55E2 File Offset: 0x000E37E2
		public PersonalizationDictionary(int initialSize)
		{
			this._dictionary = new HybridDictionary(initialSize, true);
		}

		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06004589 RID: 17801 RVA: 0x000E55F7 File Offset: 0x000E37F7
		public virtual int Count
		{
			get
			{
				return this._dictionary.Count;
			}
		}

		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x0600458A RID: 17802 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x0600458B RID: 17803 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x0600458C RID: 17804 RVA: 0x0000782E File Offset: 0x00005A2E
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x0600458D RID: 17805 RVA: 0x000E5604 File Offset: 0x000E3804
		public virtual ICollection Keys
		{
			get
			{
				return this._dictionary.Keys;
			}
		}

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x0600458E RID: 17806 RVA: 0x00004441 File Offset: 0x00002641
		public virtual object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x0600458F RID: 17807 RVA: 0x000E5611 File Offset: 0x000E3811
		public virtual ICollection Values
		{
			get
			{
				return this._dictionary.Values;
			}
		}

		// Token: 0x17001484 RID: 5252
		public virtual PersonalizationEntry this[string key]
		{
			get
			{
				key = StringUtil.CheckAndTrimString(key, "key");
				return (PersonalizationEntry)this._dictionary[key];
			}
			set
			{
				key = StringUtil.CheckAndTrimString(key, "key");
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._dictionary[key] = value;
			}
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x000E5668 File Offset: 0x000E3868
		public virtual void Add(string key, PersonalizationEntry value)
		{
			key = StringUtil.CheckAndTrimString(key, "key");
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this._dictionary.Add(key, value);
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x000E5692 File Offset: 0x000E3892
		public virtual void Clear()
		{
			this._dictionary.Clear();
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x000E569F File Offset: 0x000E389F
		public virtual bool Contains(string key)
		{
			key = StringUtil.CheckAndTrimString(key, "key");
			return this._dictionary.Contains(key);
		}

		// Token: 0x06004595 RID: 17813 RVA: 0x000E56BA File Offset: 0x000E38BA
		public virtual void CopyTo(DictionaryEntry[] array, int index)
		{
			this._dictionary.CopyTo(array, index);
		}

		// Token: 0x06004596 RID: 17814 RVA: 0x000E56C9 File Offset: 0x000E38C9
		public virtual IDictionaryEnumerator GetEnumerator()
		{
			return this._dictionary.GetEnumerator();
		}

		// Token: 0x06004597 RID: 17815 RVA: 0x000E56D6 File Offset: 0x000E38D6
		public virtual void Remove(string key)
		{
			key = StringUtil.CheckAndTrimString(key, "key");
			this._dictionary.Remove(key);
		}

		// Token: 0x06004598 RID: 17816 RVA: 0x000E56F4 File Offset: 0x000E38F4
		internal void RemoveSharedProperties()
		{
			DictionaryEntry[] array = new DictionaryEntry[this.Count];
			this.CopyTo(array, 0);
			foreach (DictionaryEntry dictionaryEntry in array)
			{
				if (((PersonalizationEntry)dictionaryEntry.Value).Scope == PersonalizationScope.Shared)
				{
					this.Remove((string)dictionaryEntry.Key);
				}
			}
		}

		// Token: 0x17001485 RID: 5253
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeString"), "key");
				}
				return this[(string)key];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!(key is string))
				{
					throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeString"), "key");
				}
				if (!(value is PersonalizationEntry))
				{
					throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypePersonalizationEntry"), "value");
				}
				this[(string)key] = (PersonalizationEntry)value;
			}
		}

		// Token: 0x0600459B RID: 17819 RVA: 0x000E57E8 File Offset: 0x000E39E8
		void IDictionary.Add(object key, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(key is string))
			{
				throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeString"), "key");
			}
			if (!(value is PersonalizationEntry))
			{
				throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypePersonalizationEntry"), "value");
			}
			this.Add((string)key, (PersonalizationEntry)value);
		}

		// Token: 0x0600459C RID: 17820 RVA: 0x000E584F File Offset: 0x000E3A4F
		bool IDictionary.Contains(object key)
		{
			if (!(key is string))
			{
				throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeString"), "key");
			}
			return this.Contains((string)key);
		}

		// Token: 0x0600459D RID: 17821 RVA: 0x000E587A File Offset: 0x000E3A7A
		void IDictionary.Remove(object key)
		{
			if (!(key is string))
			{
				throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeString"), "key");
			}
			this.Remove((string)key);
		}

		// Token: 0x0600459E RID: 17822 RVA: 0x000E58A5 File Offset: 0x000E3AA5
		void ICollection.CopyTo(Array array, int index)
		{
			if (!(array is DictionaryEntry[]))
			{
				throw new ArgumentException(SR.GetString("PersonalizationDictionary_MustBeTypeDictionaryEntryArray"), "array");
			}
			this.CopyTo((DictionaryEntry[])array, index);
		}

		// Token: 0x0600459F RID: 17823 RVA: 0x000E58D1 File Offset: 0x000E3AD1
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0400266F RID: 9839
		private HybridDictionary _dictionary;
	}
}
