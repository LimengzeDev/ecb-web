using System;

namespace System.Net
{
	// Token: 0x0200015D RID: 349
	[Flags]
	public enum SecurityProtocolType
	{
		// Token: 0x0400113A RID: 4410
		SystemDefault = 0,
		// Token: 0x0400113B RID: 4411
		Ssl3 = 48,
		// Token: 0x0400113C RID: 4412
		Tls = 192,
		// Token: 0x0400113D RID: 4413
		Tls11 = 768,
		// Token: 0x0400113E RID: 4414
		Tls12 = 3072,
		// Token: 0x0400113F RID: 4415
		Tls13 = 12288
	}
}
