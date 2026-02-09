using System;

namespace System.Transactions
{
	// Token: 0x02000052 RID: 82
	internal class DurableEnlistmentDelegated : DurableEnlistmentState
	{
		// Token: 0x060002A8 RID: 680 RVA: 0x0000F6B8 File Offset: 0x0000EAB8
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000F6CC File Offset: 0x0000EACC
		internal override void Committed(InternalEnlistment enlistment)
		{
			DurableEnlistmentState._DurableEnlistmentEnded.EnterState(enlistment);
			enlistment.Transaction.State.ChangeStatePromotedCommitted(enlistment.Transaction);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000F6FC File Offset: 0x0000EAFC
		internal override void Aborted(InternalEnlistment enlistment, Exception e)
		{
			DurableEnlistmentState._DurableEnlistmentEnded.EnterState(enlistment);
			if (enlistment.Transaction.innerException == null)
			{
				enlistment.Transaction.innerException = e;
			}
			enlistment.Transaction.State.ChangeStatePromotedAborted(enlistment.Transaction);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000F744 File Offset: 0x0000EB44
		internal override void InDoubt(InternalEnlistment enlistment, Exception e)
		{
			DurableEnlistmentState._DurableEnlistmentEnded.EnterState(enlistment);
			if (enlistment.Transaction.innerException == null)
			{
				enlistment.Transaction.innerException = e;
			}
			enlistment.Transaction.State.InDoubtFromEnlistment(enlistment.Transaction);
		}
	}
}
