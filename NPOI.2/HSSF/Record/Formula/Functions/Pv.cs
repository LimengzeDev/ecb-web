using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003CA RID: 970
	public class Pv : FinanceFunction
	{
		// Token: 0x06002328 RID: 9000 RVA: 0x00067CB0 File Offset: 0x00065EB0
		public override double Evaluate(double rate, double arg1, double arg2, double arg3, bool type)
		{
			return FinanceLib.pv(rate, arg1, arg2, arg3, type);
		}
	}
}
