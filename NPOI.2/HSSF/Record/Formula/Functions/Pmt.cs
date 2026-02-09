using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020002FD RID: 765
	public class Pmt : FinanceFunction
	{
		// Token: 0x06001C47 RID: 7239 RVA: 0x000507BF File Offset: 0x0004E9BF
		public override double Evaluate(double rate, double arg1, double arg2, double arg3, bool type)
		{
			return FinanceLib.pmt(rate, arg1, arg2, arg3, type);
		}
	}
}
