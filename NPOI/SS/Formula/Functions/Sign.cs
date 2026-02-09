using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200049C RID: 1180
	public class Sign : OneArg
	{
		// Token: 0x060029F3 RID: 10739 RVA: 0x00087B68 File Offset: 0x00085D68
		public override double Evaluate(double d)
		{
			return (double)MathX.Sign(d);
		}
	}
}
