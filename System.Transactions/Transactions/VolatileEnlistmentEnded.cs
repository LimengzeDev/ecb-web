using System;

namespace System.Transactions
{
	// Token: 0x0200005D RID: 93
	internal class VolatileEnlistmentEnded : VolatileEnlistmentState
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x00010300 File Offset: 0x0000F700
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00010314 File Offset: 0x0000F714
		internal override void ChangeStatePreparing(InternalEnlistment enlistment)
		{
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00010324 File Offset: 0x0000F724
		internal override void InternalAborted(InternalEnlistment enlistment)
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00010334 File Offset: 0x0000F734
		internal override void InternalCommitted(InternalEnlistment enlistment)
		{
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00010344 File Offset: 0x0000F744
		internal override void InternalIndoubt(InternalEnlistment enlistment)
		{
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00010354 File Offset: 0x0000F754
		internal override void InDoubt(InternalEnlistment enlistment, Exception e)
		{
		}
	}
}
