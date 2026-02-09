using System;

namespace System.Transactions
{
	// Token: 0x02000047 RID: 71
	internal class Phase1VolatileEnlistment : InternalEnlistment
	{
		// Token: 0x06000255 RID: 597 RVA: 0x0000E130 File Offset: 0x0000D530
		public Phase1VolatileEnlistment(Enlistment enlistment, InternalTransaction transaction, IEnlistmentNotification twoPhaseNotifications, ISinglePhaseNotification singlePhaseNotifications, Transaction atomicTransaction) : base(enlistment, transaction, twoPhaseNotifications, singlePhaseNotifications, atomicTransaction)
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000E14C File Offset: 0x0000D54C
		internal override void FinishEnlistment()
		{
			InternalTransaction transaction = this.transaction;
			transaction.phase1Volatiles.preparedVolatileEnlistments = transaction.phase1Volatiles.preparedVolatileEnlistments + 1;
			this.CheckComplete();
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000E174 File Offset: 0x0000D574
		internal override void CheckComplete()
		{
			if (this.transaction.phase1Volatiles.preparedVolatileEnlistments == this.transaction.phase1Volatiles.volatileEnlistmentCount + this.transaction.phase1Volatiles.dependentClones)
			{
				this.transaction.State.Phase1VolatilePrepareDone(this.transaction);
			}
		}
	}
}
