using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002CB RID: 715
	internal struct MibTcpRow
	{
		// Token: 0x040019E2 RID: 6626
		internal TcpState state;

		// Token: 0x040019E3 RID: 6627
		internal uint localAddr;

		// Token: 0x040019E4 RID: 6628
		internal byte localPort1;

		// Token: 0x040019E5 RID: 6629
		internal byte localPort2;

		// Token: 0x040019E6 RID: 6630
		internal byte ignoreLocalPort3;

		// Token: 0x040019E7 RID: 6631
		internal byte ignoreLocalPort4;

		// Token: 0x040019E8 RID: 6632
		internal uint remoteAddr;

		// Token: 0x040019E9 RID: 6633
		internal byte remotePort1;

		// Token: 0x040019EA RID: 6634
		internal byte remotePort2;

		// Token: 0x040019EB RID: 6635
		internal byte ignoreRemotePort3;

		// Token: 0x040019EC RID: 6636
		internal byte ignoreRemotePort4;
	}
}
