using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002C1 RID: 705
	internal struct IpPerAdapterInfo
	{
		// Token: 0x04001972 RID: 6514
		internal bool autoconfigEnabled;

		// Token: 0x04001973 RID: 6515
		internal bool autoconfigActive;

		// Token: 0x04001974 RID: 6516
		internal IntPtr currentDnsServer;

		// Token: 0x04001975 RID: 6517
		internal IpAddrString dnsServerList;
	}
}
