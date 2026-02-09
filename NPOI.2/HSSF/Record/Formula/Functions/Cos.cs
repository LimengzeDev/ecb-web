using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020002C6 RID: 710
	public class Cos : OneArg
	{
		// Token: 0x060019DC RID: 6620 RVA: 0x00048A8C File Offset: 0x00046C8C
		public override double Evaluate(double d)
		{
			return Math.Cos(d);
		}
	}
}
