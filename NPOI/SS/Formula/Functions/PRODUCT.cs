using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000417 RID: 1047
	public class PRODUCT : AggregateFunction
	{
		// Token: 0x0600282E RID: 10286 RVA: 0x000827D5 File Offset: 0x000809D5
		protected internal override double Evaluate(double[] values)
		{
			return MathX.Product(values);
		}
	}
}
