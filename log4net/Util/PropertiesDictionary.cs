using System;
using System.Collections;
using System.Runtime.Serialization;

namespace log4net.Util
{
	// Token: 0x02000106 RID: 262
	[Serializable]
	public sealed class PropertiesDictionary : ReadOnlyPropertiesDictionary, ISerializable, IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060007CE RID: 1998 RVA: 0x0001EDF9 File Offset: 0x0001DDF9
		public PropertiesDictionary()
		{
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0001EE04 File Offset: 0x0001DE04
		public PropertiesDictionary(ReadOnlyPropertiesDictionary propertiesDictionary) : base(propertiesDictionary)
		{
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0001EE10 File Offset: 0x0001DE10
		private PropertiesDictionary(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x170001A5 RID: 421
		public override object this[string key]
		{
			get
			{
				return base.InnerHashtable[key];
			}
			set
			{
				base.InnerHashtable[key] = value;
			}
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x0001EE4F File Offset: 0x0001DE4F
		public void Remove(string key)
		{
			base.InnerHashtable.Remove(key);
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0001EE60 File Offset: 0x0001DE60
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return base.InnerHashtable.GetEnumerator();
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x0001EE7D File Offset: 0x0001DE7D
		void IDictionary.Remove(object key)
		{
			base.InnerHashtable.Remove(key);
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0001EE90 File Offset: 0x0001DE90
		bool IDictionary.Contains(object key)
		{
			return base.InnerHashtable.Contains(key);
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x0001EEAE File Offset: 0x0001DEAE
		public override void Clear()
		{
			base.InnerHashtable.Clear();
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0001EEC0 File Offset: 0x0001DEC0
		void IDictionary.Add(object key, object value)
		{
			if (!(key is string))
			{
				throw new ArgumentException("key must be a string", "key");
			}
			base.InnerHashtable.Add(key, value);
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0001EEFC File Offset: 0x0001DEFC
		bool IDictionary.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001A7 RID: 423
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string", "key");
				}
				return base.InnerHashtable[key];
			}
			set
			{
				if (!(key is string))
				{
					throw new ArgumentException("key must be a string", "key");
				}
				base.InnerHashtable[key] = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x0001EF88 File Offset: 0x0001DF88
		ICollection IDictionary.Values
		{
			get
			{
				return base.InnerHashtable.Values;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0001EFA8 File Offset: 0x0001DFA8
		ICollection IDictionary.Keys
		{
			get
			{
				return base.InnerHashtable.Keys;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x0001EFC8 File Offset: 0x0001DFC8
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x0001EFDB File Offset: 0x0001DFDB
		void ICollection.CopyTo(Array array, int index)
		{
			base.InnerHashtable.CopyTo(array, index);
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0001EFEC File Offset: 0x0001DFEC
		bool ICollection.IsSynchronized
		{
			get
			{
				return base.InnerHashtable.IsSynchronized;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0001F00C File Offset: 0x0001E00C
		object ICollection.SyncRoot
		{
			get
			{
				return base.InnerHashtable.SyncRoot;
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0001F02C File Offset: 0x0001E02C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)base.InnerHashtable).GetEnumerator();
		}
	}
}
