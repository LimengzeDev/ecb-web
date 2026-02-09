using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020002A0 RID: 672
	public class DivideEval : TwoOperandNumericOperation
	{
		// Token: 0x06001814 RID: 6164 RVA: 0x0004378B File Offset: 0x0004198B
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
