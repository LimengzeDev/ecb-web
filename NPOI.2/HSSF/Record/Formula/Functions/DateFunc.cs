using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020002C7 RID: 711
	public class DateFunc : Fixed3ArgFunction
	{
		// Token: 0x060019DE RID: 6622 RVA: 0x00048A9C File Offset: 0x00046C9C
		private DateFunc()
		{
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x00048AA4 File Offset: 0x00046CA4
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

		// Token: 0x060019E0 RID: 6624 RVA: 0x00048B10 File Offset: 0x00046D10
		public double Evaluate(int year, int month, int day)
		{
			if (year < 0 || month < 0 || day < 0)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			if (year == 1900 && month == 2 && day == 29)
			{
				return 60.0;
			}
			if (year == 1900 && ((month == 1 && day >= 60) || (month == 2 && day >= 30)))
			{
				day--;
			}
			return DateUtil.GetExcelDate(year, month, day, 0, 0, 0, false);
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x00048B7C File Offset: 0x00046D7C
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

		// Token: 0x04000C3B RID: 3131
		public static Function instance = new DateFunc();
	}
}
