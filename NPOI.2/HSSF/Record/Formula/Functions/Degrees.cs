using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000394 RID: 916
	public class Degrees : OneArg
	{
		// Token: 0x060021B8 RID: 8632 RVA: 0x00062D17 File Offset: 0x00060F17
		public override double Evaluate(double d)
		{
			return d * 180.0 / 3.141592653589793;
		}
	}
}
