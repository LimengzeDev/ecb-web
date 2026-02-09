using System;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200005C RID: 92
	internal class VolatileEnlistmentInDoubt : VolatileEnlistmentState
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x0001025C File Offset: 0x0000F65C
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
			Monitor.Exit(enlistment.Transaction);
			try
			{
				if (DiagnosticTrace.Verbose)
				{
					EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceLtm"), enlistment.EnlistmentTraceId, NotificationCall.InDoubt);
				}
				enlistment.EnlistmentNotification.InDoubt(enlistment.PreparingEnlistment);
			}
			finally
			{
				Monitor.Enter(enlistment.Transaction);
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x000102D4 File Offset: 0x0000F6D4
		internal override void EnlistmentDone(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentEnded.EnterState(enlistment);
		}
	}
}
