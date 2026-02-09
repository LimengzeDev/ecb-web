using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200032D RID: 813
	public class Roundup : TwoArg
	{
		// Token: 0x06001E23 RID: 7715 RVA: 0x00056E7A File Offset: 0x0005507A
		public override double Evaluate(double d0, double d1)
		{
			return MathX.roundUp(d0, (int)d1);
		}
	}
}
