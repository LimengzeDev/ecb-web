using System;
using System.Transactions.Diagnostics;

namespace System.Transactions
{
	// Token: 0x02000048 RID: 72
	public class Enlistment
	{
		// Token: 0x06000258 RID: 600 RVA: 0x0000E1CC File Offset: 0x0000D5CC
		internal Enlistment(InternalEnlistment internalEnlistment)
		{
			this.internalEnlistment = internalEnlistment;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000E1E8 File Offset: 0x0000D5E8
		internal Enlistment(Guid resourceManagerIdentifier, InternalTransaction transaction, IEnlistmentNotification twoPhaseNotifications, ISinglePhaseNotification singlePhaseNotifications, Transaction atomicTransaction)
		{
			this.internalEnlistment = new DurableInternalEnlistment(this, resourceManagerIdentifier, transaction, twoPhaseNotifications, singlePhaseNotifications, atomicTransaction);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000E210 File Offset: 0x0000D610
		internal Enlistment(InternalTransaction transaction, IEnlistmentNotification twoPhaseNotifications, ISinglePhaseNotification singlePhaseNotifications, Transaction atomicTransaction, EnlistmentOptions enlistmentOptions)
		{
			if ((enlistmentOptions & EnlistmentOptions.EnlistDuringPrepareRequired) != EnlistmentOptions.None)
			{
				this.internalEnlistment = new InternalEnlistment(this, transaction, twoPhaseNotifications, singlePhaseNotifications, atomicTransaction);
				return;
			}
			this.internalEnlistment = new Phase1VolatileEnlistment(this, transaction, twoPhaseNotifications, singlePhaseNotifications, atomicTransaction);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000E24C File Offset: 0x0000D64C
		internal Enlistment(InternalTransaction transaction, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Transaction atomicTransaction)
		{
			this.internalEnlistment = new PromotableInternalEnlistment(this, transaction, promotableSinglePhaseNotification, atomicTransaction);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000E270 File Offset: 0x0000D670
		internal Enlistment(IEnlistmentNotification twoPhaseNotifications, InternalTransaction transaction, Transaction atomicTransaction)
		{
			this.internalEnlistment = new InternalEnlistment(this, twoPhaseNotifications, transaction, atomicTransaction);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000E294 File Offset: 0x0000D694
		internal Enlistment(IEnlistmentNotification twoPhaseNotifications, object syncRoot)
		{
			this.internalEnlistment = new RecoveringInternalEnlistment(this, twoPhaseNotifications, syncRoot);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000E2B8 File Offset: 0x0000D6B8
		public void Done()
		{
			if (DiagnosticTrace.Verbose)
			{
				MethodEnteredTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Enlistment.Done");
				EnlistmentCallbackPositiveTraceRecord.Trace(SR.GetString("TraceSourceLtm"), this.internalEnlistment.EnlistmentTraceId, EnlistmentCallback.Done);
			}
			object syncRoot = this.internalEnlistment.SyncRoot;
			lock (syncRoot)
			{
				this.internalEnlistment.State.EnlistmentDone(this.internalEnlistment);
			}
			if (DiagnosticTrace.Verbose)
			{
				MethodExitedTraceRecord.Trace(SR.GetString("TraceSourceLtm"), "Enlistment.Done");
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000E36C File Offset: 0x0000D76C
		internal InternalEnlistment InternalEnlistment
		{
			get
			{
				return this.internalEnlistment;
			}
		}

		// Token: 0x040000A2 RID: 162
		internal InternalEnlistment internalEnlistment;
	}
}
