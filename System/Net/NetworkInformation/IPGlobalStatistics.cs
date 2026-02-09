using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002A2 RID: 674
	[__DynamicallyInvokable]
	public abstract class IPGlobalStatistics
	{
		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x0600191B RID: 6427
		[__DynamicallyInvokable]
		public abstract int DefaultTtl { [__DynamicallyInvokable] get; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x0600191C RID: 6428
		[__DynamicallyInvokable]
		public abstract bool ForwardingEnabled { [__DynamicallyInvokable] get; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x0600191D RID: 6429
		[__DynamicallyInvokable]
		public abstract int NumberOfInterfaces { [__DynamicallyInvokable] get; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x0600191E RID: 6430
		[__DynamicallyInvokable]
		public abstract int NumberOfIPAddresses { [__DynamicallyInvokable] get; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x0600191F RID: 6431
		[__DynamicallyInvokable]
		public abstract long OutputPacketRequests { [__DynamicallyInvokable] get; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001920 RID: 6432
		[__DynamicallyInvokable]
		public abstract long OutputPacketRoutingDiscards { [__DynamicallyInvokable] get; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06001921 RID: 6433
		[__DynamicallyInvokable]
		public abstract long OutputPacketsDiscarded { [__DynamicallyInvokable] get; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06001922 RID: 6434
		[__DynamicallyInvokable]
		public abstract long OutputPacketsWithNoRoute { [__DynamicallyInvokable] get; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001923 RID: 6435
		[__DynamicallyInvokable]
		public abstract long PacketFragmentFailures { [__DynamicallyInvokable] get; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001924 RID: 6436
		[__DynamicallyInvokable]
		public abstract long PacketReassembliesRequired { [__DynamicallyInvokable] get; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001925 RID: 6437
		[__DynamicallyInvokable]
		public abstract long PacketReassemblyFailures { [__DynamicallyInvokable] get; }

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001926 RID: 6438
		[__DynamicallyInvokable]
		public abstract long PacketReassemblyTimeout { [__DynamicallyInvokable] get; }

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001927 RID: 6439
		[__DynamicallyInvokable]
		public abstract long PacketsFragmented { [__DynamicallyInvokable] get; }

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001928 RID: 6440
		[__DynamicallyInvokable]
		public abstract long PacketsReassembled { [__DynamicallyInvokable] get; }

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001929 RID: 6441
		[__DynamicallyInvokable]
		public abstract long ReceivedPackets { [__DynamicallyInvokable] get; }

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600192A RID: 6442
		[__DynamicallyInvokable]
		public abstract long ReceivedPacketsDelivered { [__DynamicallyInvokable] get; }

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600192B RID: 6443
		[__DynamicallyInvokable]
		public abstract long ReceivedPacketsDiscarded { [__DynamicallyInvokable] get; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x0600192C RID: 6444
		[__DynamicallyInvokable]
		public abstract long ReceivedPacketsForwarded { [__DynamicallyInvokable] get; }

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x0600192D RID: 6445
		[__DynamicallyInvokable]
		public abstract long ReceivedPacketsWithAddressErrors { [__DynamicallyInvokable] get; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x0600192E RID: 6446
		[__DynamicallyInvokable]
		public abstract long ReceivedPacketsWithHeadersErrors { [__DynamicallyInvokable] get; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x0600192F RID: 6447
		[__DynamicallyInvokable]
		public abstract long ReceivedPacketsWithUnknownProtocol { [__DynamicallyInvokable] get; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001930 RID: 6448
		[__DynamicallyInvokable]
		public abstract int NumberOfRoutes { [__DynamicallyInvokable] get; }

		// Token: 0x06001931 RID: 6449 RVA: 0x0007D9DE File Offset: 0x0007BBDE
		[__DynamicallyInvokable]
		protected IPGlobalStatistics()
		{
		}
	}
}
