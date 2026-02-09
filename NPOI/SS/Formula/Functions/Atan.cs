using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200047D RID: 1149
	public class Atan : OneArg
	{
		// Token: 0x0600299B RID: 10651 RVA: 0x00087023 File Offset: 0x00085223
		public override double Evaluate(double d)
		{
			return Math.Atan(d);
		}
	}
}
