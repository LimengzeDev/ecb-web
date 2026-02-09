using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000445 RID: 1093
	public class Degrees : OneArg
	{
		// Token: 0x060028C5 RID: 10437 RVA: 0x000842C4 File Offset: 0x000824C4
		public override double Evaluate(double d)
		{
			return d * 180.0 / 3.141592653589793;
		}
	}
}
