using System;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000056 RID: 86
	internal class VolatileEnlistmentPreparing : VolatileEnlistmentState
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x0000FD28 File Offset: 0x0000F128
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
			Monitor.Exit(enlistment.Transaction);
			try
			{
				if (DiagnosticTrace.Verbose)
				{
					EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceLtm"), enlistment.EnlistmentTraceId, NotificationCall.Prepare);
				}
				enlistment.EnlistmentNotification.Prepare(enlistment.PreparingEnlistment);
			}
			finally
			{
				Monitor.Enter(enlistment.Transaction);
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000FDA0 File Offset: 0x0000F1A0
		internal override void EnlistmentDone(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentDone.EnterState(enlistment);
			enlistment.FinishEnlistment();
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000FDC0 File Offset: 0x0000F1C0
		internal override void Prepared(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentPrepared.EnterState(enlistment);
			enlistment.FinishEnlistment();
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000FDE0 File Offset: 0x0000F1E0
		internal override void ForceRollback(InternalEnlistment enlistment, Exception e)
		{
			VolatileEnlistmentState._VolatileEnlistmentEnded.EnterState(enlistment);
			enlistment.Transaction.State.ChangeStateTransactionAborted(enlistment.Transaction, e);
			enlistment.FinishEnlistment();
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000FE18 File Offset: 0x0000F218
		internal override void ChangeStatePreparing(InternalEnlistment enlistment)
		{
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000FE28 File Offset: 0x0000F228
		internal override void InternalAborted(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentPreparingAborting.EnterState(enlistment);
		}
	}
}
