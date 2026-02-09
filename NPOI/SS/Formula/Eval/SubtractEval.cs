using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003FA RID: 1018
	public class SubtractEval : TwoOperandNumericOperation
	{
		// Token: 0x06002790 RID: 10128 RVA: 0x0007F7FB File Offset: 0x0007D9FB
		public override double Evaluate(double d0, double d1)
		{
			return d0 - d1;
		}
	}
}
