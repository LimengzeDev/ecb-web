using System;

namespace System.Net.Sockets
{
	// Token: 0x02000367 RID: 871
	[Flags]
	internal enum AsyncEventBits
	{
		// Token: 0x04001D80 RID: 7552
		FdNone = 0,
		// Token: 0x04001D81 RID: 7553
		FdRead = 1,
		// Token: 0x04001D82 RID: 7554
		FdWrite = 2,
		// Token: 0x04001D83 RID: 7555
		FdOob = 4,
		// Token: 0x04001D84 RID: 7556
		FdAccept = 8,
		// Token: 0x04001D85 RID: 7557
		FdConnect = 16,
		// Token: 0x04001D86 RID: 7558
		FdClose = 32,
		// Token: 0x04001D87 RID: 7559
		FdQos = 64,
		// Token: 0x04001D88 RID: 7560
		FdGroupQos = 128,
		// Token: 0x04001D89 RID: 7561
		FdRoutingInterfaceChange = 256,
		// Token: 0x04001D8A RID: 7562
		FdAddressListChange = 512,
		// Token: 0x04001D8B RID: 7563
		FdAllEvents = 1023
	}
}
