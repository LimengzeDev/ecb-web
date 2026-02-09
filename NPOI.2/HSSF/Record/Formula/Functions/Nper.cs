using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000216 RID: 534
	public class Nper : FinanceFunction
	{
		// Token: 0x06001321 RID: 4897 RVA: 0x00031A54 File Offset: 0x0002FC54
		public override double Evaluate(double rate, double arg1, double arg2, double arg3, bool type)
		{
			return FinanceLib.nper(rate, arg1, arg2, arg3, type);
		}
	}
}
