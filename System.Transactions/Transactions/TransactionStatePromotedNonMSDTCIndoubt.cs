using System;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200003B RID: 59
	internal class TransactionStatePromotedNonMSDTCIndoubt : TransactionStatePromotedNonMSDTCEnded
	{
		// Token: 0x06000207 RID: 519 RVA: 0x0000D308 File Offset: 0x0000C708
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			for (int i = 0; i < tx.phase0Volatiles.volatileEnlistmentCount; i++)
			{
				tx.phase0Volatiles.volatileEnlistments[i].twoPhaseState.InternalIndoubt(tx.phase0Volatiles.volatileEnlistments[i]);
			}
			for (int j = 0; j < tx.phase1Volatiles.volatileEnlistmentCount; j++)
			{
				tx.phase1Volatiles.volatileEnlistments[j].twoPhaseState.InternalIndoubt(tx.phase1Volatiles.volatileEnlistments[j]);
			}
			tx.FireCompletion();
			if (DiagnosticTrace.Warning)
			{
				TransactionInDoubtTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000D3B4 File Offset: 0x0000C7B4
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.InDoubt;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000D3C4 File Offset: 0x0000C7C4
		internal override void ChangeStatePromotedPhase0(InternalTransaction tx)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000D3F8 File Offset: 0x0000C7F8
		internal override void ChangeStatePromotedPhase1(InternalTransaction tx)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000D42C File Offset: 0x0000C82C
		protected override void PromotedTransactionOutcome(InternalTransaction tx)
		{
			if (tx.innerException == null && tx.PromotedTransaction != null)
			{
				tx.innerException = tx.PromotedTransaction.InnerException;
			}
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000D480 File Offset: 0x0000C880
		internal override void CheckForFinishedTransaction(InternalTransaction tx)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000D4B4 File Offset: 0x0000C8B4
		internal override void GetObjectData(InternalTransaction tx, SerializationInfo serializationInfo, StreamingContext context)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000D4E8 File Offset: 0x0000C8E8
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000D51C File Offset: 0x0000C91C
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceLtm"), SR.GetString("TransactionAborted"), tx.innerException, tx.DistributedTxId);
		}
	}
}
