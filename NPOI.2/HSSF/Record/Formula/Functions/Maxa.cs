using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003F1 RID: 1009
	public class Maxa : MinaMaxa
	{
		// Token: 0x0600245C RID: 9308 RVA: 0x0006CEDF File Offset: 0x0006B0DF
		protected override double Evaluate(double[] values)
		{
			if (values.Length <= 0)
			{
				return 0.0;
			}
			return MathX.max(values);
		}
	}
}
