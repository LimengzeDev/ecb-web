using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000482 RID: 1154
	public class Ln : OneArg
	{
		// Token: 0x060029A5 RID: 10661 RVA: 0x00087097 File Offset: 0x00085297
		public override double Evaluate(double d)
		{
			return Math.Log(d);
		}
	}
}
