using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x0200008E RID: 142
	internal class WorkdayFunction : FreeRefFunction
	{
		// Token: 0x06000375 RID: 885 RVA: 0x0000D77D File Offset: 0x0000B97D
		private WorkdayFunction(ArgumentsEvaluator anEvaluator)
		{
			this.evaluator = anEvaluator;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000D78C File Offset: 0x0000B98C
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
				double start = this.evaluator.EvaluateDateArg(args[0], rowIndex, columnIndex);
				int workdays = (int)Math.Floor(this.evaluator.EvaluateNumberArg(args[1], rowIndex, columnIndex));
				ValueEval arg = (args.Length == 3) ? args[2] : null;
				double[] holidays = this.evaluator.EvaluateDatesArg(arg, rowIndex, columnIndex);
				result = new NumberEval(DateUtil.GetExcelDate(WorkdayCalculator.instance.CalculateWorkdays(start, workdays, holidays)));
			}
			catch (EvaluationException)
			{
				result = ErrorEval.VALUE_INVALID;
			}
			return result;
		}

		// Token: 0x040002FE RID: 766
		public static FreeRefFunction instance = new WorkdayFunction(ArgumentsEvaluator.instance);

		// Token: 0x040002FF RID: 767
		private ArgumentsEvaluator evaluator;
	}
}
