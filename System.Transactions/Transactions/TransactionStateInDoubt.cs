using System;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000023 RID: 35
	internal class TransactionStateInDoubt : TransactionStateEnded
	{
		// Token: 0x06000120 RID: 288 RVA: 0x0000A618 File Offset: 0x00009A18
		internal override void EnterState(InternalTransaction tx)
		{
			base.EnterState(tx);
			base.CommonEnterState(tx);
			for (int i = 0; i < tx.phase0Volatiles.volatileEnlistmentCount; i++)
			{
				tx.phase0Volatiles.volatileEnlistments[i].twoPhaseState.InternalIndoubt(tx.phase0Volatiles.volatileEnlistments[i]);
			}
			for (int j = 0; j < tx.phase1Volatiles.volatileEnlistmentCount; j++)
			{
				tx.phase1Volatiles.volatileEnlistments[j].twoPhaseState.InternalIndoubt(tx.phase1Volatiles.volatileEnlistments[j]);
			}
			TransactionManager.TransactionTable.Remove(tx);
			if (DiagnosticTrace.Warning)
			{
				TransactionInDoubtTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
			tx.FireCompletion();
			if (tx.asyncCommit)
			{
				tx.SignalAsyncCompletion();
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000A6E4 File Offset: 0x00009AE4
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			return TransactionStatus.InDoubt;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000A6F4 File Offset: 0x00009AF4
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000A71C File Offset: 0x00009B1C
		internal override void EndCommit(InternalTransaction tx)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000A750 File Offset: 0x00009B50
		internal override void CheckForFinishedTransaction(InternalTransaction tx)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000A784 File Offset: 0x00009B84
		internal override void GetObjectData(InternalTransaction tx, SerializationInfo serializationInfo, StreamingContext context)
		{
			throw TransactionInDoubtException.Create(SR.GetString("TraceSourceBase"), SR.GetString("TransactionIndoubt"), tx.innerException, tx.DistributedTxId);
		}
	}
}
