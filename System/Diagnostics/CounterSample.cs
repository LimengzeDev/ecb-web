using System;

namespace System.Diagnostics
{
	// Token: 0x020004C0 RID: 1216
	public struct CounterSample
	{
		// Token: 0x06002D70 RID: 11632 RVA: 0x000CC319 File Offset: 0x000CA519
		public CounterSample(long rawValue, long baseValue, long counterFrequency, long systemFrequency, long timeStamp, long timeStamp100nSec, PerformanceCounterType counterType)
		{
			this.rawValue = rawValue;
			this.baseValue = baseValue;
			this.timeStamp = timeStamp;
			this.counterFrequency = counterFrequency;
			this.counterType = counterType;
			this.timeStamp100nSec = timeStamp100nSec;
			this.systemFrequency = systemFrequency;
			this.counterTimeStamp = 0L;
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x000CC358 File Offset: 0x000CA558
		public CounterSample(long rawValue, long baseValue, long counterFrequency, long systemFrequency, long timeStamp, long timeStamp100nSec, PerformanceCounterType counterType, long counterTimeStamp)
		{
			this.rawValue = rawValue;
			this.baseValue = baseValue;
			this.timeStamp = timeStamp;
			this.counterFrequency = counterFrequency;
			this.counterType = counterType;
			this.timeStamp100nSec = timeStamp100nSec;
			this.systemFrequency = systemFrequency;
			this.counterTimeStamp = counterTimeStamp;
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06002D72 RID: 11634 RVA: 0x000CC397 File Offset: 0x000CA597
		public long RawValue
		{
			get
			{
				return this.rawValue;
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x000CC39F File Offset: 0x000CA59F
		internal ulong UnsignedRawValue
		{
			get
			{
				return (ulong)this.rawValue;
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06002D74 RID: 11636 RVA: 0x000CC3A7 File Offset: 0x000CA5A7
		public long BaseValue
		{
			get
			{
				return this.baseValue;
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06002D75 RID: 11637 RVA: 0x000CC3AF File Offset: 0x000CA5AF
		public long SystemFrequency
		{
			get
			{
				return this.systemFrequency;
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06002D76 RID: 11638 RVA: 0x000CC3B7 File Offset: 0x000CA5B7
		public long CounterFrequency
		{
			get
			{
				return this.counterFrequency;
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06002D77 RID: 11639 RVA: 0x000CC3BF File Offset: 0x000CA5BF
		public long CounterTimeStamp
		{
			get
			{
				return this.counterTimeStamp;
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06002D78 RID: 11640 RVA: 0x000CC3C7 File Offset: 0x000CA5C7
		public long TimeStamp
		{
			get
			{
				return this.timeStamp;
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06002D79 RID: 11641 RVA: 0x000CC3CF File Offset: 0x000CA5CF
		public long TimeStamp100nSec
		{
			get
			{
				return this.timeStamp100nSec;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06002D7A RID: 11642 RVA: 0x000CC3D7 File Offset: 0x000CA5D7
		public PerformanceCounterType CounterType
		{
			get
			{
				return this.counterType;
			}
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x000CC3DF File Offset: 0x000CA5DF
		public static float Calculate(CounterSample counterSample)
		{
			return CounterSampleCalculator.ComputeCounterValue(counterSample);
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x000CC3E7 File Offset: 0x000CA5E7
		public static float Calculate(CounterSample counterSample, CounterSample nextCounterSample)
		{
			return CounterSampleCalculator.ComputeCounterValue(counterSample, nextCounterSample);
		}

		// Token: 0x06002D7D RID: 11645 RVA: 0x000CC3F0 File Offset: 0x000CA5F0
		public override bool Equals(object o)
		{
			return o is CounterSample && this.Equals((CounterSample)o);
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x000CC408 File Offset: 0x000CA608
		public bool Equals(CounterSample sample)
		{
			return this.rawValue == sample.rawValue && this.baseValue == sample.baseValue && this.timeStamp == sample.timeStamp && this.counterFrequency == sample.counterFrequency && this.counterType == sample.counterType && this.timeStamp100nSec == sample.timeStamp100nSec && this.systemFrequency == sample.systemFrequency && this.counterTimeStamp == sample.counterTimeStamp;
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x000CC487 File Offset: 0x000CA687
		public override int GetHashCode()
		{
			return this.rawValue.GetHashCode();
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x000CC494 File Offset: 0x000CA694
		public static bool operator ==(CounterSample a, CounterSample b)
		{
			return a.Equals(b);
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x000CC49E File Offset: 0x000CA69E
		public static bool operator !=(CounterSample a, CounterSample b)
		{
			return !a.Equals(b);
		}

		// Token: 0x04002708 RID: 9992
		private long rawValue;

		// Token: 0x04002709 RID: 9993
		private long baseValue;

		// Token: 0x0400270A RID: 9994
		private long timeStamp;

		// Token: 0x0400270B RID: 9995
		private long counterFrequency;

		// Token: 0x0400270C RID: 9996
		private PerformanceCounterType counterType;

		// Token: 0x0400270D RID: 9997
		private long timeStamp100nSec;

		// Token: 0x0400270E RID: 9998
		private long systemFrequency;

		// Token: 0x0400270F RID: 9999
		private long counterTimeStamp;

		// Token: 0x04002710 RID: 10000
		public static CounterSample Empty = new CounterSample(0L, 0L, 0L, 0L, 0L, 0L, PerformanceCounterType.NumberOfItems32);
	}
}
