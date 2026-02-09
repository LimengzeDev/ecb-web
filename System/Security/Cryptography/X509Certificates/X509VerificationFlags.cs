using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000471 RID: 1137
	[Flags]
	public enum X509VerificationFlags
	{
		// Token: 0x040025F3 RID: 9715
		NoFlag = 0,
		// Token: 0x040025F4 RID: 9716
		IgnoreNotTimeValid = 1,
		// Token: 0x040025F5 RID: 9717
		IgnoreCtlNotTimeValid = 2,
		// Token: 0x040025F6 RID: 9718
		IgnoreNotTimeNested = 4,
		// Token: 0x040025F7 RID: 9719
		IgnoreInvalidBasicConstraints = 8,
		// Token: 0x040025F8 RID: 9720
		AllowUnknownCertificateAuthority = 16,
		// Token: 0x040025F9 RID: 9721
		IgnoreWrongUsage = 32,
		// Token: 0x040025FA RID: 9722
		IgnoreInvalidName = 64,
		// Token: 0x040025FB RID: 9723
		IgnoreInvalidPolicy = 128,
		// Token: 0x040025FC RID: 9724
		IgnoreEndRevocationUnknown = 256,
		// Token: 0x040025FD RID: 9725
		IgnoreCtlSignerRevocationUnknown = 512,
		// Token: 0x040025FE RID: 9726
		IgnoreCertificateAuthorityRevocationUnknown = 1024,
		// Token: 0x040025FF RID: 9727
		IgnoreRootRevocationUnknown = 2048,
		// Token: 0x04002600 RID: 9728
		AllFlags = 4095
	}
}
