using System;

namespace System.Transactions
{
	// Token: 0x02000055 RID: 85
	internal class VolatileEnlistmentActive : VolatileEnlistmentState
	{
		// Token: 0x060002BE RID: 702 RVA: 0x0000FC98 File Offset: 0x0000F098
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000FCAC File Offset: 0x0000F0AC
		internal override void EnlistmentDone(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentDone.EnterState(enlistment);
			enlistment.FinishEnlistment();
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000FCCC File Offset: 0x0000F0CC
		internal override void ChangeStatePreparing(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentPreparing.EnterState(enlistment);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000FCE4 File Offset: 0x0000F0E4
		internal override void ChangeStateSinglePhaseCommit(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentSPC.EnterState(enlistment);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000FCFC File Offset: 0x0000F0FC
		internal override void InternalAborted(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentAborting.EnterState(enlistment);
		}
	}
}
