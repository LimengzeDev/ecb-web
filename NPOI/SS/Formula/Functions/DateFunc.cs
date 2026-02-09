using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000442 RID: 1090
	public class DateFunc : Fixed3ArgFunction
	{
		// Token: 0x060028B3 RID: 10419 RVA: 0x00083EE0 File Offset: 0x000820E0
		private DateFunc()
		{
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x00083EE8 File Offset: 0x000820E8
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			double num3;
			try
			{
				double d = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double num = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				double num2 = NumericFunction.SingleOperandEvaluate(arg2, srcRowIndex, srcColumnIndex);
				num3 = this.Evaluate(this.GetYear(d), (int)num, (int)num2);
				NumericFunction.CheckValue(num3);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num3);
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x00083F54 File Offset: 0x00082154
		public double Evaluate(int year, int month, int pDay)
		{
			if (year < 0)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			while (month <= 0)
			{
				year--;
				month += 12;
			}
			if (year == 1900 && month == 2 && pDay == 29)
			{
				return 60.0;
			}
			int num = pDay;
			if (year == 1900 && ((month == 1 && num >= 60) || (month == 2 && num >= 30)))
			{
				num--;
			}
			bool use1904windowing = false;
			return DateUtil.GetExcelDate(year, month, num, 0, 0, 0, use1904windowing);
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x00083FC8 File Offset: 0x000821C8
		private int GetYear(double d)
		{
			int num = (int)d;
			if (num < 0)
			{
				return -1;
			}
			if (num >= 1900)
			{
				return num;
			}
			return 1900 + num;
		}

		// Token: 0x04001382 RID: 4994
		public static Function instance = new DateFunc();
	}
}
