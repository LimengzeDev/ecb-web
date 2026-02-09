using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002F3 RID: 755
	internal enum IcmpV6StatType
	{
		// Token: 0x04001A81 RID: 6785
		DestinationUnreachable = 1,
		// Token: 0x04001A82 RID: 6786
		PacketTooBig,
		// Token: 0x04001A83 RID: 6787
		TimeExceeded,
		// Token: 0x04001A84 RID: 6788
		ParameterProblem,
		// Token: 0x04001A85 RID: 6789
		EchoRequest = 128,
		// Token: 0x04001A86 RID: 6790
		EchoReply,
		// Token: 0x04001A87 RID: 6791
		MembershipQuery,
		// Token: 0x04001A88 RID: 6792
		MembershipReport,
		// Token: 0x04001A89 RID: 6793
		MembershipReduction,
		// Token: 0x04001A8A RID: 6794
		RouterSolicit,
		// Token: 0x04001A8B RID: 6795
		RouterAdvertisement,
		// Token: 0x04001A8C RID: 6796
		NeighborSolict,
		// Token: 0x04001A8D RID: 6797
		NeighborAdvertisement,
		// Token: 0x04001A8E RID: 6798
		Redirect
	}
}
