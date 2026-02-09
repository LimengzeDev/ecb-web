using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000443 RID: 1091
	public class Days360 : Var2or3ArgFunction
	{
		// Token: 0x060028B8 RID: 10424 RVA: 0x00083FFC File Offset: 0x000821FC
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

		// Token: 0x060028B9 RID: 10425 RVA: 0x0008404C File Offset: 0x0008224C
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

		// Token: 0x060028BA RID: 10426 RVA: 0x000840B0 File Offset: 0x000822B0
		private double Evaluate(double d0, double d1)
		{
			DateTime startingDate = this.GetStartingDate(d0);
			DateTime endingDateAccordingToStartingDate = this.GetEndingDateAccordingToStartingDate(d1, startingDate);
			long num = (long)(startingDate.Month * 30 + startingDate.Day);
			long num2 = (long)((endingDateAccordingToStartingDate.Year - startingDate.Year) * 360 + endingDateAccordingToStartingDate.Month * 30 + endingDateAccordingToStartingDate.Day);
			return (double)(num2 - num);
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x00084110 File Offset: 0x00082310
		private DateTime GetDate(double date)
		{
			return DateUtil.GetJavaDate(date);
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x00084118 File Offset: 0x00082318
		private DateTime GetStartingDate(double date)
		{
			DateTime date2 = this.GetDate(date);
			if (this.IsLastDayOfMonth(date2))
			{
				date2 = new DateTime(date2.Year, date2.Month, 30, date2.Hour, date2.Minute, date2.Second);
			}
			return date2;
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x00084164 File Offset: 0x00082364
		private DateTime GetEndingDateAccordingToStartingDate(double date, DateTime startingDate)
		{
			DateTime dateTime = DateUtil.GetJavaDate(date, false);
			if (this.IsLastDayOfMonth(dateTime) && startingDate.Day < 30)
			{
				dateTime = this.GetFirstDayOfNextMonth(dateTime);
			}
			return dateTime;
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x00084198 File Offset: 0x00082398
		private bool IsLastDayOfMonth(DateTime date)
		{
			return date.AddDays(1.0).Month != date.Month;
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x000841CC File Offset: 0x000823CC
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
