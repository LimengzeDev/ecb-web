using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002DA RID: 730
	[Flags]
	internal enum StartIPOptions
	{
		// Token: 0x04001A2D RID: 6701
		Both = 3,
		// Token: 0x04001A2E RID: 6702
		None = 0,
		// Token: 0x04001A2F RID: 6703
		StartIPv4 = 1,
		// Token: 0x04001A30 RID: 6704
		StartIPv6 = 2
	}
}
