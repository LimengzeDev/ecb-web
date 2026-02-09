using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200010F RID: 271
	public class Exp : OneArg
	{
		// Token: 0x0600096E RID: 2414 RVA: 0x0001639D File Offset: 0x0001459D
		public override double Evaluate(double d)
		{
			return Math.Pow(2.718281828459045, d);
		}
	}
}
