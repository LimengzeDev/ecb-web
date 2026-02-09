using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000034 RID: 52
	internal abstract class TransactionStatePromotedNonMSDTCBase : TransactionState
	{
		// Token: 0x060001B0 RID: 432 RVA: 0x0000C410 File Offset: 0x0000B810
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.Active;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000C420 File Offset: 0x0000B820
		internal override Enlistment EnlistVolatile(InternalTransaction tx, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			Enlistment enlistment = new Enlistment(tx, enlistmentNotification, null, atomicTransaction, enlistmentOptions);
			if ((enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) != EnlistmentOptions.None)
			{
				base.AddVolatileEnlistment(ref tx.phase0Volatiles, enlistment);
			}
			else
			{
				base.AddVolatileEnlistment(ref tx.phase1Volatiles, enlistment);
			}
			if (DiagnosticTrace.Information)
			{
				EnlistmentTraceRecord.Trace(SR.GetString("TraceSourceLtm"), enlistment.InternalEnlistment.EnlistmentTraceId, EnlistmentType.Volatile, enlistmentOptions);
			}
			return enlistment;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000C480 File Offset: 0x0000B880
		internal override Enlistment EnlistVolatile(InternalTransaction tx, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			Enlistment enlistment = new Enlistment(tx, enlistmentNotification, enlistmentNotification, atomicTransaction, enlistmentOptions);
			if ((enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) != EnlistmentOptions.None)
			{
				base.AddVolatileEnlistment(ref tx.phase0Volatiles, enlistment);
			}
			else
			{
				base.AddVolatileEnlistment(ref tx.phase1Volatiles, enlistment);
			}
			if (DiagnosticTrace.Information)
			{
				EnlistmentTraceRecord.Trace(SR.GetString("TraceSourceLtm"), enlistment.InternalEnlistment.EnlistmentTraceId, EnlistmentType.Volatile, enlistmentOptions);
			}
			return enlistment;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000C4E0 File Offset: 0x0000B8E0
		internal override Enlistment EnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw new TransactionPromotionException(string.Format(CultureInfo.CurrentCulture, SR.GetString("PromoterTypeUnrecognized"), new object[]
			{
				tx.promoterType.ToString()
			}), tx.innerException);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000C528 File Offset: 0x0000B928
		internal override Enlistment EnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw new TransactionPromotionException(string.Format(CultureInfo.CurrentCulture, SR.GetString("PromoterTypeUnrecognized"), new object[]
			{
				tx.promoterType.ToString()
			}), tx.innerException);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000C570 File Offset: 0x0000B970
		internal override bool EnlistPromotableSinglePhase(InternalTransaction tx, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Transaction atomicTransaction, Guid promoterType)
		{
			return false;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000C580 File Offset: 0x0000B980
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			TransactionState._TransactionStateAborted.EnterState(tx);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000C5A8 File Offset: 0x0000B9A8
		internal override Guid get_Identifier(InternalTransaction tx)
		{
			return tx.distributedTransactionIdentifierNonMSDTC;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000C5BC File Offset: 0x0000B9BC
		internal override void AddOutcomeRegistrant(InternalTransaction tx, TransactionCompletedEventHandler transactionCompletedDelegate)
		{
			tx.transactionCompletedDelegate = (TransactionCompletedEventHandler)Delegate.Combine(tx.transactionCompletedDelegate, transactionCompletedDelegate);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000C5E0 File Offset: 0x0000B9E0
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			tx.asyncCommit = asyncCommit;
			tx.asyncCallback = asyncCallback;
			tx.asyncState = asyncState;
			TransactionState._TransactionStatePromotedNonMSDTCPhase0.EnterState(tx);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000C610 File Offset: 0x0000BA10
		internal override void CompleteBlockingClone(InternalTransaction tx)
		{
			if (tx.phase0Volatiles.dependentClones > 0)
			{
				tx.phase0Volatiles.dependentClones = tx.phase0Volatiles.dependentClones - 1;
				if (tx.phase0Volatiles.preparedVolatileEnlistments == tx.phase0VolatileWaveCount + tx.phase0Volatiles.dependentClones)
				{
					tx.State.Phase0VolatilePrepareDone(tx);
				}
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000C668 File Offset: 0x0000BA68
		internal override void CompleteAbortingClone(InternalTransaction tx)
		{
			tx.phase1Volatiles.dependentClones = tx.phase1Volatiles.dependentClones - 1;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000C688 File Offset: 0x0000BA88
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			tx.phase0Volatiles.dependentClones = tx.phase0Volatiles.dependentClones + 1;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000C6A8 File Offset: 0x0000BAA8
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			tx.phase1Volatiles.dependentClones = tx.phase1Volatiles.dependentClones + 1;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000C6C8 File Offset: 0x0000BAC8
		internal override bool ContinuePhase0Prepares()
		{
			return true;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000C6D8 File Offset: 0x0000BAD8
		internal override void GetObjectData(InternalTransaction tx, SerializationInfo serializationInfo, StreamingContext context)
		{
			throw new TransactionPromotionException(string.Format(CultureInfo.CurrentCulture, SR.GetString("PromoterTypeUnrecognized"), new object[]
			{
				tx.promoterType.ToString()
			}), tx.innerException);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000C720 File Offset: 0x0000BB20
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			TransactionState._TransactionStateAborted.EnterState(tx);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000C748 File Offset: 0x0000BB48
		internal override void InDoubtFromEnlistment(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedNonMSDTCIndoubt.EnterState(tx);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000C760 File Offset: 0x0000BB60
		internal override void ChangeStateAbortedDuringPromotion(InternalTransaction tx)
		{
			TransactionState._TransactionStateAborted.EnterState(tx);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000C778 File Offset: 0x0000BB78
		internal override void Timeout(InternalTransaction tx)
		{
			if (DiagnosticTrace.Warning)
			{
				TransactionTimeoutTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
			TimeoutException e = new TimeoutException(SR.GetString("TraceTransactionTimeout"));
			this.Rollback(tx, e);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000C7BC File Offset: 0x0000BBBC
		internal override void Promote(InternalTransaction tx)
		{
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000C7CC File Offset: 0x0000BBCC
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000C7DC File Offset: 0x0000BBDC
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000C7EC File Offset: 0x0000BBEC
		internal override byte[] PromotedToken(InternalTransaction tx)
		{
			return tx.promotedToken;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000C800 File Offset: 0x0000BC00
		internal override void DisposeRoot(InternalTransaction tx)
		{
			tx.State.Rollback(tx, null);
		}
	}
}
