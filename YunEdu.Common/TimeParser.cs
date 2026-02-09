using System;

namespace YunEdu.Common
{
	// Token: 0x02000044 RID: 68
	public class TimeParser
	{
		// Token: 0x06000274 RID: 628 RVA: 0x00019EB8 File Offset: 0x00018EB8
		public static int SecondToMinute(int Second)
		{
			decimal d = Second / 60m;
			return Convert.ToInt32(Math.Ceiling(d));
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00019EE8 File Offset: 0x00018EE8
		public static int GetSpanMinutes(DateTime dt1, DateTime dt2)
		{
			int result = 0;
			try
			{
				TimeSpan timeSpan = new TimeSpan(dt1.Ticks);
				TimeSpan ts = new TimeSpan(dt2.Ticks);
				TimeSpan timeSpan2 = timeSpan.Subtract(ts).Duration();
				result = timeSpan2.Days * 24 * 60 + timeSpan2.Hours * 60 + timeSpan2.Minutes;
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00019F68 File Offset: 0x00018F68
		public static int GetSpanHour(DateTime dt1, DateTime dt2)
		{
			int result = 0;
			try
			{
				TimeSpan timeSpan = new TimeSpan(dt1.Ticks);
				TimeSpan ts = new TimeSpan(dt2.Ticks);
				result = timeSpan.Subtract(ts).Duration().Days;
			}
			catch
			{
			}
			return result;
		}
	}
}
