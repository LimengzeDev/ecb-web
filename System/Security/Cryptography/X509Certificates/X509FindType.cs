using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000466 RID: 1126
	public enum X509FindType
	{
		// Token: 0x040025AE RID: 9646
		FindByThumbprint,
		// Token: 0x040025AF RID: 9647
		FindBySubjectName,
		// Token: 0x040025B0 RID: 9648
		FindBySubjectDistinguishedName,
		// Token: 0x040025B1 RID: 9649
		FindByIssuerName,
		// Token: 0x040025B2 RID: 9650
		FindByIssuerDistinguishedName,
		// Token: 0x040025B3 RID: 9651
		FindBySerialNumber,
		// Token: 0x040025B4 RID: 9652
		FindByTimeValid,
		// Token: 0x040025B5 RID: 9653
		FindByTimeNotYetValid,
		// Token: 0x040025B6 RID: 9654
		FindByTimeExpired,
		// Token: 0x040025B7 RID: 9655
		FindByTemplateName,
		// Token: 0x040025B8 RID: 9656
		FindByApplicationPolicy,
		// Token: 0x040025B9 RID: 9657
		FindByCertificatePolicy,
		// Token: 0x040025BA RID: 9658
		FindByExtension,
		// Token: 0x040025BB RID: 9659
		FindByKeyUsage,
		// Token: 0x040025BC RID: 9660
		FindBySubjectKeyIdentifier
	}
}
