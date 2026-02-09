using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000490 RID: 1168
	public class Trunc : Var1or2ArgFunction
	{
		// Token: 0x060029C8 RID: 10696 RVA: 0x0008747F File Offset: 0x0008567F
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, arg0, Trunc.TRUNC_ARG2_DEFAULT);
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x00087490 File Offset: 0x00085690
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double num3;
			try
			{
				double num = NumericFunction.SingleOperandEvaluate(arg0, srcRowIndex, srcColumnIndex);
				double y = NumericFunction.SingleOperandEvaluate(arg1, srcRowIndex, srcColumnIndex);
				double num2 = Math.Pow(10.0, y);
				if (num < 0.0)
				{
					num3 = -Math.Floor(-num * num2) / num2;
				}
				else
				{
					num3 = Math.Floor(num * num2) / num2;
				}
				NumericFunction.CheckValue(num3);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num3);
		}

		// Token: 0x040013AD RID: 5037
		private static NumberEval TRUNC_ARG2_DEFAULT = new NumberEval(0.0);
	}
}
