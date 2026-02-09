using System;
using System.Globalization;
using System.Threading;
using System.Transactions.Oletx;

namespace System.Transactions
{
	// Token: 0x02000015 RID: 21
	internal class InternalTransaction : IDisposable
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00007A50 File Offset: 0x00006E50
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00007A64 File Offset: 0x00006E64
		internal TransactionState State
		{
			get
			{
				return this.transactionState;
			}
			set
			{
				this.transactionState = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00007A78 File Offset: 0x00006E78
		internal int TransactionHash
		{
			get
			{
				return this.transactionHash;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00007A8C File Offset: 0x00006E8C
		internal long AbsoluteTimeout
		{
			get
			{
				return this.absoluteTimeout;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00007AA0 File Offset: 0x00006EA0
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00007AB4 File Offset: 0x00006EB4
		internal long CreationTime
		{
			get
			{
				return this.creationTime;
			}
			set
			{
				this.creationTime = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00007AC8 File Offset: 0x00006EC8
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00007ADC File Offset: 0x00006EDC
		internal OletxTransaction PromotedTransaction
		{
			get
			{
				return this.promotedTransaction;
			}
			set
			{
				this.promotedTransaction = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00007AF0 File Offset: 0x00006EF0
		internal static object ClassSyncObject
		{
			get
			{
				if (InternalTransaction.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref InternalTransaction.classSyncObject, value, null);
				}
				return InternalTransaction.classSyncObject;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00007B1C File Offset: 0x00006F1C
		internal Guid DistributedTxId
		{
			get
			{
				return this.State.get_Identifier(this);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00007B38 File Offset: 0x00006F38
		internal static string InstanceIdentifier
		{
			get
			{
				if (InternalTransaction.instanceIdentifier == null)
				{
					object obj = InternalTransaction.ClassSyncObject;
					lock (obj)
					{
						if (InternalTransaction.instanceIdentifier == null)
						{
							string text = Guid.NewGuid().ToString() + ":";
							InternalTransaction.instanceIdentifier = text;
						}
					}
				}
				return InternalTransaction.instanceIdentifier;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00007BBC File Offset: 0x00006FBC
		internal TransactionTraceIdentifier TransactionTraceId
		{
			get
			{
				if (!this.traceIdentifierInited)
				{
					lock (this)
					{
						if (!this.traceIdentifierInited)
						{
							TransactionTraceIdentifier transactionTraceIdentifier = new TransactionTraceIdentifier(InternalTransaction.InstanceIdentifier + Convert.ToString(this.transactionHash, CultureInfo.InvariantCulture), 0);
							this.traceIdentifier = transactionTraceIdentifier;
							this.traceIdentifierInited = true;
						}
					}
				}
				return this.traceIdentifier;
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00007C4C File Offset: 0x0000704C
		internal void SetPromoterTypeToMSDTC()
		{
			if (this.promoterType != Guid.Empty && this.promoterType != TransactionInterop.PromoterTypeDtc)
			{
				throw new InvalidOperationException(SR.GetString("PromoterTypeInvalid"));
			}
			this.promoterType = TransactionInterop.PromoterTypeDtc;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00007C98 File Offset: 0x00007098
		internal void ThrowIfPromoterTypeIsNotMSDTC()
		{
			if (this.promoterType != Guid.Empty && this.promoterType != TransactionInterop.PromoterTypeDtc)
			{
				throw new TransactionPromotionException(string.Format(CultureInfo.CurrentCulture, SR.GetString("PromoterTypeUnrecognized"), new object[]
				{
					this.promoterType.ToString()
				}), this.innerException);
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00007D04 File Offset: 0x00007104
		static InternalTransaction()
		{
			try
			{
				using (TelemetryEventSource telemetryEventSource = new TelemetryEventSource())
				{
					telemetryEventSource.InternalTransaction();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00007D64 File Offset: 0x00007164
		internal InternalTransaction(TimeSpan timeout, CommittableTransaction committableTransaction)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			this.absoluteTimeout = TransactionManager.TransactionTable.TimeoutTicks(timeout);
			TransactionState._TransactionStateActive.EnterState(this);
			this.promoteState = TransactionState._TransactionStatePromoted;
			this.committableTransaction = committableTransaction;
			this.outcomeSource = committableTransaction;
			this.transactionHash = TransactionManager.TransactionTable.Add(this);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00007DE0 File Offset: 0x000071E0
		internal InternalTransaction(Transaction outcomeSource, OletxTransaction distributedTx)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			this.promotedTransaction = distributedTx;
			this.absoluteTimeout = long.MaxValue;
			this.outcomeSource = outcomeSource;
			this.transactionHash = TransactionManager.TransactionTable.Add(this);
			TransactionState._TransactionStateNonCommittablePromoted.EnterState(this);
			this.promoteState = TransactionState._TransactionStateNonCommittablePromoted;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00007E5C File Offset: 0x0000725C
		internal InternalTransaction(Transaction outcomeSource, ITransactionPromoter promoter)
		{
			if (!TransactionManager._platformValidated)
			{
				TransactionManager.ValidatePlatform();
			}
			this.absoluteTimeout = long.MaxValue;
			this.outcomeSource = outcomeSource;
			this.transactionHash = TransactionManager.TransactionTable.Add(this);
			this.promoter = promoter;
			TransactionState._TransactionStateSubordinateActive.EnterState(this);
			this.promoteState = TransactionState._TransactionStateDelegatedSubordinate;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00007ED8 File Offset: 0x000072D8
		internal static void DistributedTransactionOutcome(InternalTransaction tx, TransactionStatus status)
		{
			FinalizedObject finalizedObject = null;
			lock (tx)
			{
				if (tx.innerException == null)
				{
					tx.innerException = tx.PromotedTransaction.InnerException;
				}
				switch (status)
				{
				case TransactionStatus.Committed:
					tx.State.ChangeStatePromotedCommitted(tx);
					break;
				case TransactionStatus.Aborted:
					tx.State.ChangeStatePromotedAborted(tx);
					break;
				case TransactionStatus.InDoubt:
					tx.State.InDoubtFromDtc(tx);
					break;
				default:
					TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), "", null, tx.DistributedTxId);
					break;
				}
				finalizedObject = tx.finalizedObject;
			}
			if (finalizedObject != null)
			{
				finalizedObject.Dispose();
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00007FA0 File Offset: 0x000073A0
		internal void SignalAsyncCompletion()
		{
			if (this.asyncResultEvent != null)
			{
				this.asyncResultEvent.Set();
			}
			if (this.asyncCallback != null)
			{
				Monitor.Exit(this);
				try
				{
					this.asyncCallback(this.committableTransaction);
				}
				finally
				{
					Monitor.Enter(this);
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000800C File Offset: 0x0000740C
		internal void FireCompletion()
		{
			TransactionCompletedEventHandler transactionCompletedEventHandler = this.transactionCompletedDelegate;
			if (transactionCompletedEventHandler != null)
			{
				TransactionEventArgs transactionEventArgs = new TransactionEventArgs();
				transactionEventArgs.transaction = this.outcomeSource.InternalClone();
				transactionCompletedEventHandler(transactionEventArgs.transaction, transactionEventArgs);
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00008048 File Offset: 0x00007448
		public void Dispose()
		{
			if (this.promotedTransaction != null)
			{
				this.promotedTransaction.Dispose();
			}
		}

		// Token: 0x04000046 RID: 70
		protected TransactionState transactionState;

		// Token: 0x04000047 RID: 71
		internal TransactionState promoteState;

		// Token: 0x04000048 RID: 72
		internal Guid promoterType = Guid.Empty;

		// Token: 0x04000049 RID: 73
		internal byte[] promotedToken;

		// Token: 0x0400004A RID: 74
		internal Guid distributedTransactionIdentifierNonMSDTC = Guid.Empty;

		// Token: 0x0400004B RID: 75
		internal FinalizedObject finalizedObject;

		// Token: 0x0400004C RID: 76
		internal int transactionHash;

		// Token: 0x0400004D RID: 77
		internal static int nextHash;

		// Token: 0x0400004E RID: 78
		private long absoluteTimeout;

		// Token: 0x0400004F RID: 79
		private long creationTime;

		// Token: 0x04000050 RID: 80
		internal InternalEnlistment durableEnlistment;

		// Token: 0x04000051 RID: 81
		internal VolatileEnlistmentSet phase0Volatiles;

		// Token: 0x04000052 RID: 82
		internal VolatileEnlistmentSet phase1Volatiles;

		// Token: 0x04000053 RID: 83
		internal int phase0VolatileWaveCount;

		// Token: 0x04000054 RID: 84
		internal OletxDependentTransaction phase0WaveDependentClone;

		// Token: 0x04000055 RID: 85
		internal int phase0WaveDependentCloneCount;

		// Token: 0x04000056 RID: 86
		internal OletxDependentTransaction abortingDependentClone;

		// Token: 0x04000057 RID: 87
		internal int abortingDependentCloneCount;

		// Token: 0x04000058 RID: 88
		internal const int volatileArrayIncrement = 8;

		// Token: 0x04000059 RID: 89
		internal Bucket tableBucket;

		// Token: 0x0400005A RID: 90
		internal int bucketIndex;

		// Token: 0x0400005B RID: 91
		internal TransactionCompletedEventHandler transactionCompletedDelegate;

		// Token: 0x0400005C RID: 92
		private OletxTransaction promotedTransaction;

		// Token: 0x0400005D RID: 93
		internal Exception innerException;

		// Token: 0x0400005E RID: 94
		internal int cloneCount;

		// Token: 0x0400005F RID: 95
		internal int enlistmentCount;

		// Token: 0x04000060 RID: 96
		internal volatile ManualResetEvent asyncResultEvent;

		// Token: 0x04000061 RID: 97
		internal bool asyncCommit;

		// Token: 0x04000062 RID: 98
		internal AsyncCallback asyncCallback;

		// Token: 0x04000063 RID: 99
		internal object asyncState;

		// Token: 0x04000064 RID: 100
		internal bool needPulse;

		// Token: 0x04000065 RID: 101
		internal TransactionInformation transactionInformation;

		// Token: 0x04000066 RID: 102
		internal CommittableTransaction committableTransaction;

		// Token: 0x04000067 RID: 103
		internal Transaction outcomeSource;

		// Token: 0x04000068 RID: 104
		private static object classSyncObject;

		// Token: 0x04000069 RID: 105
		private static volatile string instanceIdentifier;

		// Token: 0x0400006A RID: 106
		private volatile bool traceIdentifierInited;

		// Token: 0x0400006B RID: 107
		private TransactionTraceIdentifier traceIdentifier;

		// Token: 0x0400006C RID: 108
		internal ITransactionPromoter promoter;

		// Token: 0x0400006D RID: 109
		internal bool attemptingPSPEPromote;
	}
}
