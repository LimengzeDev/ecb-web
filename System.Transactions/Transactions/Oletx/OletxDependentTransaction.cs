using System;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000CA RID: 202
	[Serializable]
	internal class OletxDependentTransaction : OletxTransaction
	{
		// Token: 0x0600055A RID: 1370 RVA: 0x000197DC File Offset: 0x00018BDC
		internal OletxDependentTransaction(RealOletxTransaction realTransaction, bool delayCommit) : base(realTransaction)
		{
			if (realTransaction == null)
			{
				throw new ArgumentNullException("realTransaction");
			}
			this.volatileEnlistmentContainer = this.realOletxTransaction.AddDependentClone(delayCommit);
			if (DiagnosticTrace.Information)
			{
				DependentCloneCreatedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.TransactionTraceId, delayCommit ? DependentCloneOption.BlockCommitUntilComplete : DependentCloneOption.RollbackIfNotComplete);
			}
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00019834 File Offset: 0x00018C34
		public void Complete()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "DependentTransaction.Complete");
			}
			int num = Interlocked.CompareExchange(ref this.completed, 1, 0);
			if (1 == num)
			{
				throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceOletx"), base.DistributedTxId);
			}
			if (DiagnosticTrace.Information)
			{
				DependentCloneCompleteTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.TransactionTraceId);
			}
			this.volatileEnlistmentContainer.DependentCloneCompleted();
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "DependentTransaction.Complete");
			}
		}

		// Token: 0x040002BD RID: 701
		private OletxVolatileEnlistmentContainer volatileEnlistmentContainer;

		// Token: 0x040002BE RID: 702
		private int completed;
	}
}
