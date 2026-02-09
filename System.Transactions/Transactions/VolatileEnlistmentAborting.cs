using System;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200005A RID: 90
	internal class VolatileEnlistmentAborting : VolatileEnlistmentState
	{
		// Token: 0x060002DD RID: 733 RVA: 0x000100F4 File Offset: 0x0000F4F4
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
				enlistment.EnlistmentNotification.Rollback(enlistment.SinglePhaseEnlistment);
			}
			finally
			{
				Monitor.Enter(enlistment.Transaction);
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0001016C File Offset: 0x0000F56C
		internal override void ChangeStatePreparing(InternalEnlistment enlistment)
		{
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0001017C File Offset: 0x0000F57C
		internal override void EnlistmentDone(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentEnded.EnterState(enlistment);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00010194 File Offset: 0x0000F594
		internal override void InternalAborted(InternalEnlistment enlistment)
		{
		}
	}
}
