using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200047A RID: 1146
	public class Acosh : OneArg
	{
		// Token: 0x06002995 RID: 10645 RVA: 0x00086FF3 File Offset: 0x000851F3
		public override double Evaluate(double d)
		{
			return MathX.Acosh(d);
		}
	}
}
