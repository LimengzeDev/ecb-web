using System;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000057 RID: 87
	internal class VolatileEnlistmentSPC : VolatileEnlistmentState
	{
		// Token: 0x060002CB RID: 715 RVA: 0x0000FE54 File Offset: 0x0000F254
		internal override void EnterState(InternalEnlistment enlistment)
		{
			bool flag = false;
			enlistment.State = this;
			if (DiagnosticTrace.Verbose)
			{
				EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceLtm"), enlistment.EnlistmentTraceId, NotificationCall.SinglePhaseCommit);
			}
			Monitor.Exit(enlistment.Transaction);
			try
			{
				enlistment.SinglePhaseNotification.SinglePhaseCommit(enlistment.SinglePhaseEnlistment);
				flag = true;
			}
			finally
			{
				if (!flag)
				{
					enlistment.SinglePhaseEnlistment.InDoubt();
				}
				Monitor.Enter(enlistment.Transaction);
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000FEE0 File Offset: 0x0000F2E0
		internal override void EnlistmentDone(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentEnded.EnterState(enlistment);
			enlistment.Transaction.State.ChangeStateTransactionCommitted(enlistment.Transaction);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000FF10 File Offset: 0x0000F310
		internal override void Committed(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentEnded.EnterState(enlistment);
			enlistment.Transaction.State.ChangeStateTransactionCommitted(enlistment.Transaction);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000FF40 File Offset: 0x0000F340
		internal override void Aborted(InternalEnlistment enlistment, Exception e)
		{
			VolatileEnlistmentState._VolatileEnlistmentEnded.EnterState(enlistment);
			enlistment.Transaction.State.ChangeStateTransactionAborted(enlistment.Transaction, e);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000FF70 File Offset: 0x0000F370
		internal override void InDoubt(InternalEnlistment enlistment, Exception e)
		{
			VolatileEnlistmentState._VolatileEnlistmentEnded.EnterState(enlistment);
			if (enlistment.Transaction.innerException == null)
			{
				enlistment.Transaction.innerException = e;
			}
			enlistment.Transaction.State.InDoubtFromEnlistment(enlistment.Transaction);
		}
	}
}
