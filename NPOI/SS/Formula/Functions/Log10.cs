using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000484 RID: 1156
	public class Log10 : OneArg
	{
		// Token: 0x060029AA RID: 10666 RVA: 0x00087174 File Offset: 0x00085374
		public override double Evaluate(double d)
		{
			return Math.Log(d) / NumericFunction.LOG_10_TO_BASE_e;
		}
	}
}
