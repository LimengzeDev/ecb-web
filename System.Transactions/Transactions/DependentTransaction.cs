using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public sealed class DependentTransaction : Transaction
	{
		// Token: 0x0600004F RID: 79 RVA: 0x0000733C File Offset: 0x0000673C
		internal DependentTransaction(IsolationLevel isoLevel, InternalTransaction internalTransaction, bool blocking) : base(isoLevel, internalTransaction)
		{
			this.blocking = blocking;
			InternalTransaction internalTransaction2 = this.internalTransaction;
			lock (internalTransaction2)
			{
				if (blocking)
				{
					this.internalTransaction.State.CreateBlockingClone(this.internalTransaction);
				}
				else
				{
					this.internalTransaction.State.CreateAbortingClone(this.internalTransaction);
				}
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000073C4 File Offset: 0x000067C4
		public void Complete()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "DependentTransaction.Complete");
			}
			InternalTransaction internalTransaction = this.internalTransaction;
			lock (internalTransaction)
			{
				if (base.Disposed)
				{
					throw new ObjectDisposedException("Transaction");
				}
				if (this.complete)
				{
					throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), base.DistributedTxId);
				}
				this.complete = true;
				if (this.blocking)
				{
					this.internalTransaction.State.CompleteBlockingClone(this.internalTransaction);
				}
				else
				{
					this.internalTransaction.State.CompleteAbortingClone(this.internalTransaction);
				}
			}
			if (DiagnosticTrace.Information)
			{
				DependentCloneCompleteTraceRecord.Trace(SR.GetString("TraceSourceLtm"), base.TransactionTraceId);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "DependentTransaction.Complete");
			}
		}

		// Token: 0x04000044 RID: 68
		private bool blocking;
	}
}
