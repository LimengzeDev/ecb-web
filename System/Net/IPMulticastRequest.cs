using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001D2 RID: 466
	internal struct IPMulticastRequest
	{
		// Token: 0x040014BB RID: 5307
		internal int MulticastAddress;

		// Token: 0x040014BC RID: 5308
		internal int InterfaceAddress;

		// Token: 0x040014BD RID: 5309
		internal static readonly int Size = Marshal.SizeOf(typeof(IPMulticastRequest));
	}
}
