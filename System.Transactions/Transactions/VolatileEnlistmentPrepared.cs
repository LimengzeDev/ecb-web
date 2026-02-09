using System;

namespace System.Transactions
{
	// Token: 0x02000058 RID: 88
	internal class VolatileEnlistmentPrepared : VolatileEnlistmentState
	{
		// Token: 0x060002D1 RID: 721 RVA: 0x0000FFCC File Offset: 0x0000F3CC
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000FFE0 File Offset: 0x0000F3E0
		internal override void InternalAborted(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentAborting.EnterState(enlistment);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000FFF8 File Offset: 0x0000F3F8
		internal override void InternalCommitted(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentCommitting.EnterState(enlistment);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00010010 File Offset: 0x0000F410
		internal override void InternalIndoubt(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentInDoubt.EnterState(enlistment);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00010028 File Offset: 0x0000F428
		internal override void ChangeStatePreparing(InternalEnlistment enlistment)
		{
		}
	}
}
