using System;

namespace log4net.Core
{
	// Token: 0x0200006E RID: 110
	[Flags]
	public enum FixFlags
	{
		// Token: 0x040001A5 RID: 421
		[Obsolete("Replaced by composite Properties")]
		Mdc = 1,
		// Token: 0x040001A6 RID: 422
		Ndc = 2,
		// Token: 0x040001A7 RID: 423
		Message = 4,
		// Token: 0x040001A8 RID: 424
		ThreadName = 8,
		// Token: 0x040001A9 RID: 425
		LocationInfo = 16,
		// Token: 0x040001AA RID: 426
		UserName = 32,
		// Token: 0x040001AB RID: 427
		Domain = 64,
		// Token: 0x040001AC RID: 428
		Identity = 128,
		// Token: 0x040001AD RID: 429
		Exception = 256,
		// Token: 0x040001AE RID: 430
		Properties = 512,
		// Token: 0x040001AF RID: 431
		None = 0,
		// Token: 0x040001B0 RID: 432
		All = 268435455,
		// Token: 0x040001B1 RID: 433
		Partial = 844
	}
}
