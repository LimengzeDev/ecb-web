using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x02000029 RID: 41
	internal class TransactionStatePromotedPhase0 : TransactionStatePromotedCommitting
	{
		// Token: 0x06000156 RID: 342 RVA: 0x0000B488 File Offset: 0x0000A888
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
			this.Phase0VolatilePrepareDone(tx);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000B510 File Offset: 0x0000A910
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
			Monitor.Exit(tx);
			try
			{
				tx.phase0Volatiles.VolatileDemux.oletxEnlistment.Prepared();
			}
			finally
			{
				Monitor.Enter(tx);
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000B560 File Offset: 0x0000A960
		internal override bool ContinuePhase0Prepares()
		{
			return true;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000B570 File Offset: 0x0000A970
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			TransactionState._TransactionStatePromotedP0Aborting.EnterState(tx);
		}
	}
}
