using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200010E RID: 270
	public class Acos : OneArg
	{
		// Token: 0x0600096C RID: 2412 RVA: 0x0001638D File Offset: 0x0001458D
		public override double Evaluate(double d)
		{
			return Math.Acos(d);
		}
	}
}
