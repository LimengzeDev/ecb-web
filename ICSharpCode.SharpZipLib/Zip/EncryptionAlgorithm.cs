using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x0200004F RID: 79
	public enum EncryptionAlgorithm
	{
		// Token: 0x04000219 RID: 537
		None,
		// Token: 0x0400021A RID: 538
		PkzipClassic,
		// Token: 0x0400021B RID: 539
		Des = 26113,
		// Token: 0x0400021C RID: 540
		RC2,
		// Token: 0x0400021D RID: 541
		TripleDes168,
		// Token: 0x0400021E RID: 542
		TripleDes112 = 26121,
		// Token: 0x0400021F RID: 543
		Aes128 = 26126,
		// Token: 0x04000220 RID: 544
		Aes192,
		// Token: 0x04000221 RID: 545
		Aes256,
		// Token: 0x04000222 RID: 546
		RC2Corrected = 26370,
		// Token: 0x04000223 RID: 547
		Blowfish = 26400,
		// Token: 0x04000224 RID: 548
		Twofish,
		// Token: 0x04000225 RID: 549
		RC4 = 26625,
		// Token: 0x04000226 RID: 550
		Unknown = 65535
	}
}
