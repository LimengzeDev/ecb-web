using System;

namespace System.Net.Cache
{
	// Token: 0x02000311 RID: 785
	public enum RequestCacheLevel
	{
		// Token: 0x04001B37 RID: 6967
		Default,
		// Token: 0x04001B38 RID: 6968
		BypassCache,
		// Token: 0x04001B39 RID: 6969
		CacheOnly,
		// Token: 0x04001B3A RID: 6970
		CacheIfAvailable,
		// Token: 0x04001B3B RID: 6971
		Revalidate,
		// Token: 0x04001B3C RID: 6972
		Reload,
		// Token: 0x04001B3D RID: 6973
		NoCacheNoStore
	}
}
