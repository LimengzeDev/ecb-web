using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000081 RID: 129
	public class Log10 : OneArg
	{
		// Token: 0x060003ED RID: 1005 RVA: 0x0000992C File Offset: 0x00007B2C
		public override double Evaluate(double d)
		{
			return Math.Log(d) / NumericFunction.LOG_10_TO_BASE_e;
		}
	}
}
