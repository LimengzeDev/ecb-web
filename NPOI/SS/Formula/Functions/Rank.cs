using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000BD RID: 189
	public class Rank : Var2or3ArgFunction
	{
		// Token: 0x06000425 RID: 1061 RVA: 0x00010300 File Offset: 0x0000E500
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double num;
			AreaEval aeRange;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
				num = OperandResolver.CoerceValueToDouble(singleValue);
				if (double.IsNaN(num) || double.IsInfinity(num))
				{
					throw new EvaluationException(ErrorEval.NUM_ERROR);
				}
				aeRange = Rank.ConvertRangeArg(arg1);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return Rank.eval(srcRowIndex, srcColumnIndex, num, aeRange, true);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001036C File Offset: 0x0000E56C
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			bool descending_order = false;
			double num;
			AreaEval aeRange;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
				num = OperandResolver.CoerceValueToDouble(singleValue);
				if (double.IsNaN(num) || double.IsInfinity(num))
				{
					throw new EvaluationException(ErrorEval.NUM_ERROR);
				}
				aeRange = Rank.ConvertRangeArg(arg1);
				singleValue = OperandResolver.GetSingleValue(arg2, srcRowIndex, srcColumnIndex);
				int num2 = OperandResolver.CoerceValueToInt(singleValue);
				if (num2 == 0)
				{
					descending_order = true;
				}
				else
				{
					if (num2 != 1)
					{
						throw new EvaluationException(ErrorEval.NUM_ERROR);
					}
					descending_order = false;
				}
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return Rank.eval(srcRowIndex, srcColumnIndex, num, aeRange, descending_order);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00010408 File Offset: 0x0000E608
		private static ValueEval eval(int srcRowIndex, int srcColumnIndex, double arg0, AreaEval aeRange, bool descending_order)
		{
			int num = 1;
			int height = aeRange.Height;
			int width = aeRange.Width;
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					double value = Rank.GetValue(aeRange, i, j);
					if (!double.IsNaN(value) && ((descending_order && value > arg0) || (!descending_order && value < arg0)))
					{
						num++;
					}
				}
			}
			return new NumberEval((double)num);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00010474 File Offset: 0x0000E674
		private static double GetValue(AreaEval aeRange, int relRowIndex, int relColIndex)
		{
			ValueEval relativeValue = aeRange.GetRelativeValue(relRowIndex, relColIndex);
			if (relativeValue is NumberEval)
			{
				return ((NumberEval)relativeValue).NumberValue;
			}
			return double.NaN;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x000104A7 File Offset: 0x0000E6A7
		private static AreaEval ConvertRangeArg(ValueEval eval)
		{
			if (eval is AreaEval)
			{
				return (AreaEval)eval;
			}
			if (eval is RefEval)
			{
				return ((RefEval)eval).Offset(0, 0, 0, 0);
			}
			throw new EvaluationException(ErrorEval.VALUE_INVALID);
		}
	}
}
