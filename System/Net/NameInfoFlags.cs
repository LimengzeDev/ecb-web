using System;

namespace System.Net
{
	// Token: 0x020001D9 RID: 473
	[Flags]
	internal enum NameInfoFlags
	{
		// Token: 0x040014DB RID: 5339
		NI_NOFQDN = 1,
		// Token: 0x040014DC RID: 5340
		NI_NUMERICHOST = 2,
		// Token: 0x040014DD RID: 5341
		NI_NAMEREQD = 4,
		// Token: 0x040014DE RID: 5342
		NI_NUMERICSERV = 8,
		// Token: 0x040014DF RID: 5343
		NI_DGRAM = 16
	}
}
