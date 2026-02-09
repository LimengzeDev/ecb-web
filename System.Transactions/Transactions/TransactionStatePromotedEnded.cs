using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x0200002E RID: 46
	internal abstract class TransactionStatePromotedEnded : TransactionStateEnded
	{
		// Token: 0x06000175 RID: 373 RVA: 0x0000B9F4 File Offset: 0x0000ADF4
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			base.CommonEnterState(tx);
			if (!ThreadPool.QueueUserWorkItem(TransactionStatePromotedEnded.SignalMethod, tx))
			{
				throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedFailureOfThreadPool"), null, (tx == null) ? Guid.Empty : tx.DistributedTxId);
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000BA48 File Offset: 0x0000AE48
		internal override void AddOutcomeRegistrant(InternalTransaction tx, TransactionCompletedEventHandler transactionCompletedDelegate)
		{
			if (transactionCompletedDelegate != null)
			{
				TransactionEventArgs transactionEventArgs = new TransactionEventArgs();
				transactionEventArgs.transaction = tx.outcomeSource.InternalClone();
				transactionCompletedDelegate(transactionEventArgs.transaction, transactionEventArgs);
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000BA7C File Offset: 0x0000AE7C
		internal override void EndCommit(InternalTransaction tx)
		{
			this.PromotedTransactionOutcome(tx);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000BA90 File Offset: 0x0000AE90
		internal override void CompleteBlockingClone(InternalTransaction tx)
		{
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000BAA0 File Offset: 0x0000AEA0
		internal override void CompleteAbortingClone(InternalTransaction tx)
		{
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000BAB0 File Offset: 0x0000AEB0
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000BAD8 File Offset: 0x0000AED8
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000BB00 File Offset: 0x0000AF00
		internal override Guid get_Identifier(InternalTransaction tx)
		{
			return tx.PromotedTransaction.Identifier;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000BB18 File Offset: 0x0000AF18
		internal override void Promote(InternalTransaction tx)
		{
		}

		// Token: 0x0600017E RID: 382
		protected abstract void PromotedTransactionOutcome(InternalTransaction tx);

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000BB28 File Offset: 0x0000AF28
		private static WaitCallback SignalMethod
		{
			get
			{
				if (TransactionStatePromotedEnded.signalMethod == null)
				{
					object classSyncObject = TransactionState.ClassSyncObject;
					lock (classSyncObject)
					{
						if (TransactionStatePromotedEnded.signalMethod == null)
						{
							TransactionStatePromotedEnded.signalMethod = new WaitCallback(TransactionStatePromotedEnded.SignalCallback);
						}
					}
				}
				return TransactionStatePromotedEnded.signalMethod;
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000BB9C File Offset: 0x0000AF9C
		private static void SignalCallback(object state)
		{
			InternalTransaction internalTransaction = (InternalTransaction)state;
			InternalTransaction obj = internalTransaction;
			lock (obj)
			{
				internalTransaction.SignalAsyncCompletion();
				TransactionManager.TransactionTable.Remove(internalTransaction);
			}
		}

		// Token: 0x04000092 RID: 146
		private static volatile WaitCallback signalMethod;
	}
}
