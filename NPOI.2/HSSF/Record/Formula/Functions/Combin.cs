using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000362 RID: 866
	public class Combin : TwoArg
	{
		// Token: 0x0600202D RID: 8237 RVA: 0x0005D7C8 File Offset: 0x0005B9C8
		public override double Evaluate(double d0, double d1)
		{
			if (d0 > 2147483647.0 || d1 > 2147483647.0)
			{
				throw new EvaluationException(ErrorEval.NUM_ERROR);
			}
			return MathX.nChooseK((int)d0, (int)d1);
		}
	}
}
