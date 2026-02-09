using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000308 RID: 776
	[__DynamicallyInvokable]
	public abstract class UdpStatistics
	{
		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001B6A RID: 7018
		[__DynamicallyInvokable]
		public abstract long DatagramsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001B6B RID: 7019
		[__DynamicallyInvokable]
		public abstract long DatagramsSent { [__DynamicallyInvokable] get; }

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001B6C RID: 7020
		[__DynamicallyInvokable]
		public abstract long IncomingDatagramsDiscarded { [__DynamicallyInvokable] get; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001B6D RID: 7021
		[__DynamicallyInvokable]
		public abstract long IncomingDatagramsWithErrors { [__DynamicallyInvokable] get; }

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001B6E RID: 7022
		[__DynamicallyInvokable]
		public abstract int UdpListeners { [__DynamicallyInvokable] get; }

		// Token: 0x06001B6F RID: 7023 RVA: 0x00081C78 File Offset: 0x0007FE78
		[__DynamicallyInvokable]
		protected UdpStatistics()
		{
		}
	}
}
