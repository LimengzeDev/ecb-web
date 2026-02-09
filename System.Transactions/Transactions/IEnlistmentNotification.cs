using System;

namespace System.Transactions
{
	// Token: 0x02000064 RID: 100
	public interface IEnlistmentNotification
	{
		// Token: 0x0600031F RID: 799
		void Prepare(PreparingEnlistment preparingEnlistment);

		// Token: 0x06000320 RID: 800
		void Commit(Enlistment enlistment);

		// Token: 0x06000321 RID: 801
		void Rollback(Enlistment enlistment);

		// Token: 0x06000322 RID: 802
		void InDoubt(Enlistment enlistment);
	}
}
