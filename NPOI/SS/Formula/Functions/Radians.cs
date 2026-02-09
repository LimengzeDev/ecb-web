using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000499 RID: 1177
	public class Radians : OneArg
	{
		// Token: 0x060029EB RID: 10731 RVA: 0x00087A6B File Offset: 0x00085C6B
		public override double Evaluate(double d)
		{
			return d * 3.141592653589793 / 180.0;
		}
	}
}
