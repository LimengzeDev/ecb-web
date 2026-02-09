using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200039A RID: 922
	public class SUM : AggregateFunction
	{
		// Token: 0x060021C6 RID: 8646 RVA: 0x00062EA2 File Offset: 0x000610A2
		protected override double Evaluate(double[] values)
		{
			return MathX.sum(values);
		}
	}
}
