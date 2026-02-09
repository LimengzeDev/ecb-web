using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000481 RID: 1153
	public class Cosh : OneArg
	{
		// Token: 0x060029A3 RID: 10659 RVA: 0x00087087 File Offset: 0x00085287
		public override double Evaluate(double d)
		{
			return Math.Cosh(d);
		}
	}
}
