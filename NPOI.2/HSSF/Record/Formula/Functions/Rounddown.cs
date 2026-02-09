using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000390 RID: 912
	public class Rounddown : TwoArg
	{
		// Token: 0x060021A8 RID: 8616 RVA: 0x00062866 File Offset: 0x00060A66
		public override double Evaluate(double d0, double d1)
		{
			return MathX.roundDown(d0, (int)d1);
		}
	}
}
