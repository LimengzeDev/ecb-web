using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000413 RID: 1043
	public class LARGE : AggregateFunction
	{
		// Token: 0x06002826 RID: 10278 RVA: 0x00082738 File Offset: 0x00080938
		protected internal override double Evaluate(double[] ops)
		{
			if (ops.Length < 2)
			{
				throw new EvaluationException(ErrorEval.NUM_ERROR);
			}
			double[] array = new double[ops.Length - 1];
			int k = (int)ops[ops.Length - 1];
			Array.Copy(ops, 0, array, 0, array.Length);
			return StatsLib.kthLargest(array, k);
		}
	}
}
