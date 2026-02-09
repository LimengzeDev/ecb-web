using System;
using System.Threading;

namespace System.Runtime.InteropServices
{
	// Token: 0x020003D9 RID: 985
	[__DynamicallyInvokable]
	public sealed class HandleCollector
	{
		// Token: 0x060025E4 RID: 9700 RVA: 0x000AFDF9 File Offset: 0x000ADFF9
		[__DynamicallyInvokable]
		public HandleCollector(string name, int initialThreshold) : this(name, initialThreshold, int.MaxValue)
		{
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x000AFE08 File Offset: 0x000AE008
		[__DynamicallyInvokable]
		public HandleCollector(string name, int initialThreshold, int maximumThreshold)
		{
			if (initialThreshold < 0)
			{
				throw new ArgumentOutOfRangeException("initialThreshold", SR.GetString("ArgumentOutOfRange_NeedNonNegNumRequired"));
			}
			if (maximumThreshold < 0)
			{
				throw new ArgumentOutOfRangeException("maximumThreshold", SR.GetString("ArgumentOutOfRange_NeedNonNegNumRequired"));
			}
			if (initialThreshold > maximumThreshold)
			{
				throw new ArgumentException(SR.GetString("Argument_InvalidThreshold"));
			}
			if (name != null)
			{
				this.name = name;
			}
			else
			{
				this.name = string.Empty;
			}
			this.initialThreshold = initialThreshold;
			this.maximumThreshold = maximumThreshold;
			this.threshold = initialThreshold;
			this.handleCount = 0;
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x060025E6 RID: 9702 RVA: 0x000AFEA0 File Offset: 0x000AE0A0
		[__DynamicallyInvokable]
		public int Count
		{
			[__DynamicallyInvokable]
			get
			{
				return this.handleCount;
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x060025E7 RID: 9703 RVA: 0x000AFEA8 File Offset: 0x000AE0A8
		[__DynamicallyInvokable]
		public int InitialThreshold
		{
			[__DynamicallyInvokable]
			get
			{
				return this.initialThreshold;
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x060025E8 RID: 9704 RVA: 0x000AFEB0 File Offset: 0x000AE0B0
		[__DynamicallyInvokable]
		public int MaximumThreshold
		{
			[__DynamicallyInvokable]
			get
			{
				return this.maximumThreshold;
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x060025E9 RID: 9705 RVA: 0x000AFEB8 File Offset: 0x000AE0B8
		[__DynamicallyInvokable]
		public string Name
		{
			[__DynamicallyInvokable]
			get
			{
				return this.name;
			}
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x000AFEC0 File Offset: 0x000AE0C0
		[__DynamicallyInvokable]
		public void Add()
		{
			int num = -1;
			Interlocked.Increment(ref this.handleCount);
			if (this.handleCount < 0)
			{
				throw new InvalidOperationException(SR.GetString("InvalidOperation_HCCountOverflow"));
			}
			if (this.handleCount > this.threshold)
			{
				lock (this)
				{
					this.threshold = this.handleCount + this.handleCount / 10;
					num = this.gc_gen;
					if (this.gc_gen < 2)
					{
						this.gc_gen++;
					}
				}
			}
			if (num >= 0 && (num == 0 || this.gc_counts[num] == GC.CollectionCount(num)))
			{
				GC.Collect(num);
				Thread.Sleep(10 * num);
			}
			for (int i = 1; i < 3; i++)
			{
				this.gc_counts[i] = GC.CollectionCount(i);
			}
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x000AFFA0 File Offset: 0x000AE1A0
		[__DynamicallyInvokable]
		public void Remove()
		{
			Interlocked.Decrement(ref this.handleCount);
			if (this.handleCount < 0)
			{
				throw new InvalidOperationException(SR.GetString("InvalidOperation_HCCountOverflow"));
			}
			int num = this.handleCount + this.handleCount / 10;
			if (num < this.threshold - this.threshold / 10)
			{
				lock (this)
				{
					if (num > this.initialThreshold)
					{
						this.threshold = num;
					}
					else
					{
						this.threshold = this.initialThreshold;
					}
					this.gc_gen = 0;
				}
			}
			for (int i = 1; i < 3; i++)
			{
				this.gc_counts[i] = GC.CollectionCount(i);
			}
		}

		// Token: 0x0400205D RID: 8285
		private const int deltaPercent = 10;

		// Token: 0x0400205E RID: 8286
		private string name;

		// Token: 0x0400205F RID: 8287
		private int initialThreshold;

		// Token: 0x04002060 RID: 8288
		private int maximumThreshold;

		// Token: 0x04002061 RID: 8289
		private int threshold;

		// Token: 0x04002062 RID: 8290
		private int handleCount;

		// Token: 0x04002063 RID: 8291
		private int[] gc_counts = new int[3];

		// Token: 0x04002064 RID: 8292
		private int gc_gen;
	}
}
