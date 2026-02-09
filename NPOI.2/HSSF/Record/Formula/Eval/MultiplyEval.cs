using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020000CD RID: 205
	public class MultiplyEval : TwoOperandNumericOperation
	{
		// Token: 0x060006AA RID: 1706 RVA: 0x0000F534 File Offset: 0x0000D734
		public override double Evaluate(double d0, double d1)
		{
			return d0 * d1;
		}
	}
}
