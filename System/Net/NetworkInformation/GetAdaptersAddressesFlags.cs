using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002B8 RID: 696
	[Flags]
	internal enum GetAdaptersAddressesFlags
	{
		// Token: 0x04001914 RID: 6420
		SkipUnicast = 1,
		// Token: 0x04001915 RID: 6421
		SkipAnycast = 2,
		// Token: 0x04001916 RID: 6422
		SkipMulticast = 4,
		// Token: 0x04001917 RID: 6423
		SkipDnsServer = 8,
		// Token: 0x04001918 RID: 6424
		IncludePrefix = 16,
		// Token: 0x04001919 RID: 6425
		SkipFriendlyName = 32,
		// Token: 0x0400191A RID: 6426
		IncludeWins = 64,
		// Token: 0x0400191B RID: 6427
		IncludeGateways = 128,
		// Token: 0x0400191C RID: 6428
		IncludeAllInterfaces = 256,
		// Token: 0x0400191D RID: 6429
		IncludeAllCompartments = 512,
		// Token: 0x0400191E RID: 6430
		IncludeTunnelBindingOrder = 1024
	}
}
