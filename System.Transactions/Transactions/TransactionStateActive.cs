using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x0200001A RID: 26
	internal class TransactionStateActive : EnlistableStates
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00009818 File Offset: 0x00008C18
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000982C File Offset: 0x00008C2C
		internal override void BeginCommit(InternalTransaction tx, bool asyncCommit, AsyncCallback asyncCallback, object asyncState)
		{
			tx.asyncCommit = asyncCommit;
			tx.asyncCallback = asyncCallback;
			tx.asyncState = asyncState;
			TransactionState._TransactionStatePhase0.EnterState(tx);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000985C File Offset: 0x00008C5C
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			TransactionState._TransactionStateAborted.EnterState(tx);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00009884 File Offset: 0x00008C84
		internal override Enlistment EnlistVolatile(InternalTransaction tx, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			Enlistment enlistment = new Enlistment(tx, enlistmentNotification, null, atomicTransaction, enlistmentOptions);
			if ((enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) != EnlistmentOptions.None)
			{
				base.AddVolatileEnlistment(ref tx.phase0Volatiles, enlistment);
			}
			else
			{
				base.AddVolatileEnlistment(ref tx.phase1Volatiles, enlistment);
			}
			if (DiagnosticTrace.Information)
			{
				EnlistmentTraceRecord.Trace(SR.GetString("TraceSourceLtm"), enlistment.InternalEnlistment.EnlistmentTraceId, EnlistmentType.Volatile, enlistmentOptions);
			}
			return enlistment;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000098E4 File Offset: 0x00008CE4
		internal override Enlistment EnlistVolatile(InternalTransaction tx, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			Enlistment enlistment = new Enlistment(tx, enlistmentNotification, enlistmentNotification, atomicTransaction, enlistmentOptions);
			if ((enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) != EnlistmentOptions.None)
			{
				base.AddVolatileEnlistment(ref tx.phase0Volatiles, enlistment);
			}
			else
			{
				base.AddVolatileEnlistment(ref tx.phase1Volatiles, enlistment);
			}
			if (DiagnosticTrace.Information)
			{
				EnlistmentTraceRecord.Trace(SR.GetString("TraceSourceLtm"), enlistment.InternalEnlistment.EnlistmentTraceId, EnlistmentType.Volatile, enlistmentOptions);
			}
			return enlistment;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00009944 File Offset: 0x00008D44
		internal override bool EnlistPromotableSinglePhase(InternalTransaction tx, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Transaction atomicTransaction, Guid promoterType)
		{
			if (tx.durableEnlistment != null)
			{
				return false;
			}
			TransactionState._TransactionStatePSPEOperation.PSPEInitialize(tx, promotableSinglePhaseNotification, promoterType);
			Enlistment enlistment = new Enlistment(tx, promotableSinglePhaseNotification, atomicTransaction);
			tx.durableEnlistment = enlistment.InternalEnlistment;
			if (DiagnosticTrace.Information)
			{
				EnlistmentTraceRecord.Trace(SR.GetString("TraceSourceLtm"), tx.durableEnlistment.EnlistmentTraceId, EnlistmentType.PromotableSinglePhase, EnlistmentOptions.None);
			}
			tx.promoter = promotableSinglePhaseNotification;
			if (tx.promoterType == TransactionInterop.PromoterTypeDtc)
			{
				tx.promoteState = TransactionState._TransactionStateDelegated;
			}
			else
			{
				tx.promoteState = TransactionState._TransactionStateDelegatedNonMSDTC;
			}
			DurableEnlistmentState._DurableEnlistmentActive.EnterState(tx.durableEnlistment);
			return true;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000099E4 File Offset: 0x00008DE4
		internal override void Phase0VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000099F4 File Offset: 0x00008DF4
		internal override void Phase1VolatilePrepareDone(InternalTransaction tx)
		{
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00009A04 File Offset: 0x00008E04
		internal override void DisposeRoot(InternalTransaction tx)
		{
			tx.State.Rollback(tx, null);
		}
	}
}
