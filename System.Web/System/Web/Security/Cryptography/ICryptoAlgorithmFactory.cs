using System;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000606 RID: 1542
	internal interface ICryptoAlgorithmFactory
	{
		// Token: 0x06004DAD RID: 19885
		SymmetricAlgorithm GetEncryptionAlgorithm();

		// Token: 0x06004DAE RID: 19886
		KeyedHashAlgorithm GetValidationAlgorithm();
	}
}
