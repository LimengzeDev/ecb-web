using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x0200004D RID: 77
	internal class EnlistmentStatePromoted : EnlistmentState
	{
		// Token: 0x06000287 RID: 647 RVA: 0x0000EED8 File Offset: 0x0000E2D8
		internal override void EnterState(InternalEnlistment enlistment)
		{
			enlistment.State = this;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000EEEC File Offset: 0x0000E2EC
		internal override void EnlistmentDone(InternalEnlistment enlistment)
		{
			Monitor.Exit(enlistment.SyncRoot);
			try
			{
				enlistment.PromotedEnlistment.EnlistmentDone();
			}
			finally
			{
				Monitor.Enter(enlistment.SyncRoot);
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000EF3C File Offset: 0x0000E33C
		internal override void Prepared(InternalEnlistment enlistment)
		{
			Monitor.Exit(enlistment.SyncRoot);
			try
			{
				enlistment.PromotedEnlistment.Prepared();
			}
			finally
			{
				Monitor.Enter(enlistment.SyncRoot);
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000EF8C File Offset: 0x0000E38C
		internal override void ForceRollback(InternalEnlistment enlistment, Exception e)
		{
			Monitor.Exit(enlistment.SyncRoot);
			try
			{
				enlistment.PromotedEnlistment.ForceRollback(e);
			}
			finally
			{
				Monitor.Enter(enlistment.SyncRoot);
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000EFDC File Offset: 0x0000E3DC
		internal override void Committed(InternalEnlistment enlistment)
		{
			Monitor.Exit(enlistment.SyncRoot);
			try
			{
				enlistment.PromotedEnlistment.Committed();
			}
			finally
			{
				Monitor.Enter(enlistment.SyncRoot);
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000F02C File Offset: 0x0000E42C
		internal override void Aborted(InternalEnlistment enlistment, Exception e)
		{
			Monitor.Exit(enlistment.SyncRoot);
			try
			{
				enlistment.PromotedEnlistment.Aborted(e);
			}
			finally
			{
				Monitor.Enter(enlistment.SyncRoot);
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000F07C File Offset: 0x0000E47C
		internal override void InDoubt(InternalEnlistment enlistment, Exception e)
		{
			Monitor.Exit(enlistment.SyncRoot);
			try
			{
				enlistment.PromotedEnlistment.InDoubt(e);
			}
			finally
			{
				Monitor.Enter(enlistment.SyncRoot);
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000F0CC File Offset: 0x0000E4CC
		internal override byte[] RecoveryInformation(InternalEnlistment enlistment)
		{
			Monitor.Exit(enlistment.SyncRoot);
			byte[] recoveryInformation;
			try
			{
				recoveryInformation = enlistment.PromotedEnlistment.GetRecoveryInformation();
			}
			finally
			{
				Monitor.Enter(enlistment.SyncRoot);
			}
			return recoveryInformation;
		}
	}
}
