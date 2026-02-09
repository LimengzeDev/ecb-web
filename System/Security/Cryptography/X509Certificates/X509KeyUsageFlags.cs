using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000474 RID: 1140
	[Flags]
	public enum X509KeyUsageFlags
	{
		// Token: 0x0400260B RID: 9739
		None = 0,
		// Token: 0x0400260C RID: 9740
		EncipherOnly = 1,
		// Token: 0x0400260D RID: 9741
		CrlSign = 2,
		// Token: 0x0400260E RID: 9742
		KeyCertSign = 4,
		// Token: 0x0400260F RID: 9743
		KeyAgreement = 8,
		// Token: 0x04002610 RID: 9744
		DataEncipherment = 16,
		// Token: 0x04002611 RID: 9745
		KeyEncipherment = 32,
		// Token: 0x04002612 RID: 9746
		NonRepudiation = 64,
		// Token: 0x04002613 RID: 9747
		DigitalSignature = 128,
		// Token: 0x04002614 RID: 9748
		DecipherOnly = 32768
	}
}
