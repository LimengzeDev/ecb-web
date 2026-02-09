using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000030 RID: 48
	internal class TransactionStatePromotedCommitted : TransactionStatePromotedEnded
	{
		// Token: 0x06000195 RID: 405 RVA: 0x0000BEB0 File Offset: 0x0000B2B0
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			if (tx.phase1Volatiles.VolatileDemux != null)
			{
				tx.phase1Volatiles.VolatileDemux.BroadcastCommitted(ref tx.phase1Volatiles);
			}
			if (tx.phase0Volatiles.VolatileDemux != null)
			{
				tx.phase0Volatiles.VolatileDemux.BroadcastCommitted(ref tx.phase0Volatiles);
			}
			tx.FireCompletion();
			if (DiagnosticTrace.Verbose)
			{
				TransactionCommittedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000BF2C File Offset: 0x0000B32C
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.Committed;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000BF3C File Offset: 0x0000B33C
		internal override void ChangeStatePromotedCommitted(InternalTransaction tx)
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000BF4C File Offset: 0x0000B34C
		protected override void PromotedTransactionOutcome(InternalTransaction tx)
		{
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000BF5C File Offset: 0x0000B35C
		internal override void InDoubtFromDtc(InternalTransaction tx)
		{
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000BF6C File Offset: 0x0000B36C
		internal override void InDoubtFromEnlistment(InternalTransaction tx)
		{
		}
	}
}
