using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002B3 RID: 691
	[__DynamicallyInvokable]
	public abstract class IPv6InterfaceProperties
	{
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x060019A6 RID: 6566
		[__DynamicallyInvokable]
		public abstract int Index { [__DynamicallyInvokable] get; }

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x060019A7 RID: 6567
		[__DynamicallyInvokable]
		public abstract int Mtu { [__DynamicallyInvokable] get; }

		// Token: 0x060019A8 RID: 6568 RVA: 0x0007DD20 File Offset: 0x0007BF20
		[__DynamicallyInvokable]
		public virtual long GetScopeId(ScopeLevel scopeLevel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x0007DD27 File Offset: 0x0007BF27
		[__DynamicallyInvokable]
		protected IPv6InterfaceProperties()
		{
		}
	}
}
