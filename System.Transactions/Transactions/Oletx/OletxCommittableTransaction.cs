using System;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000C9 RID: 201
	[Serializable]
	internal class OletxCommittableTransaction : OletxTransaction
	{
		// Token: 0x06000557 RID: 1367 RVA: 0x00019734 File Offset: 0x00018B34
		internal OletxCommittableTransaction(RealOletxTransaction realOletxTransaction) : base(realOletxTransaction)
		{
			realOletxTransaction.committableTransaction = this;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x00019750 File Offset: 0x00018B50
		internal bool CommitCalled
		{
			get
			{
				return this.commitCalled;
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00019764 File Offset: 0x00018B64
		internal void BeginCommit(InternalTransaction internalTransaction)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "CommittableTransaction.BeginCommit");
				TransactionCommitCalledTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.TransactionTraceId);
			}
			this.realOletxTransaction.InternalTransaction = internalTransaction;
			this.commitCalled = true;
			this.realOletxTransaction.Commit();
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "CommittableTransaction.BeginCommit");
			}
		}

		// Token: 0x040002BC RID: 700
		private bool commitCalled;
	}
}
