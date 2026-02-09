using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200047C RID: 1148
	public class Asinh : OneArg
	{
		// Token: 0x06002999 RID: 10649 RVA: 0x00087013 File Offset: 0x00085213
		public override double Evaluate(double d)
		{
			return MathX.Asinh(d);
		}
	}
}
