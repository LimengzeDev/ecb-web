using System;

namespace System.Transactions
{
	// Token: 0x02000044 RID: 68
	internal class DurableInternalEnlistment : InternalEnlistment
	{
		// Token: 0x0600024E RID: 590 RVA: 0x0000E07C File Offset: 0x0000D47C
		internal DurableInternalEnlistment(Enlistment enlistment, Guid resourceManagerIdentifier, InternalTransaction transaction, IEnlistmentNotification twoPhaseNotifications, ISinglePhaseNotification singlePhaseNotifications, Transaction atomicTransaction) : base(enlistment, transaction, twoPhaseNotifications, singlePhaseNotifications, atomicTransaction)
		{
			this.resourceManagerIdentifier = resourceManagerIdentifier;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000E0A0 File Offset: 0x0000D4A0
		protected DurableInternalEnlistment(Enlistment enlistment, IEnlistmentNotification twoPhaseNotifications) : base(enlistment, twoPhaseNotifications)
		{
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000E0B8 File Offset: 0x0000D4B8
		internal override Guid ResourceManagerIdentifier
		{
			get
			{
				return this.resourceManagerIdentifier;
			}
		}

		// Token: 0x0400009F RID: 159
		internal Guid resourceManagerIdentifier;
	}
}
