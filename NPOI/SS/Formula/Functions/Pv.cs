using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000498 RID: 1176
	public class Pv : FinanceFunction
	{
		// Token: 0x060029E9 RID: 10729 RVA: 0x00087A55 File Offset: 0x00085C55
		public override double Evaluate(double rate, double arg1, double arg2, double arg3, bool type)
		{
			return FinanceLib.pv(rate, arg1, arg2, arg3, type);
		}
	}
}
