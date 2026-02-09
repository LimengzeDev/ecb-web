using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x0200026C RID: 620
	public class SubtractEval : TwoOperandNumericOperation
	{
		// Token: 0x06001670 RID: 5744 RVA: 0x0003CEB8 File Offset: 0x0003B0B8
		public override double Evaluate(double d0, double d1)
		{
			return d0 - d1;
		}
	}
}
