using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200039E RID: 926
	public class MEDIAN : AggregateFunction
	{
		// Token: 0x060021CE RID: 8654 RVA: 0x00062F41 File Offset: 0x00061141
		protected override double Evaluate(double[] values)
		{
			return StatsLib.median(values);
		}
	}
}
