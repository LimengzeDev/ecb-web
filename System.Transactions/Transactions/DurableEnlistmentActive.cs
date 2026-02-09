using System;

namespace System.Transactions
{
	// Token: 0x0200004F RID: 79
	internal class DurableEnlistmentActive : DurableEnlistmentState
	{
		// Token: 0x06000297 RID: 663 RVA: 0x0000F38C File Offset: 0x0000E78C
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000F3A0 File Offset: 0x0000E7A0
		internal override void EnlistmentDone(InternalEnlistment enlistment)
		{
			DurableEnlistmentState._DurableEnlistmentEnded.EnterState(enlistment);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000F3B8 File Offset: 0x0000E7B8
		internal override void InternalAborted(InternalEnlistment enlistment)
		{
			DurableEnlistmentState._DurableEnlistmentAborting.EnterState(enlistment);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000F3D0 File Offset: 0x0000E7D0
		internal override void ChangeStateCommitting(InternalEnlistment enlistment)
		{
			DurableEnlistmentState._DurableEnlistmentCommitting.EnterState(enlistment);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000F3E8 File Offset: 0x0000E7E8
		internal override void ChangeStatePromoted(InternalEnlistment enlistment, IPromotedEnlistment promotedEnlistment)
		{
			enlistment.PromotedEnlistment = promotedEnlistment;
			EnlistmentState._EnlistmentStatePromoted.EnterState(enlistment);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000F408 File Offset: 0x0000E808
		internal override void ChangeStateDelegated(InternalEnlistment enlistment)
		{
			DurableEnlistmentState._DurableEnlistmentDelegated.EnterState(enlistment);
		}
	}
}
