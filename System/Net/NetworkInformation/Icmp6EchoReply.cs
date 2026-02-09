using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002D7 RID: 727
	internal struct Icmp6EchoReply
	{
		// Token: 0x04001A27 RID: 6695
		internal Ipv6Address Address;

		// Token: 0x04001A28 RID: 6696
		internal uint Status;

		// Token: 0x04001A29 RID: 6697
		internal uint RoundTripTime;

		// Token: 0x04001A2A RID: 6698
		internal IntPtr data;
	}
}
