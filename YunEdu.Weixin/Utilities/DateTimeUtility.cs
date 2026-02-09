using System;

namespace YunEdu.Weixin.Utilities
{
	// Token: 0x02000055 RID: 85
	public static class DateTimeUtility
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x00006F58 File Offset: 0x00005158
		public static int DateTimeToInt(this DateTime dt)
		{
			DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1, 0, 0, 0, 0));
			long num = (dt.Ticks - dateTime.Ticks) / 10000000L;
			return (int)num;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00006F9C File Offset: 0x0000519C
		public static DateTime GetExpireTime(int expireInSeconds)
		{
			if (expireInSeconds > 3600)
			{
				expireInSeconds -= 600;
			}
			else if (expireInSeconds > 1800)
			{
				expireInSeconds -= 300;
			}
			else if (expireInSeconds > 300)
			{
				expireInSeconds -= 30;
			}
			return DateTime.Now.AddSeconds((double)expireInSeconds);
		}
	}
}
