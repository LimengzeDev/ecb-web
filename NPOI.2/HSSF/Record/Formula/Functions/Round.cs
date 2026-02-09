using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003CB RID: 971
	public class Round : TwoArg
	{
		// Token: 0x0600232A RID: 9002 RVA: 0x00067CC6 File Offset: 0x00065EC6
		public override double Evaluate(double d0, double d1)
		{
			return MathX.round(d0, (int)d1);
		}
	}
}
