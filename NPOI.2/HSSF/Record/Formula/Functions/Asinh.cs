using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200025E RID: 606
	public class Asinh : OneArg
	{
		// Token: 0x06001637 RID: 5687 RVA: 0x0003C4D4 File Offset: 0x0003A6D4
		public override double Evaluate(double d)
		{
			return MathX.asinh(d);
		}
	}
}
