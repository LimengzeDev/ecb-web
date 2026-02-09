using System;
using System.Collections;

namespace System.Web.Caching
{
	// Token: 0x02000870 RID: 2160
	internal sealed class CacheKeyComparer : IEqualityComparer
	{
		// Token: 0x060065D3 RID: 26067 RVA: 0x0016680F File Offset: 0x00164A0F
		internal static CacheKeyComparer GetInstance()
		{
			if (CacheKeyComparer.s_comparerInstance == null)
			{
				CacheKeyComparer.s_comparerInstance = new CacheKeyComparer();
			}
			return CacheKeyComparer.s_comparerInstance;
		}

		// Token: 0x060065D4 RID: 26068 RVA: 0x000031C1 File Offset: 0x000013C1
		private CacheKeyComparer()
		{
		}

		// Token: 0x060065D5 RID: 26069 RVA: 0x00166827 File Offset: 0x00164A27
		bool IEqualityComparer.Equals(object x, object y)
		{
			return this.Compare(x, y) == 0;
		}

		// Token: 0x060065D6 RID: 26070 RVA: 0x00166834 File Offset: 0x00164A34
		private int Compare(object x, object y)
		{
			CacheKey cacheKey = (CacheKey)x;
			CacheKey cacheKey2 = (CacheKey)y;
			if (cacheKey.IsPublic)
			{
				if (cacheKey2.IsPublic)
				{
					return string.Compare(cacheKey.Key, cacheKey2.Key, StringComparison.Ordinal);
				}
				return 1;
			}
			else
			{
				if (!cacheKey2.IsPublic)
				{
					return string.Compare(cacheKey.Key, cacheKey2.Key, StringComparison.Ordinal);
				}
				return -1;
			}
		}

		// Token: 0x060065D7 RID: 26071 RVA: 0x00166890 File Offset: 0x00164A90
		int IEqualityComparer.GetHashCode(object obj)
		{
			CacheKey cacheKey = (CacheKey)obj;
			return cacheKey.GetHashCode();
		}

		// Token: 0x04003473 RID: 13427
		private static CacheKeyComparer s_comparerInstance;
	}
}
