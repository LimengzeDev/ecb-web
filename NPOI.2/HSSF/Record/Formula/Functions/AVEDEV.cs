using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000397 RID: 919
	public class AVEDEV : AggregateFunction
	{
		// Token: 0x060021C0 RID: 8640 RVA: 0x00062E61 File Offset: 0x00061061
		protected override double Evaluate(double[] values)
		{
			return StatsLib.avedev(values);
		}
	}
}
