using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000478 RID: 1144
	public class Abs : OneArg
	{
		// Token: 0x06002991 RID: 10641 RVA: 0x00086FD3 File Offset: 0x000851D3
		public override double Evaluate(double d)
		{
			return Math.Abs(d);
		}
	}
}
