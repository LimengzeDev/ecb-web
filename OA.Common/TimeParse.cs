using System;

namespace OA.Common
{
	// Token: 0x02000033 RID: 51
	public class TimeParse
	{
		// Token: 0x0600017B RID: 379 RVA: 0x00009F7B File Offset: 0x0000817B
		public static DateTime GetFirstDayOfMonth()
		{
			return TimeParse.GetFirstDayOfMonth(DateTime.Now);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00009F87 File Offset: 0x00008187
		public static DateTime GetLastDayOfMonth()
		{
			return TimeParse.GetLastDayOfMonth(DateTime.Now);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00009F94 File Offset: 0x00008194
		public static DateTime GetFirstDayOfMonth(DateTime someday)
		{
			DateTime.DaysInMonth(someday.Year, someday.Month);
			int num = 1 - someday.Day;
			return someday.AddDays((double)num);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00009FCC File Offset: 0x000081CC
		public static DateTime GetLastDayOfMonth(DateTime someday)
		{
			int num = DateTime.DaysInMonth(someday.Year, someday.Month);
			int num2 = num - someday.Day;
			return someday.AddDays((double)num2);
		}
	}
}
