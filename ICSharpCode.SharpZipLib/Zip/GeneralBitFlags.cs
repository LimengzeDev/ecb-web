using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000050 RID: 80
	[Flags]
	public enum GeneralBitFlags
	{
		// Token: 0x04000228 RID: 552
		Encrypted = 1,
		// Token: 0x04000229 RID: 553
		Method = 6,
		// Token: 0x0400022A RID: 554
		Descriptor = 8,
		// Token: 0x0400022B RID: 555
		ReservedPKware4 = 16,
		// Token: 0x0400022C RID: 556
		Patched = 32,
		// Token: 0x0400022D RID: 557
		StrongEncryption = 64,
		// Token: 0x0400022E RID: 558
		Unused7 = 128,
		// Token: 0x0400022F RID: 559
		Unused8 = 256,
		// Token: 0x04000230 RID: 560
		Unused9 = 512,
		// Token: 0x04000231 RID: 561
		Unused10 = 1024,
		// Token: 0x04000232 RID: 562
		UnicodeText = 2048,
		// Token: 0x04000233 RID: 563
		EnhancedCompress = 4096,
		// Token: 0x04000234 RID: 564
		HeaderMasked = 8192,
		// Token: 0x04000235 RID: 565
		ReservedPkware14 = 16384,
		// Token: 0x04000236 RID: 566
		ReservedPkware15 = 32768
	}
}
