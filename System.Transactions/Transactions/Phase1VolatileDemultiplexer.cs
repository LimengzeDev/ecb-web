using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000061 RID: 97
	internal class Phase1VolatileDemultiplexer : VolatileDemultiplexer
	{
		// Token: 0x06000310 RID: 784 RVA: 0x00010A40 File Offset: 0x0000FE40
		public Phase1VolatileDemultiplexer(InternalTransaction transaction) : base(transaction)
		{
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00010A54 File Offset: 0x0000FE54
		protected override void InternalPrepare()
		{
			try
			{
				this.transaction.State.ChangeStatePromotedPhase1(this.transaction);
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

		// Token: 0x06000312 RID: 786 RVA: 0x00010AF8 File Offset: 0x0000FEF8
		protected override void InternalCommit()
		{
			this.oletxEnlistment.EnlistmentDone();
			this.transaction.State.ChangeStatePromotedCommitted(this.transaction);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00010B28 File Offset: 0x0000FF28
		protected override void InternalRollback()
		{
			this.oletxEnlistment.EnlistmentDone();
			this.transaction.State.ChangeStatePromotedAborted(this.transaction);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00010B58 File Offset: 0x0000FF58
		protected override void InternalInDoubt()
		{
			this.transaction.State.InDoubtFromDtc(this.transaction);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00010B7C File Offset: 0x0000FF7C
		public override void Prepare(IPromotedEnlistment en)
		{
			this.preparingEnlistment = en;
			VolatileDemultiplexer.PoolablePrepare(this);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00010B98 File Offset: 0x0000FF98
		public override void Commit(IPromotedEnlistment en)
		{
			this.oletxEnlistment = en;
			VolatileDemultiplexer.PoolableCommit(this);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00010BB4 File Offset: 0x0000FFB4
		public override void Rollback(IPromotedEnlistment en)
		{
			this.oletxEnlistment = en;
			VolatileDemultiplexer.PoolableRollback(this);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00010BD0 File Offset: 0x0000FFD0
		public override void InDoubt(IPromotedEnlistment en)
		{
			this.oletxEnlistment = en;
			VolatileDemultiplexer.PoolableInDoubt(this);
		}
	}
}
