using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x0200005F RID: 95
	internal abstract class VolatileDemultiplexer : IEnlistmentNotificationInternal
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x000103B4 File Offset: 0x0000F7B4
		public VolatileDemultiplexer(InternalTransaction transaction)
		{
			this.transaction = transaction;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x000103D0 File Offset: 0x0000F7D0
		internal void BroadcastCommitted(ref VolatileEnlistmentSet volatiles)
		{
			for (int i = 0; i < volatiles.volatileEnlistmentCount; i++)
			{
				volatiles.volatileEnlistments[i].twoPhaseState.InternalCommitted(volatiles.volatileEnlistments[i]);
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00010408 File Offset: 0x0000F808
		internal void BroadcastRollback(ref VolatileEnlistmentSet volatiles)
		{
			for (int i = 0; i < volatiles.volatileEnlistmentCount; i++)
			{
				volatiles.volatileEnlistments[i].twoPhaseState.InternalAborted(volatiles.volatileEnlistments[i]);
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00010440 File Offset: 0x0000F840
		internal void BroadcastInDoubt(ref VolatileEnlistmentSet volatiles)
		{
			for (int i = 0; i < volatiles.volatileEnlistmentCount; i++)
			{
				volatiles.volatileEnlistments[i].twoPhaseState.InternalIndoubt(volatiles.volatileEnlistments[i]);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00010478 File Offset: 0x0000F878
		internal static object ClassSyncObject
		{
			get
			{
				if (VolatileDemultiplexer.classSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref VolatileDemultiplexer.classSyncObject, value, null);
				}
				return VolatileDemultiplexer.classSyncObject;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x000104A4 File Offset: 0x0000F8A4
		private static WaitCallback PrepareCallback
		{
			get
			{
				if (VolatileDemultiplexer.prepareCallback == null)
				{
					object obj = VolatileDemultiplexer.ClassSyncObject;
					lock (obj)
					{
						if (VolatileDemultiplexer.prepareCallback == null)
						{
							WaitCallback waitCallback = new WaitCallback(VolatileDemultiplexer.PoolablePrepare);
							VolatileDemultiplexer.prepareCallback = waitCallback;
						}
					}
				}
				return VolatileDemultiplexer.prepareCallback;
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00010518 File Offset: 0x0000F918
		protected static void PoolablePrepare(object state)
		{
			VolatileDemultiplexer volatileDemultiplexer = (VolatileDemultiplexer)state;
			bool flag = false;
			try
			{
				Monitor.TryEnter(volatileDemultiplexer.transaction, 250, ref flag);
				if (flag)
				{
					volatileDemultiplexer.InternalPrepare();
				}
				else if (!ThreadPool.QueueUserWorkItem(VolatileDemultiplexer.PrepareCallback, volatileDemultiplexer))
				{
					throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedFailureOfThreadPool"), null);
				}
			}
			finally
			{
				if (flag)
				{
					Monitor.Exit(volatileDemultiplexer.transaction);
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x000105A0 File Offset: 0x0000F9A0
		private static WaitCallback CommitCallback
		{
			get
			{
				if (VolatileDemultiplexer.commitCallback == null)
				{
					object obj = VolatileDemultiplexer.ClassSyncObject;
					lock (obj)
					{
						if (VolatileDemultiplexer.commitCallback == null)
						{
							WaitCallback waitCallback = new WaitCallback(VolatileDemultiplexer.PoolableCommit);
							VolatileDemultiplexer.commitCallback = waitCallback;
						}
					}
				}
				return VolatileDemultiplexer.commitCallback;
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00010614 File Offset: 0x0000FA14
		protected static void PoolableCommit(object state)
		{
			VolatileDemultiplexer volatileDemultiplexer = (VolatileDemultiplexer)state;
			bool flag = false;
			try
			{
				Monitor.TryEnter(volatileDemultiplexer.transaction, 250, ref flag);
				if (flag)
				{
					volatileDemultiplexer.InternalCommit();
				}
				else if (!ThreadPool.QueueUserWorkItem(VolatileDemultiplexer.CommitCallback, volatileDemultiplexer))
				{
					throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedFailureOfThreadPool"), null);
				}
			}
			finally
			{
				if (flag)
				{
					Monitor.Exit(volatileDemultiplexer.transaction);
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0001069C File Offset: 0x0000FA9C
		private static WaitCallback RollbackCallback
		{
			get
			{
				if (VolatileDemultiplexer.rollbackCallback == null)
				{
					object obj = VolatileDemultiplexer.ClassSyncObject;
					lock (obj)
					{
						if (VolatileDemultiplexer.rollbackCallback == null)
						{
							WaitCallback waitCallback = new WaitCallback(VolatileDemultiplexer.PoolableRollback);
							VolatileDemultiplexer.rollbackCallback = waitCallback;
						}
					}
				}
				return VolatileDemultiplexer.rollbackCallback;
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00010710 File Offset: 0x0000FB10
		protected static void PoolableRollback(object state)
		{
			VolatileDemultiplexer volatileDemultiplexer = (VolatileDemultiplexer)state;
			bool flag = false;
			try
			{
				Monitor.TryEnter(volatileDemultiplexer.transaction, 250, ref flag);
				if (flag)
				{
					volatileDemultiplexer.InternalRollback();
				}
				else if (!ThreadPool.QueueUserWorkItem(VolatileDemultiplexer.RollbackCallback, volatileDemultiplexer))
				{
					throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedFailureOfThreadPool"), null);
				}
			}
			finally
			{
				if (flag)
				{
					Monitor.Exit(volatileDemultiplexer.transaction);
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00010798 File Offset: 0x0000FB98
		private static WaitCallback InDoubtCallback
		{
			get
			{
				if (VolatileDemultiplexer.inDoubtCallback == null)
				{
					object obj = VolatileDemultiplexer.ClassSyncObject;
					lock (obj)
					{
						if (VolatileDemultiplexer.inDoubtCallback == null)
						{
							WaitCallback waitCallback = new WaitCallback(VolatileDemultiplexer.PoolableInDoubt);
							VolatileDemultiplexer.inDoubtCallback = waitCallback;
						}
					}
				}
				return VolatileDemultiplexer.inDoubtCallback;
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0001080C File Offset: 0x0000FC0C
		protected static void PoolableInDoubt(object state)
		{
			VolatileDemultiplexer volatileDemultiplexer = (VolatileDemultiplexer)state;
			bool flag = false;
			try
			{
				Monitor.TryEnter(volatileDemultiplexer.transaction, 250, ref flag);
				if (flag)
				{
					volatileDemultiplexer.InternalInDoubt();
				}
				else if (!ThreadPool.QueueUserWorkItem(VolatileDemultiplexer.InDoubtCallback, volatileDemultiplexer))
				{
					throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedFailureOfThreadPool"), null);
				}
			}
			finally
			{
				if (flag)
				{
					Monitor.Exit(volatileDemultiplexer.transaction);
				}
			}
		}

		// Token: 0x060002FF RID: 767
		protected abstract void InternalPrepare();

		// Token: 0x06000300 RID: 768
		protected abstract void InternalCommit();

		// Token: 0x06000301 RID: 769
		protected abstract void InternalRollback();

		// Token: 0x06000302 RID: 770
		protected abstract void InternalInDoubt();

		// Token: 0x06000303 RID: 771
		public abstract void Prepare(IPromotedEnlistment en);

		// Token: 0x06000304 RID: 772
		public abstract void Commit(IPromotedEnlistment en);

		// Token: 0x06000305 RID: 773
		public abstract void Rollback(IPromotedEnlistment en);

		// Token: 0x06000306 RID: 774
		public abstract void InDoubt(IPromotedEnlistment en);

		// Token: 0x040000BA RID: 186
		protected InternalTransaction transaction;

		// Token: 0x040000BB RID: 187
		internal IPromotedEnlistment oletxEnlistment;

		// Token: 0x040000BC RID: 188
		internal IPromotedEnlistment preparingEnlistment;

		// Token: 0x040000BD RID: 189
		private static object classSyncObject;

		// Token: 0x040000BE RID: 190
		private static volatile WaitCallback prepareCallback;

		// Token: 0x040000BF RID: 191
		private static volatile WaitCallback commitCallback;

		// Token: 0x040000C0 RID: 192
		private static volatile WaitCallback rollbackCallback;

		// Token: 0x040000C1 RID: 193
		private static volatile WaitCallback inDoubtCallback;
	}
}
