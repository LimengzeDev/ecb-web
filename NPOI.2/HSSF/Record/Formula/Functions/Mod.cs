using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003CC RID: 972
	public class Mod : TwoArg
	{
		// Token: 0x0600232C RID: 9004 RVA: 0x00067CD8 File Offset: 0x00065ED8
		public override double Evaluate(double d0, double d1)
		{
			if (d1 == NumericFunction.ZERO)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return MathX.mod(d0, d1);
		}
	}
}
