using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000178 RID: 376
	public class Fv : FinanceFunction
	{
		// Token: 0x06000E0F RID: 3599 RVA: 0x0002348F File Offset: 0x0002168F
		public override double Evaluate(double rate, double arg1, double arg2, double arg3, bool type)
		{
			return FinanceLib.fv(rate, arg1, arg2, arg3, type);
		}
	}
}
