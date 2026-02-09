using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200044E RID: 1102
	public class Floor : TwoArg
	{
		// Token: 0x060028E2 RID: 10466 RVA: 0x000847ED File Offset: 0x000829ED
		public override double Evaluate(double d0, double d1)
		{
			if (d1 != Floor.ZERO)
			{
				return MathX.Floor(d0, d1);
			}
			if (d0 == Floor.ZERO)
			{
				return Floor.ZERO;
			}
			throw new EvaluationException(ErrorEval.DIV_ZERO);
		}

		// Token: 0x0400138A RID: 5002
		private static double ZERO;
	}
}
