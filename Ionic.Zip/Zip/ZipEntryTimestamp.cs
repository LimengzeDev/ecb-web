using System;

namespace Ionic.Zip
{
	// Token: 0x02000032 RID: 50
	[Flags]
	public enum ZipEntryTimestamp
	{
		// Token: 0x04000124 RID: 292
		None = 0,
		// Token: 0x04000125 RID: 293
		DOS = 1,
		// Token: 0x04000126 RID: 294
		Windows = 2,
		// Token: 0x04000127 RID: 295
		Unix = 4,
		// Token: 0x04000128 RID: 296
		InfoZip1 = 8
	}
}
