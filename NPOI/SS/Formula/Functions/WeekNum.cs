using System;
using System.Globalization;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000C7 RID: 199
	public class WeekNum : Fixed2ArgFunction, FreeRefFunction
	{
		// Token: 0x0600044F RID: 1103 RVA: 0x000111DC File Offset: 0x0000F3DC
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval serialNumVE, ValueEval returnTypeVE)
		{
			double date = 0.0;
			try
			{
				date = NumericFunction.SingleOperandEvaluate(serialNumVE, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException)
			{
				return ErrorEval.VALUE_INVALID;
			}
			DateTime javaDate = DateUtil.GetJavaDate(date, false);
			int num = 0;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(returnTypeVE, srcRowIndex, srcColumnIndex);
				num = OperandResolver.CoerceValueToInt(singleValue);
			}
			catch (EvaluationException)
			{
				return ErrorEval.NUM_ERROR;
			}
			if (num != 1 && num != 2)
			{
				return ErrorEval.NUM_ERROR;
			}
			return new NumberEval((double)this.getWeekNo(javaDate, num));
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001126C File Offset: 0x0000F46C
		public int getWeekNo(DateTime dt, int weekStartOn)
		{
			GregorianCalendar gregorianCalendar = new GregorianCalendar();
			int weekOfYear;
			if (weekStartOn == 1)
			{
				weekOfYear = gregorianCalendar.GetWeekOfYear(dt, CalendarWeekRule.FirstDay, DayOfWeek.Sunday);
			}
			else
			{
				weekOfYear = gregorianCalendar.GetWeekOfYear(dt, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
			}
			return weekOfYear;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001129A File Offset: 0x0000F49A
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length == 2)
			{
				return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0], args[1]);
			}
			return ErrorEval.VALUE_INVALID;
		}

		// Token: 0x0400037D RID: 893
		public static FreeRefFunction instance = new WeekNum();
	}
}
