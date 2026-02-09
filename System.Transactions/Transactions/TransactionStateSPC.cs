using System;

namespace System.Transactions
{
	// Token: 0x0200001F RID: 31
	internal class TransactionStateSPC : ActiveStates
	{
		// Token: 0x06000100 RID: 256 RVA: 0x0000A198 File Offset: 0x00009598
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			if (tx.durableEnlistment != null)
			{
				tx.durableEnlistment.State.ChangeStateCommitting(tx.durableEnlistment);
				return;
			}
			TransactionState._TransactionStateCommitted.EnterState(tx);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000A1D8 File Offset: 0x000095D8
		internal override void ChangeStateTransactionCommitted(InternalTransaction tx)
		{
			TransactionState._TransactionStateCommitted.EnterState(tx);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000A1F0 File Offset: 0x000095F0
		internal override void InDoubtFromEnlistment(InternalTransaction tx)
		{
			TransactionState._TransactionStateInDoubt.EnterState(tx);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000A208 File Offset: 0x00009608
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
