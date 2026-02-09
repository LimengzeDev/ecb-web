using System;

namespace System.Transactions
{
	// Token: 0x02000065 RID: 101
	public interface IPromotableSinglePhaseNotification : ITransactionPromoter
	{
		// Token: 0x06000323 RID: 803
		void Initialize();

		// Token: 0x06000324 RID: 804
		void SinglePhaseCommit(SinglePhaseEnlistment singlePhaseEnlistment);

		// Token: 0x06000325 RID: 805
		void Rollback(SinglePhaseEnlistment singlePhaseEnlistment);
	}
}
