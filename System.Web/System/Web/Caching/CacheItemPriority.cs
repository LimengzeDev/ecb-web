using System;

namespace System.Web.Caching
{
	// Token: 0x02000878 RID: 2168
	public enum CacheItemPriority
	{
		// Token: 0x0400348E RID: 13454
		Low = 1,
		// Token: 0x0400348F RID: 13455
		BelowNormal,
		// Token: 0x04003490 RID: 13456
		Normal,
		// Token: 0x04003491 RID: 13457
		AboveNormal,
		// Token: 0x04003492 RID: 13458
		High,
		// Token: 0x04003493 RID: 13459
		NotRemovable,
		// Token: 0x04003494 RID: 13460
		Default = 3
	}
}
