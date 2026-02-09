using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000037 RID: 55
	public class Ceiling : TwoArg
	{
		// Token: 0x06000191 RID: 401 RVA: 0x00004D78 File Offset: 0x00002F78
		public override double Evaluate(double d0, double d1)
		{
			return MathX.ceiling(d0, d1);
		}
	}
}
