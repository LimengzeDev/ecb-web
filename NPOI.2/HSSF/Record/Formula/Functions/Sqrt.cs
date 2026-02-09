using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200010B RID: 267
	public class Sqrt : OneArg
	{
		// Token: 0x06000966 RID: 2406 RVA: 0x00016341 File Offset: 0x00014541
		public override double Evaluate(double d)
		{
			return Math.Sqrt(d);
		}
	}
}
