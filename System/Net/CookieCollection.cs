using System;
using System.Collections;
using System.Runtime.Serialization;

namespace System.Net
{
	// Token: 0x020000D6 RID: 214
	[__DynamicallyInvokable]
	[Serializable]
	public class CookieCollection : ICollection, IEnumerable
	{
		// Token: 0x06000736 RID: 1846 RVA: 0x00027EB0 File Offset: 0x000260B0
		[__DynamicallyInvokable]
		public CookieCollection()
		{
			this.m_IsReadOnly = true;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00027ED5 File Offset: 0x000260D5
		internal CookieCollection(bool IsReadOnly)
		{
			this.m_IsReadOnly = IsReadOnly;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00027EFA File Offset: 0x000260FA
		public bool IsReadOnly
		{
			get
			{
				return this.m_IsReadOnly;
			}
		}

		// Token: 0x17000151 RID: 337
		public Cookie this[int index]
		{
			get
			{
				if (index < 0 || index >= this.m_list.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return (Cookie)this.m_list[index];
			}
		}

		// Token: 0x17000152 RID: 338
		[__DynamicallyInvokable]
		public Cookie this[string name]
		{
			[__DynamicallyInvokable]
			get
			{
				foreach (object obj in this.m_list)
				{
					Cookie cookie = (Cookie)obj;
					if (string.Compare(cookie.Name, name, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return cookie;
					}
				}
				return null;
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00027F9C File Offset: 0x0002619C
		[__DynamicallyInvokable]
		public void Add(Cookie cookie)
		{
			if (cookie == null)
			{
				throw new ArgumentNullException("cookie");
			}
			this.m_version++;
			int num = this.IndexOf(cookie);
			if (num == -1)
			{
				this.m_list.Add(cookie);
				return;
			}
			this.m_list[num] = cookie;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00027FEC File Offset: 0x000261EC
		[__DynamicallyInvokable]
		public void Add(CookieCollection cookies)
		{
			if (cookies == null)
			{
				throw new ArgumentNullException("cookies");
			}
			foreach (object obj in cookies)
			{
				Cookie cookie = (Cookie)obj;
				this.Add(cookie);
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x00028050 File Offset: 0x00026250
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_list.Count;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0002805D File Offset: 0x0002625D
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00028060 File Offset: 0x00026260
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00028063 File Offset: 0x00026263
		public void CopyTo(Array array, int index)
		{
			this.m_list.CopyTo(array, index);
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00028072 File Offset: 0x00026272
		public void CopyTo(Cookie[] array, int index)
		{
			this.m_list.CopyTo(array, index);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00028084 File Offset: 0x00026284
		internal DateTime TimeStamp(CookieCollection.Stamp how)
		{
			switch (how)
			{
			case CookieCollection.Stamp.Set:
				this.m_TimeStamp = DateTime.Now;
				break;
			case CookieCollection.Stamp.SetToUnused:
				this.m_TimeStamp = DateTime.MinValue;
				break;
			case CookieCollection.Stamp.SetToMaxUsed:
				this.m_TimeStamp = DateTime.MaxValue;
				break;
			}
			return this.m_TimeStamp;
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x000280D4 File Offset: 0x000262D4
		internal bool IsOtherVersionSeen
		{
			get
			{
				return this.m_has_other_versions;
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x000280DC File Offset: 0x000262DC
		internal int InternalAdd(Cookie cookie, bool isStrict)
		{
			int result = 1;
			if (isStrict)
			{
				IComparer comparer = Cookie.GetComparer();
				int num = 0;
				foreach (object obj in this.m_list)
				{
					Cookie cookie2 = (Cookie)obj;
					if (comparer.Compare(cookie, cookie2) == 0)
					{
						result = 0;
						if (cookie2.Variant <= cookie.Variant)
						{
							this.m_list[num] = cookie;
							break;
						}
						break;
					}
					else
					{
						num++;
					}
				}
				if (num == this.m_list.Count)
				{
					this.m_list.Add(cookie);
				}
			}
			else
			{
				this.m_list.Add(cookie);
			}
			if (cookie.Version != 1)
			{
				this.m_has_other_versions = true;
			}
			return result;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x000281AC File Offset: 0x000263AC
		internal int IndexOf(Cookie cookie)
		{
			IComparer comparer = Cookie.GetComparer();
			int num = 0;
			foreach (object obj in this.m_list)
			{
				Cookie y = (Cookie)obj;
				if (comparer.Compare(cookie, y) == 0)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00028220 File Offset: 0x00026420
		internal void RemoveAt(int idx)
		{
			this.m_list.RemoveAt(idx);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0002822E File Offset: 0x0002642E
		[__DynamicallyInvokable]
		public IEnumerator GetEnumerator()
		{
			return new CookieCollection.CookieCollectionEnumerator(this);
		}

		// Token: 0x04000D02 RID: 3330
		internal int m_version;

		// Token: 0x04000D03 RID: 3331
		private ArrayList m_list = new ArrayList();

		// Token: 0x04000D04 RID: 3332
		private DateTime m_TimeStamp = DateTime.MinValue;

		// Token: 0x04000D05 RID: 3333
		private bool m_has_other_versions;

		// Token: 0x04000D06 RID: 3334
		[OptionalField]
		private bool m_IsReadOnly;

		// Token: 0x020006F1 RID: 1777
		internal enum Stamp
		{
			// Token: 0x04003070 RID: 12400
			Check,
			// Token: 0x04003071 RID: 12401
			Set,
			// Token: 0x04003072 RID: 12402
			SetToUnused,
			// Token: 0x04003073 RID: 12403
			SetToMaxUsed
		}

		// Token: 0x020006F2 RID: 1778
		private class CookieCollectionEnumerator : IEnumerator
		{
			// Token: 0x06004055 RID: 16469 RVA: 0x0010D7F5 File Offset: 0x0010B9F5
			internal CookieCollectionEnumerator(CookieCollection cookies)
			{
				this.m_cookies = cookies;
				this.m_count = cookies.Count;
				this.m_version = cookies.m_version;
			}

			// Token: 0x17000EDE RID: 3806
			// (get) Token: 0x06004056 RID: 16470 RVA: 0x0010D824 File Offset: 0x0010BA24
			object IEnumerator.Current
			{
				get
				{
					if (this.m_index < 0 || this.m_index >= this.m_count)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumOpCantHappen"));
					}
					if (this.m_version != this.m_cookies.m_version)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
					}
					return this.m_cookies[this.m_index];
				}
			}

			// Token: 0x06004057 RID: 16471 RVA: 0x0010D88C File Offset: 0x0010BA8C
			bool IEnumerator.MoveNext()
			{
				if (this.m_version != this.m_cookies.m_version)
				{
					throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumFailedVersion"));
				}
				int num = this.m_index + 1;
				this.m_index = num;
				if (num < this.m_count)
				{
					return true;
				}
				this.m_index = this.m_count;
				return false;
			}

			// Token: 0x06004058 RID: 16472 RVA: 0x0010D8E4 File Offset: 0x0010BAE4
			void IEnumerator.Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x04003074 RID: 12404
			private CookieCollection m_cookies;

			// Token: 0x04003075 RID: 12405
			private int m_count;

			// Token: 0x04003076 RID: 12406
			private int m_index = -1;

			// Token: 0x04003077 RID: 12407
			private int m_version;
		}
	}
}
