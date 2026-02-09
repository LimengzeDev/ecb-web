using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200039C RID: 924
	public class MAX : AggregateFunction
	{
		// Token: 0x060021CA RID: 8650 RVA: 0x00062F01 File Offset: 0x00061101
		protected override double Evaluate(double[] values)
		{
			if (values.Length <= 0)
			{
				return 0.0;
			}
			return MathX.max(values);
		}
	}
}
