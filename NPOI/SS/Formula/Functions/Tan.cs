using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200048E RID: 1166
	public class Tan : OneArg
	{
		// Token: 0x060029C4 RID: 10692 RVA: 0x0008745F File Offset: 0x0008565F
		public override double Evaluate(double d)
		{
			return Math.Tan(d);
		}
	}
}
