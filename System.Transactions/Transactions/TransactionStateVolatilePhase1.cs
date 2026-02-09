using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200001D RID: 29
	internal class TransactionStateVolatilePhase1 : ActiveStates
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x00009F64 File Offset: 0x00009364
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			tx.committableTransaction.complete = true;
			if (tx.phase1Volatiles.dependentClones != 0)
			{
				TransactionState._TransactionStateAborted.EnterState(tx);
				return;
			}
			if (tx.phase1Volatiles.volatileEnlistmentCount == 1 && tx.durableEnlistment == null && tx.phase1Volatiles.volatileEnlistments[0].SinglePhaseNotification != null)
			{
				TransactionState._TransactionStateVolatileSPC.EnterState(tx);
				return;
			}
			if (tx.phase1Volatiles.volatileEnlistmentCount > 0)
			{
				for (int i = 0; i < tx.phase1Volatiles.volatileEnlistmentCount; i++)
				{
					tx.phase1Volatiles.volatileEnlistments[i].twoPhaseState.ChangeStatePreparing(tx.phase1Volatiles.volatileEnlistments[i]);
					if (!tx.State.ContinuePhase1Prepares())
					{
						return;
					}
				}
				return;
			}
			TransactionState._TransactionStateSPC.EnterState(tx);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000A034 File Offset: 0x00009434
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			this.ChangeStateTransactionAborted(tx, e);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000A04C File Offset: 0x0000944C
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			TransactionState._TransactionStateAborted.EnterState(tx);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000A074 File Offset: 0x00009474
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
			TransactionState._TransactionStateSPC.EnterState(tx);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000A08C File Offset: 0x0000948C
		internal override bool ContinuePhase1Prepares()
		{
			return true;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000A09C File Offset: 0x0000949C
		internal override void Timeout(InternalTransaction tx)
		{
			if (DiagnosticTrace.Warning)
			{
				TransactionTimeoutTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
			TimeoutException e = new TimeoutException(SR.GetString("TraceTransactionTimeout"));
			this.Rollback(tx, e);
		}
	}
}
