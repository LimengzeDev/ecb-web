using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020002C4 RID: 708
	public class Sin : OneArg
	{
		// Token: 0x060019D7 RID: 6615 RVA: 0x00048A58 File Offset: 0x00046C58
		public override double Evaluate(double d)
		{
			return Math.Sin(d);
		}
	}
}
