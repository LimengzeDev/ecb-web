using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000418 RID: 1048
	public class SMALL : AggregateFunction
	{
		// Token: 0x06002830 RID: 10288 RVA: 0x000827E8 File Offset: 0x000809E8
		protected internal override double Evaluate(double[] ops)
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
