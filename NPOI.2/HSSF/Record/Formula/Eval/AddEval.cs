using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x02000144 RID: 324
	public class AddEval : TwoOperandNumericOperation
	{
		// Token: 0x06000B8B RID: 2955 RVA: 0x0001BE59 File Offset: 0x0001A059
		public override double Evaluate(double d0, double d1)
		{
			return d0 + d1;
		}
	}
}
