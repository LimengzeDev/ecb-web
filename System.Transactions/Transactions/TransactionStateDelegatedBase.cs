using System;
using System.Collections;
using System.Transactions.Diagnostics;
using System.Transactions.Oletx;

namespace System.Transactions
{
	// Token: 0x02000032 RID: 50
	internal abstract class TransactionStateDelegatedBase : TransactionStatePromoted
	{
		// Token: 0x060001A9 RID: 425 RVA: 0x0000C1A4 File Offset: 0x0000B5A4
		internal override void EnterState(InternalTransaction tx)
		{
			if (tx.outcomeSource.isoLevel == IsolationLevel.Snapshot)
			{
				throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("CannotPromoteSnapshot"), null, (tx == null) ? Guid.Empty : tx.DistributedTxId);
			}
			base.CommonEnterState(tx);
			OletxTransaction oletxTransaction = null;
			try
			{
				if (DiagnosticTrace.Verbose && tx.durableEnlistment != null)
				{
					EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.durableEnlistment.EnlistmentTraceId, NotificationCall.Promote);
				}
				oletxTransaction = TransactionState._TransactionStatePSPEOperation.PSPEPromote(tx);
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
				if (oletxTransaction == null)
				{
					tx.State.ChangeStateAbortedDuringPromotion(tx);
				}
			}
			if (oletxTransaction == null)
			{
				return;
			}
			if (tx.PromotedTransaction != oletxTransaction)
			{
				tx.PromotedTransaction = oletxTransaction;
				Hashtable promotedTransactionTable = TransactionManager.PromotedTransactionTable;
				Hashtable obj = promotedTransactionTable;
				lock (obj)
				{
					tx.finalizedObject = new FinalizedObject(tx, tx.PromotedTransaction.Identifier);
					WeakReference value = new WeakReference(tx.outcomeSource, false);
					promotedTransactionTable[tx.PromotedTransaction.Identifier] = value;
				}
				TransactionManager.FireDistributedTransactionStarted(tx.outcomeSource);
				if (DiagnosticTrace.Information)
				{
					TransactionPromotedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId, oletxTransaction.TransactionTraceId);
				}
				this.PromoteEnlistmentsAndOutcome(tx);
			}
		}
	}
}
