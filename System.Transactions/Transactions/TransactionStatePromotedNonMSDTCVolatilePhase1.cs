using System;

namespace System.Transactions
{
	// Token: 0x02000036 RID: 54
	internal class TransactionStatePromotedNonMSDTCVolatilePhase1 : TransactionStatePromotedNonMSDTCBase
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x0000C9B8 File Offset: 0x0000BDB8
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			tx.committableTransaction.complete = true;
			if (tx.phase1Volatiles.dependentClones != 0)
			{
				this.ChangeStateTransactionAborted(tx, null);
				return;
			}
			if (tx.phase1Volatiles.volatileEnlistmentCount > 0)
			{
				for (int i = 0; i < tx.phase1Volatiles.volatileEnlistmentCount; i++)
				{
					tx.phase1Volatiles.volatileEnlistments[i].twoPhaseState.ChangeStatePreparing(tx.phase1Volatiles.volatileEnlistments[i]);
					if (!tx.State.ContinuePhase1Prepares())
					{
						return;
					}
				}
				return;
			}
			TransactionState._TransactionStatePromotedNonMSDTCSinglePhaseCommit.EnterState(tx);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000CA50 File Offset: 0x0000BE50
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000CA78 File Offset: 0x0000BE78
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			this.ChangeStateTransactionAborted(tx, e);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000CA90 File Offset: 0x0000BE90
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
			TransactionState._TransactionStatePromotedNonMSDTCSinglePhaseCommit.EnterState(tx);
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000CAA8 File Offset: 0x0000BEA8
		internal override bool ContinuePhase1Prepares()
		{
			return true;
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000CAB8 File Offset: 0x0000BEB8
		internal override Enlistment EnlistVolatile(InternalTransaction tx, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000CAE4 File Offset: 0x0000BEE4
		internal override Enlistment EnlistVolatile(InternalTransaction tx, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000CB10 File Offset: 0x0000BF10
		internal override bool EnlistPromotableSinglePhase(InternalTransaction tx, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Transaction atomicTransaction, Guid promoterType)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000CB3C File Offset: 0x0000BF3C
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000CB68 File Offset: 0x0000BF68
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}
	}
}
