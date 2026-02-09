using System;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000600 RID: 1536
	internal interface IDataProtectorFactory
	{
		// Token: 0x06004D9F RID: 19871
		DataProtector GetDataProtector(Purpose purpose);
	}
}
