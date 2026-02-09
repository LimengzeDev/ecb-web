using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003F2 RID: 1010
	public class Mina : MinaMaxa
	{
		// Token: 0x0600245E RID: 9310 RVA: 0x0006CEFF File Offset: 0x0006B0FF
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
