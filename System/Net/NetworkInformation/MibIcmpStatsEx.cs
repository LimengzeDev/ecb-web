using System;
using System.Runtime.InteropServices;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002C9 RID: 713
	internal struct MibIcmpStatsEx
	{
		// Token: 0x040019DE RID: 6622
		internal uint dwMsgs;

		// Token: 0x040019DF RID: 6623
		internal uint dwErrors;

		// Token: 0x040019E0 RID: 6624
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
		internal uint[] rgdwTypeCount;
	}
}
