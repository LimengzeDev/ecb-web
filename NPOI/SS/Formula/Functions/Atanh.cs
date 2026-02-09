using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200047F RID: 1151
	public class Atanh : OneArg
	{
		// Token: 0x0600299F RID: 10655 RVA: 0x00087067 File Offset: 0x00085267
		public override double Evaluate(double d)
		{
			return MathX.Atanh(d);
		}
	}
}
