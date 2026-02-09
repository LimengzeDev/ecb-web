using System;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000607 RID: 1543
	internal interface ICryptoService
	{
		// Token: 0x06004DAF RID: 19887
		byte[] Protect(byte[] clearData);

		// Token: 0x06004DB0 RID: 19888
		byte[] Unprotect(byte[] protectedData);
	}
}
