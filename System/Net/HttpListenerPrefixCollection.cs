using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Net
{
	// Token: 0x020000FB RID: 251
	public class HttpListenerPrefixCollection : ICollection<string>, IEnumerable<string>, IEnumerable
	{
		// Token: 0x06000901 RID: 2305 RVA: 0x00032AFC File Offset: 0x00030CFC
		internal HttpListenerPrefixCollection(HttpListener listener)
		{
			this.m_HttpListener = listener;
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00032B0C File Offset: 0x00030D0C
		public void CopyTo(Array array, int offset)
		{
			this.m_HttpListener.CheckDisposed();
			if (this.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("array", SR.GetString("net_array_too_small"));
			}
			if (offset + this.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			int num = 0;
			foreach (object obj in this.m_HttpListener.m_UriPrefixes.Keys)
			{
				string value = (string)obj;
				array.SetValue(value, offset + num++);
			}
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00032BC4 File Offset: 0x00030DC4
		public void CopyTo(string[] array, int offset)
		{
			this.m_HttpListener.CheckDisposed();
			if (this.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("array", SR.GetString("net_array_too_small"));
			}
			if (offset + this.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			int num = 0;
			foreach (object obj in this.m_HttpListener.m_UriPrefixes.Keys)
			{
				string text = (string)obj;
				array[offset + num++] = text;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x00032C70 File Offset: 0x00030E70
		public int Count
		{
			get
			{
				return this.m_HttpListener.m_UriPrefixes.Count;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000905 RID: 2309 RVA: 0x00032C82 File Offset: 0x00030E82
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x00032C85 File Offset: 0x00030E85
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00032C88 File Offset: 0x00030E88
		public void Add(string uriPrefix)
		{
			this.m_HttpListener.AddPrefix(uriPrefix);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x00032C96 File Offset: 0x00030E96
		public bool Contains(string uriPrefix)
		{
			return this.m_HttpListener.m_UriPrefixes.Contains(uriPrefix);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00032CA9 File Offset: 0x00030EA9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x00032CB1 File Offset: 0x00030EB1
		public IEnumerator<string> GetEnumerator()
		{
			return new ListenerPrefixEnumerator(this.m_HttpListener.m_UriPrefixes.Keys.GetEnumerator());
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00032CCD File Offset: 0x00030ECD
		public bool Remove(string uriPrefix)
		{
			return this.m_HttpListener.RemovePrefix(uriPrefix);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00032CDB File Offset: 0x00030EDB
		public void Clear()
		{
			this.m_HttpListener.RemoveAll(true);
		}

		// Token: 0x04000E05 RID: 3589
		private HttpListener m_HttpListener;
	}
}
