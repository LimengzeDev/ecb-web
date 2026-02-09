using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200010D RID: 269
	public class Asin : OneArg
	{
		// Token: 0x0600096A RID: 2410 RVA: 0x0001637D File Offset: 0x0001457D
		public override double Evaluate(double d)
		{
			return Math.Asin(d);
		}
	}
}
