using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	// Token: 0x0200014F RID: 335
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class RouteValueDictionary : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x06001372 RID: 4978 RVA: 0x0003895F File Offset: 0x00036B5F
		public RouteValueDictionary()
		{
			this._dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x00038977 File Offset: 0x00036B77
		public RouteValueDictionary(object values)
		{
			this._dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			this.AddValues(values);
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x00038996 File Offset: 0x00036B96
		public RouteValueDictionary(IDictionary<string, object> dictionary)
		{
			this._dictionary = new Dictionary<string, object>(dictionary, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001375 RID: 4981 RVA: 0x000389AF File Offset: 0x00036BAF
		public int Count
		{
			get
			{
				return this._dictionary.Count;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001376 RID: 4982 RVA: 0x000389BC File Offset: 0x00036BBC
		public Dictionary<string, object>.KeyCollection Keys
		{
			get
			{
				return this._dictionary.Keys;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x000389C9 File Offset: 0x00036BC9
		public Dictionary<string, object>.ValueCollection Values
		{
			get
			{
				return this._dictionary.Values;
			}
		}

		// Token: 0x170005E4 RID: 1508
		public object this[string key]
		{
			get
			{
				object result;
				this.TryGetValue(key, out result);
				return result;
			}
			set
			{
				this._dictionary[key] = value;
			}
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x000389FF File Offset: 0x00036BFF
		public void Add(string key, object value)
		{
			this._dictionary.Add(key, value);
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x00038A10 File Offset: 0x00036C10
		private void AddValues(object values)
		{
			if (values != null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(values);
				foreach (object obj in properties)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					object value = propertyDescriptor.GetValue(values);
					this.Add(propertyDescriptor.Name, value);
				}
			}
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x00038A80 File Offset: 0x00036C80
		public void Clear()
		{
			this._dictionary.Clear();
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x00038A8D File Offset: 0x00036C8D
		public bool ContainsKey(string key)
		{
			return this._dictionary.ContainsKey(key);
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x00038A9B File Offset: 0x00036C9B
		public bool ContainsValue(object value)
		{
			return this._dictionary.ContainsValue(value);
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x00038AA9 File Offset: 0x00036CA9
		public Dictionary<string, object>.Enumerator GetEnumerator()
		{
			return this._dictionary.GetEnumerator();
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x00038AB6 File Offset: 0x00036CB6
		public bool Remove(string key)
		{
			return this._dictionary.Remove(key);
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x00038AC4 File Offset: 0x00036CC4
		public bool TryGetValue(string key, out object value)
		{
			return this._dictionary.TryGetValue(key, out value);
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x000389BC File Offset: 0x00036BBC
		ICollection<string> IDictionary<string, object>.Keys
		{
			get
			{
				return this._dictionary.Keys;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x000389C9 File Offset: 0x00036BC9
		ICollection<object> IDictionary<string, object>.Values
		{
			get
			{
				return this._dictionary.Values;
			}
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x00038AD3 File Offset: 0x00036CD3
		void ICollection<KeyValuePair<string, object>>.Add(KeyValuePair<string, object> item)
		{
			((ICollection<KeyValuePair<string, object>>)this._dictionary).Add(item);
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00038AE1 File Offset: 0x00036CE1
		bool ICollection<KeyValuePair<string, object>>.Contains(KeyValuePair<string, object> item)
		{
			return ((ICollection<KeyValuePair<string, object>>)this._dictionary).Contains(item);
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x00038AEF File Offset: 0x00036CEF
		void ICollection<KeyValuePair<string, object>>.CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<string, object>>)this._dictionary).CopyTo(array, arrayIndex);
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x00038AFE File Offset: 0x00036CFE
		bool ICollection<KeyValuePair<string, object>>.IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<string, object>>)this._dictionary).IsReadOnly;
			}
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x00038B0B File Offset: 0x00036D0B
		bool ICollection<KeyValuePair<string, object>>.Remove(KeyValuePair<string, object> item)
		{
			return ((ICollection<KeyValuePair<string, object>>)this._dictionary).Remove(item);
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00038B19 File Offset: 0x00036D19
		IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x00038B19 File Offset: 0x00036D19
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040014DF RID: 5343
		private Dictionary<string, object> _dictionary;
	}
}
