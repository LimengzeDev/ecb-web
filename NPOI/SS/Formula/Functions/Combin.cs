using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200042E RID: 1070
	public class Combin : TwoArg
	{
		// Token: 0x06002868 RID: 10344 RVA: 0x000830A0 File Offset: 0x000812A0
		public override double Evaluate(double d0, double d1)
		{
			if (d0 > 2147483647.0 || d1 > 2147483647.0)
			{
				throw new EvaluationException(ErrorEval.NUM_ERROR);
			}
			return MathX.NChooseK((int)d0, (int)d1);
		}
	}
}
