using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000469 RID: 1129
	[Flags]
	public enum X509ChainStatusFlags
	{
		// Token: 0x040025C0 RID: 9664
		NoError = 0,
		// Token: 0x040025C1 RID: 9665
		NotTimeValid = 1,
		// Token: 0x040025C2 RID: 9666
		NotTimeNested = 2,
		// Token: 0x040025C3 RID: 9667
		Revoked = 4,
		// Token: 0x040025C4 RID: 9668
		NotSignatureValid = 8,
		// Token: 0x040025C5 RID: 9669
		NotValidForUsage = 16,
		// Token: 0x040025C6 RID: 9670
		UntrustedRoot = 32,
		// Token: 0x040025C7 RID: 9671
		RevocationStatusUnknown = 64,
		// Token: 0x040025C8 RID: 9672
		Cyclic = 128,
		// Token: 0x040025C9 RID: 9673
		InvalidExtension = 256,
		// Token: 0x040025CA RID: 9674
		InvalidPolicyConstraints = 512,
		// Token: 0x040025CB RID: 9675
		InvalidBasicConstraints = 1024,
		// Token: 0x040025CC RID: 9676
		InvalidNameConstraints = 2048,
		// Token: 0x040025CD RID: 9677
		HasNotSupportedNameConstraint = 4096,
		// Token: 0x040025CE RID: 9678
		HasNotDefinedNameConstraint = 8192,
		// Token: 0x040025CF RID: 9679
		HasNotPermittedNameConstraint = 16384,
		// Token: 0x040025D0 RID: 9680
		HasExcludedNameConstraint = 32768,
		// Token: 0x040025D1 RID: 9681
		PartialChain = 65536,
		// Token: 0x040025D2 RID: 9682
		CtlNotTimeValid = 131072,
		// Token: 0x040025D3 RID: 9683
		CtlNotSignatureValid = 262144,
		// Token: 0x040025D4 RID: 9684
		CtlNotValidForUsage = 524288,
		// Token: 0x040025D5 RID: 9685
		OfflineRevocation = 16777216,
		// Token: 0x040025D6 RID: 9686
		NoIssuanceChainPolicy = 33554432,
		// Token: 0x040025D7 RID: 9687
		ExplicitDistrust = 67108864,
		// Token: 0x040025D8 RID: 9688
		HasNotSupportedCriticalExtension = 134217728,
		// Token: 0x040025D9 RID: 9689
		HasWeakSignature = 1048576
	}
}
