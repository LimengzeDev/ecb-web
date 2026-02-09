using System;
using System.Collections;

namespace System.Transactions.Oletx
{
	// Token: 0x020000D4 RID: 212
	internal abstract class OletxVolatileEnlistmentContainer
	{
		// Token: 0x060005DE RID: 1502
		internal abstract void DecrementOutstandingNotifications(bool voteYes);

		// Token: 0x060005DF RID: 1503
		internal abstract void AddDependentClone();

		// Token: 0x060005E0 RID: 1504
		internal abstract void DependentCloneCompleted();

		// Token: 0x060005E1 RID: 1505
		internal abstract void RollbackFromTransaction();

		// Token: 0x060005E2 RID: 1506
		internal abstract void OutcomeFromTransaction(TransactionStatus outcome);

		// Token: 0x060005E3 RID: 1507
		internal abstract void Committed();

		// Token: 0x060005E4 RID: 1508
		internal abstract void Aborted();

		// Token: 0x060005E5 RID: 1509
		internal abstract void InDoubt();

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0001E960 File Offset: 0x0001DD60
		internal Guid TransactionIdentifier
		{
			get
			{
				return this.realOletxTransaction.Identifier;
			}
		}

		// Token: 0x0400030C RID: 780
		protected RealOletxTransaction realOletxTransaction;

		// Token: 0x0400030D RID: 781
		protected ArrayList enlistmentList;

		// Token: 0x0400030E RID: 782
		protected int phase;

		// Token: 0x0400030F RID: 783
		protected int outstandingNotifications;

		// Token: 0x04000310 RID: 784
		protected bool collectedVoteYes;

		// Token: 0x04000311 RID: 785
		protected int incompleteDependentClones;

		// Token: 0x04000312 RID: 786
		protected bool alreadyVoted;
	}
}
