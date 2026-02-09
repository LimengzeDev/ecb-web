using System;

namespace System.Transactions
{
	// Token: 0x02000063 RID: 99
	internal interface IEnlistmentNotificationInternal
	{
		// Token: 0x0600031B RID: 795
		void Prepare(IPromotedEnlistment preparingEnlistment);

		// Token: 0x0600031C RID: 796
		void Commit(IPromotedEnlistment enlistment);

		// Token: 0x0600031D RID: 797
		void Rollback(IPromotedEnlistment enlistment);

		// Token: 0x0600031E RID: 798
		void InDoubt(IPromotedEnlistment enlistment);
	}
}
