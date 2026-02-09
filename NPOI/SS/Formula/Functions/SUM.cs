using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000412 RID: 1042
	public class SUM : AggregateFunction
	{
		// Token: 0x06002824 RID: 10276 RVA: 0x00082727 File Offset: 0x00080927
		protected internal override double Evaluate(double[] values)
		{
			return MathX.Sum(values);
		}
	}
}
