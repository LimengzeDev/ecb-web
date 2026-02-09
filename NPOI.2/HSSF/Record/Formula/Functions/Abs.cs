using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003EE RID: 1006
	public class Abs : OneArg
	{
		// Token: 0x06002454 RID: 9300 RVA: 0x0006CE72 File Offset: 0x0006B072
		public override double Evaluate(double d)
		{
			return Math.Abs(d);
		}
	}
}
