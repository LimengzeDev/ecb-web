using System;

namespace System.Net.Cache
{
	// Token: 0x02000317 RID: 791
	internal enum CacheValidationStatus
	{
		// Token: 0x04001B5B RID: 7003
		DoNotUseCache,
		// Token: 0x04001B5C RID: 7004
		Fail,
		// Token: 0x04001B5D RID: 7005
		DoNotTakeFromCache,
		// Token: 0x04001B5E RID: 7006
		RetryResponseFromCache,
		// Token: 0x04001B5F RID: 7007
		RetryResponseFromServer,
		// Token: 0x04001B60 RID: 7008
		ReturnCachedResponse,
		// Token: 0x04001B61 RID: 7009
		CombineCachedAndServerResponse,
		// Token: 0x04001B62 RID: 7010
		CacheResponse,
		// Token: 0x04001B63 RID: 7011
		UpdateResponseInformation,
		// Token: 0x04001B64 RID: 7012
		RemoveFromCache,
		// Token: 0x04001B65 RID: 7013
		DoNotUpdateCache,
		// Token: 0x04001B66 RID: 7014
		Continue
	}
}
