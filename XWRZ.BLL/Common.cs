using System;
using YunEdu.Common;

namespace XWRZ.BLL
{
	// Token: 0x02000002 RID: 2
	public class Common
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static DateTime GetWeekFirstDaySun(DateTime datetime)
		{
			int num = Convert.ToInt32(datetime.DayOfWeek);
			int num2 = -1 * num;
			string value = datetime.AddDays((double)num2).ToString("yyyy-MM-dd");
			return Convert.ToDateTime(value);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002090 File Offset: 0x00000290
		public static DateTime GetWeekFirstDayMon(DateTime datetime)
		{
			int num = Convert.ToInt32(datetime.DayOfWeek);
			num = ((num == 0) ? 6 : (num - 1));
			int num2 = -1 * num;
			string value = datetime.AddDays((double)num2).ToString("yyyy-MM-dd");
			return Convert.ToDateTime(value);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020DC File Offset: 0x000002DC
		public static DateTime GetWeekLastDaySat(DateTime datetime)
		{
			int num = Convert.ToInt32(datetime.DayOfWeek);
			int num2 = 7 - num - 1;
			string value = datetime.AddDays((double)num2).ToString("yyyy-MM-dd");
			return Convert.ToDateTime(value);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002120 File Offset: 0x00000320
		public static DateTime GetWeekLastDaySun(DateTime datetime)
		{
			int num = Convert.ToInt32(datetime.DayOfWeek);
			num = ((num == 0) ? 7 : num);
			int num2 = 7 - num;
			string value = datetime.AddDays((double)num2).ToString("yyyy-MM-dd");
			return Convert.ToDateTime(value);
		}

		// Token: 0x02000003 RID: 3
		public enum Week
		{
			// Token: 0x04000002 RID: 2
			[EnumDescription("星期日")]
			Sun,
			// Token: 0x04000003 RID: 3
			[EnumDescription("星期一")]
			Mon,
			// Token: 0x04000004 RID: 4
			[EnumDescription("星期二")]
			Tues,
			// Token: 0x04000005 RID: 5
			[EnumDescription("星期三")]
			Wed,
			// Token: 0x04000006 RID: 6
			[EnumDescription("星期四")]
			Thur,
			// Token: 0x04000007 RID: 7
			[EnumDescription("星期五")]
			Fri,
			// Token: 0x04000008 RID: 8
			[EnumDescription("星期六")]
			Sat
		}
	}
}
