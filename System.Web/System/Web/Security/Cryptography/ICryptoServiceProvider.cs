using System;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000602 RID: 1538
	internal interface ICryptoServiceProvider
	{
		// Token: 0x06004DA4 RID: 19876
		ICryptoService GetCryptoService(Purpose purpose, CryptoServiceOptions options = CryptoServiceOptions.None);
	}
}
