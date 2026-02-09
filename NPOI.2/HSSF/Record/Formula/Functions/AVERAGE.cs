using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000398 RID: 920
	public class AVERAGE : AggregateFunction
	{
		// Token: 0x060021C2 RID: 8642 RVA: 0x00062E71 File Offset: 0x00061071
		protected override double Evaluate(double[] values)
		{
			if (values.Length < 1)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return MathX.average(values);
		}
	}
}
