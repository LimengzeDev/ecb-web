using System;
using System.Web;
using System.Web.Caching;

namespace ECB.API.Common
{
	// Token: 0x02000018 RID: 24
	public class DataCache
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00006E88 File Offset: 0x00005088
		public static object GetCache(string CacheKey)
		{
			Cache cache = HttpRuntime.Cache;
			return cache[CacheKey];
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00006EA8 File Offset: 0x000050A8
		public static void SetCache(string CacheKey, object objObject)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006EC8 File Offset: 0x000050C8
		public static void SetCache(string CacheKey, object objObject, DateTime absoluteExpiration, TimeSpan slidingExpiration)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject, null, absoluteExpiration, slidingExpiration);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006EE8 File Offset: 0x000050E8
		public static object Get(string key)
		{
			bool flag = string.IsNullOrEmpty(key);
			object result;
			if (flag)
			{
				result = null;
			}
			else
			{
				result = HttpContext.Current.Cache.Get(key);
			}
			return result;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006F1C File Offset: 0x0000511C
		public static T Get<T>(string key)
		{
			object obj = DataCache.Get(key);
			return (obj == null) ? default(T) : ((T)((object)obj));
		}
	}
}
