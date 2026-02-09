using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200047B RID: 1147
	public class Asin : OneArg
	{
		// Token: 0x06002997 RID: 10647 RVA: 0x00087003 File Offset: 0x00085203
		public override double Evaluate(double d)
		{
			return Math.Asin(d);
		}
	}
}
