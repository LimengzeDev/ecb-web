using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200044F RID: 1103
	public class Fv : FinanceFunction
	{
		// Token: 0x060028E5 RID: 10469 RVA: 0x00084821 File Offset: 0x00082A21
		public override double Evaluate(double rate, double arg1, double arg2, double arg3, bool type)
		{
			return FinanceLib.fv(rate, arg1, arg2, arg3, type);
		}
	}
}
