using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000460 RID: 1120
	[Flags]
	public enum X500DistinguishedNameFlags
	{
		// Token: 0x04002583 RID: 9603
		None = 0,
		// Token: 0x04002584 RID: 9604
		Reversed = 1,
		// Token: 0x04002585 RID: 9605
		UseSemicolons = 16,
		// Token: 0x04002586 RID: 9606
		DoNotUsePlusSign = 32,
		// Token: 0x04002587 RID: 9607
		DoNotUseQuotes = 64,
		// Token: 0x04002588 RID: 9608
		UseCommas = 128,
		// Token: 0x04002589 RID: 9609
		UseNewLines = 256,
		// Token: 0x0400258A RID: 9610
		UseUTF8Encoding = 4096,
		// Token: 0x0400258B RID: 9611
		UseT61Encoding = 8192,
		// Token: 0x0400258C RID: 9612
		ForceUTF8Encoding = 16384
	}
}
