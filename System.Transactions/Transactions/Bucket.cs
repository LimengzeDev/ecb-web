using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x02000078 RID: 120
	internal class Bucket
	{
		// Token: 0x06000395 RID: 917 RVA: 0x00012FB0 File Offset: 0x000123B0
		internal Bucket(BucketSet owningSet)
		{
			this.timedOut = false;
			this.index = -1;
			this.size = 1024;
			this.transactions = new InternalTransaction[this.size];
			this.owningSet = owningSet;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00012FF4 File Offset: 0x000123F4
		internal bool Add(InternalTransaction tx)
		{
			int num = Interlocked.Increment(ref this.index);
			if (num < this.size)
			{
				tx.tableBucket = this;
				tx.bucketIndex = num;
				Thread.MemoryBarrier();
				this.transactions[num] = tx;
				if (this.timedOut)
				{
					lock (tx)
					{
						tx.State.Timeout(tx);
						return true;
					}
					goto IL_5F;
				}
				return true;
			}
			IL_5F:
			Bucket bucket = new Bucket(this.owningSet);
			bucket.nextBucketWeak = new WeakReference(this);
			Bucket bucket2 = Interlocked.CompareExchange<Bucket>(ref this.owningSet.headBucket, bucket, this);
			if (bucket2 == this)
			{
				this.previous = bucket;
			}
			return false;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x000130B8 File Offset: 0x000124B8
		internal void Remove(InternalTransaction tx)
		{
			this.transactions[tx.bucketIndex] = null;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000130D4 File Offset: 0x000124D4
		internal void TimeoutTransactions()
		{
			int num = this.index;
			this.timedOut = true;
			Thread.MemoryBarrier();
			int num2 = 0;
			while (num2 <= num && num2 < this.size)
			{
				InternalTransaction internalTransaction = this.transactions[num2];
				if (internalTransaction != null)
				{
					InternalTransaction obj = internalTransaction;
					lock (obj)
					{
						internalTransaction.State.Timeout(internalTransaction);
					}
				}
				num2++;
			}
		}

		// Token: 0x040000EE RID: 238
		private bool timedOut;

		// Token: 0x040000EF RID: 239
		private int index;

		// Token: 0x040000F0 RID: 240
		private int size;

		// Token: 0x040000F1 RID: 241
		private InternalTransaction[] transactions;

		// Token: 0x040000F2 RID: 242
		internal WeakReference nextBucketWeak;

		// Token: 0x040000F3 RID: 243
		private Bucket previous;

		// Token: 0x040000F4 RID: 244
		private BucketSet owningSet;
	}
}
