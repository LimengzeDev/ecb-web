using System;
using System.Web;
using System.Web.Caching;

namespace YunEdu.Common
{
	// Token: 0x0200001C RID: 28
	public class DataCache
	{
		// Token: 0x060000B5 RID: 181 RVA: 0x0000A31C File Offset: 0x0000931C
		public static object GetCache(string CacheKey)
		{
			Cache cache = HttpRuntime.Cache;
			return cache[CacheKey];
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000A33C File Offset: 0x0000933C
		public static void SetCache(string CacheKey, object objObject)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000A35C File Offset: 0x0000935C
		public static void SetCache(string CacheKey, object objObject, DateTime absoluteExpiration, TimeSpan slidingExpiration)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject, null, absoluteExpiration, slidingExpiration);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000A37C File Offset: 0x0000937C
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

		// Token: 0x060000B9 RID: 185 RVA: 0x0000A3B0 File Offset: 0x000093B0
		public static T Get<T>(string key)
		{
			object obj = DataCache.Get(key);
			return (obj == null) ? default(T) : ((T)((object)obj));
		}
	}
}
