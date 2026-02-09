using System;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x0200008D RID: 141
	public class WorkdayCalculator
	{
		// Token: 0x0600036B RID: 875 RVA: 0x0000D59A File Offset: 0x0000B79A
		private WorkdayCalculator()
		{
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000D5A4 File Offset: 0x0000B7A4
		public int CalculateWorkdays(double start, double end, double[] holidays)
		{
			int num = this.PastDaysOfWeek(start, end, DayOfWeek.Saturday);
			int num2 = this.PastDaysOfWeek(start, end, DayOfWeek.Sunday);
			int num3 = this.CalculateNonWeekendHolidays(start, end, holidays);
			return (int)(end - start + 1.0) - num - num2 - num3;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000D5E4 File Offset: 0x0000B7E4
		public DateTime CalculateWorkdays(double start, int workdays, double[] holidays)
		{
			DateTime javaDate = DateUtil.GetJavaDate(start);
			int num = (workdays < 0) ? -1 : 1;
			DateTime dateTime = javaDate;
			double num2 = DateUtil.GetExcelDate(dateTime);
			while (workdays != 0)
			{
				dateTime = dateTime.AddDays((double)num);
				num2 += (double)num;
				if (dateTime.DayOfWeek != DayOfWeek.Saturday && dateTime.DayOfWeek != DayOfWeek.Sunday && !this.IsHoliday(num2, holidays))
				{
					workdays -= num;
				}
			}
			return dateTime;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000D644 File Offset: 0x0000B844
		public int PastDaysOfWeek(double start, double end, DayOfWeek dayOfWeek)
		{
			int num = 0;
			int i = (int)Math.Floor((start < end) ? start : end);
			int num2 = (int)Math.Floor((end > start) ? end : start);
			while (i <= num2)
			{
				if (DateUtil.GetJavaDate((double)i).DayOfWeek == dayOfWeek)
				{
					num++;
				}
				i++;
			}
			if (start >= end)
			{
				return -num;
			}
			return num;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000D69C File Offset: 0x0000B89C
		private int CalculateNonWeekendHolidays(double start, double end, double[] holidays)
		{
			int num = 0;
			double start2 = (start < end) ? start : end;
			double end2 = (end > start) ? end : start;
			for (int i = 0; i < holidays.Length; i++)
			{
				if (this.IsInARange(start2, end2, holidays[i]) && !this.IsWeekend(holidays[i]))
				{
					num++;
				}
			}
			if (start >= end)
			{
				return -num;
			}
			return num;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000D6F0 File Offset: 0x0000B8F0
		private bool IsWeekend(double aDate)
		{
			DateTime javaDate = DateUtil.GetJavaDate(aDate);
			return javaDate.DayOfWeek == DayOfWeek.Saturday || javaDate.DayOfWeek == DayOfWeek.Sunday;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000D71C File Offset: 0x0000B91C
		private bool IsHoliday(double aDate, double[] holidays)
		{
			for (int i = 0; i < holidays.Length; i++)
			{
				if (Math.Round(holidays[i]) == Math.Round(aDate))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000D74A File Offset: 0x0000B94A
		private int IsNonWorkday(double aDate, double[] holidays)
		{
			if (!this.IsWeekend(aDate) && !this.IsHoliday(aDate, holidays))
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000D762 File Offset: 0x0000B962
		private bool IsInARange(double start, double end, double aDate)
		{
			return aDate >= start && aDate <= end;
		}

		// Token: 0x040002FD RID: 765
		public static WorkdayCalculator instance = new WorkdayCalculator();
	}
}
