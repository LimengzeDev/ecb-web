using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x0200002C RID: 44
	internal class TransactionStatePromotedP0Aborting : TransactionStatePromotedAborting
	{
		// Token: 0x0600016F RID: 367 RVA: 0x0000B8D8 File Offset: 0x0000ACD8
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			this.ChangeStatePromotedAborted(tx);
			if (tx.phase0Volatiles.VolatileDemux.preparingEnlistment != null)
			{
				Monitor.Exit(tx);
				try
				{
					tx.phase0Volatiles.VolatileDemux.oletxEnlistment.ForceRollback();
					return;
				}
				finally
				{
					Monitor.Enter(tx);
				}
			}
			tx.PromotedTransaction.Rollback();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000B950 File Offset: 0x0000AD50
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
		}
	}
}
