using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200047E RID: 1150
	public class Atan2 : TwoArg
	{
		// Token: 0x0600299D RID: 10653 RVA: 0x00087033 File Offset: 0x00085233
		public override double Evaluate(double d0, double d1)
		{
			if (d0 == 0.0 && d1 == 0.0)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return Math.Atan2(d1, d0);
		}
	}
}
