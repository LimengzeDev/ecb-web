using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000080 RID: 128
	public class Tan : OneArg
	{
		// Token: 0x060003EB RID: 1003 RVA: 0x0000991C File Offset: 0x00007B1C
		public override double Evaluate(double d)
		{
			return Math.Tan(d);
		}
	}
}
