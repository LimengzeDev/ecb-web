using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000410 RID: 1040
	public class AVERAGE : AggregateFunction
	{
		// Token: 0x06002820 RID: 10272 RVA: 0x000826F6 File Offset: 0x000808F6
		protected internal override double Evaluate(double[] values)
		{
			if (values.Length < 1)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return MathX.Average(values);
		}
	}
}
