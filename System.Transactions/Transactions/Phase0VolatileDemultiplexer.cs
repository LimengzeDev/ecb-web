using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000060 RID: 96
	internal class Phase0VolatileDemultiplexer : VolatileDemultiplexer
	{
		// Token: 0x06000307 RID: 775 RVA: 0x00010894 File Offset: 0x0000FC94
		public Phase0VolatileDemultiplexer(InternalTransaction transaction) : base(transaction)
		{
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000108A8 File Offset: 0x0000FCA8
		protected override void InternalPrepare()
		{
			try
			{
				this.transaction.State.ChangeStatePromotedPhase0(this.transaction);
			}
			catch (TransactionAbortedException ex)
			{
				this.oletxEnlistment.ForceRollback(ex);
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), ex);
				}
			}
			catch (TransactionInDoubtException exception)
			{
				this.oletxEnlistment.EnlistmentDone();
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), exception);
				}
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0001094C File Offset: 0x0000FD4C
		protected override void InternalCommit()
		{
			this.oletxEnlistment.EnlistmentDone();
			this.transaction.State.ChangeStatePromotedCommitted(this.transaction);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0001097C File Offset: 0x0000FD7C
		protected override void InternalRollback()
		{
			this.oletxEnlistment.EnlistmentDone();
			this.transaction.State.ChangeStatePromotedAborted(this.transaction);
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000109AC File Offset: 0x0000FDAC
		protected override void InternalInDoubt()
		{
			this.transaction.State.InDoubtFromDtc(this.transaction);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000109D0 File Offset: 0x0000FDD0
		public override void Prepare(IPromotedEnlistment en)
		{
			this.preparingEnlistment = en;
			VolatileDemultiplexer.PoolablePrepare(this);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000109EC File Offset: 0x0000FDEC
		public override void Commit(IPromotedEnlistment en)
		{
			this.oletxEnlistment = en;
			VolatileDemultiplexer.PoolableCommit(this);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00010A08 File Offset: 0x0000FE08
		public override void Rollback(IPromotedEnlistment en)
		{
			this.oletxEnlistment = en;
			VolatileDemultiplexer.PoolableRollback(this);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00010A24 File Offset: 0x0000FE24
		public override void InDoubt(IPromotedEnlistment en)
		{
			this.oletxEnlistment = en;
			VolatileDemultiplexer.PoolableInDoubt(this);
		}
	}
}
