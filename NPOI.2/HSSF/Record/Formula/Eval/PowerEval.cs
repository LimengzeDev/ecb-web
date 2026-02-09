using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020003A4 RID: 932
	public class PowerEval : TwoOperandNumericOperation
	{
		// Token: 0x060021DB RID: 8667 RVA: 0x00063058 File Offset: 0x00061258
		public override double Evaluate(double d0, double d1)
		{
			return Math.Pow(d0, d1);
		}
	}
}
