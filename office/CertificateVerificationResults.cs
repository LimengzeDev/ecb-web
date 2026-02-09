using System;

namespace Microsoft.Office.Core
{
	// Token: 0x02000113 RID: 275
	public enum CertificateVerificationResults
	{
		// Token: 0x040006D7 RID: 1751
		certverresError,
		// Token: 0x040006D8 RID: 1752
		certverresVerifying,
		// Token: 0x040006D9 RID: 1753
		certverresUnverified,
		// Token: 0x040006DA RID: 1754
		certverresValid,
		// Token: 0x040006DB RID: 1755
		certverresInvalid,
		// Token: 0x040006DC RID: 1756
		certverresExpired,
		// Token: 0x040006DD RID: 1757
		certverresRevoked,
		// Token: 0x040006DE RID: 1758
		certverresUntrusted
	}
}
