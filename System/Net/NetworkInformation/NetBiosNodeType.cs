using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002E5 RID: 741
	[__DynamicallyInvokable]
	public enum NetBiosNodeType
	{
		// Token: 0x04001A40 RID: 6720
		[__DynamicallyInvokable]
		Unknown,
		// Token: 0x04001A41 RID: 6721
		[__DynamicallyInvokable]
		Broadcast,
		// Token: 0x04001A42 RID: 6722
		[__DynamicallyInvokable]
		Peer2Peer,
		// Token: 0x04001A43 RID: 6723
		[__DynamicallyInvokable]
		Mixed = 4,
		// Token: 0x04001A44 RID: 6724
		[__DynamicallyInvokable]
		Hybrid = 8
	}
}
