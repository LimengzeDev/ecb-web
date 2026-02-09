using System;

namespace System.Transactions
{
	// Token: 0x0200006A RID: 106
	public interface ISinglePhaseNotification : IEnlistmentNotification
	{
		// Token: 0x0600032A RID: 810
		void SinglePhaseCommit(SinglePhaseEnlistment singlePhaseEnlistment);
	}
}
