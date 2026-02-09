using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001D6 RID: 470
	internal struct WSAData
	{
		// Token: 0x040014C6 RID: 5318
		internal short wVersion;

		// Token: 0x040014C7 RID: 5319
		internal short wHighVersion;

		// Token: 0x040014C8 RID: 5320
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 257)]
		internal string szDescription;

		// Token: 0x040014C9 RID: 5321
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
		internal string szSystemStatus;

		// Token: 0x040014CA RID: 5322
		internal short iMaxSockets;

		// Token: 0x040014CB RID: 5323
		internal short iMaxUdpDg;

		// Token: 0x040014CC RID: 5324
		internal IntPtr lpVendorInfo;
	}
}
