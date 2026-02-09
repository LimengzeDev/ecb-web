using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200048C RID: 1164
	public class Sinh : OneArg
	{
		// Token: 0x060029C0 RID: 10688 RVA: 0x0008743F File Offset: 0x0008563F
		public override double Evaluate(double d)
		{
			return MathX.Sinh(d);
		}
	}
}
