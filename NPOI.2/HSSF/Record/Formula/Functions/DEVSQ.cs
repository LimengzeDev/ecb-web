using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000399 RID: 921
	public class DEVSQ : AggregateFunction
	{
		// Token: 0x060021C4 RID: 8644 RVA: 0x00062E92 File Offset: 0x00061092
		protected override double Evaluate(double[] values)
		{
			return StatsLib.devsq(values);
		}
	}
}
