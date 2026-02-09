using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200039F RID: 927
	public class PRODUCT : AggregateFunction
	{
		// Token: 0x060021D0 RID: 8656 RVA: 0x00062F51 File Offset: 0x00061151
		protected override double Evaluate(double[] values)
		{
			return MathX.product(values);
		}
	}
}
