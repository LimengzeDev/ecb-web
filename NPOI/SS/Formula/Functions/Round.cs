using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000488 RID: 1160
	public class Round : TwoArg
	{
		// Token: 0x060029B8 RID: 10680 RVA: 0x000873F9 File Offset: 0x000855F9
		public override double Evaluate(double d0, double d1)
		{
			return MathX.Round(d0, (int)d1);
		}
	}
}
