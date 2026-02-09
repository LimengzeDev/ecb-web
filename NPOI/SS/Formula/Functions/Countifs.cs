using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000099 RID: 153
	public class Countifs : FreeRefFunction
	{
		// Token: 0x06000394 RID: 916 RVA: 0x0000DE8C File Offset: 0x0000C08C
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			double num = double.NaN;
			if (args.Length == 0 || args.Length % 2 > 0)
			{
				return ErrorEval.VALUE_INVALID;
			}
			int i = 0;
			while (i < args.Length)
			{
				ValueEval valueEval = args[i];
				ValueEval valueEval2 = args[i + 1];
				i += 2;
				NumberEval numberEval = (NumberEval)new Countif().Evaluate(new ValueEval[]
				{
					valueEval,
					valueEval2
				}, ec.RowIndex, ec.ColumnIndex);
				if (double.IsNaN(num))
				{
					num = numberEval.NumberValue;
				}
				else if (numberEval.NumberValue < num)
				{
					num = numberEval.NumberValue;
				}
			}
			return new NumberEval(double.IsNaN(num) ? 0.0 : num);
		}

		// Token: 0x04000304 RID: 772
		public static FreeRefFunction instance = new Countifs();
	}
}
