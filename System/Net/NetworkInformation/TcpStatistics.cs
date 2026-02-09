using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000307 RID: 775
	[__DynamicallyInvokable]
	public abstract class TcpStatistics
	{
		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001B5B RID: 7003
		[__DynamicallyInvokable]
		public abstract long ConnectionsAccepted { [__DynamicallyInvokable] get; }

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001B5C RID: 7004
		[__DynamicallyInvokable]
		public abstract long ConnectionsInitiated { [__DynamicallyInvokable] get; }

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001B5D RID: 7005
		[__DynamicallyInvokable]
		public abstract long CumulativeConnections { [__DynamicallyInvokable] get; }

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001B5E RID: 7006
		[__DynamicallyInvokable]
		public abstract long CurrentConnections { [__DynamicallyInvokable] get; }

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001B5F RID: 7007
		[__DynamicallyInvokable]
		public abstract long ErrorsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001B60 RID: 7008
		[__DynamicallyInvokable]
		public abstract long FailedConnectionAttempts { [__DynamicallyInvokable] get; }

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001B61 RID: 7009
		[__DynamicallyInvokable]
		public abstract long MaximumConnections { [__DynamicallyInvokable] get; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001B62 RID: 7010
		[__DynamicallyInvokable]
		public abstract long MaximumTransmissionTimeout { [__DynamicallyInvokable] get; }

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001B63 RID: 7011
		[__DynamicallyInvokable]
		public abstract long MinimumTransmissionTimeout { [__DynamicallyInvokable] get; }

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001B64 RID: 7012
		[__DynamicallyInvokable]
		public abstract long ResetConnections { [__DynamicallyInvokable] get; }

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001B65 RID: 7013
		[__DynamicallyInvokable]
		public abstract long SegmentsReceived { [__DynamicallyInvokable] get; }

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001B66 RID: 7014
		[__DynamicallyInvokable]
		public abstract long SegmentsResent { [__DynamicallyInvokable] get; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001B67 RID: 7015
		[__DynamicallyInvokable]
		public abstract long SegmentsSent { [__DynamicallyInvokable] get; }

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001B68 RID: 7016
		[__DynamicallyInvokable]
		public abstract long ResetsSent { [__DynamicallyInvokable] get; }

		// Token: 0x06001B69 RID: 7017 RVA: 0x00081C70 File Offset: 0x0007FE70
		[__DynamicallyInvokable]
		protected TcpStatistics()
		{
		}
	}
}
