using System;

namespace System.Net.Cache
{
	// Token: 0x02000313 RID: 787
	public enum HttpRequestCacheLevel
	{
		// Token: 0x04001B40 RID: 6976
		Default,
		// Token: 0x04001B41 RID: 6977
		BypassCache,
		// Token: 0x04001B42 RID: 6978
		CacheOnly,
		// Token: 0x04001B43 RID: 6979
		CacheIfAvailable,
		// Token: 0x04001B44 RID: 6980
		Revalidate,
		// Token: 0x04001B45 RID: 6981
		Reload,
		// Token: 0x04001B46 RID: 6982
		NoCacheNoStore,
		// Token: 0x04001B47 RID: 6983
		CacheOrNextCacheOnly,
		// Token: 0x04001B48 RID: 6984
		Refresh
	}
}
