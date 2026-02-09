using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003F7 RID: 1015
	public class DivideEval : TwoOperandNumericOperation
	{
		// Token: 0x0600278A RID: 10122 RVA: 0x0007F7B9 File Offset: 0x0007D9B9
		public override double Evaluate(double d0, double d1)
		{
			if (d1 == 0.0)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return d0 / d1;
		}
	}
}
