using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x0200008B RID: 139
	public class NetworkdaysFunction : FreeRefFunction
	{
		// Token: 0x06000364 RID: 868 RVA: 0x0000D48F File Offset: 0x0000B68F
		private NetworkdaysFunction(ArgumentsEvaluator anEvaluator)
		{
			this.evaluator = anEvaluator;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000D4A0 File Offset: 0x0000B6A0
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length < 2 || args.Length > 3)
			{
				return ErrorEval.VALUE_INVALID;
			}
			int rowIndex = ec.RowIndex;
			int columnIndex = ec.ColumnIndex;
			ValueEval result;
			try
			{
				double num = this.evaluator.EvaluateDateArg(args[0], rowIndex, columnIndex);
				double num2 = this.evaluator.EvaluateDateArg(args[1], rowIndex, columnIndex);
				if (num > num2)
				{
					result = ErrorEval.NAME_INVALID;
				}
				else
				{
					ValueEval arg = (args.Length == 3) ? args[2] : null;
					double[] holidays = this.evaluator.EvaluateDatesArg(arg, rowIndex, columnIndex);
					result = new NumberEval((double)WorkdayCalculator.instance.CalculateWorkdays(num, num2, holidays));
				}
			}
			catch (EvaluationException)
			{
				result = ErrorEval.VALUE_INVALID;
			}
			return result;
		}

		// Token: 0x040002F9 RID: 761
		public static FreeRefFunction instance = new NetworkdaysFunction(ArgumentsEvaluator.instance);

		// Token: 0x040002FA RID: 762
		private ArgumentsEvaluator evaluator;
	}
}
