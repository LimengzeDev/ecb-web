using System;

namespace System.Transactions
{
	// Token: 0x02000069 RID: 105
	internal interface ISinglePhaseNotificationInternal : IEnlistmentNotificationInternal
	{
		// Token: 0x06000329 RID: 809
		void SinglePhaseCommit(IPromotedEnlistment singlePhaseEnlistment);
	}
}
