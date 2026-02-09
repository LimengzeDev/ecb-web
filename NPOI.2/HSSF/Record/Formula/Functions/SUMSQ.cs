using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003A2 RID: 930
	public class SUMSQ : AggregateFunction
	{
		// Token: 0x060021D6 RID: 8662 RVA: 0x00062FD2 File Offset: 0x000611D2
		protected override double Evaluate(double[] values)
		{
			return MathX.sumsq(values);
		}
	}
}
