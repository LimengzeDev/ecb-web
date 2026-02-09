using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Record.Formula.Atp
{
	// Token: 0x02000090 RID: 144
	public class YearFracCalculator
	{
		// Token: 0x0600041F RID: 1055 RVA: 0x0000A348 File Offset: 0x00008548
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

		// Token: 0x06000420 RID: 1056 RVA: 0x0000A3E4 File Offset: 0x000085E4
		public static double Basis0(int startDateVal, int endDateVal)
		{
			YearFracCalculator.SimpleDate simpleDate = YearFracCalculator.CreateDate(startDateVal);
			YearFracCalculator.SimpleDate simpleDate2 = YearFracCalculator.CreateDate(endDateVal);
			int num = simpleDate.day;
			int num2 = simpleDate2.day;
			if (num == YearFracCalculator.LONG_MONTH_LEN && num2 == YearFracCalculator.LONG_MONTH_LEN)
			{
				num = YearFracCalculator.SHORT_MONTH_LEN;
				num2 = YearFracCalculator.SHORT_MONTH_LEN;
			}
			else if (num == YearFracCalculator.LONG_MONTH_LEN)
			{
				num = YearFracCalculator.SHORT_MONTH_LEN;
			}
			else if (num == YearFracCalculator.SHORT_MONTH_LEN && num2 == YearFracCalculator.LONG_MONTH_LEN)
			{
				num2 = YearFracCalculator.SHORT_MONTH_LEN;
			}
			else if (simpleDate.month == 2 && YearFracCalculator.IsLastDayOfMonth(simpleDate))
			{
				num = YearFracCalculator.SHORT_MONTH_LEN;
				if (simpleDate2.month == 2 && YearFracCalculator.IsLastDayOfMonth(simpleDate2))
				{
					num2 = YearFracCalculator.SHORT_MONTH_LEN;
				}
			}
			return YearFracCalculator.CalculateAdjusted(simpleDate, simpleDate2, num, num2);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000A48C File Offset: 0x0000868C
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
				num = (double)YearFracCalculator.DAYS_PER_LEAP_YEAR;
			}
			else
			{
				num = (double)YearFracCalculator.DAYS_PER_NORMAL_YEAR;
			}
			return YearFracCalculator.DateDiff(simpleDate.ticks, simpleDate2.ticks) / num;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000A4F0 File Offset: 0x000086F0
		public static double Basis2(int startDateVal, int endDateVal)
		{
			return (double)(endDateVal - startDateVal) / 360.0;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000A500 File Offset: 0x00008700
		public static double Basis3(double startDateVal, double endDateVal)
		{
			return (endDateVal - startDateVal) / 365.0;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000A510 File Offset: 0x00008710
		public static double Basis4(int startDateVal, int endDateVal)
		{
			YearFracCalculator.SimpleDate simpleDate = YearFracCalculator.CreateDate(startDateVal);
			YearFracCalculator.SimpleDate simpleDate2 = YearFracCalculator.CreateDate(endDateVal);
			int num = simpleDate.day;
			int num2 = simpleDate2.day;
			if (num == YearFracCalculator.LONG_MONTH_LEN)
			{
				num = YearFracCalculator.SHORT_MONTH_LEN;
			}
			if (num2 == YearFracCalculator.LONG_MONTH_LEN)
			{
				num2 = YearFracCalculator.SHORT_MONTH_LEN;
			}
			return YearFracCalculator.CalculateAdjusted(simpleDate, simpleDate2, num, num2);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000A560 File Offset: 0x00008760
		private static double CalculateAdjusted(YearFracCalculator.SimpleDate startDate, YearFracCalculator.SimpleDate endDate, int date1day, int date2day)
		{
			double num = (double)((endDate.year - startDate.year) * 360 + (endDate.month - startDate.month) * YearFracCalculator.SHORT_MONTH_LEN + (date2day - date1day));
			return num / 360.0;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000A5A5 File Offset: 0x000087A5
		private static bool IsLastDayOfMonth(YearFracCalculator.SimpleDate date)
		{
			return date.day >= YearFracCalculator.SHORT_FEB_LEN && date.day == YearFracCalculator.GetLastDayOfMonth(date);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000A5C4 File Offset: 0x000087C4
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
				return YearFracCalculator.LONG_MONTH_LEN;
			case 4:
			case 6:
			case 9:
			case 11:
				return YearFracCalculator.SHORT_MONTH_LEN;
			}
			if (YearFracCalculator.IsLeapYear(date.year))
			{
				return YearFracCalculator.LONG_FEB_LEN;
			}
			return YearFracCalculator.SHORT_FEB_LEN;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000A638 File Offset: 0x00008838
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
					return end.day == YearFracCalculator.LONG_FEB_LEN;
				default:
					return true;
				}
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000A6C8 File Offset: 0x000088C8
		private static double DateDiff(long startDateTicks, long endDateTicks)
		{
			return new TimeSpan(endDateTicks - startDateTicks).TotalDays;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000A6E8 File Offset: 0x000088E8
		private static double AverageYearLength(int startYear, int endYear)
		{
			int num = 0;
			for (int i = startYear; i <= endYear; i++)
			{
				num += YearFracCalculator.DAYS_PER_NORMAL_YEAR;
				if (YearFracCalculator.IsLeapYear(i))
				{
					num++;
				}
			}
			double num2 = (double)(endYear - startYear + 1);
			return (double)num / num2;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000A722 File Offset: 0x00008922
		private static bool IsLeapYear(int i)
		{
			return i % 4 == 0 && (i % 400 == 0 || i % 100 != 0);
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000A740 File Offset: 0x00008940
		private static bool IsGreaterThanOneYear(YearFracCalculator.SimpleDate start, YearFracCalculator.SimpleDate end)
		{
			return start.year != end.year && (start.year + 1 != end.year || (start.month <= end.month && (start.month < end.month || start.day < end.day)));
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000A79D File Offset: 0x0000899D
		private static YearFracCalculator.SimpleDate CreateDate(int dayCount)
		{
			return new YearFracCalculator.SimpleDate(DateUtil.GetJavaDate((double)dayCount));
		}

		// Token: 0x040001E0 RID: 480
		private static int MS_PER_HOUR = 3600000;

		// Token: 0x040001E1 RID: 481
		private static int MS_PER_DAY = 24 * YearFracCalculator.MS_PER_HOUR;

		// Token: 0x040001E2 RID: 482
		private static int DAYS_PER_NORMAL_YEAR = 365;

		// Token: 0x040001E3 RID: 483
		private static int DAYS_PER_LEAP_YEAR = YearFracCalculator.DAYS_PER_NORMAL_YEAR + 1;

		// Token: 0x040001E4 RID: 484
		private static int LONG_MONTH_LEN = 31;

		// Token: 0x040001E5 RID: 485
		private static int SHORT_MONTH_LEN = 30;

		// Token: 0x040001E6 RID: 486
		private static int SHORT_FEB_LEN = 28;

		// Token: 0x040001E7 RID: 487
		private static int LONG_FEB_LEN = YearFracCalculator.SHORT_FEB_LEN + 1;

		// Token: 0x02000091 RID: 145
		private class SimpleDate
		{
			// Token: 0x06000430 RID: 1072 RVA: 0x0000A80F File Offset: 0x00008A0F
			public SimpleDate(DateTime date)
			{
				this.year = date.Year;
				this.month = date.Month;
				this.day = date.Day;
				this.ticks = date.Ticks;
			}

			// Token: 0x040001E8 RID: 488
			public const int JANUARY = 1;

			// Token: 0x040001E9 RID: 489
			public const int FEBRUARY = 2;

			// Token: 0x040001EA RID: 490
			public int year;

			// Token: 0x040001EB RID: 491
			public int month;

			// Token: 0x040001EC RID: 492
			public int day;

			// Token: 0x040001ED RID: 493
			public long ticks;
		}
	}
}
