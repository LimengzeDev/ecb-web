using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002AA RID: 682
	[__DynamicallyInvokable]
	public abstract class UnicastIPAddressInformation : IPAddressInformation
	{
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001959 RID: 6489
		[__DynamicallyInvokable]
		public abstract long AddressPreferredLifetime { [__DynamicallyInvokable] get; }

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x0600195A RID: 6490
		[__DynamicallyInvokable]
		public abstract long AddressValidLifetime { [__DynamicallyInvokable] get; }

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x0600195B RID: 6491
		[__DynamicallyInvokable]
		public abstract long DhcpLeaseLifetime { [__DynamicallyInvokable] get; }

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x0600195C RID: 6492
		[__DynamicallyInvokable]
		public abstract DuplicateAddressDetectionState DuplicateAddressDetectionState { [__DynamicallyInvokable] get; }

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x0600195D RID: 6493
		[__DynamicallyInvokable]
		public abstract PrefixOrigin PrefixOrigin { [__DynamicallyInvokable] get; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x0600195E RID: 6494
		[__DynamicallyInvokable]
		public abstract SuffixOrigin SuffixOrigin { [__DynamicallyInvokable] get; }

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x0600195F RID: 6495
		[__DynamicallyInvokable]
		public abstract IPAddress IPv4Mask { [__DynamicallyInvokable] get; }

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001960 RID: 6496 RVA: 0x0007D9FE File Offset: 0x0007BBFE
		[__DynamicallyInvokable]
		public virtual int PrefixLength
		{
			[__DynamicallyInvokable]
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x0007DA05 File Offset: 0x0007BC05
		[__DynamicallyInvokable]
		protected UnicastIPAddressInformation()
		{
		}
	}
}
