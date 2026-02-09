using System;

namespace System.Windows.Forms
{
	// Token: 0x02000351 RID: 849
	public enum SecurityIDType
	{
		// Token: 0x040020A5 RID: 8357
		User = 1,
		// Token: 0x040020A6 RID: 8358
		Group,
		// Token: 0x040020A7 RID: 8359
		Domain,
		// Token: 0x040020A8 RID: 8360
		Alias,
		// Token: 0x040020A9 RID: 8361
		WellKnownGroup,
		// Token: 0x040020AA RID: 8362
		DeletedAccount,
		// Token: 0x040020AB RID: 8363
		Invalid,
		// Token: 0x040020AC RID: 8364
		Unknown,
		// Token: 0x040020AD RID: 8365
		Computer
	}
}
