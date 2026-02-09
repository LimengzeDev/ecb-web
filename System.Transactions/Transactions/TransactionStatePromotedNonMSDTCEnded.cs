using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x02000038 RID: 56
	internal abstract class TransactionStatePromotedNonMSDTCEnded : TransactionStateEnded
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x0000CDB0 File Offset: 0x0000C1B0
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			base.CommonEnterState(tx);
			if (!ThreadPool.QueueUserWorkItem(TransactionStatePromotedNonMSDTCEnded.SignalMethod, tx))
			{
				throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedFailureOfThreadPool"), null, (tx == null) ? Guid.Empty : tx.DistributedTxId);
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000CE04 File Offset: 0x0000C204
		internal override void AddOutcomeRegistrant(InternalTransaction tx, TransactionCompletedEventHandler transactionCompletedDelegate)
		{
			if (transactionCompletedDelegate != null)
			{
				TransactionEventArgs transactionEventArgs = new TransactionEventArgs();
				transactionEventArgs.transaction = tx.outcomeSource.InternalClone();
				transactionCompletedDelegate(transactionEventArgs.transaction, transactionEventArgs);
			}
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000CE38 File Offset: 0x0000C238
		internal override void EndCommit(InternalTransaction tx)
		{
			this.PromotedTransactionOutcome(tx);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000CE4C File Offset: 0x0000C24C
		internal override void CompleteBlockingClone(InternalTransaction tx)
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000CE5C File Offset: 0x0000C25C
		internal override void CompleteAbortingClone(InternalTransaction tx)
		{
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000CE6C File Offset: 0x0000C26C
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000CE94 File Offset: 0x0000C294
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000CEBC File Offset: 0x0000C2BC
		internal override Guid get_Identifier(InternalTransaction tx)
		{
			return tx.distributedTransactionIdentifierNonMSDTC;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000CED0 File Offset: 0x0000C2D0
		internal override void Promote(InternalTransaction tx)
		{
		}

		// Token: 0x060001F2 RID: 498
		protected abstract void PromotedTransactionOutcome(InternalTransaction tx);

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000CEE0 File Offset: 0x0000C2E0
		private static WaitCallback SignalMethod
		{
			get
			{
				if (TransactionStatePromotedNonMSDTCEnded.signalMethod == null)
				{
					object classSyncObject = TransactionState.ClassSyncObject;
					lock (classSyncObject)
					{
						if (TransactionStatePromotedNonMSDTCEnded.signalMethod == null)
						{
							TransactionStatePromotedNonMSDTCEnded.signalMethod = new WaitCallback(TransactionStatePromotedNonMSDTCEnded.SignalCallback);
						}
					}
				}
				return TransactionStatePromotedNonMSDTCEnded.signalMethod;
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000CF54 File Offset: 0x0000C354
		private static void SignalCallback(object state)
		{
			InternalTransaction internalTransaction = (InternalTransaction)state;
			InternalTransaction obj = internalTransaction;
			lock (obj)
			{
				internalTransaction.SignalAsyncCompletion();
			}
		}

		// Token: 0x04000093 RID: 147
		private static volatile WaitCallback signalMethod;
	}
}
