using System;

namespace System.Web.Caching
{
	// Token: 0x02000879 RID: 2169
	public enum CacheItemRemovedReason
	{
		// Token: 0x04003496 RID: 13462
		Removed = 1,
		// Token: 0x04003497 RID: 13463
		Expired,
		// Token: 0x04003498 RID: 13464
		Underused,
		// Token: 0x04003499 RID: 13465
		DependencyChanged
	}
}
