using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000496 RID: 1174
	public class Pmt : FinanceFunction
	{
		// Token: 0x060029E5 RID: 10725 RVA: 0x00087A2E File Offset: 0x00085C2E
		public override double Evaluate(double rate, double arg1, double arg2, double arg3, bool type)
		{
			return FinanceLib.pmt(rate, arg1, arg2, arg3, type);
		}
	}
}
