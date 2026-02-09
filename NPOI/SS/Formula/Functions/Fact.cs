using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000449 RID: 1097
	public class Fact : OneArg
	{
		// Token: 0x060028CE RID: 10446 RVA: 0x00084374 File Offset: 0x00082574
		public override double Evaluate(double d)
		{
			return MathX.Factorial((int)d);
		}
	}
}
