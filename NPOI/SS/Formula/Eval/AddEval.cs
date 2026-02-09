using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003F6 RID: 1014
	public class AddEval : TwoOperandNumericOperation
	{
		// Token: 0x06002788 RID: 10120 RVA: 0x0007F7AC File Offset: 0x0007D9AC
		public override double Evaluate(double d0, double d1)
		{
			return d0 + d1;
		}
	}
}
