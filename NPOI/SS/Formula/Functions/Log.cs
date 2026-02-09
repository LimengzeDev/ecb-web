using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000483 RID: 1155
	public class Log : Var1or2ArgFunction
	{
		// Token: 0x060029A8 RID: 10664 RVA: 0x000870B0 File Offset: 0x000852B0
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			double num;
			try
			{
				double d = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				num = Math.Log(d) / NumericFunction.LOG_10_TO_BASE_e;
				NumericFunction.CheckValue(num);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num);
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x00087100 File Offset: 0x00085300
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double num4;
			try
			{
				double d = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double num = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				double num2 = Math.Log(d);
				double num3 = num;
				if (num3 == 2.718281828459045)
				{
					num4 = num2;
				}
				else
				{
					num4 = num2 / Math.Log(num3);
				}
				NumericFunction.CheckValue(num4);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num4);
		}
	}
}
