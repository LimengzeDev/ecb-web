using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200041A RID: 1050
	public class SUMSQ : AggregateFunction
	{
		// Token: 0x06002834 RID: 10292 RVA: 0x00082856 File Offset: 0x00080A56
		protected internal override double Evaluate(double[] values)
		{
			return MathX.Sumsq(values);
		}
	}
}
