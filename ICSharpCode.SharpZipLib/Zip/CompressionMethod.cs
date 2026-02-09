using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x0200004E RID: 78
	public enum CompressionMethod
	{
		// Token: 0x04000213 RID: 531
		Stored,
		// Token: 0x04000214 RID: 532
		Deflated = 8,
		// Token: 0x04000215 RID: 533
		Deflate64,
		// Token: 0x04000216 RID: 534
		BZip2 = 11,
		// Token: 0x04000217 RID: 535
		WinZipAES = 99
	}
}
