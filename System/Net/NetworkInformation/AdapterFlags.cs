using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002B5 RID: 693
	[Flags]
	internal enum AdapterFlags
	{
		// Token: 0x040018FF RID: 6399
		DnsEnabled = 1,
		// Token: 0x04001900 RID: 6400
		RegisterAdapterSuffix = 2,
		// Token: 0x04001901 RID: 6401
		DhcpEnabled = 4,
		// Token: 0x04001902 RID: 6402
		ReceiveOnly = 8,
		// Token: 0x04001903 RID: 6403
		NoMulticast = 16,
		// Token: 0x04001904 RID: 6404
		Ipv6OtherStatefulConfig = 32,
		// Token: 0x04001905 RID: 6405
		NetBiosOverTcp = 64,
		// Token: 0x04001906 RID: 6406
		IPv4Enabled = 128,
		// Token: 0x04001907 RID: 6407
		IPv6Enabled = 256,
		// Token: 0x04001908 RID: 6408
		IPv6ManagedAddressConfigurationSupported = 512
	}
}
