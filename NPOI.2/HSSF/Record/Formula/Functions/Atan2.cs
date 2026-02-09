using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200010C RID: 268
	public class Atan2 : TwoArg
	{
		// Token: 0x06000968 RID: 2408 RVA: 0x00016351 File Offset: 0x00014551
		public override double Evaluate(double d0, double d1)
		{
			if (d0 == NumericFunction.ZERO && d1 == NumericFunction.ZERO)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return Math.Atan2(d1, d0);
		}
	}
}
