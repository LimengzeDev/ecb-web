using System;

namespace System.Transactions
{
	// Token: 0x02000035 RID: 53
	internal class TransactionStatePromotedNonMSDTCPhase0 : TransactionStatePromotedNonMSDTCBase
	{
		// Token: 0x060001CA RID: 458 RVA: 0x0000C830 File Offset: 0x0000BC30
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			int volatileEnlistmentCount = tx.phase0Volatiles.volatileEnlistmentCount;
			int dependentClones = tx.phase0Volatiles.dependentClones;
			tx.phase0VolatileWaveCount = volatileEnlistmentCount;
			if (tx.phase0Volatiles.preparedVolatileEnlistments < volatileEnlistmentCount + dependentClones)
			{
				for (int i = 0; i < volatileEnlistmentCount; i++)
				{
					tx.phase0Volatiles.volatileEnlistments[i].twoPhaseState.ChangeStatePreparing(tx.phase0Volatiles.volatileEnlistments[i]);
					if (!tx.State.ContinuePhase0Prepares())
					{
						return;
					}
				}
				return;
			}
			TransactionState._TransactionStatePromotedNonMSDTCVolatilePhase1.EnterState(tx);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000C8BC File Offset: 0x0000BCBC
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000C8E4 File Offset: 0x0000BCE4
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			this.ChangeStateTransactionAborted(tx, e);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000C8FC File Offset: 0x0000BCFC
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
			int volatileEnlistmentCount = tx.phase0Volatiles.volatileEnlistmentCount;
			int dependentClones = tx.phase0Volatiles.dependentClones;
			tx.phase0VolatileWaveCount = volatileEnlistmentCount;
			if (tx.phase0Volatiles.preparedVolatileEnlistments < volatileEnlistmentCount + dependentClones)
			{
				for (int i = 0; i < volatileEnlistmentCount; i++)
				{
					tx.phase0Volatiles.volatileEnlistments[i].twoPhaseState.ChangeStatePreparing(tx.phase0Volatiles.volatileEnlistments[i]);
					if (!tx.State.ContinuePhase0Prepares())
					{
						return;
					}
				}
				return;
			}
			TransactionState._TransactionStatePromotedNonMSDTCVolatilePhase1.EnterState(tx);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000C984 File Offset: 0x0000BD84
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000C994 File Offset: 0x0000BD94
		internal override bool ContinuePhase0Prepares()
		{
			return true;
		}
	}
}
