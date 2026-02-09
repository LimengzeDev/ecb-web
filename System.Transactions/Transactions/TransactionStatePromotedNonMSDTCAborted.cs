using System;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000039 RID: 57
	internal class TransactionStatePromotedNonMSDTCAborted : TransactionStatePromotedNonMSDTCEnded
	{
		// Token: 0x060001F6 RID: 502 RVA: 0x0000CFB8 File Offset: 0x0000C3B8
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			for (int i = 0; i < tx.phase0Volatiles.volatileEnlistmentCount; i++)
			{
				tx.phase0Volatiles.volatileEnlistments[i].twoPhaseState.InternalAborted(tx.phase0Volatiles.volatileEnlistments[i]);
			}
			for (int j = 0; j < tx.phase1Volatiles.volatileEnlistmentCount; j++)
			{
				tx.phase1Volatiles.volatileEnlistments[j].twoPhaseState.InternalAborted(tx.phase1Volatiles.volatileEnlistments[j]);
			}
			if (tx.durableEnlistment != null)
			{
				tx.durableEnlistment.State.InternalAborted(tx.durableEnlistment);
			}
			tx.FireCompletion();
			if (DiagnosticTrace.Warning)
			{
				TransactionAbortedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000D080 File Offset: 0x0000C480
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.Aborted;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000D090 File Offset: 0x0000C490
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000D0A0 File Offset: 0x0000C4A0
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			throw TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000D0D4 File Offset: 0x0000C4D4
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			throw TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000D108 File Offset: 0x0000C508
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			throw TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000D13C File Offset: 0x0000C53C
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000D14C File Offset: 0x0000C54C
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000D15C File Offset: 0x0000C55C
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000D16C File Offset: 0x0000C56C
		protected override void PromotedTransactionOutcome(InternalTransaction tx)
		{
			if (tx.innerException == null && tx.PromotedTransaction != null)
			{
				tx.innerException = tx.PromotedTransaction.InnerException;
			}
			throw TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000D1C0 File Offset: 0x0000C5C0
		internal override void CheckForFinishedTransaction(InternalTransaction tx)
		{
			throw new TransactionAbortedException(tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000D1E0 File Offset: 0x0000C5E0
		internal override void GetObjectData(InternalTransaction tx, SerializationInfo serializationInfo, StreamingContext context)
		{
			throw TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}
	}
}
