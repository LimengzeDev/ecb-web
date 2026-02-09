using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000141 RID: 321
	public class Days360 : Var2or3ArgFunction
	{
		// Token: 0x06000B7D RID: 2941 RVA: 0x0001BB50 File Offset: 0x00019D50
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double value;
			try
			{
				double d = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double d2 = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				value = this.Evaluate(d, d2);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(value);
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0001BBA0 File Offset: 0x00019DA0
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			double value;
			try
			{
				double d = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double d2 = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				ValueEval singleValue = OperandResolver.GetSingleValue(arg2, srcRowIndex, srcColumnIndex);
				OperandResolver.CoerceValueToBoolean(singleValue, false);
				value = this.Evaluate(d, d2);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(value);
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0001BC04 File Offset: 0x00019E04
		private double Evaluate(double d0, double d1)
		{
			DateTime startingDate = this.GetStartingDate(d0);
			DateTime endingDateAccordingToStartingDate = this.GetEndingDateAccordingToStartingDate(d1, startingDate);
			long num = (long)(startingDate.Month * 30 + startingDate.Day);
			long num2 = (long)((endingDateAccordingToStartingDate.Year - startingDate.Year) * 360 + endingDateAccordingToStartingDate.Month * 30 + endingDateAccordingToStartingDate.Day);
			return (double)(num2 - num);
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0001BC64 File Offset: 0x00019E64
		private DateTime GetDate(double date)
		{
			return DateUtil.GetJavaDate(date);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0001BC6C File Offset: 0x00019E6C
		private DateTime GetStartingDate(double date)
		{
			DateTime date2 = this.GetDate(date);
			if (this.IsLastDayOfMonth(date2))
			{
				date2 = new DateTime(date2.Year, date2.Month, 30, date2.Hour, date2.Minute, date2.Second);
			}
			return date2;
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0001BCB8 File Offset: 0x00019EB8
		private DateTime GetEndingDateAccordingToStartingDate(double date, DateTime startingDate)
		{
			DateTime dateTime = DateUtil.GetJavaDate(date, false);
			if (this.IsLastDayOfMonth(dateTime) && startingDate.Day < 30)
			{
				dateTime = this.GetFirstDayOfNextMonth(dateTime);
			}
			return dateTime;
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0001BCEC File Offset: 0x00019EEC
		private bool IsLastDayOfMonth(DateTime date)
		{
			return date.AddDays(1.0).Month != date.Month;
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0001BD20 File Offset: 0x00019F20
		private DateTime GetFirstDayOfNextMonth(DateTime date)
		{
			DateTime result;
			if (date.Month < 12)
			{
				result = new DateTime(date.Year, date.Month + 1, 1, date.Hour, date.Minute, date.Second);
			}
			else
			{
				result = new DateTime(date.Year + 1, 1, 1, date.Hour, date.Minute, date.Second);
			}
			return result;
		}
	}
}
