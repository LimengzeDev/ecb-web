using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200048F RID: 1167
	public class Tanh : OneArg
	{
		// Token: 0x060029C6 RID: 10694 RVA: 0x0008746F File Offset: 0x0008566F
		public override double Evaluate(double d)
		{
			return Math.Tanh(d);
		}
	}
}
