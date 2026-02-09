using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000476 RID: 1142
	public class Nper : FinanceFunction
	{
		// Token: 0x06002989 RID: 10633 RVA: 0x00086D97 File Offset: 0x00084F97
		public override double Evaluate(double rate, double arg1, double arg2, double arg3, bool type)
		{
			return FinanceLib.nper(rate, arg1, arg2, arg3, type);
		}
	}
}
