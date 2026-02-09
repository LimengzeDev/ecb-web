using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200040F RID: 1039
	public class AVEDEV : AggregateFunction
	{
		// Token: 0x0600281E RID: 10270 RVA: 0x000826E6 File Offset: 0x000808E6
		protected internal override double Evaluate(double[] values)
		{
			return StatsLib.avedev(values);
		}
	}
}
