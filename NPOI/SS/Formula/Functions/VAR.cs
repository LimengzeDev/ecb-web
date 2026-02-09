using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200041B RID: 1051
	public class VAR : AggregateFunction
	{
		// Token: 0x06002836 RID: 10294 RVA: 0x00082866 File Offset: 0x00080A66
		protected internal override double Evaluate(double[] values)
		{
			if (values.Length < 1)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return StatsLib.var(values);
		}
	}
}
