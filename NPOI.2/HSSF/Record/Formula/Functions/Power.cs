using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000214 RID: 532
	public class Power : TwoArg
	{
		// Token: 0x0600131D RID: 4893 RVA: 0x00031A33 File Offset: 0x0002FC33
		public override double Evaluate(double d0, double d1)
		{
			return Math.Pow(d0, d1);
		}
	}
}
