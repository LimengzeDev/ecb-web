using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000411 RID: 1041
	public class DEVSQ : AggregateFunction
	{
		// Token: 0x06002822 RID: 10274 RVA: 0x00082717 File Offset: 0x00080917
		protected internal override double Evaluate(double[] values)
		{
			return StatsLib.devsq(values);
		}
	}
}
