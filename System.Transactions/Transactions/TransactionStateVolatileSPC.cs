using System;

namespace System.Transactions
{
	// Token: 0x0200001E RID: 30
	internal class TransactionStateVolatileSPC : ActiveStates
	{
		// Token: 0x060000FB RID: 251 RVA: 0x0000A0F4 File Offset: 0x000094F4
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			tx.phase1Volatiles.volatileEnlistments[0].twoPhaseState.ChangeStateSinglePhaseCommit(tx.phase1Volatiles.volatileEnlistments[0]);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000A12C File Offset: 0x0000952C
		internal override void ChangeStateTransactionCommitted(InternalTransaction tx)
		{
			TransactionState._TransactionStateCommitted.EnterState(tx);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000A144 File Offset: 0x00009544
		internal override void InDoubtFromEnlistment(InternalTransaction tx)
		{
			TransactionState._TransactionStateInDoubt.EnterState(tx);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000A15C File Offset: 0x0000955C
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			TransactionState._TransactionStateAborted.EnterState(tx);
		}
	}
}
