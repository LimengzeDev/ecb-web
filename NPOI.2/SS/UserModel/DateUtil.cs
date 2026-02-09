using System;
using System.Text.RegularExpressions;

namespace NPOI.SS.UserModel
{
	// Token: 0x020000EF RID: 239
	public class DateUtil
	{
		// Token: 0x0600082C RID: 2092 RVA: 0x00012D58 File Offset: 0x00010F58
		public static int AbsoluteDay(DateTime cal, bool use1904windowing)
		{
			int num = (cal - new DateTime(1899, 12, 31)).Days;
			if (cal > new DateTime(1900, 3, 1) && use1904windowing)
			{
				num++;
			}
			return num;
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00012D9E File Offset: 0x00010F9E
		public static double GetExcelDate(DateTime date)
		{
			return DateUtil.GetExcelDate(date, false);
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00012DA8 File Offset: 0x00010FA8
		public static double GetExcelDate(int year, int month, int day, int hour, int minute, int second, bool use1904windowing)
		{
			if ((!use1904windowing && year < 1900) || (use1904windowing && year < 1904))
			{
				return (double)DateUtil.BAD_DATE;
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

		// Token: 0x0600082F RID: 2095 RVA: 0x00012EFC File Offset: 0x000110FC
		public static double GetExcelDate(DateTime date, bool use1904windowing)
		{
			if ((!use1904windowing && date.Year < 1900) || (use1904windowing && date.Year < 1904))
			{
				return (double)DateUtil.BAD_DATE;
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

		// Token: 0x06000830 RID: 2096 RVA: 0x00012F9A File Offset: 0x0001119A
		public static DateTime GetJavaDate(double date)
		{
			return DateUtil.GetJavaDate(date, false);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00012FA4 File Offset: 0x000111A4
		public static DateTime GetJavaDate(double date, bool use1904windowing)
		{
			if (!DateUtil.IsValidExcelDate(date))
			{
				throw new ArgumentException(string.Format("invalid Excel date double value: {0}", date));
			}
			int year = 1900;
			int num = -1;
			int num2 = (int)Math.Floor(date);
			if (use1904windowing)
			{
				year = 1904;
				num = 1;
			}
			else if (num2 < 61)
			{
				num = 0;
			}
			DateTime dateTime = new DateTime(year, 1, 1);
			dateTime = dateTime.AddDays((double)(num2 + num - 1));
			int num3 = (int)((date - (double)num2) * (double)DateUtil.DAY_MILLISECONDS + 0.5);
			return dateTime.AddMilliseconds((double)num3);
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00013030 File Offset: 0x00011230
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

		// Token: 0x06000833 RID: 2099 RVA: 0x00013078 File Offset: 0x00011278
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
			int num = DateUtil.ParseInt(strVal2, "hour", DateUtil.HOURS_PER_DAY);
			int num2 = DateUtil.ParseInt(strVal3, "minute", DateUtil.MINUTES_PER_HOUR);
			int num3 = DateUtil.ParseInt(strVal, "second", DateUtil.SECONDS_PER_MINUTE);
			double num4 = (double)(num3 + (num2 + num * 60) * 60);
			return num4 / (double)DateUtil.SECONDS_PER_DAY;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00013148 File Offset: 0x00011348
		public static bool IsADateFormat(int formatIndex, string formatString)
		{
			if (DateUtil.IsInternalDateFormat(formatIndex))
			{
				return true;
			}
			if (formatString == null || formatString.Length == 0)
			{
				return false;
			}
			string input = Regex.Replace(formatString, "\\\\-", "-");
			input = Regex.Replace(input, "\\\\,", ",");
			input = Regex.Replace(input, "\\\\ ", " ");
			input = Regex.Replace(input, ";@", "");
			input = Regex.Replace(input, "^\\[\\$\\-.*?\\]", "");
			input = Regex.Replace(input, "^\\[[a-zA-Z]+\\]", "");
			return Regex.IsMatch(input, "^[yYmMdDhHsS\\-/,. :]+[ampAMP]*$");
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x000131E4 File Offset: 0x000113E4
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

		// Token: 0x06000836 RID: 2102 RVA: 0x0001322C File Offset: 0x0001142C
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

		// Token: 0x06000837 RID: 2103 RVA: 0x000132B0 File Offset: 0x000114B0
		private static int ParseInt(string strVal, string fieldName, int rangeMax)
		{
			return DateUtil.ParseInt(strVal, fieldName, 0, rangeMax - 1);
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x000132C0 File Offset: 0x000114C0
		private static int ParseInt(string strVal, string fieldName, int lowerLimit, int upperLimit)
		{
			int num;
			try
			{
				num = int.Parse(strVal);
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

		// Token: 0x06000839 RID: 2105 RVA: 0x00013364 File Offset: 0x00011564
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

		// Token: 0x0600083A RID: 2106 RVA: 0x000133C0 File Offset: 0x000115C0
		public static bool IsCellDateFormatted(Cell cell)
		{
			if (cell == null)
			{
				return false;
			}
			bool result = false;
			double numericCellValue = cell.NumericCellValue;
			if (DateUtil.IsValidExcelDate(numericCellValue))
			{
				CellStyle cellStyle = cell.CellStyle;
				int dataFormat = (int)cellStyle.DataFormat;
				string dataFormatString = cellStyle.GetDataFormatString();
				result = DateUtil.IsADateFormat(dataFormat, dataFormatString);
			}
			return result;
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00013404 File Offset: 0x00011604
		public static bool IsCellInternalDateFormatted(Cell cell)
		{
			if (cell == null)
			{
				return false;
			}
			bool result = false;
			double numericCellValue = cell.NumericCellValue;
			if (DateUtil.IsValidExcelDate(numericCellValue))
			{
				CellStyle cellStyle = cell.CellStyle;
				int dataFormat = (int)cellStyle.DataFormat;
				result = DateUtil.IsInternalDateFormat(dataFormat);
			}
			return result;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0001343D File Offset: 0x0001163D
		public static bool IsValidExcelDate(double value)
		{
			return value > -5E-324;
		}

		// Token: 0x04000361 RID: 865
		private static int SECONDS_PER_MINUTE = 60;

		// Token: 0x04000362 RID: 866
		private static int MINUTES_PER_HOUR = 60;

		// Token: 0x04000363 RID: 867
		private static int HOURS_PER_DAY = 24;

		// Token: 0x04000364 RID: 868
		private static int SECONDS_PER_DAY = DateUtil.HOURS_PER_DAY * DateUtil.MINUTES_PER_HOUR * DateUtil.SECONDS_PER_MINUTE;

		// Token: 0x04000365 RID: 869
		private static int BAD_DATE = -1;

		// Token: 0x04000366 RID: 870
		private static long DAY_MILLISECONDS = 86400000L;

		// Token: 0x04000367 RID: 871
		private static char[] TIME_SEPARATOR_PATTERN = new char[]
		{
			':'
		};
	}
}
