using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020000C5 RID: 197
	public class Sinh : OneArg
	{
		// Token: 0x0600068A RID: 1674 RVA: 0x0000ED76 File Offset: 0x0000CF76
		public override double Evaluate(double d)
		{
			return MathX.sinh(d);
		}
	}
}
