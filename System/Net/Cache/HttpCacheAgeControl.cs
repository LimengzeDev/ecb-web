using System;

namespace System.Net.Cache
{
	// Token: 0x02000314 RID: 788
	public enum HttpCacheAgeControl
	{
		// Token: 0x04001B4A RID: 6986
		None,
		// Token: 0x04001B4B RID: 6987
		MinFresh,
		// Token: 0x04001B4C RID: 6988
		MaxAge,
		// Token: 0x04001B4D RID: 6989
		MaxStale = 4,
		// Token: 0x04001B4E RID: 6990
		MaxAgeAndMinFresh = 3,
		// Token: 0x04001B4F RID: 6991
		MaxAgeAndMaxStale = 6
	}
}
