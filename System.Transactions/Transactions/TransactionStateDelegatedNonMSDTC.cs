using System;
using System.Transactions.Diagnostics;
using System.Transactions.Oletx;

namespace System.Transactions
{
	// Token: 0x0200003C RID: 60
	internal class TransactionStateDelegatedNonMSDTC : TransactionStatePromotedNonMSDTCBase
	{
		// Token: 0x06000211 RID: 529 RVA: 0x0000D564 File Offset: 0x0000C964
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
			try
			{
				if (DiagnosticTrace.Verbose && tx.durableEnlistment != null)
				{
					EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.durableEnlistment.EnlistmentTraceId, NotificationCall.Promote);
				}
				OletxTransaction oletxTransaction = TransactionState._TransactionStatePSPEOperation.PSPEPromote(tx);
			}
			catch (TransactionPromotionException ex)
			{
				tx.innerException = ex;
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), ex);
				}
			}
			finally
			{
				if (tx.promotedToken == null)
				{
					tx.State.ChangeStateAbortedDuringPromotion(tx);
				}
			}
		}
	}
}
