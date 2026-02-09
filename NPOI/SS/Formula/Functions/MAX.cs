using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000414 RID: 1044
	public class MAX : AggregateFunction
	{
		// Token: 0x06002828 RID: 10280 RVA: 0x00082785 File Offset: 0x00080985
		protected internal override double Evaluate(double[] values)
		{
			if (values.Length <= 0)
			{
				return 0.0;
			}
			return MathX.Max(values);
		}
	}
}
