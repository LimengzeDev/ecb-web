using System;
using System.Web;
using System.Web.Caching;

namespace XueYun.Common
{
	// Token: 0x02000014 RID: 20
	public class DataCache
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002388 File Offset: 0x00000588
		public static object GetCache(string CacheKey)
		{
			Cache cache = HttpRuntime.Cache;
			return cache[CacheKey];
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000023A8 File Offset: 0x000005A8
		public static void SetCache(string CacheKey, object objObject)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000023C8 File Offset: 0x000005C8
		public static void SetCache(string CacheKey, object objObject, DateTime absoluteExpiration, TimeSpan slidingExpiration)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject, null, absoluteExpiration, slidingExpiration);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000023E8 File Offset: 0x000005E8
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

		// Token: 0x06000010 RID: 16 RVA: 0x0000241C File Offset: 0x0000061C
		public static T Get<T>(string key)
		{
			object obj = DataCache.Get(key);
			return (obj == null) ? default(T) : ((T)((object)obj));
		}
	}
}
