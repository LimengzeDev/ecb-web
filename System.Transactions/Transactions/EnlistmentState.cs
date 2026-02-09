using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x0200004C RID: 76
	internal abstract class EnlistmentState
	{
		// Token: 0x06000274 RID: 628
		internal abstract void EnterState(InternalEnlistment enlistment);

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000275 RID: 629 RVA: 0x0000EB5C File Offset: 0x0000DF5C
		private static object ClassSyncObject
		{
			get
			{
				if (EnlistmentState.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref EnlistmentState.classSyncObject, value, null);
				}
				return EnlistmentState.classSyncObject;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000EB88 File Offset: 0x0000DF88
		internal static EnlistmentStatePromoted _EnlistmentStatePromoted
		{
			get
			{
				if (EnlistmentState._enlistmentStatePromoted == null)
				{
					object obj = EnlistmentState.ClassSyncObject;
					lock (obj)
					{
						if (EnlistmentState._enlistmentStatePromoted == null)
						{
							EnlistmentStatePromoted enlistmentStatePromoted = new EnlistmentStatePromoted();
							EnlistmentState._enlistmentStatePromoted = enlistmentStatePromoted;
						}
					}
				}
				return EnlistmentState._enlistmentStatePromoted;
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000EBF4 File Offset: 0x0000DFF4
		internal virtual void EnlistmentDone(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000EC24 File Offset: 0x0000E024
		internal virtual void Prepared(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000EC54 File Offset: 0x0000E054
		internal virtual void ForceRollback(InternalEnlistment enlistment, Exception e)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000EC84 File Offset: 0x0000E084
		internal virtual void Committed(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000ECB4 File Offset: 0x0000E0B4
		internal virtual void Aborted(InternalEnlistment enlistment, Exception e)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000ECE4 File Offset: 0x0000E0E4
		internal virtual void InDoubt(InternalEnlistment enlistment, Exception e)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000ED14 File Offset: 0x0000E114
		internal virtual byte[] RecoveryInformation(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000ED44 File Offset: 0x0000E144
		internal virtual void InternalAborted(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000ED74 File Offset: 0x0000E174
		internal virtual void InternalCommitted(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000EDA4 File Offset: 0x0000E1A4
		internal virtual void InternalIndoubt(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000EDD4 File Offset: 0x0000E1D4
		internal virtual void ChangeStateCommitting(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000EE04 File Offset: 0x0000E204
		internal virtual void ChangeStatePromoted(InternalEnlistment enlistment, IPromotedEnlistment promotedEnlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000EE34 File Offset: 0x0000E234
		internal virtual void ChangeStateDelegated(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000EE64 File Offset: 0x0000E264
		internal virtual void ChangeStatePreparing(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000EE94 File Offset: 0x0000E294
		internal virtual void ChangeStateSinglePhaseCommit(InternalEnlistment enlistment)
		{
			throw TransactionException.CreateEnlistmentStateException(SR.GetString("TraceSourceLtm"), null, (enlistment == null) ? Guid.Empty : enlistment.DistributedTxId);
		}

		// Token: 0x040000A7 RID: 167
		internal static volatile EnlistmentStatePromoted _enlistmentStatePromoted;

		// Token: 0x040000A8 RID: 168
		private static object classSyncObject;
	}
}
