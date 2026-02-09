using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x020003C8 RID: 968
	public class YearFracCalculator
	{
		// Token: 0x0600269C RID: 9884 RVA: 0x0007BC28 File Offset: 0x00079E28
		public static double Calculate(double pStartDateVal, double pEndDateVal, int basis)
		{
			if (basis < 0 || basis >= 5)
			{
				throw new EvaluationException(ErrorEval.NUM_ERROR);
			}
			int num = (int)Math.Floor(pStartDateVal);
			int num2 = (int)Math.Floor(pEndDateVal);
			if (num == num2)
			{
				return 0.0;
			}
			if (num > num2)
			{
				int num3 = num;
				num = num2;
				num2 = num3;
			}
			switch (basis)
			{
			case 0:
				return YearFracCalculator.Basis0(num, num2);
			case 1:
				return YearFracCalculator.Basis1(num, num2);
			case 2:
				return YearFracCalculator.Basis2(num, num2);
			case 3:
				return YearFracCalculator.Basis3((double)num, (double)num2);
			case 4:
				return YearFracCalculator.Basis4(num, num2);
			default:
				throw new InvalidOperationException("cannot happen");
			}
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x0007BCC4 File Offset: 0x00079EC4
		public static double Basis0(int startDateVal, int endDateVal)
		{
			YearFracCalculator.SimpleDate simpleDate = YearFracCalculator.CreateDate(startDateVal);
			YearFracCalculator.SimpleDate simpleDate2 = YearFracCalculator.CreateDate(endDateVal);
			int num = simpleDate.day;
			int num2 = simpleDate2.day;
			if (num == 31 && num2 == 31)
			{
				num = 30;
				num2 = 30;
			}
			else if (num == 31)
			{
				num = 30;
			}
			else if (num == 30 && num2 == 31)
			{
				num2 = 30;
			}
			else if (simpleDate.month == 2 && YearFracCalculator.IsLastDayOfMonth(simpleDate))
			{
				num = 30;
				if (simpleDate2.month == 2 && YearFracCalculator.IsLastDayOfMonth(simpleDate2))
				{
					num2 = 30;
				}
			}
			return YearFracCalculator.CalculateAdjusted(simpleDate, simpleDate2, num, num2);
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x0007BD4C File Offset: 0x00079F4C
		public static double Basis1(int startDateVal, int endDateVal)
		{
			YearFracCalculator.SimpleDate simpleDate = YearFracCalculator.CreateDate(startDateVal);
			YearFracCalculator.SimpleDate simpleDate2 = YearFracCalculator.CreateDate(endDateVal);
			double num;
			if (YearFracCalculator.IsGreaterThanOneYear(simpleDate, simpleDate2))
			{
				num = YearFracCalculator.AverageYearLength(simpleDate.year, simpleDate2.year);
			}
			else if (YearFracCalculator.ShouldCountFeb29(simpleDate, simpleDate2))
			{
				num = 366.0;
			}
			else
			{
				num = 365.0;
			}
			return YearFracCalculator.DateDiff(simpleDate.ticks, simpleDate2.ticks) / num;
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x0007BDB6 File Offset: 0x00079FB6
		public static double Basis2(int startDateVal, int endDateVal)
		{
			return (double)(endDateVal - startDateVal) / 360.0;
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x0007BDC6 File Offset: 0x00079FC6
		public static double Basis3(double startDateVal, double endDateVal)
		{
			return (endDateVal - startDateVal) / 365.0;
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x0007BDD8 File Offset: 0x00079FD8
		public static double Basis4(int startDateVal, int endDateVal)
		{
			YearFracCalculator.SimpleDate simpleDate = YearFracCalculator.CreateDate(startDateVal);
			YearFracCalculator.SimpleDate simpleDate2 = YearFracCalculator.CreateDate(endDateVal);
			int num = simpleDate.day;
			int num2 = simpleDate2.day;
			if (num == 31)
			{
				num = 30;
			}
			if (num2 == 31)
			{
				num2 = 30;
			}
			return YearFracCalculator.CalculateAdjusted(simpleDate, simpleDate2, num, num2);
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x0007BE1C File Offset: 0x0007A01C
		private static double CalculateAdjusted(YearFracCalculator.SimpleDate startDate, YearFracCalculator.SimpleDate endDate, int date1day, int date2day)
		{
			double num = (double)((endDate.year - startDate.year) * 360 + (endDate.month - startDate.month) * 30 + (date2day - date1day));
			return num / 360.0;
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x0007BE5E File Offset: 0x0007A05E
		private static bool IsLastDayOfMonth(YearFracCalculator.SimpleDate date)
		{
			return date.day >= 28 && date.day == YearFracCalculator.GetLastDayOfMonth(date);
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x0007BE7C File Offset: 0x0007A07C
		private static int GetLastDayOfMonth(YearFracCalculator.SimpleDate date)
		{
			switch (date.month)
			{
			case 1:
			case 3:
			case 5:
			case 7:
			case 8:
			case 10:
			case 12:
				return 31;
			case 4:
			case 6:
			case 9:
			case 11:
				return 30;
			}
			if (YearFracCalculator.IsLeapYear(date.year))
			{
				return 29;
			}
			return 28;
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x0007BEE4 File Offset: 0x0007A0E4
		private static bool ShouldCountFeb29(YearFracCalculator.SimpleDate start, YearFracCalculator.SimpleDate end)
		{
			bool flag = YearFracCalculator.IsLeapYear(start.year);
			if (flag && start.year == end.year)
			{
				return true;
			}
			bool flag2 = YearFracCalculator.IsLeapYear(end.year);
			if (!flag && !flag2)
			{
				return false;
			}
			if (flag)
			{
				switch (start.month)
				{
				case 1:
				case 2:
					return true;
				default:
					return false;
				}
			}
			else
			{
				if (!flag2)
				{
					return false;
				}
				switch (end.month)
				{
				case 1:
					return false;
				case 2:
					return end.day == 29;
				default:
					return true;
				}
			}
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x0007BF70 File Offset: 0x0007A170
		private static double DateDiff(long startDateTicks, long endDateTicks)
		{
			return new TimeSpan(endDateTicks - startDateTicks).TotalDays;
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x0007BF90 File Offset: 0x0007A190
		private static double AverageYearLength(int startYear, int endYear)
		{
			int num = 0;
			for (int i = startYear; i <= endYear; i++)
			{
				num += 365;
				if (YearFracCalculator.IsLeapYear(i))
				{
					num++;
				}
			}
			double num2 = (double)(endYear - startYear + 1);
			return (double)num / num2;
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x0007BFCA File Offset: 0x0007A1CA
		private static bool IsLeapYear(int i)
		{
			return i % 4 == 0 && (i % 400 == 0 || i % 100 != 0);
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x0007BFE8 File Offset: 0x0007A1E8
		private static bool IsGreaterThanOneYear(YearFracCalculator.SimpleDate start, YearFracCalculator.SimpleDate end)
		{
			return start.year != end.year && (start.year + 1 != end.year || (start.month <= end.month && (start.month < end.month || start.day < end.day)));
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x0007C048 File Offset: 0x0007A248
		private static YearFracCalculator.SimpleDate CreateDate(int dayCount)
		{
			DateTime now = DateTime.Now;
			DateUtil.SetCalendar(ref now, dayCount, 0, false, false);
			return new YearFracCalculator.SimpleDate(now);
		}

		// Token: 0x040012AA RID: 4778
		private const int MS_PER_HOUR = 3600000;

		// Token: 0x040012AB RID: 4779
		private const int MS_PER_DAY = 86400000;

		// Token: 0x040012AC RID: 4780
		private const int DAYS_PER_NORMAL_YEAR = 365;

		// Token: 0x040012AD RID: 4781
		private const int DAYS_PER_LEAP_YEAR = 366;

		// Token: 0x040012AE RID: 4782
		private const int LONG_MONTH_LEN = 31;

		// Token: 0x040012AF RID: 4783
		private const int SHORT_MONTH_LEN = 30;

		// Token: 0x040012B0 RID: 4784
		private const int SHORT_FEB_LEN = 28;

		// Token: 0x040012B1 RID: 4785
		private const int LONG_FEB_LEN = 29;

		// Token: 0x020003C9 RID: 969
		private class SimpleDate
		{
			// Token: 0x060026AC RID: 9900 RVA: 0x0007C074 File Offset: 0x0007A274
			public SimpleDate(DateTime date)
			{
				this.year = date.Year;
				this.month = date.Month;
				this.day = date.Day;
				this.ticks = date.Ticks;
			}

			// Token: 0x040012B2 RID: 4786
			public const int JANUARY = 1;

			// Token: 0x040012B3 RID: 4787
			public const int FEBRUARY = 2;

			// Token: 0x040012B4 RID: 4788
			public int year;

			// Token: 0x040012B5 RID: 4789
			public int month;

			// Token: 0x040012B6 RID: 4790
			public int day;

			// Token: 0x040012B7 RID: 4791
			public long ticks;
		}
	}
}
