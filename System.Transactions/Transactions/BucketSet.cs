using System;

namespace System.Transactions
{
	// Token: 0x02000077 RID: 119
	internal class BucketSet
	{
		// Token: 0x06000391 RID: 913 RVA: 0x00012F18 File Offset: 0x00012318
		internal BucketSet(TransactionTable table, long absoluteTimeout)
		{
			this.headBucket = new Bucket(this);
			this.table = table;
			this.absoluteTimeout = absoluteTimeout;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00012F48 File Offset: 0x00012348
		internal long AbsoluteTimeout
		{
			get
			{
				return this.absoluteTimeout;
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00012F5C File Offset: 0x0001235C
		internal void Add(InternalTransaction newTx)
		{
			while (!this.headBucket.Add(newTx))
			{
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00012F78 File Offset: 0x00012378
		internal void TimeoutTransactions()
		{
			Bucket bucket = this.headBucket;
			do
			{
				bucket.TimeoutTransactions();
				WeakReference nextBucketWeak = bucket.nextBucketWeak;
				if (nextBucketWeak != null)
				{
					bucket = (Bucket)nextBucketWeak.Target;
				}
				else
				{
					bucket = null;
				}
			}
			while (bucket != null);
		}

		// Token: 0x040000E9 RID: 233
		internal object nextSetWeak;

		// Token: 0x040000EA RID: 234
		internal BucketSet prevSet;

		// Token: 0x040000EB RID: 235
		private TransactionTable table;

		// Token: 0x040000EC RID: 236
		private long absoluteTimeout;

		// Token: 0x040000ED RID: 237
		internal Bucket headBucket;
	}
}
