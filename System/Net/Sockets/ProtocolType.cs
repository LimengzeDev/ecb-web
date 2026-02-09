using System;

namespace System.Net.Sockets
{
	// Token: 0x02000372 RID: 882
	public enum ProtocolType
	{
		// Token: 0x04001DF4 RID: 7668
		IP,
		// Token: 0x04001DF5 RID: 7669
		IPv6HopByHopOptions = 0,
		// Token: 0x04001DF6 RID: 7670
		Icmp,
		// Token: 0x04001DF7 RID: 7671
		Igmp,
		// Token: 0x04001DF8 RID: 7672
		Ggp,
		// Token: 0x04001DF9 RID: 7673
		IPv4,
		// Token: 0x04001DFA RID: 7674
		Tcp = 6,
		// Token: 0x04001DFB RID: 7675
		Pup = 12,
		// Token: 0x04001DFC RID: 7676
		Udp = 17,
		// Token: 0x04001DFD RID: 7677
		Idp = 22,
		// Token: 0x04001DFE RID: 7678
		IPv6 = 41,
		// Token: 0x04001DFF RID: 7679
		IPv6RoutingHeader = 43,
		// Token: 0x04001E00 RID: 7680
		IPv6FragmentHeader,
		// Token: 0x04001E01 RID: 7681
		IPSecEncapsulatingSecurityPayload = 50,
		// Token: 0x04001E02 RID: 7682
		IPSecAuthenticationHeader,
		// Token: 0x04001E03 RID: 7683
		IcmpV6 = 58,
		// Token: 0x04001E04 RID: 7684
		IPv6NoNextHeader,
		// Token: 0x04001E05 RID: 7685
		IPv6DestinationOptions,
		// Token: 0x04001E06 RID: 7686
		ND = 77,
		// Token: 0x04001E07 RID: 7687
		Raw = 255,
		// Token: 0x04001E08 RID: 7688
		Unspecified = 0,
		// Token: 0x04001E09 RID: 7689
		Ipx = 1000,
		// Token: 0x04001E0A RID: 7690
		Spx = 1256,
		// Token: 0x04001E0B RID: 7691
		SpxII,
		// Token: 0x04001E0C RID: 7692
		Unknown = -1
	}
}
