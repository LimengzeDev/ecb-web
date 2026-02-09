using System;
using System.Globalization;
using System.Text;

namespace OA.Common
{
	// Token: 0x0200001C RID: 28
	public class DateConvert
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00004188 File Offset: 0x00002388
		public static string Week()
		{
			string[] array = new string[]
			{
				"星期日",
				"星期一",
				"星期二",
				"星期三",
				"星期四",
				"星期五",
				"星期六"
			};
			return array[Convert.ToInt32(DateTime.Now.DayOfWeek)];
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000041F4 File Offset: 0x000023F4
		public static string GetChineseDate(DateTime time)
		{
			DateConvert.GetYear(time);
			string month = DateConvert.GetMonth(time);
			string day = DateConvert.GetDay(time);
			string stemBranch = DateConvert.GetStemBranch(time);
			return string.Concat(new string[]
			{
				stemBranch,
				"年 ",
				month,
				"月 ",
				day
			});
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004250 File Offset: 0x00002450
		protected static string GetStemBranch(DateTime time)
		{
			int sexagenaryYear = DateConvert.calendar.GetSexagenaryYear(time);
			return "甲乙丙丁戊己庚辛壬癸".Substring(sexagenaryYear % 10 - 1, 1) + "子丑寅卯辰巳午未申酉戌亥".Substring(sexagenaryYear % 12 - 1, 1);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004294 File Offset: 0x00002494
		protected static string GetYear(DateTime time)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = DateConvert.calendar.GetYear(time);
			do
			{
				int index = num % 10;
				stringBuilder.Insert(0, DateConvert.ChineseNumber[index]);
				num /= 10;
			}
			while (num > 0);
			return stringBuilder.ToString();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000042DC File Offset: 0x000024DC
		protected static string GetMonth(DateTime time)
		{
			int num = DateConvert.calendar.GetMonth(time);
			int year = DateConvert.calendar.GetYear(time);
			int num2 = 0;
			for (int i = 3; i <= num; i++)
			{
				if (DateConvert.calendar.IsLeapMonth(year, i))
				{
					num2 = i;
					break;
				}
			}
			if (num2 > 0)
			{
				num--;
			}
			return ((num2 == num + 1) ? "闰" : "") + DateConvert.ChineseMonthName[num - 1];
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004349 File Offset: 0x00002549
		protected static string GetDay(DateTime time)
		{
			return DateConvert.ChineseDayName[DateConvert.calendar.GetDayOfMonth(time) - 1];
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004360 File Offset: 0x00002560
		public static string GetDayName(DateTime time)
		{
			string[] array = new string[]
			{
				"星期日",
				"星期一",
				"星期二",
				"星期三",
				"星期四",
				"星期五",
				"星期六"
			};
			return array[Convert.ToInt32(time.DayOfWeek)];
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000043C4 File Offset: 0x000025C4
		public static string getDateDiff(DateTime dateTimeStamp)
		{
			int num = 60;
			int num2 = num * 60;
			int num3 = num2 * 24;
			int num4 = num3 * 30;
			TimeSpan timeSpan = DateTime.Now - dateTimeStamp;
			double totalSeconds = timeSpan.TotalSeconds;
			double num5 = timeSpan.TotalSeconds / (double)num4;
			double num6 = timeSpan.TotalSeconds / (double)(7 * num3);
			double num7 = timeSpan.TotalSeconds / (double)num3;
			double num8 = timeSpan.TotalSeconds / (double)num2;
			double num9 = timeSpan.TotalSeconds / (double)num;
			string result;
			if (num5 >= 1.0)
			{
				result = dateTimeStamp.ToString("MM月dd日");
			}
			else if (num6 >= 1.0)
			{
				result = dateTimeStamp.ToString("MM月dd日");
			}
			else if (num7 >= 1.0)
			{
				result = Convert.ToInt32(num7) + "天前";
			}
			else if (num8 >= 1.0)
			{
				result = Convert.ToInt32(num8) + "小时前";
			}
			else if (num9 >= 1.0)
			{
				result = Convert.ToInt32(num9) + "分钟前";
			}
			else
			{
				result = "刚刚";
			}
			return result;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000044FC File Offset: 0x000026FC
		public static string Togreet()
		{
			DateTime dateTime = Convert.ToDateTime("0:00:00");
			TimeSpan timeSpan = new TimeSpan(Convert.ToDateTime(DateTime.Now.ToString()).Ticks - dateTime.Ticks);
			int num = (int)timeSpan.TotalHours;
			string result;
			if (num >= 23 || num < 5)
			{
				result = "凌晨好";
			}
			else if (num >= 5 && num < 11)
			{
				result = "上午好";
			}
			else if (num >= 11 && num < 14)
			{
				result = "中午好";
			}
			else if (num >= 14 && num < 19)
			{
				result = "下午好";
			}
			else
			{
				result = "晚上好";
			}
			return result;
		}

		// Token: 0x0400007D RID: 125
		public const string CelestialStem = "甲乙丙丁戊己庚辛壬癸";

		// Token: 0x0400007E RID: 126
		public const string TerrestrialBranch = "子丑寅卯辰巳午未申酉戌亥";

		// Token: 0x0400007F RID: 127
		public string ChineseTimeNow = "";

		// Token: 0x04000080 RID: 128
		public string ForignTimeNow = "";

		// Token: 0x04000081 RID: 129
		private static ChineseLunisolarCalendar calendar = new ChineseLunisolarCalendar();

		// Token: 0x04000082 RID: 130
		private static string ChineseNumber = "〇一二三四五六七八九";

		// Token: 0x04000083 RID: 131
		public static readonly string[] ChineseDayName = new string[]
		{
			"初一",
			"初二",
			"初三",
			"初四",
			"初五",
			"初六",
			"初七",
			"初八",
			"初九",
			"初十",
			"十一",
			"十二",
			"十三",
			"十四",
			"十五",
			"十六",
			"十七",
			"十八",
			"十九",
			"二十",
			"廿一",
			"廿二",
			"廿三",
			"廿四",
			"廿五",
			"廿六",
			"廿七",
			"廿八",
			"廿九",
			"三十"
		};

		// Token: 0x04000084 RID: 132
		public static readonly string[] ChineseMonthName = new string[]
		{
			"正",
			"二",
			"三",
			"四",
			"五",
			"六",
			"七",
			"八",
			"九",
			"十",
			"十一",
			"十二"
		};
	}
}
