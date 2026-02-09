using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000470 RID: 1136
	public class Mina : MinaMaxa
	{
		// Token: 0x06002978 RID: 10616 RVA: 0x00086A80 File Offset: 0x00084C80
		protected internal override double Evaluate(double[] values)
		{
			if (values.Length <= 0)
			{
				return 0.0;
			}
			return MathX.Min(values);
		}
	}
}
