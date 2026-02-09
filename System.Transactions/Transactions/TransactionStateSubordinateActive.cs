using System;

namespace System.Transactions
{
	// Token: 0x0200001B RID: 27
	internal class TransactionStateSubordinateActive : TransactionStateActive
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00009A34 File Offset: 0x00008E34
		internal override void EnterState(InternalTransaction tx)
		{
			base.CommonEnterState(tx);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00009A48 File Offset: 0x00008E48
		internal override void Rollback(InternalTransaction tx, Exception e)
		{
			if (tx.innerException == null)
			{
				tx.innerException = e;
			}
			((ISimpleTransactionSuperior)tx.promoter).Rollback();
			TransactionState._TransactionStateAborted.EnterState(tx);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00009A80 File Offset: 0x00008E80
		internal override Enlistment EnlistVolatile(InternalTransaction tx, IEnlistmentNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			tx.promoteState.EnterState(tx);
			return tx.State.EnlistVolatile(tx, enlistmentNotification, enlistmentOptions, atomicTransaction);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00009AAC File Offset: 0x00008EAC
		internal override Enlistment EnlistVolatile(InternalTransaction tx, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			tx.promoteState.EnterState(tx);
			return tx.State.EnlistVolatile(tx, enlistmentNotification, enlistmentOptions, atomicTransaction);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00009AD8 File Offset: 0x00008ED8
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			tx.promoteState.EnterState(tx);
			return tx.State.get_Status(tx);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00009B00 File Offset: 0x00008F00
		internal override void AddOutcomeRegistrant(InternalTransaction tx, TransactionCompletedEventHandler transactionCompletedDelegate)
		{
			tx.promoteState.EnterState(tx);
			tx.State.AddOutcomeRegistrant(tx, transactionCompletedDelegate);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00009B28 File Offset: 0x00008F28
		internal override bool EnlistPromotableSinglePhase(InternalTransaction tx, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Transaction atomicTransaction, Guid promoterType)
		{
			return false;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00009B38 File Offset: 0x00008F38
		internal override void CreateBlockingClone(InternalTransaction tx)
		{
			tx.promoteState.EnterState(tx);
			tx.State.CreateBlockingClone(tx);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00009B60 File Offset: 0x00008F60
		internal override void CreateAbortingClone(InternalTransaction tx)
		{
			tx.promoteState.EnterState(tx);
			tx.State.CreateAbortingClone(tx);
		}
	}
}
