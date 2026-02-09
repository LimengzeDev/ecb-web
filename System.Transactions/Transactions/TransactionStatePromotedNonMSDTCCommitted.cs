using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200003A RID: 58
	internal class TransactionStatePromotedNonMSDTCCommitted : TransactionStatePromotedNonMSDTCEnded
	{
		// Token: 0x06000203 RID: 515 RVA: 0x0000D228 File Offset: 0x0000C628
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			for (int i = 0; i < tx.phase0Volatiles.volatileEnlistmentCount; i++)
			{
				tx.phase0Volatiles.volatileEnlistments[i].twoPhaseState.InternalCommitted(tx.phase0Volatiles.volatileEnlistments[i]);
			}
			for (int j = 0; j < tx.phase1Volatiles.volatileEnlistmentCount; j++)
			{
				tx.phase1Volatiles.volatileEnlistments[j].twoPhaseState.InternalCommitted(tx.phase1Volatiles.volatileEnlistments[j]);
			}
			tx.FireCompletion();
			if (DiagnosticTrace.Verbose)
			{
				TransactionCommittedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000D2D4 File Offset: 0x0000C6D4
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.Committed;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000D2E4 File Offset: 0x0000C6E4
		protected override void PromotedTransactionOutcome(InternalTransaction tx)
		{
		}
	}
}
