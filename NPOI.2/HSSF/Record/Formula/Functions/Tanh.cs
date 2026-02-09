using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020002FE RID: 766
	public class Tanh : OneArg
	{
		// Token: 0x06001C49 RID: 7241 RVA: 0x000507D5 File Offset: 0x0004E9D5
		public override double Evaluate(double d)
		{
			return Math.Tanh(d);
		}
	}
}
