using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000419 RID: 1049
	public class STDEV : AggregateFunction
	{
		// Token: 0x06002832 RID: 10290 RVA: 0x00082835 File Offset: 0x00080A35
		protected internal override double Evaluate(double[] values)
		{
			if (values.Length < 1)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return StatsLib.stdev(values);
		}
	}
}
