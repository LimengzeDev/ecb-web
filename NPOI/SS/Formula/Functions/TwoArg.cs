using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000429 RID: 1065
	public abstract class TwoArg : Fixed2ArgFunction
	{
		// Token: 0x0600285B RID: 10331 RVA: 0x00082EC4 File Offset: 0x000810C4
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double num;
			try
			{
				double d = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double d2 = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				num = this.Evaluate(d, d2);
				NumericFunction.CheckValue(num);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num);
		}

		// Token: 0x0600285C RID: 10332
		public abstract double Evaluate(double d0, double d1);
	}
}
