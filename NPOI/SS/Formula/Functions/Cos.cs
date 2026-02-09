using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000480 RID: 1152
	public class Cos : OneArg
	{
		// Token: 0x060029A1 RID: 10657 RVA: 0x00087077 File Offset: 0x00085277
		public override double Evaluate(double d)
		{
			return Math.Cos(d);
		}
	}
}
