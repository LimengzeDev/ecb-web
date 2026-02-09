using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000115 RID: 277
	public class DateUtil
	{
		// Token: 0x06000727 RID: 1831 RVA: 0x00018FF8 File Offset: 0x000171F8
		public static int AbsoluteDay(DateTime cal, bool use1904windowing)
		{
			int num = (cal - new DateTime(1899, 12, 31)).Days;
			if (cal > new DateTime(1900, 3, 1) && use1904windowing)
			{
				num++;
			}
			return num;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0001903E File Offset: 0x0001723E
		public static double GetExcelDate(DateTime date)
		{
			return DateUtil.GetExcelDate(date, false);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00019048 File Offset: 0x00017248
		public static double GetExcelDate(int year, int month, int day, int hour, int minute, int second, bool use1904windowing)
		{
			if ((!use1904windowing && year < 1900) || (use1904windowing && year < 1904))
			{
				return -1.0;
			}
			DateTime d;
			if (use1904windowing)
			{
				d = new DateTime(1904, 1, 1);
			}
			else
			{
				d = new DateTime(1900, 1, 1);
			}
			int months = 0;
			if (month > 12)
			{
				months = month - 12;
				month = 12;
			}
			int num = 0;
			if (month == 1 || month == 3 || month == 5 || month == 7 || month == 8 || month == 10 || month == 12)
			{
				if (day > 31)
				{
					num = day - 31;
					day = 31;
				}
			}
			else if (month == 4 || month == 6 || month == 9 || month == 11)
			{
				if (day > 30)
				{
					num = day - 30;
					day = 30;
				}
			}
			else if (DateTime.IsLeapYear(year))
			{
				if (day > 29)
				{
					num = day - 29;
					day = 29;
				}
			}
			else if (day > 28)
			{
				num = day - 28;
				day = 28;
			}
			if (day <= 0)
			{
				num = day - 1;
				day = 1;
			}
			DateTime d2 = new DateTime(year, month, day, hour, minute, second);
			d2 = d2.AddMonths(months);
			d2 = d2.AddDays((double)num);
			double num2 = (d2 - d).TotalDays + 1.0;
			if (!use1904windowing && num2 >= 60.0)
			{
				num2 += 1.0;
			}
			else if (use1904windowing)
			{
				num2 -= 1.0;
			}
			return num2;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x000191A0 File Offset: 0x000173A0
		public static double GetExcelDate(DateTime date, bool use1904windowing)
		{
			if ((!use1904windowing && date.Year < 1900) || (use1904windowing && date.Year < 1904))
			{
				return -1.0;
			}
			DateTime d;
			if (use1904windowing)
			{
				d = new DateTime(1904, 1, 1);
			}
			else
			{
				d = new DateTime(1900, 1, 1);
			}
			double num = (date - d).TotalDays + 1.0;
			if (!use1904windowing && num >= 60.0)
			{
				num += 1.0;
			}
			else if (use1904windowing)
			{
				num -= 1.0;
			}
			return num;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00019241 File Offset: 0x00017441
		public static DateTime GetJavaDate(double date)
		{
			return DateUtil.GetJavaDate(date, false);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0001924A File Offset: 0x0001744A
		public static DateTime GetJavaDate(double date, bool use1904windowing)
		{
			return DateUtil.GetJavaCalendar(date, use1904windowing, false);
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00019254 File Offset: 0x00017454
		public static DateTime getJavaDate(double date, bool use1904windowing, TimeZone tz)
		{
			return DateUtil.GetJavaCalendar(date, use1904windowing, false);
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0001925E File Offset: 0x0001745E
		public static DateTime GetJavaDate(double date, bool use1904windowing, TimeZone tz, bool roundSeconds)
		{
			return DateUtil.GetJavaCalendar(date, use1904windowing, roundSeconds);
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00019268 File Offset: 0x00017468
		public static void SetCalendar(ref DateTime calendar, int wholeDays, int millisecondsInDay, bool use1904windowing, bool roundSeconds)
		{
			int year = 1900;
			int num = -1;
			if (use1904windowing)
			{
				year = 1904;
				num = 1;
			}
			else if (wholeDays < 61)
			{
				num = 0;
			}
			DateTime dateTime = new DateTime(year, 1, 1).AddDays((double)(wholeDays + num - 1)).AddMilliseconds((double)millisecondsInDay);
			if (roundSeconds)
			{
				dateTime = dateTime.AddMilliseconds(500.0);
				dateTime = dateTime.AddMilliseconds((double)(-(double)dateTime.Millisecond));
			}
			calendar = dateTime;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x000192E0 File Offset: 0x000174E0
		public static DateTime GetJavaCalendar(double date, bool use1904windowing)
		{
			return DateUtil.GetJavaCalendar(date, use1904windowing, false);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x000192EC File Offset: 0x000174EC
		public static DateTime GetJavaCalendar(double date, bool use1904windowing, bool roundSeconds)
		{
			if (!DateUtil.IsValidExcelDate(date))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "Invalid Excel date double value: {0}", new object[]
				{
					date
				}));
			}
			int num = (int)Math.Floor(date);
			int millisecondsInDay = (int)((date - (double)num) * 86400000.0 + 0.5);
			DateTime now = DateTime.Now;
			DateUtil.SetCalendar(ref now, num, millisecondsInDay, use1904windowing, roundSeconds);
			return now;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0001935C File Offset: 0x0001755C
		public static double ConvertTime(string timeStr)
		{
			double result;
			try
			{
				result = DateUtil.ConvertTimeInternal(timeStr);
			}
			catch (FormatException ex)
			{
				string message = "Bad time format '" + timeStr + "' expected 'HH:MM' or 'HH:MM:SS' - " + ex.Message;
				throw new ArgumentException(message);
			}
			return result;
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x000193A4 File Offset: 0x000175A4
		private static double ConvertTimeInternal(string timeStr)
		{
			int length = timeStr.Length;
			if (length < 4 || length > 8)
			{
				throw new FormatException("Bad length");
			}
			string[] array = timeStr.Split(DateUtil.TIME_SEPARATOR_PATTERN);
			string strVal;
			switch (array.Length)
			{
			case 2:
				strVal = "00";
				break;
			case 3:
				strVal = array[2];
				break;
			default:
				throw new FormatException("Expected 2 or 3 fields but got (" + array.Length + ")");
			}
			string strVal2 = array[0];
			string strVal3 = array[1];
			int num = DateUtil.ParseInt(strVal2, "hour", 24);
			int num2 = DateUtil.ParseInt(strVal3, "minute", 60);
			int num3 = DateUtil.ParseInt(strVal, "second", 60);
			double num4 = (double)(num3 + (num2 + num * 60) * 60);
			return num4 / 86400.0;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00019470 File Offset: 0x00017670
		public static bool IsADateFormat(int formatIndex, string formatString)
		{
			bool result;
			lock (DateUtil.syncIsADateFormat)
			{
				if (formatString != null && formatIndex == DateUtil.lastFormatIndex && formatString.Equals(DateUtil.lastFormatString))
				{
					result = DateUtil.cached;
				}
				else if (DateUtil.IsInternalDateFormat(formatIndex))
				{
					DateUtil.lastFormatIndex = formatIndex;
					DateUtil.lastFormatString = formatString;
					DateUtil.cached = true;
					result = true;
				}
				else if (formatString == null || formatString.Length == 0)
				{
					DateUtil.lastFormatIndex = formatIndex;
					DateUtil.lastFormatString = formatString;
					DateUtil.cached = false;
					result = false;
				}
				else
				{
					string text = Regex.Replace(formatString, ";@", "");
					StringBuilder stringBuilder = new StringBuilder(text.Length);
					int i = 0;
					while (i < text.Length)
					{
						char c = text[i];
						if (i >= text.Length - 1)
						{
							goto IL_FC;
						}
						char c2 = text[i + 1];
						if (c == '\\')
						{
							char c3 = c2;
							if (c3 != ' ')
							{
								switch (c3)
								{
								case ',':
								case '-':
								case '.':
									break;
								default:
									if (c3 != '\\')
									{
										goto IL_FC;
									}
									break;
								}
							}
						}
						else
						{
							if (c != ';' || c2 != '@')
							{
								goto IL_FC;
							}
							i++;
						}
						IL_104:
						i++;
						continue;
						IL_FC:
						stringBuilder.Append(c);
						goto IL_104;
					}
					text = stringBuilder.ToString();
					if (DateUtil.date_ptrn4.IsMatch(text))
					{
						DateUtil.lastFormatIndex = formatIndex;
						DateUtil.lastFormatString = formatString;
						DateUtil.cached = true;
						result = true;
					}
					else
					{
						text = DateUtil.date_ptrn1.Replace(text, "");
						text = DateUtil.date_ptrn2.Replace(text, "");
						if (text.IndexOf(';') > 0 && text.IndexOf(';') < text.Length - 1)
						{
							text = text.Substring(0, text.IndexOf(';'));
						}
						if (!DateUtil.date_ptrn3a.Match(text).Success)
						{
							result = false;
						}
						else
						{
							text = Regex.Replace(text, "\"[^\"\\\\]*(?:\\\\.[^\"\\\\]*)*\"", "");
							bool flag2 = DateUtil.date_ptrn3b.IsMatch(text);
							DateUtil.lastFormatIndex = formatIndex;
							DateUtil.lastFormatString = formatString;
							DateUtil.cached = flag2;
							result = flag2;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00019684 File Offset: 0x00017884
		public static DateTime ParseYYYYMMDDDate(string dateStr)
		{
			DateTime result;
			try
			{
				result = DateUtil.ParseYYYYMMDDDateInternal(dateStr);
			}
			catch (FormatException ex)
			{
				string message = "Bad time format " + dateStr + " expected 'YYYY/MM/DD' - " + ex.Message;
				throw new ArgumentException(message);
			}
			return result;
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000196CC File Offset: 0x000178CC
		private static DateTime ParseYYYYMMDDDateInternal(string timeStr)
		{
			if (timeStr.Length != 10)
			{
				throw new FormatException("Bad length");
			}
			string strVal = timeStr.Substring(0, 4);
			string strVal2 = timeStr.Substring(5, 2);
			string strVal3 = timeStr.Substring(8, 2);
			int year = DateUtil.ParseInt(strVal, "year", -32768, 32767);
			int month = DateUtil.ParseInt(strVal2, "month", 1, 12);
			int day = DateUtil.ParseInt(strVal3, "day", 1, 31);
			DateTime result = new DateTime(year, month, day, 0, 0, 0);
			return result;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00019750 File Offset: 0x00017950
		private static int ParseInt(string strVal, string fieldName, int rangeMax)
		{
			return DateUtil.ParseInt(strVal, fieldName, 0, rangeMax - 1);
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00019760 File Offset: 0x00017960
		private static int ParseInt(string strVal, string fieldName, int lowerLimit, int upperLimit)
		{
			int num;
			try
			{
				num = int.Parse(strVal, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				throw new FormatException(string.Concat(new string[]
				{
					"Bad int format '",
					strVal,
					"' for ",
					fieldName,
					" field"
				}));
			}
			if (num < lowerLimit || num > upperLimit)
			{
				throw new FormatException(string.Concat(new object[]
				{
					fieldName,
					" value (",
					num,
					") is outside the allowable range(0..",
					upperLimit,
					")"
				}));
			}
			return num;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0001980C File Offset: 0x00017A0C
		public static bool IsInternalDateFormat(int format)
		{
			switch (format)
			{
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
				break;
			default:
				switch (format)
				{
				case 45:
				case 46:
				case 47:
					break;
				default:
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00019868 File Offset: 0x00017A68
		public static bool IsCellDateFormatted(ICell cell)
		{
			if (cell == null)
			{
				return false;
			}
			bool result = false;
			double numericCellValue = cell.NumericCellValue;
			if (DateUtil.IsValidExcelDate(numericCellValue))
			{
				ICellStyle cellStyle = cell.CellStyle;
				if (cellStyle == null)
				{
					return false;
				}
				int dataFormat = (int)cellStyle.DataFormat;
				string dataFormatString = cellStyle.GetDataFormatString();
				result = DateUtil.IsADateFormat(dataFormat, dataFormatString);
			}
			return result;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x000198B0 File Offset: 0x00017AB0
		public static bool IsCellInternalDateFormatted(ICell cell)
		{
			if (cell == null)
			{
				return false;
			}
			bool result = false;
			double numericCellValue = cell.NumericCellValue;
			if (DateUtil.IsValidExcelDate(numericCellValue))
			{
				ICellStyle cellStyle = cell.CellStyle;
				int dataFormat = (int)cellStyle.DataFormat;
				result = DateUtil.IsInternalDateFormat(dataFormat);
			}
			return result;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x000198E9 File Offset: 0x00017AE9
		public static bool IsValidExcelDate(double value)
		{
			return value > -5E-324;
		}

		// Token: 0x040004B4 RID: 1204
		public const int SECONDS_PER_MINUTE = 60;

		// Token: 0x040004B5 RID: 1205
		public const int MINUTES_PER_HOUR = 60;

		// Token: 0x040004B6 RID: 1206
		public const int HOURS_PER_DAY = 24;

		// Token: 0x040004B7 RID: 1207
		public const int SECONDS_PER_DAY = 86400;

		// Token: 0x040004B8 RID: 1208
		private const int BAD_DATE = -1;

		// Token: 0x040004B9 RID: 1209
		public const long DAY_MILLISECONDS = 86400000L;

		// Token: 0x040004BA RID: 1210
		private static readonly char[] TIME_SEPARATOR_PATTERN = new char[]
		{
			':'
		};

		// Token: 0x040004BB RID: 1211
		private static Regex date_ptrn1 = new Regex("^\\[\\$\\-.*?\\]");

		// Token: 0x040004BC RID: 1212
		private static Regex date_ptrn2 = new Regex("^\\[[a-zA-Z]+\\]");

		// Token: 0x040004BD RID: 1213
		private static Regex date_ptrn3a = new Regex("[yYmMdDhHsS]");

		// Token: 0x040004BE RID: 1214
		private static Regex date_ptrn3b = new Regex("^[\\[\\]yYmMdDhHsS\\-T/,. :\"\\\\]+0*[ampAMP/]*$");

		// Token: 0x040004BF RID: 1215
		private static Regex date_ptrn4 = new Regex("^\\[([hH]+|[mM]+|[sS]+)\\]$");

		// Token: 0x040004C0 RID: 1216
		private static int lastFormatIndex = -1;

		// Token: 0x040004C1 RID: 1217
		private static string lastFormatString = null;

		// Token: 0x040004C2 RID: 1218
		private static bool cached = false;

		// Token: 0x040004C3 RID: 1219
		private static string syncIsADateFormat = "IsADateFormat";
	}
}
