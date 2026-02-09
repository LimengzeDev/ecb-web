using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200039D RID: 925
	public class MIN : AggregateFunction
	{
		// Token: 0x060021CC RID: 8652 RVA: 0x00062F21 File Offset: 0x00061121
		protected override double Evaluate(double[] values)
		{
			if (values.Length <= 0)
			{
				return 0.0;
			}
			return MathX.min(values);
		}
	}
}
