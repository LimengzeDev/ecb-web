using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x0200002D RID: 45
	internal class TransactionStatePromotedP1Aborting : TransactionStatePromotedAborting
	{
		// Token: 0x06000172 RID: 370 RVA: 0x0000B974 File Offset: 0x0000AD74
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			this.ChangeStatePromotedAborted(tx);
			Monitor.Exit(tx);
			try
			{
				tx.phase1Volatiles.VolatileDemux.oletxEnlistment.ForceRollback();
			}
			finally
			{
				Monitor.Enter(tx);
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000B9D0 File Offset: 0x0000ADD0
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
		}
	}
}
