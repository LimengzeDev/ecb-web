using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x02000076 RID: 118
	internal class TransactionTable
	{
		// Token: 0x06000389 RID: 905 RVA: 0x00012A54 File Offset: 0x00011E54
		internal TransactionTable()
		{
			this.timer = new Timer(new TimerCallback(this.ThreadTimer), null, -1, this.timerInterval);
			this.timerEnabled = false;
			this.timerInterval = 512;
			this.ticks = 0L;
			this.headBucketSet = new BucketSet(this, long.MaxValue);
			this.rwLock = new CheapUnfairReaderWriterLock();
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00012AC0 File Offset: 0x00011EC0
		internal long TimeoutTicks(TimeSpan timeout)
		{
			if (timeout != TimeSpan.Zero)
			{
				return (timeout.Ticks / 10000L >> 9) + this.ticks;
			}
			return long.MaxValue;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00012B00 File Offset: 0x00011F00
		internal TimeSpan RecalcTimeout(InternalTransaction tx)
		{
			return TimeSpan.FromMilliseconds((double)((tx.AbsoluteTimeout - this.ticks) * (long)this.timerInterval));
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00012B28 File Offset: 0x00011F28
		private long CurrentTime
		{
			get
			{
				if (this.timerEnabled)
				{
					return this.lastTimerTime;
				}
				return DateTime.UtcNow.Ticks;
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00012B54 File Offset: 0x00011F54
		internal int Add(InternalTransaction txNew)
		{
			Thread.BeginCriticalRegion();
			int result = 0;
			try
			{
				result = this.rwLock.AcquireReaderLock();
				try
				{
					if (txNew.AbsoluteTimeout != 9223372036854775807L && !this.timerEnabled)
					{
						if (!this.timer.Change(this.timerInterval, this.timerInterval))
						{
							throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedTimerFailure"), null);
						}
						this.lastTimerTime = DateTime.UtcNow.Ticks;
						this.timerEnabled = true;
					}
					txNew.CreationTime = this.CurrentTime;
					this.AddIter(txNew);
				}
				finally
				{
					this.rwLock.ReleaseReaderLock();
				}
			}
			finally
			{
				Thread.EndCriticalRegion();
			}
			return result;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00012C3C File Offset: 0x0001203C
		private void AddIter(InternalTransaction txNew)
		{
			BucketSet bucketSet = this.headBucketSet;
			while (bucketSet.AbsoluteTimeout != txNew.AbsoluteTimeout)
			{
				BucketSet bucketSet2 = null;
				do
				{
					WeakReference weakReference = (WeakReference)bucketSet.nextSetWeak;
					BucketSet bucketSet3 = null;
					if (weakReference != null)
					{
						bucketSet3 = (BucketSet)weakReference.Target;
					}
					if (bucketSet3 == null)
					{
						BucketSet bucketSet4 = new BucketSet(this, txNew.AbsoluteTimeout);
						WeakReference value = new WeakReference(bucketSet4);
						WeakReference weakReference2 = (WeakReference)Interlocked.CompareExchange(ref bucketSet.nextSetWeak, value, weakReference);
						if (weakReference2 == weakReference)
						{
							bucketSet4.prevSet = bucketSet;
						}
					}
					else
					{
						bucketSet2 = bucketSet;
						bucketSet = bucketSet3;
					}
				}
				while (bucketSet.AbsoluteTimeout > txNew.AbsoluteTimeout);
				if (bucketSet.AbsoluteTimeout != txNew.AbsoluteTimeout)
				{
					BucketSet bucketSet5 = new BucketSet(this, txNew.AbsoluteTimeout);
					WeakReference value2 = new WeakReference(bucketSet5);
					bucketSet5.nextSetWeak = bucketSet2.nextSetWeak;
					WeakReference weakReference3 = (WeakReference)Interlocked.CompareExchange(ref bucketSet2.nextSetWeak, value2, bucketSet5.nextSetWeak);
					if (weakReference3 == bucketSet5.nextSetWeak)
					{
						if (weakReference3 != null)
						{
							BucketSet bucketSet6 = (BucketSet)weakReference3.Target;
							if (bucketSet6 != null)
							{
								bucketSet6.prevSet = bucketSet5;
							}
						}
						bucketSet5.prevSet = bucketSet2;
					}
					bucketSet = bucketSet2;
				}
			}
			bucketSet.Add(txNew);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00012D5C File Offset: 0x0001215C
		internal void Remove(InternalTransaction tx)
		{
			tx.tableBucket.Remove(tx);
			tx.tableBucket = null;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00012D7C File Offset: 0x0001217C
		private void ThreadTimer(object state)
		{
			if (!this.timerEnabled)
			{
				return;
			}
			this.ticks += 1L;
			this.lastTimerTime = DateTime.UtcNow.Ticks;
			BucketSet bucketSet = null;
			BucketSet bucketSet2 = this.headBucketSet;
			BucketSet bucketSet3 = null;
			WeakReference weakReference = (WeakReference)bucketSet2.nextSetWeak;
			if (weakReference != null)
			{
				bucketSet3 = (BucketSet)weakReference.Target;
			}
			if (bucketSet3 == null)
			{
				this.rwLock.AcquireWriterLock();
				try
				{
					weakReference = (WeakReference)bucketSet2.nextSetWeak;
					if (weakReference != null)
					{
						bucketSet3 = (BucketSet)weakReference.Target;
					}
					if (bucketSet3 == null)
					{
						if (!this.timer.Change(-1, -1))
						{
							throw TransactionException.CreateInvalidOperationException(SR.GetString("TraceSourceLtm"), SR.GetString("UnexpectedTimerFailure"), null);
						}
						this.timerEnabled = false;
						return;
					}
				}
				finally
				{
					this.rwLock.ReleaseWriterLock();
				}
			}
			for (;;)
			{
				weakReference = (WeakReference)bucketSet2.nextSetWeak;
				if (weakReference == null)
				{
					break;
				}
				bucketSet3 = (BucketSet)weakReference.Target;
				if (bucketSet3 == null)
				{
					return;
				}
				bucketSet = bucketSet2;
				bucketSet2 = bucketSet3;
				if (bucketSet2.AbsoluteTimeout <= this.ticks)
				{
					Thread.BeginCriticalRegion();
					try
					{
						WeakReference weakReference2 = (WeakReference)Interlocked.CompareExchange(ref bucketSet.nextSetWeak, null, weakReference);
						if (weakReference2 == weakReference)
						{
							BucketSet bucketSet4;
							do
							{
								if (weakReference2 != null)
								{
									bucketSet4 = (BucketSet)weakReference2.Target;
								}
								else
								{
									bucketSet4 = null;
								}
								if (bucketSet4 != null)
								{
									bucketSet4.TimeoutTransactions();
									weakReference2 = (WeakReference)bucketSet4.nextSetWeak;
								}
							}
							while (bucketSet4 != null);
							return;
						}
					}
					finally
					{
						Thread.EndCriticalRegion();
					}
					bucketSet2 = bucketSet;
				}
			}
		}

		// Token: 0x040000E0 RID: 224
		private Timer timer;

		// Token: 0x040000E1 RID: 225
		private bool timerEnabled;

		// Token: 0x040000E2 RID: 226
		private const int timerInternalExponent = 9;

		// Token: 0x040000E3 RID: 227
		private int timerInterval;

		// Token: 0x040000E4 RID: 228
		private const long TicksPerMillisecond = 10000L;

		// Token: 0x040000E5 RID: 229
		private long ticks;

		// Token: 0x040000E6 RID: 230
		private long lastTimerTime;

		// Token: 0x040000E7 RID: 231
		private BucketSet headBucketSet;

		// Token: 0x040000E8 RID: 232
		private CheapUnfairReaderWriterLock rwLock;
	}
}
