using System;

namespace YunEdu.Weixin.Utilities
{
	// Token: 0x02000054 RID: 84
	public class ApiUtility
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x00006F35 File Offset: 0x00005135
		public static string GetFullCacheKey(CacheNameSpace space, string key)
		{
			return string.Format("{0}:{1}", space.ToString(), key);
		}
	}
}
