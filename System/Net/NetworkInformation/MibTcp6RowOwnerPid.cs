using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002CD RID: 717
	internal struct MibTcp6RowOwnerPid
	{
		// Token: 0x040019EE RID: 6638
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		internal byte[] localAddr;

		// Token: 0x040019EF RID: 6639
		internal uint localScopeId;

		// Token: 0x040019F0 RID: 6640
		internal byte localPort1;

		// Token: 0x040019F1 RID: 6641
		internal byte localPort2;

		// Token: 0x040019F2 RID: 6642
		internal byte ignoreLocalPort3;

		// Token: 0x040019F3 RID: 6643
		internal byte ignoreLocalPort4;

		// Token: 0x040019F4 RID: 6644
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		internal byte[] remoteAddr;

		// Token: 0x040019F5 RID: 6645
		internal uint remoteScopeId;

		// Token: 0x040019F6 RID: 6646
		internal byte remotePort1;

		// Token: 0x040019F7 RID: 6647
		internal byte remotePort2;

		// Token: 0x040019F8 RID: 6648
		internal byte ignoreRemotePort3;

		// Token: 0x040019F9 RID: 6649
		internal byte ignoreRemotePort4;

		// Token: 0x040019FA RID: 6650
		internal TcpState state;

		// Token: 0x040019FB RID: 6651
		internal uint owningPid;
	}
}
