using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000416 RID: 1046
	public class MEDIAN : AggregateFunction
	{
		// Token: 0x0600282C RID: 10284 RVA: 0x000827C5 File Offset: 0x000809C5
		protected internal override double Evaluate(double[] values)
		{
			return StatsLib.median(values);
		}
	}
}
