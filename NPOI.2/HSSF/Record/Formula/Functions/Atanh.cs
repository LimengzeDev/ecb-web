using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200002E RID: 46
	public class Atanh : OneArg
	{
		// Token: 0x0600017F RID: 383 RVA: 0x00004C90 File Offset: 0x00002E90
		public override double Evaluate(double d)
		{
			return MathX.atanh(d);
		}
	}
}
