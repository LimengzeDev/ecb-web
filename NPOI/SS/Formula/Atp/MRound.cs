using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x020003C4 RID: 964
	internal class MRound : FreeRefFunction
	{
		// Token: 0x0600268D RID: 9869 RVA: 0x0007B8B9 File Offset: 0x00079AB9
		private MRound()
		{
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x0007B8C4 File Offset: 0x00079AC4
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				double num = OperandResolver.CoerceValueToDouble(OperandResolver.GetSingleValue(args[0], ec.RowIndex, ec.ColumnIndex));
				double num2 = OperandResolver.CoerceValueToDouble(OperandResolver.GetSingleValue(args[1], ec.RowIndex, ec.ColumnIndex));
				double num3;
				if (num2 == 0.0)
				{
					num3 = 0.0;
				}
				else
				{
					if (num * num2 < 0.0)
					{
						throw new EvaluationException(ErrorEval.NUM_ERROR);
					}
					num3 = num2 * Math.Round(num / num2, MidpointRounding.AwayFromZero);
				}
				NumericFunction.CheckValue(num3);
				result = new NumberEval(num3);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x040012A4 RID: 4772
		public static FreeRefFunction Instance = new MRound();
	}
}
