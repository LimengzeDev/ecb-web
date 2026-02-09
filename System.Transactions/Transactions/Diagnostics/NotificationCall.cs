using System;

namespace System.Transactions.Diagnostics
{
	// Token: 0x0200008A RID: 138
	internal enum NotificationCall
	{
		// Token: 0x040001BB RID: 443
		Prepare,
		// Token: 0x040001BC RID: 444
		Commit,
		// Token: 0x040001BD RID: 445
		Rollback,
		// Token: 0x040001BE RID: 446
		InDoubt,
		// Token: 0x040001BF RID: 447
		SinglePhaseCommit,
		// Token: 0x040001C0 RID: 448
		Promote
	}
}
