using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002A5 RID: 677
	[__DynamicallyInvokable]
	public abstract class IPInterfaceStatistics
	{
		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x0600193F RID: 6463
		[__DynamicallyInvokable]
		public abstract long BytesReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001940 RID: 6464
		[__DynamicallyInvokable]
		public abstract long BytesSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001941 RID: 6465
		[__DynamicallyInvokable]
		public abstract long IncomingPacketsDiscarded { [__DynamicallyInvokable] get; }

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001942 RID: 6466
		[__DynamicallyInvokable]
		public abstract long IncomingPacketsWithErrors { [__DynamicallyInvokable] get; }

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001943 RID: 6467
		[__DynamicallyInvokable]
		public abstract long IncomingUnknownProtocolPackets { [__DynamicallyInvokable] get; }

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001944 RID: 6468
		[__DynamicallyInvokable]
		public abstract long NonUnicastPacketsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001945 RID: 6469
		[__DynamicallyInvokable]
		public abstract long NonUnicastPacketsSent { [__DynamicallyInvokable] get; }

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001946 RID: 6470
		[__DynamicallyInvokable]
		public abstract long OutgoingPacketsDiscarded { [__DynamicallyInvokable] get; }

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001947 RID: 6471
		[__DynamicallyInvokable]
		public abstract long OutgoingPacketsWithErrors { [__DynamicallyInvokable] get; }

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001948 RID: 6472
		[__DynamicallyInvokable]
		public abstract long OutputQueueLength { [__DynamicallyInvokable] get; }

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001949 RID: 6473
		[__DynamicallyInvokable]
		public abstract long UnicastPacketsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x0600194A RID: 6474
		[__DynamicallyInvokable]
		public abstract long UnicastPacketsSent { [__DynamicallyInvokable] get; }

		// Token: 0x0600194B RID: 6475 RVA: 0x0007D9EE File Offset: 0x0007BBEE
		[__DynamicallyInvokable]
		protected IPInterfaceStatistics()
		{
		}
	}
}
