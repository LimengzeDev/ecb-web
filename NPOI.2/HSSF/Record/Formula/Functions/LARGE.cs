using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200039B RID: 923
	public class LARGE : AggregateFunction
	{
		// Token: 0x060021C8 RID: 8648 RVA: 0x00062EB4 File Offset: 0x000610B4
		protected override double Evaluate(double[] ops)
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
