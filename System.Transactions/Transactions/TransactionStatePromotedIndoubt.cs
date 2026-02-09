using System;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000031 RID: 49
	internal class TransactionStatePromotedIndoubt : TransactionStatePromotedEnded
	{
		// Token: 0x0600019C RID: 412 RVA: 0x0000BF90 File Offset: 0x0000B390
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			if (tx.phase1Volatiles.VolatileDemux != null)
			{
				tx.phase1Volatiles.VolatileDemux.BroadcastInDoubt(ref tx.phase1Volatiles);
			}
			if (tx.phase0Volatiles.VolatileDemux != null)
			{
				tx.phase0Volatiles.VolatileDemux.BroadcastInDoubt(ref tx.phase0Volatiles);
			}
			tx.FireCompletion();
			if (DiagnosticTrace.Warning)
			{
				TransactionInDoubtTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000C00C File Offset: 0x0000B40C
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.InDoubt;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000C01C File Offset: 0x0000B41C
		internal override void RestartCommitIfNeeded(InternalTransaction tx)
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000C02C File Offset: 0x0000B42C
		internal override void ChangeStatePromotedPhase0(InternalTransaction tx)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000C060 File Offset: 0x0000B460
		internal override void ChangeStatePromotedPhase1(InternalTransaction tx)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000C094 File Offset: 0x0000B494
		internal override void InDoubtFromDtc(InternalTransaction tx)
		{
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000C0A4 File Offset: 0x0000B4A4
		internal override void InDoubtFromEnlistment(InternalTransaction tx)
		{
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000C0B4 File Offset: 0x0000B4B4
		protected override void PromotedTransactionOutcome(InternalTransaction tx)
		{
			if (tx.innerException == null && tx.PromotedTransaction != null)
			{
				tx.innerException = tx.PromotedTransaction.InnerException;
			}
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000C108 File Offset: 0x0000B508
		internal override void CheckForFinishedTransaction(InternalTransaction tx)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000C13C File Offset: 0x0000B53C
		internal override void GetObjectData(InternalTransaction tx, SerializationInfo serializationInfo, StreamingContext context)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000C170 File Offset: 0x0000B570
		internal override void ChangeStatePromotedAborted(InternalTransaction tx)
		{
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000C180 File Offset: 0x0000B580
		internal override void ChangeStatePromotedCommitted(InternalTransaction tx)
		{
		}
	}
}
