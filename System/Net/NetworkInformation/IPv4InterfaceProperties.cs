using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002B2 RID: 690
	[__DynamicallyInvokable]
	public abstract class IPv4InterfaceProperties
	{
		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x0600199E RID: 6558
		[__DynamicallyInvokable]
		public abstract bool UsesWins { [__DynamicallyInvokable] get; }

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x0600199F RID: 6559
		[__DynamicallyInvokable]
		public abstract bool IsDhcpEnabled { [__DynamicallyInvokable] get; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060019A0 RID: 6560
		[__DynamicallyInvokable]
		public abstract bool IsAutomaticPrivateAddressingActive { [__DynamicallyInvokable] get; }

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060019A1 RID: 6561
		[__DynamicallyInvokable]
		public abstract bool IsAutomaticPrivateAddressingEnabled { [__DynamicallyInvokable] get; }

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060019A2 RID: 6562
		[__DynamicallyInvokable]
		public abstract int Index { [__DynamicallyInvokable] get; }

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060019A3 RID: 6563
		[__DynamicallyInvokable]
		public abstract bool IsForwardingEnabled { [__DynamicallyInvokable] get; }

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060019A4 RID: 6564
		[__DynamicallyInvokable]
		public abstract int Mtu { [__DynamicallyInvokable] get; }

		// Token: 0x060019A5 RID: 6565 RVA: 0x0007DD18 File Offset: 0x0007BF18
		[__DynamicallyInvokable]
		protected IPv4InterfaceProperties()
		{
		}
	}
}
