using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200048B RID: 1163
	public class Sin : OneArg
	{
		// Token: 0x060029BE RID: 10686 RVA: 0x0008742F File Offset: 0x0008562F
		public override double Evaluate(double d)
		{
			return Math.Sin(d);
		}
	}
}
