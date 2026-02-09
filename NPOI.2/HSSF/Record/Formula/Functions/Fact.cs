using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200032E RID: 814
	public class Fact : OneArg
	{
		// Token: 0x06001E25 RID: 7717 RVA: 0x00056E8C File Offset: 0x0005508C
		public override double Evaluate(double d)
		{
			return MathX.factorial((int)d);
		}
	}
}
