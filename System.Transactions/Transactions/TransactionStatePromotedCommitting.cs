using System;
using System.Transactions.Oletx;

namespace System.Transactions
{
	// Token: 0x02000028 RID: 40
	internal class TransactionStatePromotedCommitting : TransactionStatePromotedBase
	{
		// Token: 0x06000151 RID: 337 RVA: 0x0000B3F4 File Offset: 0x0000A7F4
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			OletxCommittableTransaction oletxCommittableTransaction = (OletxCommittableTransaction)tx.PromotedTransaction;
			oletxCommittableTransaction.BeginCommit(tx);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000B41C File Offset: 0x0000A81C
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000B444 File Offset: 0x0000A844
		internal override void ChangeStatePromotedPhase0(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedPhase0.EnterState(tx);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000B45C File Offset: 0x0000A85C
		internal override void ChangeStatePromotedPhase1(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedPhase1.EnterState(tx);
		}
	}
}
