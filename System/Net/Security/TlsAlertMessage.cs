using System;

namespace System.Net.Security
{
	// Token: 0x02000362 RID: 866
	internal enum TlsAlertMessage
	{
		// Token: 0x04001D3F RID: 7487
		CloseNotify,
		// Token: 0x04001D40 RID: 7488
		UnexpectedMessage = 10,
		// Token: 0x04001D41 RID: 7489
		BadRecordMac = 20,
		// Token: 0x04001D42 RID: 7490
		DecryptionFailed,
		// Token: 0x04001D43 RID: 7491
		RecordOverflow,
		// Token: 0x04001D44 RID: 7492
		DecompressionFail = 30,
		// Token: 0x04001D45 RID: 7493
		HandshakeFailure = 40,
		// Token: 0x04001D46 RID: 7494
		BadCertificate = 42,
		// Token: 0x04001D47 RID: 7495
		UnsupportedCert,
		// Token: 0x04001D48 RID: 7496
		CertificateRevoked,
		// Token: 0x04001D49 RID: 7497
		CertificateExpired,
		// Token: 0x04001D4A RID: 7498
		CertificateUnknown,
		// Token: 0x04001D4B RID: 7499
		IllegalParameter,
		// Token: 0x04001D4C RID: 7500
		UnknownCA,
		// Token: 0x04001D4D RID: 7501
		AccessDenied,
		// Token: 0x04001D4E RID: 7502
		DecodeError,
		// Token: 0x04001D4F RID: 7503
		DecryptError,
		// Token: 0x04001D50 RID: 7504
		ExportRestriction = 60,
		// Token: 0x04001D51 RID: 7505
		ProtocolVersion = 70,
		// Token: 0x04001D52 RID: 7506
		InsuffientSecurity,
		// Token: 0x04001D53 RID: 7507
		InternalError = 80,
		// Token: 0x04001D54 RID: 7508
		UserCanceled = 90,
		// Token: 0x04001D55 RID: 7509
		NoRenegotiation = 100,
		// Token: 0x04001D56 RID: 7510
		UnsupportedExt = 110
	}
}
