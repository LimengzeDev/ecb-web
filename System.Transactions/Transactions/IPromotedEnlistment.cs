using System;

namespace System.Transactions
{
	// Token: 0x02000042 RID: 66
	internal interface IPromotedEnlistment
	{
		// Token: 0x06000228 RID: 552
		void EnlistmentDone();

		// Token: 0x06000229 RID: 553
		void Prepared();

		// Token: 0x0600022A RID: 554
		void ForceRollback();

		// Token: 0x0600022B RID: 555
		void ForceRollback(Exception e);

		// Token: 0x0600022C RID: 556
		void Committed();

		// Token: 0x0600022D RID: 557
		void Aborted();

		// Token: 0x0600022E RID: 558
		void Aborted(Exception e);

		// Token: 0x0600022F RID: 559
		void InDoubt();

		// Token: 0x06000230 RID: 560
		void InDoubt(Exception e);

		// Token: 0x06000231 RID: 561
		byte[] GetRecoveryInformation();

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000232 RID: 562
		// (set) Token: 0x06000233 RID: 563
		InternalEnlistment InternalEnlistment { get; set; }
	}
}
