using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002C3 RID: 707
	internal struct MibUdpStats
	{
		// Token: 0x040019A2 RID: 6562
		internal uint datagramsReceived;

		// Token: 0x040019A3 RID: 6563
		internal uint incomingDatagramsDiscarded;

		// Token: 0x040019A4 RID: 6564
		internal uint incomingDatagramsWithErrors;

		// Token: 0x040019A5 RID: 6565
		internal uint datagramsSent;

		// Token: 0x040019A6 RID: 6566
		internal uint udpListeners;
	}
}
