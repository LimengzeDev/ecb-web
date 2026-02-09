using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002B9 RID: 697
	internal struct IpAddrString
	{
		// Token: 0x0400191F RID: 6431
		internal IntPtr Next;

		// Token: 0x04001920 RID: 6432
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
		internal string IpAddress;

		// Token: 0x04001921 RID: 6433
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
		internal string IpMask;

		// Token: 0x04001922 RID: 6434
		internal uint Context;
	}
}
