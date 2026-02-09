using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200029F RID: 671
	[__DynamicallyInvokable]
	public abstract class IPAddressInformation
	{
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060018F4 RID: 6388
		[__DynamicallyInvokable]
		public abstract IPAddress Address { [__DynamicallyInvokable] get; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060018F5 RID: 6389
		[__DynamicallyInvokable]
		public abstract bool IsDnsEligible { [__DynamicallyInvokable] get; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060018F6 RID: 6390
		[__DynamicallyInvokable]
		public abstract bool IsTransient { [__DynamicallyInvokable] get; }

		// Token: 0x060018F7 RID: 6391 RVA: 0x0007D8D5 File Offset: 0x0007BAD5
		[__DynamicallyInvokable]
		protected IPAddressInformation()
		{
		}
	}
}
