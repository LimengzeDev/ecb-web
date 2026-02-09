using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000CF RID: 207
	[Serializable]
	internal class OletxTransaction : ISerializable, IObjectReference
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0001C274 File Offset: 0x0001B674
		internal RealOletxTransaction RealTransaction
		{
			get
			{
				return this.realOletxTransaction;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001C288 File Offset: 0x0001B688
		internal Guid Identifier
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.get_Identifier");
				}
				Guid identifier = this.realOletxTransaction.Identifier;
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.get_Identifier");
				}
				return identifier;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0001C2D8 File Offset: 0x0001B6D8
		internal Guid DistributedTxId
		{
			get
			{
				Guid result = Guid.Empty;
				if (this.realOletxTransaction != null && this.realOletxTransaction.InternalTransaction != null)
				{
					result = this.realOletxTransaction.InternalTransaction.DistributedTxId;
				}
				return result;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0001C314 File Offset: 0x0001B714
		internal TransactionStatus Status
		{
			get
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.get_Status");
				}
				TransactionStatus status = this.realOletxTransaction.Status;
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.get_Status");
				}
				return status;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0001C364 File Offset: 0x0001B764
		internal Exception InnerException
		{
			get
			{
				return this.realOletxTransaction.innerException;
			}
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001C37C File Offset: 0x0001B77C
		internal OletxTransaction(RealOletxTransaction realOletxTransaction)
		{
			this.realOletxTransaction = realOletxTransaction;
			this.realOletxTransaction.OletxTransactionCreated();
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001C3AC File Offset: 0x0001B7AC
		protected OletxTransaction(SerializationInfo serializationInfo, StreamingContext context)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			this.propagationTokenForDeserialize = (byte[])serializationInfo.GetValue("OletxTransactionPropagationToken", typeof(byte[]));
			if (this.propagationTokenForDeserialize.Length < 24)
			{
				throw new ArgumentException(SR.GetString("InvalidArgument"), "serializationInfo");
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0001C41C File Offset: 0x0001B81C
		public object GetRealObject(StreamingContext context)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "IObjectReference.GetRealObject");
			}
			if (this.propagationTokenForDeserialize == null)
			{
				if (DiagnosticTrace.Critical)
				{
					InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), SR.GetString("UnableToDeserializeTransaction"));
				}
				throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("UnableToDeserializeTransactionInternalError"), null);
			}
			if (null != this.savedLtmPromotedTransaction)
			{
				if (DiagnosticTrace.Verbose)
				{
					MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "IObjectReference.GetRealObject");
				}
				return this.savedLtmPromotedTransaction;
			}
			Transaction transactionFromTransmitterPropagationToken = TransactionInterop.GetTransactionFromTransmitterPropagationToken(this.propagationTokenForDeserialize);
			this.savedLtmPromotedTransaction = transactionFromTransmitterPropagationToken;
			if (DiagnosticTrace.Verbose)
			{
				TransactionDeserializedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), transactionFromTransmitterPropagationToken.internalTransaction.PromotedTransaction.TransactionTraceId);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "IObjectReference.GetRealObject");
			}
			return transactionFromTransmitterPropagationToken;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001C50C File Offset: 0x0001B90C
		internal void Dispose()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "IDisposable.Dispose");
			}
			if (Interlocked.CompareExchange(ref this.disposed, 1, 0) == 0)
			{
				this.realOletxTransaction.OletxTransactionDisposed();
			}
			GC.SuppressFinalize(this);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "IDisposable.Dispose");
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001C574 File Offset: 0x0001B974
		internal void Rollback()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.Rollback");
			}
			if (DiagnosticTrace.Warning)
			{
				TransactionRollbackCalledTraceRecord.Trace(SR.GetString("TraceSourceOletx"), this.TransactionTraceId);
			}
			this.realOletxTransaction.Rollback();
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.Rollback");
			}
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001C5E0 File Offset: 0x0001B9E0
		internal IPromotedEnlistment EnlistVolatile(ISinglePhaseNotificationInternal singlePhaseNotification, EnlistmentOptions enlistmentOptions)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.EnlistVolatile( ISinglePhaseNotificationInternal )");
			}
			if (this.realOletxTransaction == null || this.realOletxTransaction.TooLateForEnlistments)
			{
				throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TooLate"), null, this.DistributedTxId);
			}
			IPromotedEnlistment result = this.realOletxTransaction.EnlistVolatile(singlePhaseNotification, enlistmentOptions, this);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.EnlistVolatile( ISinglePhaseNotificationInternal )");
			}
			return result;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001C66C File Offset: 0x0001BA6C
		internal IPromotedEnlistment EnlistVolatile(IEnlistmentNotificationInternal enlistmentNotification, EnlistmentOptions enlistmentOptions)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.EnlistVolatile( IEnlistmentNotificationInternal )");
			}
			if (this.realOletxTransaction == null || this.realOletxTransaction.TooLateForEnlistments)
			{
				throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TooLate"), null, this.DistributedTxId);
			}
			IPromotedEnlistment result = this.realOletxTransaction.EnlistVolatile(enlistmentNotification, enlistmentOptions, this);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.EnlistVolatile( IEnlistmentNotificationInternal )");
			}
			return result;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001C6F8 File Offset: 0x0001BAF8
		internal IPromotedEnlistment EnlistDurable(Guid resourceManagerIdentifier, ISinglePhaseNotificationInternal singlePhaseNotification, bool canDoSinglePhase, EnlistmentOptions enlistmentOptions)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.EnlistDurable( ISinglePhaseNotificationInternal )");
			}
			if (this.realOletxTransaction == null || this.realOletxTransaction.TooLateForEnlistments)
			{
				throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TooLate"), null, this.DistributedTxId);
			}
			OletxTransactionManager oletxTransactionManagerInstance = this.realOletxTransaction.OletxTransactionManagerInstance;
			OletxResourceManager oletxResourceManager = oletxTransactionManagerInstance.FindOrRegisterResourceManager(resourceManagerIdentifier);
			OletxEnlistment result = oletxResourceManager.EnlistDurable(this, canDoSinglePhase, singlePhaseNotification, enlistmentOptions);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.EnlistDurable( ISinglePhaseNotificationInternal )");
			}
			return result;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001C794 File Offset: 0x0001BB94
		internal OletxDependentTransaction DependentClone(bool delayCommit)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.DependentClone");
			}
			if (TransactionStatus.Aborted == this.Status)
			{
				throw TransactionAbortedException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionAborted"), this.realOletxTransaction.innerException, this.DistributedTxId);
			}
			if (TransactionStatus.InDoubt == this.Status)
			{
				throw TransactionInDoubtException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionIndoubt"), this.realOletxTransaction.innerException, this.DistributedTxId);
			}
			if (this.Status != TransactionStatus.Active)
			{
				throw TransactionException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionAlreadyOver"), null, this.DistributedTxId);
			}
			OletxDependentTransaction result = new OletxDependentTransaction(this.realOletxTransaction, delayCommit);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.DependentClone");
			}
			return result;
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001C878 File Offset: 0x0001BC78
		internal TransactionTraceIdentifier TransactionTraceId
		{
			get
			{
				if (TransactionTraceIdentifier.Empty == this.traceIdentifier)
				{
					RealOletxTransaction obj = this.realOletxTransaction;
					lock (obj)
					{
						if (TransactionTraceIdentifier.Empty == this.traceIdentifier)
						{
							try
							{
								TransactionTraceIdentifier transactionTraceIdentifier = new TransactionTraceIdentifier(this.realOletxTransaction.Identifier.ToString(), 0);
								Thread.MemoryBarrier();
								this.traceIdentifier = transactionTraceIdentifier;
							}
							catch (TransactionException exception)
							{
								if (DiagnosticTrace.Verbose)
								{
									ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), exception);
								}
							}
						}
					}
				}
				return this.traceIdentifier;
			}
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001C950 File Offset: 0x0001BD50
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public void GetObjectData(SerializationInfo serializationInfo, StreamingContext context)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.GetObjectData");
			}
			byte[] transmitterPropagationToken = TransactionInterop.GetTransmitterPropagationToken(this);
			serializationInfo.SetType(typeof(OletxTransaction));
			serializationInfo.AddValue("OletxTransactionPropagationToken", transmitterPropagationToken);
			if (DiagnosticTrace.Information)
			{
				TransactionSerializedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), this.TransactionTraceId);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxTransaction.GetObjectData");
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001C9E4 File Offset: 0x0001BDE4
		public virtual IsolationLevel IsolationLevel
		{
			get
			{
				return this.realOletxTransaction.TransactionIsolationLevel;
			}
		}

		// Token: 0x040002DE RID: 734
		internal RealOletxTransaction realOletxTransaction;

		// Token: 0x040002DF RID: 735
		protected const string propagationTokenString = "OletxTransactionPropagationToken";

		// Token: 0x040002E0 RID: 736
		private byte[] propagationTokenForDeserialize;

		// Token: 0x040002E1 RID: 737
		protected int disposed;

		// Token: 0x040002E2 RID: 738
		internal Transaction savedLtmPromotedTransaction;

		// Token: 0x040002E3 RID: 739
		private TransactionTraceIdentifier traceIdentifier = TransactionTraceIdentifier.Empty;
	}
}
