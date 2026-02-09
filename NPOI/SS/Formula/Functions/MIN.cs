using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000415 RID: 1045
	public class MIN : AggregateFunction
	{
		// Token: 0x0600282A RID: 10282 RVA: 0x000827A5 File Offset: 0x000809A5
		protected internal override double Evaluate(double[] values)
		{
			if (values.Length <= 0)
			{
				return 0.0;
			}
			return MathX.Min(values);
		}
	}
}
