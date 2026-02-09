using System;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200005B RID: 91
	internal class VolatileEnlistmentCommitting : VolatileEnlistmentState
	{
		// Token: 0x060002E2 RID: 738 RVA: 0x000101B8 File Offset: 0x0000F5B8
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
			Monitor.Exit(enlistment.Transaction);
			try
			{
				if (DiagnosticTrace.Verbose)
				{
					EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceLtm"), enlistment.EnlistmentTraceId, NotificationCall.Commit);
				}
				enlistment.EnlistmentNotification.Commit(enlistment.Enlistment);
			}
			finally
			{
				Monitor.Enter(enlistment.Transaction);
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00010230 File Offset: 0x0000F630
		internal override void EnlistmentDone(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentEnded.EnterState(enlistment);
		}
	}
}
