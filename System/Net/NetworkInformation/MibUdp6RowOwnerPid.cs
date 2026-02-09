using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002D3 RID: 723
	internal struct MibUdp6RowOwnerPid
	{
		// Token: 0x04001A11 RID: 6673
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		internal byte[] localAddr;

		// Token: 0x04001A12 RID: 6674
		internal uint localScopeId;

		// Token: 0x04001A13 RID: 6675
		internal byte localPort1;

		// Token: 0x04001A14 RID: 6676
		internal byte localPort2;

		// Token: 0x04001A15 RID: 6677
		internal byte ignoreLocalPort3;

		// Token: 0x04001A16 RID: 6678
		internal byte ignoreLocalPort4;

		// Token: 0x04001A17 RID: 6679
		internal uint owningPid;
	}
}
