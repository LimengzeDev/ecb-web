using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200041E RID: 1054
	public class LargeSmall : Fixed2ArgFunction
	{
		// Token: 0x0600283D RID: 10301 RVA: 0x000828C8 File Offset: 0x00080AC8
		protected LargeSmall(bool isLarge)
		{
			this._isLarge = isLarge;
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x000828D8 File Offset: 0x00080AD8
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double num;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(arg1, srcRowIndex, srcColumnIndex);
				num = OperandResolver.CoerceValueToDouble(singleValue);
			}
			catch (EvaluationException)
			{
				return ErrorEval.VALUE_INVALID;
			}
			if (num < 1.0)
			{
				return ErrorEval.NUM_ERROR;
			}
			int num2 = (int)Math.Ceiling(num);
			double num3;
			try
			{
				double[] array = AggregateFunction.ValueCollector.CollectValues(new ValueEval[]
				{
					arg0
				});
				if (num2 > array.Length)
				{
					return ErrorEval.NUM_ERROR;
				}
				num3 = (this._isLarge ? StatsLib.kthLargest(array, num2) : StatsLib.kthSmallest(array, num2));
				NumericFunction.CheckValue(num3);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(num3);
		}

		// Token: 0x04001356 RID: 4950
		private bool _isLarge;
	}
}
