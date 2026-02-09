using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003F8 RID: 1016
	public class MultiplyEval : TwoOperandNumericOperation
	{
		// Token: 0x0600278C RID: 10124 RVA: 0x0007F7DD File Offset: 0x0007D9DD
		public override double Evaluate(double d0, double d1)
		{
			return d0 * d1;
		}
	}
}
