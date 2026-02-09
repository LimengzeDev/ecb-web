using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200048A RID: 1162
	public class Roundup : TwoArg
	{
		// Token: 0x060029BC RID: 10684 RVA: 0x0008741D File Offset: 0x0008561D
		public override double Evaluate(double d0, double d1)
		{
			return MathX.RoundUp(d0, (int)d1);
		}
	}
}
