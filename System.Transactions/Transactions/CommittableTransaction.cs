using System;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public sealed class CommittableTransaction : Transaction, IAsyncResult
	{
		// Token: 0x06000051 RID: 81 RVA: 0x000074CC File Offset: 0x000068CC
		public CommittableTransaction() : this(TransactionManager.DefaultIsolationLevel, TransactionManager.DefaultTimeout)
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000074EC File Offset: 0x000068EC
		public CommittableTransaction(TimeSpan timeout) : this(TransactionManager.DefaultIsolationLevel, timeout)
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00007508 File Offset: 0x00006908
		public CommittableTransaction(TransactionOptions options) : this(options.IsolationLevel, options.Timeout)
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000752C File Offset: 0x0000692C
		internal CommittableTransaction(IsolationLevel isoLevel, TimeSpan timeout) : base(isoLevel, null)
		{
			this.internalTransaction = new InternalTransaction(timeout, this);
			this.internalTransaction.cloneCount = 1;
			this.cloneId = 1;
			if (DiagnosticTrace.Information)
			{
				TransactionCreatedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), base.TransactionTraceId);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00007580 File Offset: 0x00006980
		public IAsyncResult BeginCommit(AsyncCallback asyncCallback, object asyncState)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "CommittableTransaction.BeginCommit");
				TransactionCommitCalledTraceRecord.Trace(SR.GetString("TraceSourceLtm"), base.TransactionTraceId);
			}
			if (base.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			InternalTransaction internalTransaction = this.internalTransaction;
			lock (internalTransaction)
			{
				if (this.complete)
				{
					throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), base.DistributedTxId);
				}
				this.internalTransaction.State.BeginCommit(this.internalTransaction, true, asyncCallback, asyncState);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "CommittableTransaction.BeginCommit");
			}
			return this;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000765C File Offset: 0x00006A5C
		public void Commit()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "CommittableTransaction.Commit");
				TransactionCommitCalledTraceRecord.Trace(SR.GetString("TraceSourceLtm"), base.TransactionTraceId);
			}
			if (base.Disposed)
			{
				throw new ObjectDisposedException("Transaction");
			}
			InternalTransaction internalTransaction = this.internalTransaction;
			lock (internalTransaction)
			{
				if (this.complete)
				{
					throw TransactionException.CreateTransactionCompletedException(SR.GetString("TraceSourceLtm"), base.DistributedTxId);
				}
				this.internalTransaction.State.BeginCommit(this.internalTransaction, false, null, null);
				while (!this.internalTransaction.State.IsCompleted(this.internalTransaction) && Monitor.Wait(this.internalTransaction))
				{
				}
				this.internalTransaction.State.EndCommit(this.internalTransaction);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "CommittableTransaction.Commit");
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00007774 File Offset: 0x00006B74
		internal override void InternalDispose()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "IDisposable.Dispose");
			}
			if (Interlocked.Exchange(ref this.disposed, 1) == 1)
			{
				return;
			}
			if (this.internalTransaction.State.get_Status(this.internalTransaction) == TransactionStatus.Active)
			{
				InternalTransaction internalTransaction = this.internalTransaction;
				lock (internalTransaction)
				{
					this.internalTransaction.State.DisposeRoot(this.internalTransaction);
				}
			}
			if ((long)Interlocked.Decrement(ref this.internalTransaction.cloneCount) == 0L)
			{
				this.internalTransaction.Dispose();
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "IDisposable.Dispose");
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00007850 File Offset: 0x00006C50
		public void EndCommit(IAsyncResult asyncResult)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "CommittableTransaction.EndCommit");
			}
			if (asyncResult != this)
			{
				throw new ArgumentException(SR.GetString("BadAsyncResult"), "asyncResult");
			}
			InternalTransaction internalTransaction = this.internalTransaction;
			lock (internalTransaction)
			{
				while (!this.internalTransaction.State.IsCompleted(this.internalTransaction) && Monitor.Wait(this.internalTransaction))
				{
				}
				this.internalTransaction.State.EndCommit(this.internalTransaction);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "CommittableTransaction.EndCommit");
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00007920 File Offset: 0x00006D20
		object IAsyncResult.AsyncState
		{
			get
			{
				return this.internalTransaction.asyncState;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00007938 File Offset: 0x00006D38
		bool IAsyncResult.CompletedSynchronously
		{
			get
			{
				return this.completedSynchronously;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005B RID: 91 RVA: 0x0000794C File Offset: 0x00006D4C
		WaitHandle IAsyncResult.AsyncWaitHandle
		{
			get
			{
				if (this.internalTransaction.asyncResultEvent == null)
				{
					InternalTransaction internalTransaction = this.internalTransaction;
					lock (internalTransaction)
					{
						if (this.internalTransaction.asyncResultEvent == null)
						{
							ManualResetEvent asyncResultEvent = new ManualResetEvent(this.internalTransaction.State.get_Status(this.internalTransaction) > TransactionStatus.Active);
							this.internalTransaction.asyncResultEvent = asyncResultEvent;
						}
					}
				}
				return this.internalTransaction.asyncResultEvent;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000079EC File Offset: 0x00006DEC
		bool IAsyncResult.IsCompleted
		{
			get
			{
				InternalTransaction internalTransaction = this.internalTransaction;
				bool result;
				lock (internalTransaction)
				{
					result = (this.internalTransaction.State.get_Status(this.internalTransaction) > TransactionStatus.Active);
				}
				return result;
			}
		}

		// Token: 0x04000045 RID: 69
		internal bool completedSynchronously;
	}
}
