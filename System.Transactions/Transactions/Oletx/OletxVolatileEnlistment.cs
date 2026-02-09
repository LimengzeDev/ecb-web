using System;
using System.Threading;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000D7 RID: 215
	internal class OletxVolatileEnlistment : OletxBaseEnlistment, IPromotedEnlistment
	{
		// Token: 0x06000604 RID: 1540 RVA: 0x0001FDF8 File Offset: 0x0001F1F8
		internal OletxVolatileEnlistment(IEnlistmentNotificationInternal enlistmentNotification, EnlistmentOptions enlistmentOptions, OletxTransaction oletxTransaction) : base(null, oletxTransaction)
		{
			this.iEnlistmentNotification = enlistmentNotification;
			this.enlistDuringPrepareRequired = ((enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) > EnlistmentOptions.None);
			this.container = null;
			this.pendingOutcome = TransactionStatus.Active;
			if (DiagnosticTrace.Information)
			{
				EnlistmentTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentType.Volatile, enlistmentOptions);
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001FE4C File Offset: 0x0001F24C
		internal void Prepare(OletxVolatileEnlistmentContainer container)
		{
			OletxVolatileEnlistment.OletxVolatileEnlistmentState oletxVolatileEnlistmentState = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Active;
			IEnlistmentNotificationInternal enlistmentNotificationInternal = null;
			lock (this)
			{
				enlistmentNotificationInternal = this.iEnlistmentNotification;
				if (this.state == OletxVolatileEnlistment.OletxVolatileEnlistmentState.Active)
				{
					oletxVolatileEnlistmentState = (this.state = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Preparing);
				}
				else
				{
					oletxVolatileEnlistmentState = this.state;
				}
				this.container = container;
			}
			if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Preparing == oletxVolatileEnlistmentState)
			{
				if (enlistmentNotificationInternal != null)
				{
					if (DiagnosticTrace.Verbose)
					{
						EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.Prepare);
					}
					enlistmentNotificationInternal.Prepare(this);
					return;
				}
				if (DiagnosticTrace.Critical)
				{
					InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
				}
				throw new InvalidOperationException(SR.GetString("InternalError"));
			}
			else
			{
				if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Done == oletxVolatileEnlistmentState)
				{
					container.DecrementOutstandingNotifications(true);
					return;
				}
				if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Prepared == oletxVolatileEnlistmentState && this.enlistDuringPrepareRequired)
				{
					container.DecrementOutstandingNotifications(true);
					return;
				}
				if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Aborting == oletxVolatileEnlistmentState || OletxVolatileEnlistment.OletxVolatileEnlistmentState.Aborted == oletxVolatileEnlistmentState)
				{
					container.DecrementOutstandingNotifications(false);
					return;
				}
				if (DiagnosticTrace.Critical)
				{
					InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
				}
				throw new InvalidOperationException(SR.GetString("InternalError"));
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001FF70 File Offset: 0x0001F370
		internal void Commit()
		{
			OletxVolatileEnlistment.OletxVolatileEnlistmentState oletxVolatileEnlistmentState = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Active;
			IEnlistmentNotificationInternal enlistmentNotificationInternal = null;
			lock (this)
			{
				if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Prepared == this.state)
				{
					oletxVolatileEnlistmentState = (this.state = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Committing);
					enlistmentNotificationInternal = this.iEnlistmentNotification;
				}
				else
				{
					oletxVolatileEnlistmentState = this.state;
				}
			}
			if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Committing == oletxVolatileEnlistmentState)
			{
				if (enlistmentNotificationInternal != null)
				{
					if (DiagnosticTrace.Verbose)
					{
						EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.Commit);
					}
					enlistmentNotificationInternal.Commit(this);
					return;
				}
				if (DiagnosticTrace.Critical)
				{
					InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
				}
				throw new InvalidOperationException(SR.GetString("InternalError"));
			}
			else
			{
				if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Done != oletxVolatileEnlistmentState)
				{
					if (DiagnosticTrace.Critical)
					{
						InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
					}
					throw new InvalidOperationException(SR.GetString("InternalError"));
				}
				return;
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00020064 File Offset: 0x0001F464
		internal void Rollback()
		{
			OletxVolatileEnlistment.OletxVolatileEnlistmentState oletxVolatileEnlistmentState = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Active;
			IEnlistmentNotificationInternal enlistmentNotificationInternal = null;
			lock (this)
			{
				if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Prepared == this.state || this.state == OletxVolatileEnlistment.OletxVolatileEnlistmentState.Active)
				{
					oletxVolatileEnlistmentState = (this.state = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Aborting);
					enlistmentNotificationInternal = this.iEnlistmentNotification;
				}
				else
				{
					if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Preparing == this.state)
					{
						this.pendingOutcome = TransactionStatus.Aborted;
					}
					oletxVolatileEnlistmentState = this.state;
				}
			}
			if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Aborting == oletxVolatileEnlistmentState)
			{
				if (enlistmentNotificationInternal != null)
				{
					if (DiagnosticTrace.Verbose)
					{
						EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.Rollback);
					}
					enlistmentNotificationInternal.Rollback(this);
					return;
				}
			}
			else if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Preparing != oletxVolatileEnlistmentState && OletxVolatileEnlistment.OletxVolatileEnlistmentState.Done != oletxVolatileEnlistmentState)
			{
				if (DiagnosticTrace.Critical)
				{
					InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
				}
				throw new InvalidOperationException(SR.GetString("InternalError"));
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00020148 File Offset: 0x0001F548
		internal void InDoubt()
		{
			OletxVolatileEnlistment.OletxVolatileEnlistmentState oletxVolatileEnlistmentState = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Active;
			IEnlistmentNotificationInternal enlistmentNotificationInternal = null;
			lock (this)
			{
				if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Prepared == this.state)
				{
					oletxVolatileEnlistmentState = (this.state = OletxVolatileEnlistment.OletxVolatileEnlistmentState.InDoubt);
					enlistmentNotificationInternal = this.iEnlistmentNotification;
				}
				else
				{
					if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Preparing == this.state)
					{
						this.pendingOutcome = TransactionStatus.InDoubt;
					}
					oletxVolatileEnlistmentState = this.state;
				}
			}
			if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.InDoubt == oletxVolatileEnlistmentState)
			{
				if (enlistmentNotificationInternal != null)
				{
					if (DiagnosticTrace.Verbose)
					{
						EnlistmentNotificationCallTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, NotificationCall.InDoubt);
					}
					enlistmentNotificationInternal.InDoubt(this);
					return;
				}
				if (DiagnosticTrace.Critical)
				{
					InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
				}
				throw new InvalidOperationException(SR.GetString("InternalError"));
			}
			else
			{
				if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Preparing != oletxVolatileEnlistmentState && OletxVolatileEnlistment.OletxVolatileEnlistmentState.Done != oletxVolatileEnlistmentState)
				{
					if (DiagnosticTrace.Critical)
					{
						InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
					}
					throw new InvalidOperationException(SR.GetString("InternalError"));
				}
				return;
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00020250 File Offset: 0x0001F650
		void IPromotedEnlistment.EnlistmentDone()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxEnlistment.EnlistmentDone");
				EnlistmentCallbackPositiveTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentCallback.Done);
			}
			OletxVolatileEnlistment.OletxVolatileEnlistmentState oletxVolatileEnlistmentState = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Active;
			OletxVolatileEnlistmentContainer oletxVolatileEnlistmentContainer = null;
			lock (this)
			{
				oletxVolatileEnlistmentState = this.state;
				oletxVolatileEnlistmentContainer = this.container;
				if (this.state != OletxVolatileEnlistment.OletxVolatileEnlistmentState.Active && OletxVolatileEnlistment.OletxVolatileEnlistmentState.Preparing != this.state && OletxVolatileEnlistment.OletxVolatileEnlistmentState.Aborting != this.state && OletxVolatileEnlistment.OletxVolatileEnlistmentState.Committing != this.state && OletxVolatileEnlistment.OletxVolatileEnlistmentState.InDoubt != this.state)
				{
					throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
				}
				this.state = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Done;
			}
			if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Preparing == oletxVolatileEnlistmentState && oletxVolatileEnlistmentContainer != null)
			{
				oletxVolatileEnlistmentContainer.DecrementOutstandingNotifications(true);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxEnlistment.EnlistmentDone");
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00020348 File Offset: 0x0001F748
		void IPromotedEnlistment.Prepared()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPreparingEnlistment.Prepared");
				EnlistmentCallbackPositiveTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentCallback.Prepared);
			}
			OletxVolatileEnlistmentContainer oletxVolatileEnlistmentContainer = null;
			TransactionStatus transactionStatus = TransactionStatus.Active;
			lock (this)
			{
				if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Preparing != this.state)
				{
					throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
				}
				this.state = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Prepared;
				transactionStatus = this.pendingOutcome;
				if (this.container == null)
				{
					if (DiagnosticTrace.Critical)
					{
						InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
					}
					throw new InvalidOperationException(SR.GetString("InternalError"));
				}
				oletxVolatileEnlistmentContainer = this.container;
			}
			oletxVolatileEnlistmentContainer.DecrementOutstandingNotifications(true);
			switch (transactionStatus)
			{
			case TransactionStatus.Active:
				goto IL_10F;
			case TransactionStatus.Aborted:
				this.Rollback();
				goto IL_10F;
			case TransactionStatus.InDoubt:
				this.InDoubt();
				goto IL_10F;
			}
			if (DiagnosticTrace.Critical)
			{
				InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
			}
			throw new InvalidOperationException(SR.GetString("InternalError"));
			IL_10F:
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPreparingEnlistment.Prepared");
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0002049C File Offset: 0x0001F89C
		void IPromotedEnlistment.ForceRollback()
		{
			((IPromotedEnlistment)this).ForceRollback(null);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x000204B0 File Offset: 0x0001F8B0
		void IPromotedEnlistment.ForceRollback(Exception e)
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPreparingEnlistment.ForceRollback");
			}
			if (DiagnosticTrace.Warning)
			{
				EnlistmentCallbackNegativeTraceRecord.Trace(SR.GetString("TraceSourceOletx"), base.InternalTraceIdentifier, EnlistmentCallback.ForceRollback);
			}
			OletxVolatileEnlistmentContainer oletxVolatileEnlistmentContainer = null;
			lock (this)
			{
				if (OletxVolatileEnlistment.OletxVolatileEnlistmentState.Preparing != this.state)
				{
					throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceOletx"), null, base.DistributedTxId);
				}
				this.state = OletxVolatileEnlistment.OletxVolatileEnlistmentState.Done;
				if (this.container == null)
				{
					if (DiagnosticTrace.Critical)
					{
						InternalErrorTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "");
					}
					throw new InvalidOperationException(SR.GetString("InternalError"));
				}
				oletxVolatileEnlistmentContainer = this.container;
			}
			Interlocked.CompareExchange<Exception>(ref this.oletxTransaction.realOletxTransaction.innerException, e, null);
			oletxVolatileEnlistmentContainer.DecrementOutstandingNotifications(false);
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), "OletxPreparingEnlistment.ForceRollback");
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x000205C8 File Offset: 0x0001F9C8
		void IPromotedEnlistment.Committed()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x000205DC File Offset: 0x0001F9DC
		void IPromotedEnlistment.Aborted()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000205F0 File Offset: 0x0001F9F0
		void IPromotedEnlistment.Aborted(Exception e)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00020604 File Offset: 0x0001FA04
		void IPromotedEnlistment.InDoubt()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00020618 File Offset: 0x0001FA18
		void IPromotedEnlistment.InDoubt(Exception e)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x0002062C File Offset: 0x0001FA2C
		byte[] IPromotedEnlistment.GetRecoveryInformation()
		{
			throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceOletx"), SR.GetString("VolEnlistNoRecoveryInfo"), null, base.DistributedTxId);
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0002065C File Offset: 0x0001FA5C
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x00020670 File Offset: 0x0001FA70
		InternalEnlistment IPromotedEnlistment.InternalEnlistment
		{
			get
			{
				return this.internalEnlistment;
			}
			set
			{
				this.internalEnlistment = value;
			}
		}

		// Token: 0x04000318 RID: 792
		private IEnlistmentNotificationInternal iEnlistmentNotification;

		// Token: 0x04000319 RID: 793
		private OletxVolatileEnlistment.OletxVolatileEnlistmentState state;

		// Token: 0x0400031A RID: 794
		private OletxVolatileEnlistmentContainer container;

		// Token: 0x0400031B RID: 795
		internal bool enlistDuringPrepareRequired;

		// Token: 0x0400031C RID: 796
		private TransactionStatus pendingOutcome;

		// Token: 0x020000DD RID: 221
		private enum OletxVolatileEnlistmentState
		{
			// Token: 0x0400033B RID: 827
			Active,
			// Token: 0x0400033C RID: 828
			Preparing,
			// Token: 0x0400033D RID: 829
			Committing,
			// Token: 0x0400033E RID: 830
			Aborting,
			// Token: 0x0400033F RID: 831
			Prepared,
			// Token: 0x04000340 RID: 832
			Aborted,
			// Token: 0x04000341 RID: 833
			InDoubt,
			// Token: 0x04000342 RID: 834
			Done
		}
	}
}
