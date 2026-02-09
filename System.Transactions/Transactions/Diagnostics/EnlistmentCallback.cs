using System;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200008B RID: 139
	internal enum EnlistmentCallback
	{
		// Token: 0x040001C2 RID: 450
		Done,
		// Token: 0x040001C3 RID: 451
		Prepared,
		// Token: 0x040001C4 RID: 452
		ForceRollback,
		// Token: 0x040001C5 RID: 453
		Committed,
		// Token: 0x040001C6 RID: 454
		Aborted,
		// Token: 0x040001C7 RID: 455
		InDoubt
	}
}
