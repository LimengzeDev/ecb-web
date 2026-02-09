using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200041C RID: 1052
	public class VARP : AggregateFunction
	{
		// Token: 0x06002838 RID: 10296 RVA: 0x00082887 File Offset: 0x00080A87
		protected internal override double Evaluate(double[] values)
		{
			if (values.Length < 1)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return StatsLib.varp(values);
		}
	}
}
