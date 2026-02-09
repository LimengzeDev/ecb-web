using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200047D RID: 1149
	[Flags]
	public enum OpenFlags
	{
		// Token: 0x0400262A RID: 9770
		ReadOnly = 0,
		// Token: 0x0400262B RID: 9771
		ReadWrite = 1,
		// Token: 0x0400262C RID: 9772
		MaxAllowed = 2,
		// Token: 0x0400262D RID: 9773
		OpenExistingOnly = 4,
		// Token: 0x0400262E RID: 9774
		IncludeArchived = 8
	}
}
