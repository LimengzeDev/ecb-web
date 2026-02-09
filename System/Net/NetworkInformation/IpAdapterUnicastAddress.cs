using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002BD RID: 701
	internal struct IpAdapterUnicastAddress
	{
		// Token: 0x04001935 RID: 6453
		internal uint length;

		// Token: 0x04001936 RID: 6454
		internal AdapterAddressFlags flags;

		// Token: 0x04001937 RID: 6455
		internal IntPtr next;

		// Token: 0x04001938 RID: 6456
		internal IpSocketAddress address;

		// Token: 0x04001939 RID: 6457
		internal PrefixOrigin prefixOrigin;

		// Token: 0x0400193A RID: 6458
		internal SuffixOrigin suffixOrigin;

		// Token: 0x0400193B RID: 6459
		internal DuplicateAddressDetectionState dadState;

		// Token: 0x0400193C RID: 6460
		internal uint validLifetime;

		// Token: 0x0400193D RID: 6461
		internal uint preferredLifetime;

		// Token: 0x0400193E RID: 6462
		internal uint leaseLifetime;

		// Token: 0x0400193F RID: 6463
		internal byte prefixLength;
	}
}
