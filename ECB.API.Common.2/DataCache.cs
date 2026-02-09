using System;
using System.Web;
using System.Web.Caching;

namespace ECB.API.Common
{
	// Token: 0x02000015 RID: 21
	public class DataCache
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002438 File Offset: 0x00000638
		public static object GetCache(string CacheKey)
		{
			Cache cache = HttpRuntime.Cache;
			return cache[CacheKey];
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002458 File Offset: 0x00000658
		public static void SetCache(string CacheKey, object objObject)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002478 File Offset: 0x00000678
		public static void SetCache(string CacheKey, object objObject, DateTime absoluteExpiration, TimeSpan slidingExpiration)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject, null, absoluteExpiration, slidingExpiration);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002498 File Offset: 0x00000698
		public static object Get(string key)
		{
			object result;
			if (string.IsNullOrEmpty(key))
			{
				result = null;
			}
			else
			{
				result = HttpContext.Current.Cache.Get(key);
			}
			return result;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000024CC File Offset: 0x000006CC
		public static T Get<T>(string key)
		{
			object obj = DataCache.Get(key);
			return (obj == null) ? default(T) : ((T)((object)obj));
		}
	}
}
