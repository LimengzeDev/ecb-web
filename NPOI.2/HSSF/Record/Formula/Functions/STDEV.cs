using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003A1 RID: 929
	public class STDEV : AggregateFunction
	{
		// Token: 0x060021D4 RID: 8660 RVA: 0x00062FB1 File Offset: 0x000611B1
		protected override double Evaluate(double[] values)
		{
			if (values.Length < 1)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			return StatsLib.stdev(values);
		}
	}
}
