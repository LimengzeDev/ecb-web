using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x0200002A RID: 42
	internal class TransactionStatePromotedPhase1 : TransactionStatePromotedCommitting
	{
		// Token: 0x0600015B RID: 347 RVA: 0x0000B5AC File Offset: 0x0000A9AC
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			if (tx.committableTransaction != null)
			{
				tx.committableTransaction.complete = true;
			}
			if (tx.phase1Volatiles.dependentClones != 0)
			{
				tx.State.ChangeStateTransactionAborted(tx, null);
				return;
			}
			int volatileEnlistmentCount = tx.phase1Volatiles.volatileEnlistmentCount;
			if (tx.phase1Volatiles.preparedVolatileEnlistments < volatileEnlistmentCount)
			{
				for (int i = 0; i < volatileEnlistmentCount; i++)
				{
					tx.phase1Volatiles.volatileEnlistments[i].twoPhaseState.ChangeStatePreparing(tx.phase1Volatiles.volatileEnlistments[i]);
					if (!tx.State.ContinuePhase1Prepares())
					{
						return;
					}
				}
				return;
			}
			this.Phase1VolatilePrepareDone(tx);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000B654 File Offset: 0x0000AA54
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000B67C File Offset: 0x0000AA7C
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000B6A4 File Offset: 0x0000AAA4
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			TransactionState._TransactionStatePromotedP1Aborting.EnterState(tx);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000B6CC File Offset: 0x0000AACC
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
			Monitor.Exit(tx);
			try
			{
				tx.phase1Volatiles.VolatileDemux.oletxEnlistment.Prepared();
			}
			finally
			{
				Monitor.Enter(tx);
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000B71C File Offset: 0x0000AB1C
		internal override bool ContinuePhase1Prepares()
		{
			return true;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000B72C File Offset: 0x0000AB2C
		internal override Enlistment EnlistVolatile(InternalTransaction tx, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000B758 File Offset: 0x0000AB58
		internal override Enlistment EnlistVolatile(InternalTransaction tx, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000B784 File Offset: 0x0000AB84
		internal override Enlistment EnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000B7B0 File Offset: 0x0000ABB0
		internal override Enlistment EnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			throw TransactionException.Create(SR.GetString("TooLate"), (tx == null) ? Guid.Empty : tx.DistributedTxId);
		}
	}
}
