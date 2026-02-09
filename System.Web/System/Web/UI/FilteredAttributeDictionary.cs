using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.UI
{
	// Token: 0x0200028B RID: 651
	internal sealed class FilteredAttributeDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06001EA7 RID: 7847 RVA: 0x0006221C File Offset: 0x0006041C
		internal FilteredAttributeDictionary(ParsedAttributeCollection owner, string filter)
		{
			this._filter = filter;
			this._owner = owner;
			this._data = new ListDictionary(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001EA8 RID: 7848 RVA: 0x00062242 File Offset: 0x00060442
		internal IDictionary Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001EA9 RID: 7849 RVA: 0x0006224A File Offset: 0x0006044A
		public string Filter
		{
			get
			{
				return this._filter;
			}
		}

		// Token: 0x17000897 RID: 2199
		public string this[string key]
		{
			get
			{
				return (string)this._data[key];
			}
			set
			{
				this._owner.ReplaceFilteredAttribute(this._filter, key, value);
			}
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x0006227A File Offset: 0x0006047A
		public void Add(string key, string value)
		{
			this._owner.AddFilteredAttribute(this._filter, key, value);
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x0006228F File Offset: 0x0006048F
		public void Clear()
		{
			this._owner.ClearFilter(this._filter);
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x000622A2 File Offset: 0x000604A2
		public bool Contains(string key)
		{
			return this._data.Contains(key);
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x000622B0 File Offset: 0x000604B0
		public void Remove(string key)
		{
			this._owner.RemoveFilteredAttribute(this._filter, key);
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700089A RID: 2202
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "key");
				}
				return this[key.ToString()];
			}
			set
			{
				if (!(key is string))
				{
					throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "key");
				}
				if (!(value is string))
				{
					throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "value");
				}
				this[key.ToString()] = value.ToString();
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001EB4 RID: 7860 RVA: 0x00062349 File Offset: 0x00060549
		ICollection IDictionary.Keys
		{
			get
			{
				return this._data.Keys;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x00062356 File Offset: 0x00060556
		ICollection IDictionary.Values
		{
			get
			{
				return this._data.Values;
			}
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x00062364 File Offset: 0x00060564
		void IDictionary.Add(object key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!(key is string))
			{
				throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "key");
			}
			if (!(value is string))
			{
				throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "value");
			}
			if (value == null)
			{
				value = string.Empty;
			}
			this.Add(key.ToString(), value.ToString());
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x000623D5 File Offset: 0x000605D5
		bool IDictionary.Contains(object key)
		{
			if (!(key is string))
			{
				throw new ArgumentException(SR.GetString("FilteredAttributeDictionary_ArgumentMustBeString"), "key");
			}
			return this.Contains(key.ToString());
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x00062400 File Offset: 0x00060600
		void IDictionary.Clear()
		{
			this.Clear();
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x00062408 File Offset: 0x00060608
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return this._data.GetEnumerator();
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x00062415 File Offset: 0x00060615
		void IDictionary.Remove(object key)
		{
			this.Remove(key.ToString());
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001EBB RID: 7867 RVA: 0x00062423 File Offset: 0x00060623
		int ICollection.Count
		{
			get
			{
				return this._data.Count;
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06001EBC RID: 7868 RVA: 0x00062430 File Offset: 0x00060630
		bool ICollection.IsSynchronized
		{
			get
			{
				return this._data.IsSynchronized;
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001EBD RID: 7869 RVA: 0x0006243D File Offset: 0x0006063D
		object ICollection.SyncRoot
		{
			get
			{
				return this._data.SyncRoot;
			}
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x0006244A File Offset: 0x0006064A
		void ICollection.CopyTo(Array array, int index)
		{
			this._data.CopyTo(array, index);
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x00062408 File Offset: 0x00060608
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._data.GetEnumerator();
		}

		// Token: 0x040019A5 RID: 6565
		private string _filter;

		// Token: 0x040019A6 RID: 6566
		private IDictionary _data;

		// Token: 0x040019A7 RID: 6567
		private ParsedAttributeCollection _owner;
	}
}
