using System;

namespace System.Transactions
{
	// Token: 0x02000053 RID: 83
	internal class DurableEnlistmentEnded : DurableEnlistmentState
	{
		// Token: 0x060002AD RID: 685 RVA: 0x0000F7A0 File Offset: 0x0000EBA0
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000F7B4 File Offset: 0x0000EBB4
		internal override void InternalAborted(InternalEnlistment enlistment)
		{
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000F7C4 File Offset: 0x0000EBC4
		internal override void InDoubt(InternalEnlistment enlistment, Exception e)
		{
		}
	}
}
