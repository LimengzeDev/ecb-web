using System;
using System.Runtime.Serialization;
using System.Threading;
using System.Transactions.Diagnostics;
using System.Transactions.Oletx;

namespace System.Transactions
{
	// Token: 0x02000024 RID: 36
	internal abstract class TransactionStatePromotedBase : TransactionState
	{
		// Token: 0x06000127 RID: 295 RVA: 0x0000A7CC File Offset: 0x00009BCC
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.Active;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000A7DC File Offset: 0x00009BDC
		internal override Enlistment EnlistVolatile(InternalTransaction tx, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			Monitor.Exit(tx);
			Enlistment result;
			try
			{
				Enlistment enlistment = new Enlistment(enlistmentNotification, tx, atomicTransaction);
				EnlistmentState._EnlistmentStatePromoted.EnterState(enlistment.InternalEnlistment);
				enlistment.InternalEnlistment.PromotedEnlistment = tx.PromotedTransaction.EnlistVolatile(enlistment.InternalEnlistment, enlistmentOptions);
				result = enlistment;
			}
			finally
			{
				Monitor.Enter(tx);
			}
			return result;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000A850 File Offset: 0x00009C50
		internal override Enlistment EnlistVolatile(InternalTransaction tx, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			Monitor.Exit(tx);
			Enlistment result;
			try
			{
				Enlistment enlistment = new Enlistment(enlistmentNotification, tx, atomicTransaction);
				EnlistmentState._EnlistmentStatePromoted.EnterState(enlistment.InternalEnlistment);
				enlistment.InternalEnlistment.PromotedEnlistment = tx.PromotedTransaction.EnlistVolatile(enlistment.InternalEnlistment, enlistmentOptions);
				result = enlistment;
			}
			finally
			{
				Monitor.Enter(tx);
			}
			return result;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000A8C4 File Offset: 0x00009CC4
		internal override Enlistment EnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			tx.ThrowIfPromoterTypeIsNotMSDTC();
			Monitor.Exit(tx);
			Enlistment result;
			try
			{
				Enlistment enlistment = new Enlistment(resourceManagerIdentifier, tx, enlistmentNotification, null, atomicTransaction);
				EnlistmentState._EnlistmentStatePromoted.EnterState(enlistment.InternalEnlistment);
				enlistment.InternalEnlistment.PromotedEnlistment = tx.PromotedTransaction.EnlistDurable(resourceManagerIdentifier, (DurableInternalEnlistment)enlistment.InternalEnlistment, false, enlistmentOptions);
				result = enlistment;
			}
			finally
			{
				Monitor.Enter(tx);
			}
			return result;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000A948 File Offset: 0x00009D48
		internal override Enlistment EnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			tx.ThrowIfPromoterTypeIsNotMSDTC();
			Monitor.Exit(tx);
			Enlistment result;
			try
			{
				Enlistment enlistment = new Enlistment(resourceManagerIdentifier, tx, enlistmentNotification, enlistmentNotification, atomicTransaction);
				EnlistmentState._EnlistmentStatePromoted.EnterState(enlistment.InternalEnlistment);
				enlistment.InternalEnlistment.PromotedEnlistment = tx.PromotedTransaction.EnlistDurable(resourceManagerIdentifier, (DurableInternalEnlistment)enlistment.InternalEnlistment, true, enlistmentOptions);
				result = enlistment;
			}
			finally
			{
				Monitor.Enter(tx);
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000A9CC File Offset: 0x00009DCC
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			Monitor.Exit(tx);
			try
			{
				tx.PromotedTransaction.Rollback();
			}
			finally
			{
				Monitor.Enter(tx);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000AA20 File Offset: 0x00009E20
		internal override Guid get_Identifier(InternalTransaction tx)
		{
			if (tx != null && tx.PromotedTransaction != null)
			{
				return tx.PromotedTransaction.Identifier;
			}
			return Guid.Empty;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000AA4C File Offset: 0x00009E4C
		internal override void AddOutcomeRegistrant(InternalTransaction tx, TransactionCompletedEventHandler transactionCompletedDelegate)
		{
			tx.transactionCompletedDelegate = (TransactionCompletedEventHandler)Delegate.Combine(tx.transactionCompletedDelegate, transactionCompletedDelegate);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000AA70 File Offset: 0x00009E70
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			tx.asyncCommit = asyncCommit;
			tx.asyncCallback = asyncCallback;
			tx.asyncState = asyncState;
			TransactionState._TransactionStatePromotedCommitting.EnterState(tx);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000AAA0 File Offset: 0x00009EA0
		internal override void RestartCommitIfNeeded(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedP0Wave.EnterState(tx);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000AAB8 File Offset: 0x00009EB8
		internal override bool EnlistPromotableSinglePhase(InternalTransaction tx, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Transaction atomicTransaction, Guid promoterType)
		{
			return false;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000AAC8 File Offset: 0x00009EC8
		internal override void CompleteBlockingClone(InternalTransaction tx)
		{
			if (tx.phase0Volatiles.dependentClones > 0)
			{
				tx.phase0Volatiles.dependentClones = tx.phase0Volatiles.dependentClones - 1;
				if (tx.phase0Volatiles.preparedVolatileEnlistments == tx.phase0VolatileWaveCount + tx.phase0Volatiles.dependentClones)
				{
					tx.State.Phase0VolatilePrepareDone(tx);
					return;
				}
			}
			else
			{
				tx.phase0WaveDependentCloneCount--;
				if (tx.phase0WaveDependentCloneCount == 0)
				{
					OletxDependentTransaction phase0WaveDependentClone = tx.phase0WaveDependentClone;
					tx.phase0WaveDependentClone = null;
					Monitor.Exit(tx);
					try
					{
						try
						{
							phase0WaveDependentClone.Complete();
						}
						finally
						{
							phase0WaveDependentClone.Dispose();
						}
					}
					finally
					{
						Monitor.Enter(tx);
					}
				}
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000AB98 File Offset: 0x00009F98
		internal override void CompleteAbortingClone(InternalTransaction tx)
		{
			if (tx.phase1Volatiles.VolatileDemux != null)
			{
				tx.phase1Volatiles.dependentClones = tx.phase1Volatiles.dependentClones - 1;
				return;
			}
			tx.abortingDependentCloneCount--;
			if (tx.abortingDependentCloneCount == 0)
			{
				OletxDependentTransaction abortingDependentClone = tx.abortingDependentClone;
				tx.abortingDependentClone = null;
				Monitor.Exit(tx);
				try
				{
					try
					{
						abortingDependentClone.Complete();
					}
					finally
					{
						abortingDependentClone.Dispose();
					}
				}
				finally
				{
					Monitor.Enter(tx);
				}
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000AC3C File Offset: 0x0000A03C
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			if (tx.phase0WaveDependentClone == null)
			{
				tx.phase0WaveDependentClone = tx.PromotedTransaction.DependentClone(true);
			}
			tx.phase0WaveDependentCloneCount++;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000AC74 File Offset: 0x0000A074
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			if (tx.phase1Volatiles.VolatileDemux != null)
			{
				tx.phase1Volatiles.dependentClones = tx.phase1Volatiles.dependentClones + 1;
				return;
			}
			if (tx.abortingDependentClone == null)
			{
				tx.abortingDependentClone = tx.PromotedTransaction.DependentClone(false);
			}
			tx.abortingDependentCloneCount++;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000ACC8 File Offset: 0x0000A0C8
		internal override bool ContinuePhase0Prepares()
		{
			return true;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000ACD8 File Offset: 0x0000A0D8
		internal override void GetObjectData(InternalTransaction tx, SerializationInfo serializationInfo, StreamingContext context)
		{
			tx.ThrowIfPromoterTypeIsNotMSDTC();
			ISerializable promotedTransaction = tx.PromotedTransaction;
			if (promotedTransaction == null)
			{
				throw new NotSupportedException();
			}
			serializationInfo.FullTypeName = tx.PromotedTransaction.GetType().FullName;
			promotedTransaction.GetObjectData(serializationInfo, context);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000AD1C File Offset: 0x0000A11C
		internal override void ChangeStatePromotedAborted(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedAborted.EnterState(tx);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000AD34 File Offset: 0x0000A134
		internal override void ChangeStatePromotedCommitted(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedCommitted.EnterState(tx);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000AD4C File Offset: 0x0000A14C
		internal override void InDoubtFromDtc(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedIndoubt.EnterState(tx);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000AD64 File Offset: 0x0000A164
		internal override void InDoubtFromEnlistment(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedIndoubt.EnterState(tx);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000AD7C File Offset: 0x0000A17C
		internal override void ChangeStateAbortedDuringPromotion(InternalTransaction tx)
		{
			TransactionState._TransactionStateAborted.EnterState(tx);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000AD94 File Offset: 0x0000A194
		internal override void Timeout(InternalTransaction tx)
		{
			try
			{
				if (tx.innerException == null)
				{
					tx.innerException = new TimeoutException(SR.GetString("TraceTransactionTimeout"));
				}
				tx.PromotedTransaction.Rollback();
				if (DiagnosticTrace.Warning)
				{
					TransactionTimeoutTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
				}
			}
			catch (TransactionException exception)
			{
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), exception);
				}
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000AE20 File Offset: 0x0000A220
		internal override void Promote(InternalTransaction tx)
		{
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000AE30 File Offset: 0x0000A230
		internal override byte[] PromotedToken(InternalTransaction tx)
		{
			return tx.promotedToken;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000AE44 File Offset: 0x0000A244
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000AE54 File Offset: 0x0000A254
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
		}
	}
}
