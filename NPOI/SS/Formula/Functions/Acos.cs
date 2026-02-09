using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000479 RID: 1145
	public class Acos : OneArg
	{
		// Token: 0x06002993 RID: 10643 RVA: 0x00086FE3 File Offset: 0x000851E3
		public override double Evaluate(double d)
		{
			return Math.Acos(d);
		}
	}
}
