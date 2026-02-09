using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000C1 RID: 193
	public class Slope : Fixed2ArgFunction
	{
		// Token: 0x06000436 RID: 1078 RVA: 0x00010C62 File Offset: 0x0000EE62
		public Slope()
		{
			this.func = new LinearRegressionFunction(LinearRegressionFunction.FUNCTION.SLOPE);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00010C76 File Offset: 0x0000EE76
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			return this.func.Evaluate(srcRowIndex, srcColumnIndex, arg0, arg1);
		}

		// Token: 0x0400036A RID: 874
		private LinearRegressionFunction func;
	}
}
