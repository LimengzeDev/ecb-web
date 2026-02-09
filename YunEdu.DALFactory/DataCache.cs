using System;
using System.Web;
using System.Web.Caching;

namespace YunEdu.DALFactory
{
	// Token: 0x02000003 RID: 3
	public class DataCache
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00003588 File Offset: 0x00001788
		public static object GetCache(string CacheKey)
		{
			Cache cache = HttpRuntime.Cache;
			return cache[CacheKey];
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000035A8 File Offset: 0x000017A8
		public static void SetCache(string CacheKey, object objObject)
		{
			Cache cache = HttpRuntime.Cache;
			cache.Insert(CacheKey, objObject);
		}
	}
}
