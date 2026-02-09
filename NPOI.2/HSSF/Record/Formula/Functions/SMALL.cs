using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003A0 RID: 928
	public class SMALL : AggregateFunction
	{
		// Token: 0x060021D2 RID: 8658 RVA: 0x00062F64 File Offset: 0x00061164
		protected override double Evaluate(double[] ops)
		{
			if (ops.Length < 2)
			{
				throw new EvaluationException(ErrorEval.NUM_ERROR);
			}
			double[] array = new double[ops.Length - 1];
			int k = (int)ops[ops.Length - 1];
			Array.Copy(ops, 0, array, 0, array.Length);
			return StatsLib.kthSmallest(array, k);
		}
	}
}
