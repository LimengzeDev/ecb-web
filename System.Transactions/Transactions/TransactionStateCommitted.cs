using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000022 RID: 34
	internal class TransactionStateCommitted : TransactionStateEnded
	{
		// Token: 0x0600011B RID: 283 RVA: 0x0000A4F0 File Offset: 0x000098F0
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			base.CommonEnterState(tx);
			for (int i = 0; i < tx.phase0Volatiles.volatileEnlistmentCount; i++)
			{
				tx.phase0Volatiles.volatileEnlistments[i].twoPhaseState.InternalCommitted(tx.phase0Volatiles.volatileEnlistments[i]);
			}
			for (int j = 0; j < tx.phase1Volatiles.volatileEnlistmentCount; j++)
			{
				tx.phase1Volatiles.volatileEnlistments[j].twoPhaseState.InternalCommitted(tx.phase1Volatiles.volatileEnlistments[j]);
			}
			TransactionManager.TransactionTable.Remove(tx);
			if (DiagnosticTrace.Verbose)
			{
				TransactionCommittedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
			tx.FireCompletion();
			if (tx.asyncCommit)
			{
				tx.SignalAsyncCompletion();
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000A5BC File Offset: 0x000099BC
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.Committed;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000A5CC File Offset: 0x000099CC
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000A5F4 File Offset: 0x000099F4
		internal override void EndCommit(InternalTransaction tx)
		{
		}
	}
}
