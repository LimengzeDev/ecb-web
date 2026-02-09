using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002BE RID: 702
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct IpAdapterAddresses
	{
		// Token: 0x04001940 RID: 6464
		internal const int MAX_ADAPTER_ADDRESS_LENGTH = 8;

		// Token: 0x04001941 RID: 6465
		internal uint length;

		// Token: 0x04001942 RID: 6466
		internal uint index;

		// Token: 0x04001943 RID: 6467
		internal IntPtr next;

		// Token: 0x04001944 RID: 6468
		[MarshalAs(UnmanagedType.LPStr)]
		internal string AdapterName;

		// Token: 0x04001945 RID: 6469
		internal IntPtr firstUnicastAddress;

		// Token: 0x04001946 RID: 6470
		internal IntPtr firstAnycastAddress;

		// Token: 0x04001947 RID: 6471
		internal IntPtr firstMulticastAddress;

		// Token: 0x04001948 RID: 6472
		internal IntPtr firstDnsServerAddress;

		// Token: 0x04001949 RID: 6473
		internal string dnsSuffix;

		// Token: 0x0400194A RID: 6474
		internal string description;

		// Token: 0x0400194B RID: 6475
		internal string friendlyName;

		// Token: 0x0400194C RID: 6476
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		internal byte[] address;

		// Token: 0x0400194D RID: 6477
		internal uint addressLength;

		// Token: 0x0400194E RID: 6478
		internal AdapterFlags flags;

		// Token: 0x0400194F RID: 6479
		internal uint mtu;

		// Token: 0x04001950 RID: 6480
		internal NetworkInterfaceType type;

		// Token: 0x04001951 RID: 6481
		internal OperationalStatus operStatus;

		// Token: 0x04001952 RID: 6482
		internal uint ipv6Index;

		// Token: 0x04001953 RID: 6483
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		internal uint[] zoneIndices;

		// Token: 0x04001954 RID: 6484
		internal IntPtr firstPrefix;

		// Token: 0x04001955 RID: 6485
		internal ulong transmitLinkSpeed;

		// Token: 0x04001956 RID: 6486
		internal ulong receiveLinkSpeed;

		// Token: 0x04001957 RID: 6487
		internal IntPtr firstWinsServerAddress;

		// Token: 0x04001958 RID: 6488
		internal IntPtr firstGatewayAddress;

		// Token: 0x04001959 RID: 6489
		internal uint ipv4Metric;

		// Token: 0x0400195A RID: 6490
		internal uint ipv6Metric;

		// Token: 0x0400195B RID: 6491
		internal ulong luid;

		// Token: 0x0400195C RID: 6492
		internal IpSocketAddress dhcpv4Server;

		// Token: 0x0400195D RID: 6493
		internal uint compartmentId;

		// Token: 0x0400195E RID: 6494
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		internal byte[] networkGuid;

		// Token: 0x0400195F RID: 6495
		internal InterfaceConnectionType connectionType;

		// Token: 0x04001960 RID: 6496
		internal InterfaceTunnelType tunnelType;

		// Token: 0x04001961 RID: 6497
		internal IpSocketAddress dhcpv6Server;

		// Token: 0x04001962 RID: 6498
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 130)]
		internal byte[] dhcpv6ClientDuid;

		// Token: 0x04001963 RID: 6499
		internal uint dhcpv6ClientDuidLength;

		// Token: 0x04001964 RID: 6500
		internal uint dhcpV6Iaid;
	}
}
