using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200035F RID: 863
	public class Floor : TwoArg
	{
		// Token: 0x06002025 RID: 8229 RVA: 0x0005D720 File Offset: 0x0005B920
		public override double Evaluate(double d0, double d1)
		{
			if (d1 != Floor.ZERO)
			{
				return MathX.floor(d0, d1);
			}
			if (d0 == Floor.ZERO)
			{
				return Floor.ZERO;
			}
			throw new EvaluationException(ErrorEval.DIV_ZERO);
		}

		// Token: 0x04000F7C RID: 3964
		private static double ZERO;
	}
}
