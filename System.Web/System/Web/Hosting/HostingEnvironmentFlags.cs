using System;

namespace System.Web.Hosting
{
	// Token: 0x020007AA RID: 1962
	[Flags]
	internal enum HostingEnvironmentFlags
	{
		// Token: 0x040030F6 RID: 12534
		Default = 0,
		// Token: 0x040030F7 RID: 12535
		HideFromAppManager = 1,
		// Token: 0x040030F8 RID: 12536
		ThrowHostingInitErrors = 2,
		// Token: 0x040030F9 RID: 12537
		DontCallAppInitialize = 4,
		// Token: 0x040030FA RID: 12538
		ClientBuildManager = 8,
		// Token: 0x040030FB RID: 12539
		SupportsMultiTargeting = 16
	}
}
