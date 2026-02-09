using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000497 RID: 1175
	public class Power : TwoArg
	{
		// Token: 0x060029E7 RID: 10727 RVA: 0x00087A44 File Offset: 0x00085C44
		public override double Evaluate(double d0, double d1)
		{
			return Math.Pow(d0, d1);
		}
	}
}
