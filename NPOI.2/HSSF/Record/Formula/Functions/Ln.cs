using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000082 RID: 130
	public class Ln : OneArg
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x00009942 File Offset: 0x00007B42
		public override double Evaluate(double d)
		{
			return Math.Log(d);
		}
	}
}
