using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000454 RID: 1108
	public class Int : OneArg
	{
		// Token: 0x060028FF RID: 10495 RVA: 0x0008508D File Offset: 0x0008328D
		public override double Evaluate(double d)
		{
			if (d > 0.0)
			{
				return Math.Round(d - 0.49);
			}
			return Math.Round(d - 0.5);
		}
	}
}
