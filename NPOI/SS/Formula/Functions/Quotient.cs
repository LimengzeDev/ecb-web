using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000BC RID: 188
	public class Quotient : Fixed2ArgFunction, FreeRefFunction
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x00010244 File Offset: 0x0000E444
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval venumerator, ValueEval vedenominator)
		{
			double num = 0.0;
			try
			{
				num = OperandResolver.CoerceValueToDouble(venumerator);
			}
			catch (EvaluationException)
			{
				return ErrorEval.VALUE_INVALID;
			}
			double num2 = 0.0;
			try
			{
				num2 = OperandResolver.CoerceValueToDouble(vedenominator);
			}
			catch (EvaluationException)
			{
				return ErrorEval.VALUE_INVALID;
			}
			if (num2 == 0.0)
			{
				return ErrorEval.DIV_ZERO;
			}
			return new NumberEval((double)((int)(num / num2)));
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000102C4 File Offset: 0x0000E4C4
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0], args[1]);
		}

		// Token: 0x04000367 RID: 871
		public static FreeRefFunction instance = new Quotient();
	}
}
