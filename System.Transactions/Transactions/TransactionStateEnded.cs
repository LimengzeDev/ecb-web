using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x02000020 RID: 32
	internal abstract class TransactionStateEnded : TransactionState
	{
		// Token: 0x06000105 RID: 261 RVA: 0x0000A244 File Offset: 0x00009644
		internal override void EnterState(InternalTransaction tx)
		{
			if (tx.needPulse)
			{
				Monitor.Pulse(tx);
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000A260 File Offset: 0x00009660
		internal override void AddOutcomeRegistrant(InternalTransaction tx, TransactionCompletedEventHandler transactionCompletedDelegate)
		{
			if (transactionCompletedDelegate != null)
			{
				TransactionEventArgs transactionEventArgs = new TransactionEventArgs();
				transactionEventArgs.transaction = tx.outcomeSource.InternalClone();
				transactionCompletedDelegate(transactionEventArgs.transaction, transactionEventArgs);
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000A294 File Offset: 0x00009694
		internal override bool IsCompleted(InternalTransaction tx)
		{
			return true;
		}
	}
}
