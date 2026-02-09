using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200048D RID: 1165
	public class Sqrt : OneArg
	{
		// Token: 0x060029C2 RID: 10690 RVA: 0x0008744F File Offset: 0x0008564F
		public override double Evaluate(double d)
		{
			return Math.Sqrt(d);
		}
	}
}
