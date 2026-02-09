using System;
using System.Collections;

namespace System.Configuration
{
	// Token: 0x020000AE RID: 174
	public class SettingsPropertyValueCollection : IEnumerable, ICloneable, ICollection
	{
		// Token: 0x060005F9 RID: 1529 RVA: 0x000239AC File Offset: 0x00021BAC
		public SettingsPropertyValueCollection()
		{
			this._Indices = new Hashtable(10, StringComparer.CurrentCultureIgnoreCase);
			this._Values = new ArrayList();
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000239D4 File Offset: 0x00021BD4
		public void Add(SettingsPropertyValue property)
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException();
			}
			int num = this._Values.Add(property);
			try
			{
				this._Indices.Add(property.Name, num);
			}
			catch (Exception)
			{
				this._Values.RemoveAt(num);
				throw;
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00023A34 File Offset: 0x00021C34
		public void Remove(string name)
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException();
			}
			object obj = this._Indices[name];
			if (obj == null || !(obj is int))
			{
				return;
			}
			int num = (int)obj;
			if (num >= this._Values.Count)
			{
				return;
			}
			this._Values.RemoveAt(num);
			this._Indices.Remove(name);
			ArrayList arrayList = new ArrayList();
			foreach (object obj2 in this._Indices)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				if ((int)dictionaryEntry.Value > num)
				{
					arrayList.Add(dictionaryEntry.Key);
				}
			}
			foreach (object obj3 in arrayList)
			{
				string key = (string)obj3;
				this._Indices[key] = (int)this._Indices[key] - 1;
			}
		}

		// Token: 0x170000F6 RID: 246
		public SettingsPropertyValue this[string name]
		{
			get
			{
				object obj = this._Indices[name];
				if (obj == null || !(obj is int))
				{
					return null;
				}
				int num = (int)obj;
				if (num >= this._Values.Count)
				{
					return null;
				}
				return (SettingsPropertyValue)this._Values[num];
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00023BBB File Offset: 0x00021DBB
		public IEnumerator GetEnumerator()
		{
			return this._Values.GetEnumerator();
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00023BC8 File Offset: 0x00021DC8
		public object Clone()
		{
			return new SettingsPropertyValueCollection(this._Indices, this._Values);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00023BDB File Offset: 0x00021DDB
		public void SetReadOnly()
		{
			if (this._ReadOnly)
			{
				return;
			}
			this._ReadOnly = true;
			this._Values = ArrayList.ReadOnly(this._Values);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00023BFE File Offset: 0x00021DFE
		public void Clear()
		{
			this._Values.Clear();
			this._Indices.Clear();
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00023C16 File Offset: 0x00021E16
		public int Count
		{
			get
			{
				return this._Values.Count;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00023C23 File Offset: 0x00021E23
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00023C26 File Offset: 0x00021E26
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00023C29 File Offset: 0x00021E29
		public void CopyTo(Array array, int index)
		{
			this._Values.CopyTo(array, index);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00023C38 File Offset: 0x00021E38
		private SettingsPropertyValueCollection(Hashtable indices, ArrayList values)
		{
			this._Indices = (Hashtable)indices.Clone();
			this._Values = (ArrayList)values.Clone();
		}

		// Token: 0x04000C55 RID: 3157
		private Hashtable _Indices;

		// Token: 0x04000C56 RID: 3158
		private ArrayList _Values;

		// Token: 0x04000C57 RID: 3159
		private bool _ReadOnly;
	}
}
