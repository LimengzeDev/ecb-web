using System;

namespace System.Transactions
{
	// Token: 0x0200003D RID: 61
	internal class TransactionStateDelegatedSubordinate : TransactionStateDelegatedBase
	{
		// Token: 0x06000213 RID: 531 RVA: 0x0000D634 File Offset: 0x0000CA34
		internal override bool PromoteDurable(InternalTransaction tx)
		{
			return true;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000D644 File Offset: 0x0000CA44
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			tx.PromotedTransaction.Rollback();
			TransactionState._TransactionStatePromotedAborted.EnterState(tx);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000D678 File Offset: 0x0000CA78
		internal override void ChangeStatePromotedPhase0(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedPhase0.EnterState(tx);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000D690 File Offset: 0x0000CA90
		internal override void ChangeStatePromotedPhase1(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedPhase1.EnterState(tx);
		}
	}
}
