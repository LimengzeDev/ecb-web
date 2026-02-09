using System;

namespace System.Transactions
{
	// Token: 0x0200005E RID: 94
	internal class VolatileEnlistmentDone : VolatileEnlistmentEnded
	{
		// Token: 0x060002EF RID: 751 RVA: 0x00010378 File Offset: 0x0000F778
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0001038C File Offset: 0x0000F78C
		internal override void ChangeStatePreparing(InternalEnlistment enlistment)
		{
			enlistment.CheckComplete();
		}
	}
}
