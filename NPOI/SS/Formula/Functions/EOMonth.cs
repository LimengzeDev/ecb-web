using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000A4 RID: 164
	public class EOMonth : FreeRefFunction
	{
		// Token: 0x060003C2 RID: 962 RVA: 0x0000EA24 File Offset: 0x0000CC24
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				double num = NumericFunction.SingleOperandEvaluate(args[0], ec.RowIndex, ec.ColumnIndex);
				int months = (int)NumericFunction.SingleOperandEvaluate(args[1], ec.RowIndex, ec.ColumnIndex);
				if (num >= 0.0 && num < 1.0)
				{
					num = 1.0;
				}
				DateTime date = DateUtil.GetJavaDate(num, false).AddMonths(months);
				date = date.AddMonths(1);
				date = new DateTime(date.Year, date.Month, 1);
				date = date.AddDays(-1.0);
				result = new NumberEval(DateUtil.GetExcelDate(date));
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x04000319 RID: 793
		public static FreeRefFunction instance = new EOMonth();
	}
}
