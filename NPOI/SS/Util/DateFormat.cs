using System;
using System.Globalization;

namespace NPOI.SS.Util
{
	// Token: 0x02000303 RID: 771
	public class DateFormat
	{
		// Token: 0x06001CFF RID: 7423 RVA: 0x00065EB8 File Offset: 0x000640B8
		public static string GetDateTimePattern(int dateStyle, int timeStyle, CultureInfo locale)
		{
			DateTimeFormatInfo dateTimeFormat = locale.DateTimeFormat;
			string datePattern = DateFormat.GetDatePattern(dateStyle, locale);
			string timePattern = DateFormat.GetTimePattern(timeStyle, locale);
			if (locale.TextInfo.IsRightToLeft)
			{
				return timePattern + " " + datePattern;
			}
			return datePattern + " " + timePattern;
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x00065F04 File Offset: 0x00064104
		public static string GetDatePattern(int dateStyle, CultureInfo locale)
		{
			DateTimeFormatInfo dateTimeFormat = locale.DateTimeFormat;
			switch (dateStyle)
			{
			case 0:
				return dateTimeFormat.LongDatePattern;
			case 1:
				return dateTimeFormat.LongDatePattern.Replace("dddd,", "").Trim();
			case 2:
				return dateTimeFormat.ShortDatePattern;
			case 3:
				return dateTimeFormat.ShortDatePattern.Replace("yyyy", "yy").Replace("YYYY", "YY");
			default:
				return dateTimeFormat.ShortDatePattern;
			}
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x00065F88 File Offset: 0x00064188
		public static string GetTimePattern(int timeStyle, CultureInfo locale)
		{
			DateTimeFormatInfo dateTimeFormat = locale.DateTimeFormat;
			switch (timeStyle)
			{
			case 3:
				return dateTimeFormat.ShortTimePattern;
			}
			return dateTimeFormat.LongTimePattern;
		}

		// Token: 0x04001083 RID: 4227
		public const int FULL = 0;

		// Token: 0x04001084 RID: 4228
		public const int LONG = 1;

		// Token: 0x04001085 RID: 4229
		public const int MEDIUM = 2;

		// Token: 0x04001086 RID: 4230
		public const int SHORT = 3;

		// Token: 0x04001087 RID: 4231
		public const int DEFAULT = 2;
	}
}
