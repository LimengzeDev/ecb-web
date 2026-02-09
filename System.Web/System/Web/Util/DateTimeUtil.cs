using System;

namespace System.Web.Util
{
	// Token: 0x020001F1 RID: 497
	internal sealed class DateTimeUtil
	{
		// Token: 0x060018B9 RID: 6329 RVA: 0x000031C1 File Offset: 0x000013C1
		private DateTimeUtil()
		{
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x0004C970 File Offset: 0x0004AB70
		internal static DateTime FromFileTimeToUtc(long filetime)
		{
			long ticks = filetime + 504911232000000000L;
			return new DateTime(ticks, DateTimeKind.Utc);
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x0004C990 File Offset: 0x0004AB90
		internal static DateTime ConvertToUniversalTime(DateTime localTime)
		{
			if (localTime < DateTimeUtil.MinValuePlusOneDay)
			{
				return DateTime.MinValue;
			}
			if (localTime > DateTimeUtil.MaxValueMinusOneDay)
			{
				return DateTime.MaxValue;
			}
			return localTime.ToUniversalTime();
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x0004C9BF File Offset: 0x0004ABBF
		internal static DateTime ConvertToLocalTime(DateTime utcTime)
		{
			if (utcTime < DateTimeUtil.MinValuePlusOneDay)
			{
				return DateTime.MinValue;
			}
			if (utcTime > DateTimeUtil.MaxValueMinusOneDay)
			{
				return DateTime.MaxValue;
			}
			return utcTime.ToLocalTime();
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x0004C9F0 File Offset: 0x0004ABF0
		internal static TimeSpan GetTimeoutFromTimeUnit(int timeoutValue, TimeUnit timeoutUnit)
		{
			switch (timeoutUnit)
			{
			case TimeUnit.Days:
				return new TimeSpan(timeoutValue, 0, 0, 0);
			case TimeUnit.Hours:
				return new TimeSpan(timeoutValue, 0, 0);
			case TimeUnit.Minutes:
				return new TimeSpan(0, timeoutValue, 0);
			case TimeUnit.Seconds:
				return new TimeSpan(0, 0, timeoutValue);
			case TimeUnit.Milliseconds:
				return new TimeSpan(0, 0, 0, 0, timeoutValue);
			}
			throw new ArgumentException(SR.GetString("InvalidArgumentValue", new object[]
			{
				"timeoutUnit"
			}));
		}

		// Token: 0x04001786 RID: 6022
		private const long FileTimeOffset = 504911232000000000L;

		// Token: 0x04001787 RID: 6023
		private static readonly DateTime MinValuePlusOneDay = DateTime.MinValue.AddDays(1.0);

		// Token: 0x04001788 RID: 6024
		private static readonly DateTime MaxValueMinusOneDay = DateTime.MaxValue.AddDays(-1.0);
	}
}
