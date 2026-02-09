using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000037 RID: 55
	internal class TransactionStatePromotedNonMSDTCSinglePhaseCommit : TransactionStatePromotedNonMSDTCBase
	{
		// Token: 0x060001DC RID: 476 RVA: 0x0000CBA8 File Offset: 0x0000BFA8
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			if (DiagnosticTrace.Verbose)
			{
				EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.durableEnlistment.EnlistmentTraceId, NotificationCall.SinglePhaseCommit);
			}
			TransactionManager.TransactionTable.Remove(tx);
			tx.durableEnlistment.State.ChangeStateCommitting(tx.durableEnlistment);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000CC00 File Offset: 0x0000C000
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000CC28 File Offset: 0x0000C028
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000CC50 File Offset: 0x0000C050
		internal override void ChangeStateTransactionCommitted(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedNonMSDTCCommitted.EnterState(tx);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000CC68 File Offset: 0x0000C068
		internal override void InDoubtFromEnlistment(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedNonMSDTCIndoubt.EnterState(tx);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000CC80 File Offset: 0x0000C080
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			TransactionState._TransactionStatePromotedNonMSDTCAborted.EnterState(tx);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000CCA8 File Offset: 0x0000C0A8
		internal override void ChangeStateAbortedDuringPromotion(InternalTransaction tx)
		{
			TransactionState._TransactionStateAborted.EnterState(tx);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000CCC0 File Offset: 0x0000C0C0
		internal override Enlistment EnlistVolatile(InternalTransaction tx, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000CCEC File Offset: 0x0000C0EC
		internal override Enlistment EnlistVolatile(InternalTransaction tx, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000CD18 File Offset: 0x0000C118
		internal override bool EnlistPromotableSinglePhase(InternalTransaction tx, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Transaction atomicTransaction, Guid promoterType)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000CD44 File Offset: 0x0000C144
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000CD70 File Offset: 0x0000C170
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}
	}
}
