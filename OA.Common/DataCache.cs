using System;
using System.Web;
using System.Web.Caching;

namespace OA.Common
{
	// Token: 0x02000018 RID: 24
	public class DataCache
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002A58 File Offset: 0x00000C58
		public static object GetCache(string CacheKey)
		{
			Cache cache = HttpRuntime.Cache;
			return cache[CacheKey];
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002A74 File Offset: 0x00000C74
		public static void SetCache(string CacheKey, object objObject)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002A90 File Offset: 0x00000C90
		public static void SetCache(string CacheKey, object objObject, DateTime absoluteExpiration, TimeSpan slidingExpiration)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject, null, absoluteExpiration, slidingExpiration);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002AAE File Offset: 0x00000CAE
		public static object Get(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}
			return HttpContext.Current.Cache.Get(key);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002ACC File Offset: 0x00000CCC
		public static bool IsExistsCache(string CacheKye)
		{
			Cache cache = HttpRuntime.Cache;
			return cache[CacheKye] != null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002AEC File Offset: 0x00000CEC
		public static T Get<T>(string key)
		{
			object obj = DataCache.Get(key);
			if (obj != null)
			{
				return (T)((object)obj);
			}
			return default(T);
		}
	}
}
