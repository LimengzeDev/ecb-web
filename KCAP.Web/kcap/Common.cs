using System;

namespace KCAP.Web.kcap
{
	// Token: 0x02000004 RID: 4
	public class Common
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00003018 File Offset: 0x00001218
		public static string ConvertChinese(DateTime dt)
		{
			string[] array = new string[]
			{
				"一",
				"二",
				"三",
				"四",
				"五",
				"六",
				"七",
				"八",
				"九",
				"十"
			};
			string text;
			if (dt.Month <= array.Length)
			{
				text = array[dt.Month - 1];
			}
			else
			{
				text = "十" + array[dt.Month - 11];
			}
			text += "月";
			string text2 = "";
			if (dt.Day <= array.Length)
			{
				text2 = array[dt.Day - 1];
			}
			else
			{
				if (int.Parse(dt.Day.ToString().Substring(0, 1)) > 1)
				{
					text2 = array[int.Parse(dt.Day.ToString().Substring(0, 1)) - 1];
				}
				text2 += "十";
				if (int.Parse(dt.Day.ToString().Substring(0, 1)) > 0)
				{
					text2 += array[int.Parse(dt.Day.ToString().Substring(1, 1)) - 1];
				}
			}
			text2 += "日";
			string text3 = "周";
			if (dt.DayOfWeek == DayOfWeek.Sunday)
			{
				text3 += "日";
			}
			else
			{
				text3 += array[dt.DayOfWeek - DayOfWeek.Monday];
			}
			return string.Concat(new string[]
			{
				text,
				text2,
				"（",
				text3,
				"）"
			});
		}
	}
}
