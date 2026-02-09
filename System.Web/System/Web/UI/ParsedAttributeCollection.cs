using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x020002E4 RID: 740
	internal sealed class ParsedAttributeCollection : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x0600226A RID: 8810 RVA: 0x000704CF File Offset: 0x0006E6CF
		internal ParsedAttributeCollection()
		{
			this._filterTable = new ListDictionary(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x0600226B RID: 8811 RVA: 0x000704E8 File Offset: 0x0006E6E8
		private IDictionary AllFiltersDictionary
		{
			get
			{
				if (this._allFiltersDictionary == null)
				{
					this._allFiltersDictionary = new ListDictionary(StringComparer.OrdinalIgnoreCase);
					foreach (object obj in this._filterTable.Values)
					{
						FilteredAttributeDictionary filteredAttributeDictionary = (FilteredAttributeDictionary)obj;
						foreach (object obj2 in ((IEnumerable)filteredAttributeDictionary))
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
							this._allFiltersDictionary[Util.CreateFilteredName(filteredAttributeDictionary.Filter, dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
						}
					}
				}
				return this._allFiltersDictionary;
			}
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x000705CC File Offset: 0x0006E7CC
		public void AddFilteredAttribute(string filter, string name, string value)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (filter == null)
			{
				filter = string.Empty;
			}
			if (this._allFiltersDictionary != null)
			{
				this._allFiltersDictionary.Add(Util.CreateFilteredName(filter, name), value);
			}
			FilteredAttributeDictionary filteredAttributeDictionary = (FilteredAttributeDictionary)this._filterTable[filter];
			if (filteredAttributeDictionary == null)
			{
				filteredAttributeDictionary = new FilteredAttributeDictionary(this, filter);
				this._filterTable[filter] = filteredAttributeDictionary;
			}
			filteredAttributeDictionary.Data.Add(name, value);
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x00070658 File Offset: 0x0006E858
		public void AddAttributeValuePositionInformation(string name, int line, int column)
		{
			Pair value = new Pair(line, column);
			this.AttributeValuePositionsDictionary[name] = value;
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x00070684 File Offset: 0x0006E884
		public IDictionary<string, Pair> AttributeValuePositionsDictionary
		{
			get
			{
				if (this._attributeValuePositionInfo == null)
				{
					this._attributeValuePositionInfo = new Dictionary<string, Pair>(StringComparer.OrdinalIgnoreCase);
				}
				return this._attributeValuePositionInfo;
			}
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x000706A4 File Offset: 0x0006E8A4
		public void ClearFilter(string filter)
		{
			if (filter == null)
			{
				filter = string.Empty;
			}
			if (this._allFiltersDictionary != null)
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this._allFiltersDictionary.Keys)
				{
					string text = (string)obj;
					string text2;
					string s = Util.ParsePropertyDeviceFilter(text, out text2);
					if (StringUtil.EqualsIgnoreCase(s, filter))
					{
						arrayList.Add(text);
					}
				}
				foreach (object obj2 in arrayList)
				{
					string key = (string)obj2;
					this._allFiltersDictionary.Remove(key);
				}
			}
			this._filterTable.Remove(filter);
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x00070794 File Offset: 0x0006E994
		public ICollection GetFilteredAttributeDictionaries()
		{
			return this._filterTable.Values;
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x000707A4 File Offset: 0x0006E9A4
		public void RemoveFilteredAttribute(string filter, string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			if (filter == null)
			{
				filter = string.Empty;
			}
			if (this._allFiltersDictionary != null)
			{
				this._allFiltersDictionary.Remove(Util.CreateFilteredName(filter, name));
			}
			FilteredAttributeDictionary filteredAttributeDictionary = (FilteredAttributeDictionary)this._filterTable[filter];
			if (filteredAttributeDictionary != null)
			{
				filteredAttributeDictionary.Data.Remove(name);
			}
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x0007080C File Offset: 0x0006EA0C
		public void ReplaceFilteredAttribute(string filter, string name, string value)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("name");
			}
			if (filter == null)
			{
				filter = string.Empty;
			}
			if (this._allFiltersDictionary != null)
			{
				this._allFiltersDictionary[Util.CreateFilteredName(filter, name)] = value;
			}
			FilteredAttributeDictionary filteredAttributeDictionary = (FilteredAttributeDictionary)this._filterTable[filter];
			if (filteredAttributeDictionary == null)
			{
				filteredAttributeDictionary = new FilteredAttributeDictionary(this, filter);
				this._filterTable[filter] = filteredAttributeDictionary;
			}
			filteredAttributeDictionary.Data[name] = value;
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06002273 RID: 8819 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06002274 RID: 8820 RVA: 0x0000782E File Offset: 0x00005A2E
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170009A8 RID: 2472
		object IDictionary.this[object key]
		{
			get
			{
				return this.AllFiltersDictionary[key];
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				string name;
				string filter = Util.ParsePropertyDeviceFilter(key.ToString(), out name);
				this.ReplaceFilteredAttribute(filter, name, value.ToString());
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06002277 RID: 8823 RVA: 0x000708CF File Offset: 0x0006EACF
		ICollection IDictionary.Keys
		{
			get
			{
				return this.AllFiltersDictionary.Keys;
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06002278 RID: 8824 RVA: 0x000708DC File Offset: 0x0006EADC
		ICollection IDictionary.Values
		{
			get
			{
				return this.AllFiltersDictionary.Values;
			}
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x000708EC File Offset: 0x0006EAEC
		void IDictionary.Add(object key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (value == null)
			{
				value = string.Empty;
			}
			string name;
			string filter = Util.ParsePropertyDeviceFilter(key.ToString(), out name);
			this.AddFilteredAttribute(filter, name, value.ToString());
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x0007092D File Offset: 0x0006EB2D
		bool IDictionary.Contains(object key)
		{
			return this.AllFiltersDictionary.Contains(key);
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x0007093B File Offset: 0x0006EB3B
		void IDictionary.Clear()
		{
			this.AllFiltersDictionary.Clear();
			this._filterTable.Clear();
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x00070953 File Offset: 0x0006EB53
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return this.AllFiltersDictionary.GetEnumerator();
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x00070960 File Offset: 0x0006EB60
		void IDictionary.Remove(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string name;
			string filter = Util.ParsePropertyDeviceFilter(key.ToString(), out name);
			this.RemoveFilteredAttribute(filter, name);
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x0600227E RID: 8830 RVA: 0x00070991 File Offset: 0x0006EB91
		int ICollection.Count
		{
			get
			{
				return this.AllFiltersDictionary.Count;
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x0600227F RID: 8831 RVA: 0x0007099E File Offset: 0x0006EB9E
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.AllFiltersDictionary.IsSynchronized;
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06002280 RID: 8832 RVA: 0x000709AB File Offset: 0x0006EBAB
		object ICollection.SyncRoot
		{
			get
			{
				return this.AllFiltersDictionary.SyncRoot;
			}
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x000709B8 File Offset: 0x0006EBB8
		void ICollection.CopyTo(Array array, int index)
		{
			this.AllFiltersDictionary.CopyTo(array, index);
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x00070953 File Offset: 0x0006EB53
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.AllFiltersDictionary.GetEnumerator();
		}

		// Token: 0x04001C3F RID: 7231
		private IDictionary _filterTable;

		// Token: 0x04001C40 RID: 7232
		private IDictionary _allFiltersDictionary;

		// Token: 0x04001C41 RID: 7233
		private IDictionary<string, Pair> _attributeValuePositionInfo;
	}
}
