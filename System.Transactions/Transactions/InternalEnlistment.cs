using System;
using System.Globalization;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x02000043 RID: 67
	internal class InternalEnlistment : ISinglePhaseNotificationInternal, IEnlistmentNotificationInternal
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000DBC4 File Offset: 0x0000CFC4
		internal Guid DistributedTxId
		{
			get
			{
				Guid result = Guid.Empty;
				if (this.Transaction != null)
				{
					result = this.Transaction.DistributedTxId;
				}
				return result;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000DBEC File Offset: 0x0000CFEC
		protected InternalEnlistment(Enlistment enlistment, IEnlistmentNotification twoPhaseNotifications)
		{
			this.enlistment = enlistment;
			this.twoPhaseNotifications = twoPhaseNotifications;
			this.enlistmentId = 1;
			this.traceIdentifier = EnlistmentTraceIdentifier.Empty;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000DC20 File Offset: 0x0000D020
		protected InternalEnlistment(Enlistment enlistment, InternalTransaction transaction, Transaction atomicTransaction)
		{
			this.enlistment = enlistment;
			this.transaction = transaction;
			this.atomicTransaction = atomicTransaction;
			int enlistmentCount = transaction.enlistmentCount;
			transaction.enlistmentCount = enlistmentCount + 1;
			this.enlistmentId = enlistmentCount;
			this.traceIdentifier = EnlistmentTraceIdentifier.Empty;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000DC6C File Offset: 0x0000D06C
		internal InternalEnlistment(Enlistment enlistment, InternalTransaction transaction, IEnlistmentNotification twoPhaseNotifications, ISinglePhaseNotification singlePhaseNotifications, Transaction atomicTransaction)
		{
			this.enlistment = enlistment;
			this.transaction = transaction;
			this.twoPhaseNotifications = twoPhaseNotifications;
			this.singlePhaseNotifications = singlePhaseNotifications;
			this.atomicTransaction = atomicTransaction;
			int enlistmentCount = transaction.enlistmentCount;
			transaction.enlistmentCount = enlistmentCount + 1;
			this.enlistmentId = enlistmentCount;
			this.traceIdentifier = EnlistmentTraceIdentifier.Empty;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000DCC8 File Offset: 0x0000D0C8
		internal InternalEnlistment(Enlistment enlistment, IEnlistmentNotification twoPhaseNotifications, InternalTransaction transaction, Transaction atomicTransaction)
		{
			this.enlistment = enlistment;
			this.twoPhaseNotifications = twoPhaseNotifications;
			this.transaction = transaction;
			this.atomicTransaction = atomicTransaction;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0000DCF8 File Offset: 0x0000D0F8
		// (set) Token: 0x0600023A RID: 570 RVA: 0x0000DD0C File Offset: 0x0000D10C
		internal EnlistmentState State
		{
			get
			{
				return this.twoPhaseState;
			}
			set
			{
				this.twoPhaseState = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000DD20 File Offset: 0x0000D120
		internal Enlistment Enlistment
		{
			get
			{
				return this.enlistment;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000DD34 File Offset: 0x0000D134
		internal PreparingEnlistment PreparingEnlistment
		{
			get
			{
				if (this.preparingEnlistment == null)
				{
					this.preparingEnlistment = new PreparingEnlistment(this);
				}
				return this.preparingEnlistment;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000DD5C File Offset: 0x0000D15C
		internal SinglePhaseEnlistment SinglePhaseEnlistment
		{
			get
			{
				if (this.singlePhaseEnlistment == null)
				{
					this.singlePhaseEnlistment = new SinglePhaseEnlistment(this);
				}
				return this.singlePhaseEnlistment;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000DD84 File Offset: 0x0000D184
		internal InternalTransaction Transaction
		{
			get
			{
				return this.transaction;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000DD98 File Offset: 0x0000D198
		internal virtual object SyncRoot
		{
			get
			{
				return this.transaction;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000DDAC File Offset: 0x0000D1AC
		internal IEnlistmentNotification EnlistmentNotification
		{
			get
			{
				return this.twoPhaseNotifications;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000DDC0 File Offset: 0x0000D1C0
		internal ISinglePhaseNotification SinglePhaseNotification
		{
			get
			{
				return this.singlePhaseNotifications;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000DDD4 File Offset: 0x0000D1D4
		internal virtual IPromotableSinglePhaseNotification PromotableSinglePhaseNotification
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000243 RID: 579 RVA: 0x0000DDE8 File Offset: 0x0000D1E8
		// (set) Token: 0x06000244 RID: 580 RVA: 0x0000DDFC File Offset: 0x0000D1FC
		internal IPromotedEnlistment PromotedEnlistment
		{
			get
			{
				return this.promotedEnlistment;
			}
			set
			{
				this.promotedEnlistment = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000DE10 File Offset: 0x0000D210
		internal EnlistmentTraceIdentifier EnlistmentTraceId
		{
			get
			{
				if (this.traceIdentifier == EnlistmentTraceIdentifier.Empty)
				{
					object syncRoot = this.SyncRoot;
					lock (syncRoot)
					{
						if (this.traceIdentifier == EnlistmentTraceIdentifier.Empty)
						{
							EnlistmentTraceIdentifier enlistmentTraceIdentifier;
							if (null != this.atomicTransaction)
							{
								enlistmentTraceIdentifier = new EnlistmentTraceIdentifier(Guid.Empty, this.atomicTransaction.TransactionTraceId, this.enlistmentId);
							}
							else
							{
								enlistmentTraceIdentifier = new EnlistmentTraceIdentifier(Guid.Empty, new TransactionTraceIdentifier(InternalTransaction.InstanceIdentifier + Convert.ToString(Interlocked.Increment(ref InternalTransaction.nextHash), CultureInfo.InvariantCulture), 0), this.enlistmentId);
							}
							Thread.MemoryBarrier();
							this.traceIdentifier = enlistmentTraceIdentifier;
						}
					}
				}
				return this.traceIdentifier;
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000DEF4 File Offset: 0x0000D2F4
		internal virtual void FinishEnlistment()
		{
			InternalTransaction internalTransaction = this.Transaction;
			internalTransaction.phase0Volatiles.preparedVolatileEnlistments = internalTransaction.phase0Volatiles.preparedVolatileEnlistments + 1;
			this.CheckComplete();
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000DF1C File Offset: 0x0000D31C
		internal virtual void CheckComplete()
		{
			if (this.Transaction.phase0Volatiles.preparedVolatileEnlistments == this.Transaction.phase0VolatileWaveCount + this.Transaction.phase0Volatiles.dependentClones)
			{
				this.Transaction.State.Phase0VolatilePrepareDone(this.Transaction);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000DF70 File Offset: 0x0000D370
		internal virtual Guid ResourceManagerIdentifier
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000DF84 File Offset: 0x0000D384
		void ISinglePhaseNotificationInternal.SinglePhaseCommit(IPromotedEnlistment singlePhaseEnlistment)
		{
			bool flag = false;
			this.promotedEnlistment = singlePhaseEnlistment;
			try
			{
				this.singlePhaseNotifications.SinglePhaseCommit(this.SinglePhaseEnlistment);
				flag = true;
			}
			finally
			{
				if (!flag)
				{
					this.SinglePhaseEnlistment.InDoubt();
				}
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000DFDC File Offset: 0x0000D3DC
		void IEnlistmentNotificationInternal.Prepare(IPromotedEnlistment preparingEnlistment)
		{
			this.promotedEnlistment = preparingEnlistment;
			this.twoPhaseNotifications.Prepare(this.PreparingEnlistment);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000E004 File Offset: 0x0000D404
		void IEnlistmentNotificationInternal.Commit(IPromotedEnlistment enlistment)
		{
			this.promotedEnlistment = enlistment;
			this.twoPhaseNotifications.Commit(this.Enlistment);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000E02C File Offset: 0x0000D42C
		void IEnlistmentNotificationInternal.Rollback(IPromotedEnlistment enlistment)
		{
			this.promotedEnlistment = enlistment;
			this.twoPhaseNotifications.Rollback(this.Enlistment);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000E054 File Offset: 0x0000D454
		void IEnlistmentNotificationInternal.InDoubt(IPromotedEnlistment enlistment)
		{
			this.promotedEnlistment = enlistment;
			this.twoPhaseNotifications.InDoubt(this.Enlistment);
		}

		// Token: 0x04000094 RID: 148
		internal EnlistmentState twoPhaseState;

		// Token: 0x04000095 RID: 149
		protected IEnlistmentNotification twoPhaseNotifications;

		// Token: 0x04000096 RID: 150
		protected ISinglePhaseNotification singlePhaseNotifications;

		// Token: 0x04000097 RID: 151
		protected InternalTransaction transaction;

		// Token: 0x04000098 RID: 152
		private Transaction atomicTransaction;

		// Token: 0x04000099 RID: 153
		private EnlistmentTraceIdentifier traceIdentifier;

		// Token: 0x0400009A RID: 154
		private int enlistmentId;

		// Token: 0x0400009B RID: 155
		private Enlistment enlistment;

		// Token: 0x0400009C RID: 156
		private PreparingEnlistment preparingEnlistment;

		// Token: 0x0400009D RID: 157
		private SinglePhaseEnlistment singlePhaseEnlistment;

		// Token: 0x0400009E RID: 158
		private IPromotedEnlistment promotedEnlistment;
	}
}
