using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x0200008A RID: 138
	internal class IfError : FreeRefFunction
	{
		// Token: 0x06000360 RID: 864 RVA: 0x0000D413 File Offset: 0x0000B613
		private IfError()
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000D41C File Offset: 0x0000B61C
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				result = IfError.EvaluateInternal(args[0], args[1], ec.RowIndex, ec.ColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000D46C File Offset: 0x0000B66C
		private static ValueEval EvaluateInternal(ValueEval arg, ValueEval iferror, int srcCellRow, int srcCellCol)
		{
			arg = WorkbookEvaluator.DereferenceResult(arg, srcCellRow, srcCellCol);
			if (arg is ErrorEval)
			{
				return iferror;
			}
			return arg;
		}

		// Token: 0x040002F8 RID: 760
		public static FreeRefFunction Instance = new IfError();
	}
}
