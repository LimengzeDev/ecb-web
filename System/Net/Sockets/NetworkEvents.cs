using System;
using System.Runtime.InteropServices;

namespace System.Net.Sockets
{
	// Token: 0x02000369 RID: 873
	internal struct NetworkEvents
	{
		// Token: 0x04001D98 RID: 7576
		public AsyncEventBits Events;

		// Token: 0x04001D99 RID: 7577
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
		public int[] ErrorCodes;
	}
}
