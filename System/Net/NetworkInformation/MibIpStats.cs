using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002C5 RID: 709
	internal struct MibIpStats
	{
		// Token: 0x040019B6 RID: 6582
		internal bool forwardingEnabled;

		// Token: 0x040019B7 RID: 6583
		internal uint defaultTtl;

		// Token: 0x040019B8 RID: 6584
		internal uint packetsReceived;

		// Token: 0x040019B9 RID: 6585
		internal uint receivedPacketsWithHeaderErrors;

		// Token: 0x040019BA RID: 6586
		internal uint receivedPacketsWithAddressErrors;

		// Token: 0x040019BB RID: 6587
		internal uint packetsForwarded;

		// Token: 0x040019BC RID: 6588
		internal uint receivedPacketsWithUnknownProtocols;

		// Token: 0x040019BD RID: 6589
		internal uint receivedPacketsDiscarded;

		// Token: 0x040019BE RID: 6590
		internal uint receivedPacketsDelivered;

		// Token: 0x040019BF RID: 6591
		internal uint packetOutputRequests;

		// Token: 0x040019C0 RID: 6592
		internal uint outputPacketRoutingDiscards;

		// Token: 0x040019C1 RID: 6593
		internal uint outputPacketsDiscarded;

		// Token: 0x040019C2 RID: 6594
		internal uint outputPacketsWithNoRoute;

		// Token: 0x040019C3 RID: 6595
		internal uint packetReassemblyTimeout;

		// Token: 0x040019C4 RID: 6596
		internal uint packetsReassemblyRequired;

		// Token: 0x040019C5 RID: 6597
		internal uint packetsReassembled;

		// Token: 0x040019C6 RID: 6598
		internal uint packetsReassemblyFailed;

		// Token: 0x040019C7 RID: 6599
		internal uint packetsFragmented;

		// Token: 0x040019C8 RID: 6600
		internal uint packetsFragmentFailed;

		// Token: 0x040019C9 RID: 6601
		internal uint packetsFragmentCreated;

		// Token: 0x040019CA RID: 6602
		internal uint interfaces;

		// Token: 0x040019CB RID: 6603
		internal uint ipAddresses;

		// Token: 0x040019CC RID: 6604
		internal uint routes;
	}
}
