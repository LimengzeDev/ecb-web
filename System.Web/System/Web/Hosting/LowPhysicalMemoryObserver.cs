using System;

namespace System.Web.Hosting
{
	// Token: 0x0200078A RID: 1930
	public class LowPhysicalMemoryObserver : IObserver<LowPhysicalMemoryInfo>
	{
		// Token: 0x06005C75 RID: 23669 RVA: 0x00003A85 File Offset: 0x00001C85
		public void OnCompleted()
		{
		}

		// Token: 0x06005C76 RID: 23670 RVA: 0x00003A85 File Offset: 0x00001C85
		public void OnError(Exception error)
		{
		}

		// Token: 0x06005C77 RID: 23671 RVA: 0x0013FD20 File Offset: 0x0013DF20
		public void OnNext(LowPhysicalMemoryInfo lowMemoryInfo)
		{
			int num = 0;
			int num2 = GC.CollectionCount(2);
			DateTime utcNow = DateTime.UtcNow;
			if (num2 != this._lastTrimGen2Count)
			{
				long ticks = utcNow.Subtract(this._lastTrimTime).Ticks;
				if (ticks > 0L)
				{
					num = Math.Min(50, (int)((long)this._lastTrimPercent * (long)((ulong)-1294967296) / ticks));
					num = Math.Max(10, num);
				}
				HostingEnvironment.TrimCache(num);
				this._lastTrimGen2Count = num2;
				this._lastTrimTime = utcNow;
				this._lastTrimPercent = num;
			}
		}

		// Token: 0x040030B2 RID: 12466
		private const int MIN_TOTAL_MEMORY_TRIM_PERCENT = 10;

		// Token: 0x040030B3 RID: 12467
		private const long TARGET_TOTAL_MEMORY_TRIM_INTERVAL_TICKS = 3000000000L;

		// Token: 0x040030B4 RID: 12468
		private int _lastTrimPercent = 10;

		// Token: 0x040030B5 RID: 12469
		private int _lastTrimGen2Count = -1;

		// Token: 0x040030B6 RID: 12470
		private DateTime _lastTrimTime = DateTime.MinValue;
	}
}
