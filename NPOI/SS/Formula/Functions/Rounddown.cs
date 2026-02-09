using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000489 RID: 1161
	public class Rounddown : TwoArg
	{
		// Token: 0x060029BA RID: 10682 RVA: 0x0008740B File Offset: 0x0008560B
		public override double Evaluate(double d0, double d1)
		{
			return MathX.RoundDown(d0, (int)d1);
		}
	}
}
