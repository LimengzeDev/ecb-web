using System;
using System.Threading;

namespace System.Transactions
{
	// Token: 0x02000075 RID: 117
	internal class CheapUnfairReaderWriterLock
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000382 RID: 898 RVA: 0x000128C0 File Offset: 0x00011CC0
		private object SyncRoot
		{
			get
			{
				if (this.syncRoot == null)
				{
					Interlocked.CompareExchange(ref this.syncRoot, new object(), null);
				}
				return this.syncRoot;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000383 RID: 899 RVA: 0x000128F0 File Offset: 0x00011CF0
		private bool ReadersPresent
		{
			get
			{
				return this.readersIn != this.readersOut;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00012910 File Offset: 0x00011D10
		private ManualResetEvent WriterFinishedEvent
		{
			get
			{
				if (this.writerFinishedEvent == null)
				{
					Interlocked.CompareExchange(ref this.writerFinishedEvent, new ManualResetEvent(true), null);
				}
				return (ManualResetEvent)this.writerFinishedEvent;
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00012944 File Offset: 0x00011D44
		public int AcquireReaderLock()
		{
			int result;
			for (;;)
			{
				if (this.writerPresent)
				{
					this.WriterFinishedEvent.WaitOne();
				}
				result = Interlocked.Increment(ref this.readersIn);
				if (!this.writerPresent)
				{
					break;
				}
				Interlocked.Decrement(ref this.readersIn);
			}
			return result;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0001298C File Offset: 0x00011D8C
		public void AcquireWriterLock()
		{
			Monitor.Enter(this.SyncRoot);
			this.writerPresent = true;
			this.WriterFinishedEvent.Reset();
			do
			{
				int num = 0;
				while (this.ReadersPresent && num < 100)
				{
					Thread.Sleep(0);
					num++;
				}
				if (this.ReadersPresent)
				{
					Thread.Sleep(500);
				}
			}
			while (this.ReadersPresent);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000129EC File Offset: 0x00011DEC
		public void ReleaseReaderLock()
		{
			Interlocked.Increment(ref this.readersOut);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00012A08 File Offset: 0x00011E08
		public void ReleaseWriterLock()
		{
			try
			{
				this.writerPresent = false;
				this.WriterFinishedEvent.Set();
			}
			finally
			{
				Monitor.Exit(this.SyncRoot);
			}
		}

		// Token: 0x040000D9 RID: 217
		private object writerFinishedEvent;

		// Token: 0x040000DA RID: 218
		private int readersIn;

		// Token: 0x040000DB RID: 219
		private int readersOut;

		// Token: 0x040000DC RID: 220
		private bool writerPresent;

		// Token: 0x040000DD RID: 221
		private object syncRoot;

		// Token: 0x040000DE RID: 222
		private const int MAX_SPIN_COUNT = 100;

		// Token: 0x040000DF RID: 223
		private const int SLEEP_TIME = 500;
	}
}
