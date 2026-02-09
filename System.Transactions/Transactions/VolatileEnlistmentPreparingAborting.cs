using System;

namespace System.Transactions
{
	// Token: 0x02000059 RID: 89
	internal class VolatileEnlistmentPreparingAborting : VolatileEnlistmentState
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x0001004C File Offset: 0x0000F44C
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00010060 File Offset: 0x0000F460
		internal override void EnlistmentDone(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentEnded.EnterState(enlistment);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00010078 File Offset: 0x0000F478
		internal override void Prepared(InternalEnlistment enlistment)
		{
			VolatileEnlistmentState._VolatileEnlistmentAborting.EnterState(enlistment);
			enlistment.FinishEnlistment();
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00010098 File Offset: 0x0000F498
		internal override void ForceRollback(InternalEnlistment enlistment, Exception e)
		{
			VolatileEnlistmentState._VolatileEnlistmentEnded.EnterState(enlistment);
			if (enlistment.Transaction.innerException == null)
			{
				enlistment.Transaction.innerException = e;
			}
			enlistment.FinishEnlistment();
		}

		// Token: 0x060002DB RID: 731 RVA: 0x000100D0 File Offset: 0x0000F4D0
		internal override void InternalAborted(InternalEnlistment enlistment)
		{
		}
	}
}
