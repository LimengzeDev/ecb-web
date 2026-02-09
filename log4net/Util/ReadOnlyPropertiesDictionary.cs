using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security;
using System.Xml;

namespace log4net.Util
{
	// Token: 0x02000105 RID: 261
	[Serializable]
	public class ReadOnlyPropertiesDictionary : ISerializable, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060007B5 RID: 1973 RVA: 0x0001EA09 File Offset: 0x0001DA09
		public ReadOnlyPropertiesDictionary()
		{
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x0001EA20 File Offset: 0x0001DA20
		public ReadOnlyPropertiesDictionary(ReadOnlyPropertiesDictionary propertiesDictionary)
		{
			foreach (object obj in ((IEnumerable)propertiesDictionary))
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.InnerHashtable.Add(dictionaryEntry.Key, dictionaryEntry.Value);
			}
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0001EAA8 File Offset: 0x0001DAA8
		protected ReadOnlyPropertiesDictionary(SerializationInfo info, StreamingContext context)
		{
			foreach (SerializationEntry serializationEntry in info)
			{
				this.InnerHashtable[XmlConvert.DecodeName(serializationEntry.Name)] = serializationEntry.Value;
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x0001EB08 File Offset: 0x0001DB08
		public string[] GetKeys()
		{
			string[] array = new string[this.InnerHashtable.Count];
			this.InnerHashtable.Keys.CopyTo(array, 0);
			return array;
		}

		// Token: 0x1700019B RID: 411
		public virtual object this[string key]
		{
			get
			{
				return this.InnerHashtable[key];
			}
			set
			{
				throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0001EB6C File Offset: 0x0001DB6C
		public bool Contains(string key)
		{
			return this.InnerHashtable.Contains(key);
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x0001EB8C File Offset: 0x0001DB8C
		protected Hashtable InnerHashtable
		{
			get
			{
				return this.m_hashtable;
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0001EBA4 File Offset: 0x0001DBA4
		[SecurityCritical]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			foreach (object obj in this.InnerHashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = dictionaryEntry.Key as string;
				object value = dictionaryEntry.Value;
				if (text != null && value != null && value.GetType().IsSerializable)
				{
					info.AddValue(XmlConvert.EncodeLocalName(text), value);
				}
			}
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0001EC50 File Offset: 0x0001DC50
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return this.InnerHashtable.GetEnumerator();
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0001EC6D File Offset: 0x0001DC6D
		void IDictionary.Remove(object key)
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0001EC7C File Offset: 0x0001DC7C
		bool IDictionary.Contains(object key)
		{
			return this.InnerHashtable.Contains(key);
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0001EC9A File Offset: 0x0001DC9A
		public virtual void Clear()
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0001ECA7 File Offset: 0x0001DCA7
		void IDictionary.Add(object key, object value)
		{
			throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x0001ECB4 File Offset: 0x0001DCB4
		bool IDictionary.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700019E RID: 414
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string");
				}
				return this.InnerHashtable[key];
			}
			set
			{
				throw new NotSupportedException("This is a Read Only Dictionary and can not be modified");
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0001ED0C File Offset: 0x0001DD0C
		ICollection IDictionary.Values
		{
			get
			{
				return this.InnerHashtable.Values;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0001ED2C File Offset: 0x0001DD2C
		ICollection IDictionary.Keys
		{
			get
			{
				return this.InnerHashtable.Keys;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0001ED4C File Offset: 0x0001DD4C
		bool IDictionary.IsFixedSize
		{
			get
			{
				return this.InnerHashtable.IsFixedSize;
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0001ED69 File Offset: 0x0001DD69
		void ICollection.CopyTo(Array array, int index)
		{
			this.InnerHashtable.CopyTo(array, index);
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0001ED7C File Offset: 0x0001DD7C
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.InnerHashtable.IsSynchronized;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x0001ED9C File Offset: 0x0001DD9C
		public int Count
		{
			get
			{
				return this.InnerHashtable.Count;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x0001EDBC File Offset: 0x0001DDBC
		object ICollection.SyncRoot
		{
			get
			{
				return this.InnerHashtable.SyncRoot;
			}
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0001EDDC File Offset: 0x0001DDDC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this.InnerHashtable).GetEnumerator();
		}

		// Token: 0x040002E1 RID: 737
		private Hashtable m_hashtable = new Hashtable();
	}
}
