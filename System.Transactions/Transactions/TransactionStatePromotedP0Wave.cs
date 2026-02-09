using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000027 RID: 39
	internal class TransactionStatePromotedP0Wave : TransactionStatePromotedBase
	{
		// Token: 0x0600014B RID: 331 RVA: 0x0000B30C File Offset: 0x0000A70C
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000B320 File Offset: 0x0000A720
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000B348 File Offset: 0x0000A748
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
			try
			{
				TransactionState._TransactionStatePromotedCommitting.EnterState(tx);
			}
			catch (TransactionException ex)
			{
				if (tx.innerException == null)
				{
					tx.innerException = ex;
				}
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), ex);
				}
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000B3A8 File Offset: 0x0000A7A8
		internal override bool ContinuePhase0Prepares()
		{
			return true;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000B3B8 File Offset: 0x0000A7B8
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			TransactionState._TransactionStatePromotedP0Aborting.EnterState(tx);
		}
	}
}
