using System;

namespace System.Transactions
{
	// Token: 0x02000033 RID: 51
	internal class TransactionStateDelegated : TransactionStateDelegatedBase
	{
		// Token: 0x060001AB RID: 427 RVA: 0x0000C368 File Offset: 0x0000B768
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			tx.asyncCommit = asyncCommit;
			tx.asyncCallback = asyncCallback;
			tx.asyncState = asyncState;
			TransactionState._TransactionStateDelegatedCommitting.EnterState(tx);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000C398 File Offset: 0x0000B798
		internal override bool PromoteDurable(InternalTransaction tx)
		{
			tx.durableEnlistment.State.ChangeStateDelegated(tx.durableEnlistment);
			return true;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000C3BC File Offset: 0x0000B7BC
		internal override void RestartCommitIfNeeded(InternalTransaction tx)
		{
			TransactionState._TransactionStateDelegatedP0Wave.EnterState(tx);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000C3D4 File Offset: 0x0000B7D4
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			TransactionState._TransactionStateDelegatedAborting.EnterState(tx);
		}
	}
}
