using System;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200002F RID: 47
	internal class TransactionStatePromotedAborted : TransactionStatePromotedEnded
	{
		// Token: 0x06000182 RID: 386 RVA: 0x0000BC0C File Offset: 0x0000B00C
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			if (tx.phase1Volatiles.VolatileDemux != null)
			{
				tx.phase1Volatiles.VolatileDemux.BroadcastRollback(ref tx.phase1Volatiles);
			}
			if (tx.phase0Volatiles.VolatileDemux != null)
			{
				tx.phase0Volatiles.VolatileDemux.BroadcastRollback(ref tx.phase0Volatiles);
			}
			tx.FireCompletion();
			if (DiagnosticTrace.Warning)
			{
				TransactionAbortedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000BC88 File Offset: 0x0000B088
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.Aborted;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000BC98 File Offset: 0x0000B098
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000BCA8 File Offset: 0x0000B0A8
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			throw TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000BCDC File Offset: 0x0000B0DC
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			throw TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000BD10 File Offset: 0x0000B110
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			throw TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000BD44 File Offset: 0x0000B144
		internal override void RestartCommitIfNeeded(InternalTransaction tx)
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000BD54 File Offset: 0x0000B154
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000BD64 File Offset: 0x0000B164
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000BD74 File Offset: 0x0000B174
		internal override void ChangeStatePromotedPhase0(InternalTransaction tx)
		{
			throw new TransactionAbortedException(tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000BD94 File Offset: 0x0000B194
		internal override void ChangeStatePromotedPhase1(InternalTransaction tx)
		{
			throw new TransactionAbortedException(tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000BDB4 File Offset: 0x0000B1B4
		internal override void ChangeStatePromotedAborted(InternalTransaction tx)
		{
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000BDC4 File Offset: 0x0000B1C4
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000BDD4 File Offset: 0x0000B1D4
		protected override void PromotedTransactionOutcome(InternalTransaction tx)
		{
			if (tx.innerException == null && tx.PromotedTransaction != null)
			{
				tx.innerException = tx.PromotedTransaction.InnerException;
			}
			throw TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000BE28 File Offset: 0x0000B228
		internal override void CheckForFinishedTransaction(InternalTransaction tx)
		{
			throw new TransactionAbortedException(tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000BE48 File Offset: 0x0000B248
		internal override void GetObjectData(InternalTransaction tx, SerializationInfo serializationInfo, StreamingContext context)
		{
			throw TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000BE7C File Offset: 0x0000B27C
		internal override void InDoubtFromDtc(InternalTransaction tx)
		{
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000BE8C File Offset: 0x0000B28C
		internal override void InDoubtFromEnlistment(InternalTransaction tx)
		{
		}
	}
}
