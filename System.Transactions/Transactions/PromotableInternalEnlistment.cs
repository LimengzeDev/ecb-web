using System;

namespace System.Transactions
{
	// Token: 0x02000046 RID: 70
	internal class PromotableInternalEnlistment : InternalEnlistment
	{
		// Token: 0x06000253 RID: 595 RVA: 0x0000E0FC File Offset: 0x0000D4FC
		internal PromotableInternalEnlistment(Enlistment enlistment, InternalTransaction transaction, IPromotableSinglePhaseNotification promotableSinglePhaseNotification, Transaction atomicTransaction) : base(enlistment, transaction, atomicTransaction)
		{
			this.promotableNotificationInterface = promotableSinglePhaseNotification;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000E11C File Offset: 0x0000D51C
		internal override IPromotableSinglePhaseNotification PromotableSinglePhaseNotification
		{
			get
			{
				return this.promotableNotificationInterface;
			}
		}

		// Token: 0x040000A1 RID: 161
		private IPromotableSinglePhaseNotification promotableNotificationInterface;
	}
}
