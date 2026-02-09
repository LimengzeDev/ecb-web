using System;

namespace System.Transactions.Oletx
{
	// Token: 0x020000B8 RID: 184
	internal enum ShimNotificationType
	{
		// Token: 0x04000261 RID: 609
		None,
		// Token: 0x04000262 RID: 610
		Phase0RequestNotify,
		// Token: 0x04000263 RID: 611
		VoteRequestNotify,
		// Token: 0x04000264 RID: 612
		PrepareRequestNotify,
		// Token: 0x04000265 RID: 613
		CommitRequestNotify,
		// Token: 0x04000266 RID: 614
		AbortRequestNotify,
		// Token: 0x04000267 RID: 615
		CommittedNotify,
		// Token: 0x04000268 RID: 616
		AbortedNotify,
		// Token: 0x04000269 RID: 617
		InDoubtNotify,
		// Token: 0x0400026A RID: 618
		EnlistmentTmDownNotify,
		// Token: 0x0400026B RID: 619
		ResourceManagerTmDownNotify
	}
}
