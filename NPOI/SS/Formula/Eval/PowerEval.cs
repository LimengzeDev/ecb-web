using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003F9 RID: 1017
	public class PowerEval : TwoOperandNumericOperation
	{
		// Token: 0x0600278E RID: 10126 RVA: 0x0007F7EA File Offset: 0x0007D9EA
		public override double Evaluate(double d0, double d1)
		{
			return Math.Pow(d0, d1);
		}
	}
}
