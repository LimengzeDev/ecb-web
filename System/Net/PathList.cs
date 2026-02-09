using System;
using System.Collections;

namespace System.Net
{
	// Token: 0x020000D9 RID: 217
	[Serializable]
	internal class PathList
	{
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0002963D File Offset: 0x0002783D
		public int Count
		{
			get
			{
				return this.m_list.Count;
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0002964C File Offset: 0x0002784C
		public int GetCookiesCount()
		{
			int num = 0;
			object syncRoot = this.SyncRoot;
			lock (syncRoot)
			{
				foreach (object obj in this.m_list.Values)
				{
					CookieCollection cookieCollection = (CookieCollection)obj;
					num += cookieCollection.Count;
				}
			}
			return num;
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x000296DC File Offset: 0x000278DC
		public ICollection Values
		{
			get
			{
				return this.m_list.Values;
			}
		}

		// Token: 0x1700015F RID: 351
		public object this[string s]
		{
			get
			{
				return this.m_list[s];
			}
			set
			{
				object syncRoot = this.SyncRoot;
				lock (syncRoot)
				{
					this.m_list[s] = value;
				}
			}
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00029740 File Offset: 0x00027940
		public IEnumerator GetEnumerator()
		{
			return this.m_list.GetEnumerator();
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0002974D File Offset: 0x0002794D
		public object SyncRoot
		{
			get
			{
				return this.m_list.SyncRoot;
			}
		}

		// Token: 0x04000D13 RID: 3347
		private SortedList m_list = SortedList.Synchronized(new SortedList(PathList.PathListComparer.StaticInstance));

		// Token: 0x020006F3 RID: 1779
		[Serializable]
		private class PathListComparer : IComparer
		{
			// Token: 0x06004059 RID: 16473 RVA: 0x0010D8F0 File Offset: 0x0010BAF0
			int IComparer.Compare(object ol, object or)
			{
				string text = CookieParser.CheckQuoted((string)ol);
				string text2 = CookieParser.CheckQuoted((string)or);
				int length = text.Length;
				int length2 = text2.Length;
				int num = Math.Min(length, length2);
				for (int i = 0; i < num; i++)
				{
					if (text[i] != text2[i])
					{
						return (int)(text[i] - text2[i]);
					}
				}
				return length2 - length;
			}

			// Token: 0x04003078 RID: 12408
			internal static readonly PathList.PathListComparer StaticInstance = new PathList.PathListComparer();
		}
	}
}
