using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000305 RID: 773
	[__DynamicallyInvokable]
	public abstract class TcpConnectionInformation
	{
		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001B57 RID: 6999
		[__DynamicallyInvokable]
		public abstract IPEndPoint LocalEndPoint { [__DynamicallyInvokable] get; }

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001B58 RID: 7000
		[__DynamicallyInvokable]
		public abstract IPEndPoint RemoteEndPoint { [__DynamicallyInvokable] get; }

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001B59 RID: 7001
		[__DynamicallyInvokable]
		public abstract TcpState State { [__DynamicallyInvokable] get; }

		// Token: 0x06001B5A RID: 7002 RVA: 0x00081C68 File Offset: 0x0007FE68
		[__DynamicallyInvokable]
		protected TcpConnectionInformation()
		{
		}
	}
}
