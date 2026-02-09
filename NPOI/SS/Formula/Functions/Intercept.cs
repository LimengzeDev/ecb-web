using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000AD RID: 173
	public class Intercept : Fixed2ArgFunction
	{
		// Token: 0x060003EE RID: 1006 RVA: 0x0000F467 File Offset: 0x0000D667
		public Intercept()
		{
			this.func = new LinearRegressionFunction(LinearRegressionFunction.FUNCTION.INTERCEPT);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000F47B File Offset: 0x0000D67B
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			return this.func.Evaluate(srcRowIndex, srcColumnIndex, arg0, arg1);
		}

		// Token: 0x0400032B RID: 811
		private LinearRegressionFunction func;
	}
}
