using System;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000040 RID: 64
	internal class TransactionStateDelegatedCommitting : TransactionStatePromotedCommitting
	{
		// Token: 0x06000222 RID: 546 RVA: 0x0000DA60 File Offset: 0x0000CE60
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			Monitor.Exit(tx);
			if (DiagnosticTrace.Verbose)
			{
				EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.durableEnlistment.EnlistmentTraceId, NotificationCall.SinglePhaseCommit);
			}
			try
			{
				tx.durableEnlistment.PromotableSinglePhaseNotification.SinglePhaseCommit(tx.durableEnlistment.SinglePhaseEnlistment);
			}
			finally
			{
				Monitor.Enter(tx);
			}
		}
	}
}
