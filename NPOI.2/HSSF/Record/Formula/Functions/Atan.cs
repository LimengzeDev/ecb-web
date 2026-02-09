using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020002FF RID: 767
	public class Atan : OneArg
	{
		// Token: 0x06001C4B RID: 7243 RVA: 0x000507E5 File Offset: 0x0004E9E5
		public override double Evaluate(double d)
		{
			return Math.Atan(d);
		}
	}
}
