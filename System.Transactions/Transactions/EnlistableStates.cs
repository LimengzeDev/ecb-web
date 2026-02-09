using System;
using System.Runtime.Serialization;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000019 RID: 25
	internal abstract class EnlistableStates : ActiveStates
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x000095CC File Offset: 0x000089CC
		internal override Enlistment EnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			tx.ThrowIfPromoterTypeIsNotMSDTC();
			tx.promoteState.EnterState(tx);
			return tx.State.EnlistDurable(tx, resourceManagerIdentifier, enlistmentNotification, enlistmentOptions, atomicTransaction);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00009600 File Offset: 0x00008A00
		internal override Enlistment EnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			tx.ThrowIfPromoterTypeIsNotMSDTC();
			if (tx.durableEnlistment != null || (enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) != EnlistmentOptions.None)
			{
				tx.promoteState.EnterState(tx);
				return tx.State.EnlistDurable(tx, resourceManagerIdentifier, enlistmentNotification, enlistmentOptions, atomicTransaction);
			}
			Enlistment enlistment = new Enlistment(resourceManagerIdentifier, tx, enlistmentNotification, enlistmentNotification, atomicTransaction);
			tx.durableEnlistment = enlistment.InternalEnlistment;
			DurableEnlistmentState._DurableEnlistmentActive.EnterState(tx.durableEnlistment);
			if (DiagnosticTrace.Information)
			{
				EnlistmentTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.durableEnlistment.EnlistmentTraceId, EnlistmentType.Durable, EnlistmentOptions.None);
			}
			return enlistment;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000968C File Offset: 0x00008A8C
		internal override void Timeout(InternalTransaction tx)
		{
			if (DiagnosticTrace.Warning)
			{
				TransactionTimeoutTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.TransactionTraceId);
			}
			TimeoutException e = new TimeoutException(SR.GetString("TraceTransactionTimeout"));
			this.Rollback(tx, e);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000096D0 File Offset: 0x00008AD0
		internal override void GetObjectData(InternalTransaction tx, SerializationInfo serializationInfo, StreamingContext context)
		{
			tx.ThrowIfPromoterTypeIsNotMSDTC();
			tx.promoteState.EnterState(tx);
			tx.State.GetObjectData(tx, serializationInfo, context);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00009700 File Offset: 0x00008B00
		internal override void CompleteBlockingClone(InternalTransaction tx)
		{
			tx.phase0Volatiles.dependentClones = tx.phase0Volatiles.dependentClones - 1;
			if (tx.phase0Volatiles.preparedVolatileEnlistments == tx.phase0VolatileWaveCount + tx.phase0Volatiles.dependentClones)
			{
				tx.State.Phase0VolatilePrepareDone(tx);
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00009748 File Offset: 0x00008B48
		internal override void CompleteAbortingClone(InternalTransaction tx)
		{
			tx.phase1Volatiles.dependentClones = tx.phase1Volatiles.dependentClones - 1;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00009768 File Offset: 0x00008B68
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			tx.phase0Volatiles.dependentClones = tx.phase0Volatiles.dependentClones + 1;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00009788 File Offset: 0x00008B88
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			tx.phase1Volatiles.dependentClones = tx.phase1Volatiles.dependentClones + 1;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000097A8 File Offset: 0x00008BA8
		internal override void Promote(InternalTransaction tx)
		{
			tx.promoteState.EnterState(tx);
			tx.State.CheckForFinishedTransaction(tx);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000097D0 File Offset: 0x00008BD0
		internal override byte[] PromotedToken(InternalTransaction tx)
		{
			if (tx.promotedToken == null)
			{
				tx.promoteState.EnterState(tx);
				tx.State.CheckForFinishedTransaction(tx);
			}
			return tx.promotedToken;
		}
	}
}
