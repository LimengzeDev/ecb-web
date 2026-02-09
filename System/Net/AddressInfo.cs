using System;
using System.Net.Sockets;

namespace System.Net
{
	// Token: 0x020001D7 RID: 471
	internal struct AddressInfo
	{
		// Token: 0x040014CD RID: 5325
		internal AddressInfoHints ai_flags;

		// Token: 0x040014CE RID: 5326
		internal AddressFamily ai_family;

		// Token: 0x040014CF RID: 5327
		internal SocketType ai_socktype;

		// Token: 0x040014D0 RID: 5328
		internal ProtocolFamily ai_protocol;

		// Token: 0x040014D1 RID: 5329
		internal int ai_addrlen;

		// Token: 0x040014D2 RID: 5330
		internal unsafe sbyte* ai_canonname;

		// Token: 0x040014D3 RID: 5331
		internal unsafe byte* ai_addr;

		// Token: 0x040014D4 RID: 5332
		internal unsafe AddressInfo* ai_next;
	}
}
