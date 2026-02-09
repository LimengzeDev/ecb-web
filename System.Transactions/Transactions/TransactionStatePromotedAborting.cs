using System;

namespace System.Transactions
{
	// Token: 0x0200002B RID: 43
	internal abstract class TransactionStatePromotedAborting : TransactionStatePromotedBase
	{
		// Token: 0x06000166 RID: 358 RVA: 0x0000B7F0 File Offset: 0x0000ABF0
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000B804 File Offset: 0x0000AC04
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.Aborted;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000B814 File Offset: 0x0000AC14
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000B83C File Offset: 0x0000AC3C
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000B864 File Offset: 0x0000AC64
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000B88C File Offset: 0x0000AC8C
		internal override void ChangeStatePromotedAborted(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedAborted.EnterState(tx);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000B8A4 File Offset: 0x0000ACA4
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000B8B4 File Offset: 0x0000ACB4
		internal override void RestartCommitIfNeeded(InternalTransaction tx)
		{
		}
	}
}
