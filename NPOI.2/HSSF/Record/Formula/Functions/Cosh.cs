using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000215 RID: 533
	public class Cosh : OneArg
	{
		// Token: 0x0600131F RID: 4895 RVA: 0x00031A44 File Offset: 0x0002FC44
		public override double Evaluate(double d)
		{
			return Math.Cosh(d);
		}
	}
}
