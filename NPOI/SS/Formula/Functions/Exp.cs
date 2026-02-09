using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000448 RID: 1096
	public class Exp : OneArg
	{
		// Token: 0x060028CC RID: 10444 RVA: 0x0008435B File Offset: 0x0008255B
		public override double Evaluate(double d)
		{
			return Math.Pow(2.718281828459045, d);
		}
	}
}
