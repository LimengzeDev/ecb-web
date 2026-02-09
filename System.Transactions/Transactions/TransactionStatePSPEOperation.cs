using System;
using System.Transactions.Oletx;

namespace System.Transactions
{
	// Token: 0x0200003E RID: 62
	internal class TransactionStatePSPEOperation : TransactionState
	{
		// Token: 0x06000218 RID: 536 RVA: 0x0000D6BC File Offset: 0x0000CABC
		internal override void EnterState(InternalTransaction tx)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000D6D0 File Offset: 0x0000CAD0
		internal override TransactionStatus get_Status(InternalTransaction tx)
		{
			throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000D6F8 File Offset: 0x0000CAF8
		internal void PSPEInitialize(InternalTransaction tx, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Guid promoterType)
		{
			base.CommonEnterState(tx);
			try
			{
				promotableSinglePhaseNotification.Initialize();
				tx.promoterType = promoterType;
			}
			finally
			{
				TransactionState._TransactionStateActive.CommonEnterState(tx);
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000D744 File Offset: 0x0000CB44
		internal void Phase0PSPEInitialize(InternalTransaction tx, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Guid promoterType)
		{
			base.CommonEnterState(tx);
			try
			{
				promotableSinglePhaseNotification.Initialize();
				tx.promoterType = promoterType;
			}
			finally
			{
				TransactionState._TransactionStatePhase0.CommonEnterState(tx);
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000D790 File Offset: 0x0000CB90
		internal OletxTransaction PSPEPromote(InternalTransaction tx)
		{
			bool flag = true;
			TransactionState state = tx.State;
			base.CommonEnterState(tx);
			OletxTransaction oletxTransaction = null;
			try
			{
				if (tx.attemptingPSPEPromote)
				{
					throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("PromotedReturnedInvalidValue"), null, tx.DistributedTxId);
				}
				tx.attemptingPSPEPromote = true;
				byte[] array = tx.promoter.Promote();
				if (tx.promoterType != TransactionInterop.PromoterTypeDtc)
				{
					if (array == null)
					{
						throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("PromotedReturnedInvalidValue"), null, tx.DistributedTxId);
					}
					tx.promotedToken = array;
					return null;
				}
				else
				{
					if (array == null)
					{
						if (tx.PromotedTransaction == null)
						{
							throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("PromotedReturnedInvalidValue"), null, tx.DistributedTxId);
						}
						flag = false;
						oletxTransaction = tx.PromotedTransaction;
					}
					if (oletxTransaction == null)
					{
						try
						{
							oletxTransaction = TransactionInterop.GetOletxTransactionFromTransmitterPropigationToken(array);
						}
						catch (ArgumentException innerException)
						{
							throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("PromotedReturnedInvalidValue"), innerException, tx.DistributedTxId);
						}
						if (TransactionManager.FindPromotedTransaction(oletxTransaction.Identifier) != null)
						{
							oletxTransaction.Dispose();
							throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("PromotedTransactionExists"), null, tx.DistributedTxId);
						}
					}
				}
			}
			finally
			{
				tx.attemptingPSPEPromote = false;
				if (flag)
				{
					state.CommonEnterState(tx);
				}
			}
			return oletxTransaction;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000D920 File Offset: 0x0000CD20
		internal override Enlistment PromoteAndEnlistDurable(InternalTransaction tx, Guid resourceManagerIdentifier, IPromotableSinglePhaseNotification promotableNotification, ISinglePhaseNotification enlistmentNotification, EnlistmentOptions enlistmentOptions, Transaction atomicTransaction)
		{
			if (!tx.attemptingPSPEPromote)
			{
				throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
			}
			if (promotableNotification != tx.promoter)
			{
				throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("InvalidIPromotableSinglePhaseNotificationSpecified"), null, tx.DistributedTxId);
			}
			tx.durableEnlistment = null;
			tx.promoteState = TransactionState._TransactionStatePromoted;
			tx.promoteState.EnterState(tx);
			Enlistment enlistment = tx.State.EnlistDurable(tx, resourceManagerIdentifier, enlistmentNotification, enlistmentOptions, atomicTransaction);
			tx.durableEnlistment = enlistment.InternalEnlistment;
			return enlistment;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000D9BC File Offset: 0x0000CDBC
		internal override void SetDistributedTransactionId(InternalTransaction tx, IPromotableSinglePhaseNotification promotableNotification, Guid distributedTransactionIdentifier)
		{
			if (!tx.attemptingPSPEPromote)
			{
				throw TransactionException.CreateTransactionStateException(SR.GetString("TraceSourceLtm"), tx.innerException, tx.DistributedTxId);
			}
			if (promotableNotification != tx.promoter)
			{
				throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("InvalidIPromotableSinglePhaseNotificationSpecified"), null, tx.DistributedTxId);
			}
			tx.distributedTransactionIdentifierNonMSDTC = distributedTransactionIdentifier;
		}
	}
}
