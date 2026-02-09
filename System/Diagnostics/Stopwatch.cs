using System;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x02000505 RID: 1285
	[__DynamicallyInvokable]
	public class Stopwatch
	{
		// Token: 0x060030E8 RID: 12520 RVA: 0x000DDEA4 File Offset: 0x000DC0A4
		static Stopwatch()
		{
			if (!SafeNativeMethods.QueryPerformanceFrequency(out Stopwatch.Frequency))
			{
				Stopwatch.IsHighResolution = false;
				Stopwatch.Frequency = 10000000L;
				Stopwatch.tickFrequency = 1.0;
				return;
			}
			Stopwatch.IsHighResolution = true;
			Stopwatch.tickFrequency = 10000000.0;
			Stopwatch.tickFrequency /= (double)Stopwatch.Frequency;
		}

		// Token: 0x060030E9 RID: 12521 RVA: 0x000DDF04 File Offset: 0x000DC104
		[__DynamicallyInvokable]
		public Stopwatch()
		{
			this.Reset();
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x000DDF12 File Offset: 0x000DC112
		[__DynamicallyInvokable]
		public void Start()
		{
			if (!this.isRunning)
			{
				this.startTimeStamp = Stopwatch.GetTimestamp();
				this.isRunning = true;
			}
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x000DDF30 File Offset: 0x000DC130
		[__DynamicallyInvokable]
		public static Stopwatch StartNew()
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			return stopwatch;
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x000DDF4C File Offset: 0x000DC14C
		[__DynamicallyInvokable]
		public void Stop()
		{
			if (this.isRunning)
			{
				long timestamp = Stopwatch.GetTimestamp();
				long num = timestamp - this.startTimeStamp;
				this.elapsed += num;
				this.isRunning = false;
				if (this.elapsed < 0L)
				{
					this.elapsed = 0L;
				}
			}
		}

		// Token: 0x060030ED RID: 12525 RVA: 0x000DDF97 File Offset: 0x000DC197
		[__DynamicallyInvokable]
		public void Reset()
		{
			this.elapsed = 0L;
			this.isRunning = false;
			this.startTimeStamp = 0L;
		}

		// Token: 0x060030EE RID: 12526 RVA: 0x000DDFB0 File Offset: 0x000DC1B0
		[__DynamicallyInvokable]
		public void Restart()
		{
			this.elapsed = 0L;
			this.startTimeStamp = Stopwatch.GetTimestamp();
			this.isRunning = true;
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x060030EF RID: 12527 RVA: 0x000DDFCC File Offset: 0x000DC1CC
		[__DynamicallyInvokable]
		public bool IsRunning
		{
			[__DynamicallyInvokable]
			get
			{
				return this.isRunning;
			}
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060030F0 RID: 12528 RVA: 0x000DDFD4 File Offset: 0x000DC1D4
		[__DynamicallyInvokable]
		public TimeSpan Elapsed
		{
			[__DynamicallyInvokable]
			get
			{
				return new TimeSpan(this.GetElapsedDateTimeTicks());
			}
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060030F1 RID: 12529 RVA: 0x000DDFE1 File Offset: 0x000DC1E1
		[__DynamicallyInvokable]
		public long ElapsedMilliseconds
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetElapsedDateTimeTicks() / 10000L;
			}
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060030F2 RID: 12530 RVA: 0x000DDFF0 File Offset: 0x000DC1F0
		[__DynamicallyInvokable]
		public long ElapsedTicks
		{
			[__DynamicallyInvokable]
			get
			{
				return this.GetRawElapsedTicks();
			}
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x000DDFF8 File Offset: 0x000DC1F8
		[__DynamicallyInvokable]
		public static long GetTimestamp()
		{
			if (Stopwatch.IsHighResolution)
			{
				long result = 0L;
				SafeNativeMethods.QueryPerformanceCounter(out result);
				return result;
			}
			return DateTime.UtcNow.Ticks;
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x000DE028 File Offset: 0x000DC228
		private long GetRawElapsedTicks()
		{
			long num = this.elapsed;
			if (this.isRunning)
			{
				long timestamp = Stopwatch.GetTimestamp();
				long num2 = timestamp - this.startTimeStamp;
				num += num2;
			}
			return num;
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x000DE058 File Offset: 0x000DC258
		private long GetElapsedDateTimeTicks()
		{
			long rawElapsedTicks = this.GetRawElapsedTicks();
			if (Stopwatch.IsHighResolution)
			{
				double num = (double)rawElapsedTicks;
				num *= Stopwatch.tickFrequency;
				return (long)num;
			}
			return rawElapsedTicks;
		}

		// Token: 0x040028BC RID: 10428
		private const long TicksPerMillisecond = 10000L;

		// Token: 0x040028BD RID: 10429
		private const long TicksPerSecond = 10000000L;

		// Token: 0x040028BE RID: 10430
		private long elapsed;

		// Token: 0x040028BF RID: 10431
		private long startTimeStamp;

		// Token: 0x040028C0 RID: 10432
		private bool isRunning;

		// Token: 0x040028C1 RID: 10433
		[__DynamicallyInvokable]
		public static readonly long Frequency;

		// Token: 0x040028C2 RID: 10434
		[__DynamicallyInvokable]
		public static readonly bool IsHighResolution;

		// Token: 0x040028C3 RID: 10435
		private static readonly double tickFrequency;
	}
}
