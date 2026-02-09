using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200042A RID: 1066
	public class Ceiling : TwoArg
	{
		// Token: 0x0600285D RID: 10333 RVA: 0x00082F1C File Offset: 0x0008111C
		public override double Evaluate(double d0, double d1)
		{
			return MathX.Ceiling(d0, d1);
		}
	}
}
