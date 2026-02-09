using System;

namespace System.Web.Configuration
{
	// Token: 0x02000714 RID: 1812
	public enum MachineKeyValidation
	{
		// Token: 0x04002E6E RID: 11886
		MD5,
		// Token: 0x04002E6F RID: 11887
		SHA1,
		// Token: 0x04002E70 RID: 11888
		TripleDES,
		// Token: 0x04002E71 RID: 11889
		AES,
		// Token: 0x04002E72 RID: 11890
		HMACSHA256,
		// Token: 0x04002E73 RID: 11891
		HMACSHA384,
		// Token: 0x04002E74 RID: 11892
		HMACSHA512,
		// Token: 0x04002E75 RID: 11893
		Custom
	}
}
