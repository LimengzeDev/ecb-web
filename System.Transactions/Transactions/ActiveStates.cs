using System;

namespace System.Transactions
{
	// Token: 0x02000018 RID: 24
	internal abstract class ActiveStates : TransactionState
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00009584 File Offset: 0x00008984
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.Active;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00009594 File Offset: 0x00008994
		internal override void AddOutcomeRegistrant(InternalTransaction tx, TransactionCompletedEventHandler transactionCompletedDelegate)
		{
			tx.transactionCompletedDelegate = (TransactionCompletedEventHandler)Delegate.Combine(tx.transactionCompletedDelegate, transactionCompletedDelegate);
		}
	}
}
