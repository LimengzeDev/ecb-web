using System;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000603 RID: 1539
	internal interface IMasterKeyProvider
	{
		// Token: 0x06004DA5 RID: 19877
		CryptographicKey GetEncryptionKey();

		// Token: 0x06004DA6 RID: 19878
		CryptographicKey GetValidationKey();
	}
}
