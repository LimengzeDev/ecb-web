using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x020003C6 RID: 966
	internal class RandBetween : FreeRefFunction
	{
		// Token: 0x06002694 RID: 9876 RVA: 0x0007BA45 File Offset: 0x00079C45
		private RandBetween()
		{
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x0007BA50 File Offset: 0x00079C50
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			double num;
			double num2;
			try
			{
				num = OperandResolver.CoerceValueToDouble(OperandResolver.GetSingleValue(args[0], ec.RowIndex, ec.ColumnIndex));
				num2 = OperandResolver.CoerceValueToDouble(OperandResolver.GetSingleValue(args[1], ec.RowIndex, ec.ColumnIndex));
				if (num > num2)
				{
					return ErrorEval.NUM_ERROR;
				}
			}
			catch (EvaluationException)
			{
				return ErrorEval.VALUE_INVALID;
			}
			num = Math.Ceiling(num);
			num2 = Math.Floor(num2);
			if (num > num2)
			{
				num2 = num;
			}
			Random random = new Random();
			return new NumberEval(num + (double)((int)(random.NextDouble() * (num2 - num + 1.0))));
		}

		// Token: 0x040012A8 RID: 4776
		public static FreeRefFunction Instance = new RandBetween();
	}
}
