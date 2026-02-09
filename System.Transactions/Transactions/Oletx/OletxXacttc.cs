using System;

namespace System.Transactions.Oletx
{
	// Token: 0x020000BD RID: 189
	[Flags]
	internal enum OletxXacttc
	{
		// Token: 0x0400028E RID: 654
		XACTTC_NONE = 0,
		// Token: 0x0400028F RID: 655
		XACTTC_SYNC_PHASEONE = 1,
		// Token: 0x04000290 RID: 656
		XACTTC_SYNC_PHASETWO = 2,
		// Token: 0x04000291 RID: 657
		XACTTC_SYNC = 2,
		// Token: 0x04000292 RID: 658
		XACTTC_ASYNC_PHASEONE = 4,
		// Token: 0x04000293 RID: 659
		XACTTC_ASYNC = 4
	}
}
