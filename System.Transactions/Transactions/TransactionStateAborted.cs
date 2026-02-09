using System;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000021 RID: 33
	internal class TransactionStateAborted : TransactionStateEnded
	{
		// Token: 0x06000109 RID: 265 RVA: 0x0000A2B8 File Offset: 0x000096B8
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			base.CommonEnterState(tx);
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
			TransactionManager.TransactionTable.Remove(tx);
			if (DiagnosticTrace.Warning)
			{
				TransactionAbortedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
			tx.FireCompletion();
			if (tx.asyncCommit)
			{
				tx.SignalAsyncCompletion();
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000A3A0 File Offset: 0x000097A0
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.Aborted;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000A3B0 File Offset: 0x000097B0
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000A3C0 File Offset: 0x000097C0
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			throw this.CreateTransactionAbortedException(tx);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000A3D4 File Offset: 0x000097D4
		internal override void EndCommit(InternalTransaction tx)
		{
			throw this.CreateTransactionAbortedException(tx);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000A3E8 File Offset: 0x000097E8
		internal override void RestartCommitIfNeeded(InternalTransaction tx)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000A3F8 File Offset: 0x000097F8
		internal override void Timeout(InternalTransaction tx)
		{
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000A408 File Offset: 0x00009808
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000A418 File Offset: 0x00009818
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000A428 File Offset: 0x00009828
		internal override void ChangeStateTransactionAborted(InternalTransaction tx, Exception e)
		{
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000A438 File Offset: 0x00009838
		internal override void ChangeStatePromotedAborted(InternalTransaction tx)
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000A448 File Offset: 0x00009848
		internal override void ChangeStateAbortedDuringPromotion(InternalTransaction tx)
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000A458 File Offset: 0x00009858
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			throw this.CreateTransactionAbortedException(tx);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000A46C File Offset: 0x0000986C
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			throw this.CreateTransactionAbortedException(tx);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000A480 File Offset: 0x00009880
		internal override void GetObjectData(InternalTransaction tx, SerializationInfo serializationInfo, StreamingContext context)
		{
			throw this.CreateTransactionAbortedException(tx);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000A494 File Offset: 0x00009894
		internal override void CheckForFinishedTransaction(InternalTransaction tx)
		{
			throw this.CreateTransactionAbortedException(tx);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000A4A8 File Offset: 0x000098A8
		private TransactionException CreateTransactionAbortedException(InternalTransaction tx)
		{
			return TransactionAbortedException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}
	}
}
