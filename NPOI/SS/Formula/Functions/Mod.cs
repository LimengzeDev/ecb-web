using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000471 RID: 1137
	public class Mod : TwoArg
	{
		// Token: 0x0600297A RID: 10618 RVA: 0x00086AA0 File Offset: 0x00084CA0
		public override double Evaluate(double d0, double d1)
		{
			if (d1 == 0.0)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return MathX.Mod(d0, d1);
		}
	}
}
