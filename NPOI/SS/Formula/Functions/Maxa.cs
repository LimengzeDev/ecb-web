using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200046F RID: 1135
	public class Maxa : MinaMaxa
	{
		// Token: 0x06002976 RID: 10614 RVA: 0x00086A60 File Offset: 0x00084C60
		protected internal override double Evaluate(double[] values)
		{
			if (values.Length <= 0)
			{
				return 0.0;
			}
			return MathX.Max(values);
		}
	}
}
