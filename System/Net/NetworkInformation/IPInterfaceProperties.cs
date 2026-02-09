using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002A4 RID: 676
	[__DynamicallyInvokable]
	public abstract class IPInterfaceProperties
	{
		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001932 RID: 6450
		[__DynamicallyInvokable]
		public abstract bool IsDnsEnabled { [__DynamicallyInvokable] get; }

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001933 RID: 6451
		[__DynamicallyInvokable]
		public abstract string DnsSuffix { [__DynamicallyInvokable] get; }

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001934 RID: 6452
		[__DynamicallyInvokable]
		public abstract bool IsDynamicDnsEnabled { [__DynamicallyInvokable] get; }

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001935 RID: 6453
		[__DynamicallyInvokable]
		public abstract UnicastIPAddressInformationCollection UnicastAddresses { [__DynamicallyInvokable] get; }

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001936 RID: 6454
		[__DynamicallyInvokable]
		public abstract MulticastIPAddressInformationCollection MulticastAddresses { [__DynamicallyInvokable] get; }

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001937 RID: 6455
		[__DynamicallyInvokable]
		public abstract IPAddressInformationCollection AnycastAddresses { [__DynamicallyInvokable] get; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001938 RID: 6456
		[__DynamicallyInvokable]
		public abstract IPAddressCollection DnsAddresses { [__DynamicallyInvokable] get; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001939 RID: 6457
		[__DynamicallyInvokable]
		public abstract GatewayIPAddressInformationCollection GatewayAddresses { [__DynamicallyInvokable] get; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x0600193A RID: 6458
		[__DynamicallyInvokable]
		public abstract IPAddressCollection DhcpServerAddresses { [__DynamicallyInvokable] get; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x0600193B RID: 6459
		[__DynamicallyInvokable]
		public abstract IPAddressCollection WinsServersAddresses { [__DynamicallyInvokable] get; }

		// Token: 0x0600193C RID: 6460
		[__DynamicallyInvokable]
		public abstract IPv4InterfaceProperties GetIPv4Properties();

		// Token: 0x0600193D RID: 6461
		[__DynamicallyInvokable]
		public abstract IPv6InterfaceProperties GetIPv6Properties();

		// Token: 0x0600193E RID: 6462 RVA: 0x0007D9E6 File Offset: 0x0007BBE6
		[__DynamicallyInvokable]
		protected IPInterfaceProperties()
		{
		}
	}
}
