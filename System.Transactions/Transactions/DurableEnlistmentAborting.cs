using System;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000050 RID: 80
	internal class DurableEnlistmentAborting : DurableEnlistmentState
	{
		// Token: 0x0600029E RID: 670 RVA: 0x0000F434 File Offset: 0x0000E834
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
			Monitor.Exit(enlistment.Transaction);
			try
			{
				if (DiagnosticTrace.Verbose)
				{
					EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceLtm"), enlistment.EnlistmentTraceId, NotificationCall.Rollback);
				}
				if (enlistment.SinglePhaseNotification != null)
				{
					enlistment.SinglePhaseNotification.Rollback(enlistment.SinglePhaseEnlistment);
				}
				else
				{
					enlistment.PromotableSinglePhaseNotification.Rollback(enlistment.SinglePhaseEnlistment);
				}
			}
			finally
			{
				Monitor.Enter(enlistment.Transaction);
			}
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000F4C8 File Offset: 0x0000E8C8
		internal override void Aborted(InternalEnlistment enlistment, Exception e)
		{
			if (enlistment.Transaction.innerException == null)
			{
				enlistment.Transaction.innerException = e;
			}
			DurableEnlistmentState._DurableEnlistmentEnded.EnterState(enlistment);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000F4FC File Offset: 0x0000E8FC
		internal override void EnlistmentDone(InternalEnlistment enlistment)
		{
			DurableEnlistmentState._DurableEnlistmentEnded.EnterState(enlistment);
		}
	}
}
