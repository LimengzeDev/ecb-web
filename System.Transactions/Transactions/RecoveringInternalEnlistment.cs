using System;

namespace System.Transactions
{
	// Token: 0x02000045 RID: 69
	internal class RecoveringInternalEnlistment : DurableInternalEnlistment
	{
		// Token: 0x06000251 RID: 593 RVA: 0x0000E0CC File Offset: 0x0000D4CC
		internal RecoveringInternalEnlistment(Enlistment enlistment, IEnlistmentNotification twoPhaseNotifications, object syncRoot) : base(enlistment, twoPhaseNotifications)
		{
			this.syncRoot = syncRoot;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000E0E8 File Offset: 0x0000D4E8
		internal override object SyncRoot
		{
			get
			{
				return this.syncRoot;
			}
		}

		// Token: 0x040000A0 RID: 160
		private object syncRoot;
	}
}
