using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200049F RID: 1183
	public class Sumif : Var2or3ArgFunction
	{
		// Token: 0x06002A02 RID: 10754 RVA: 0x00088000 File Offset: 0x00086200
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			AreaEval areaEval;
			try
			{
				areaEval = Sumif.ConvertRangeArg(arg0);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return Sumif.Eval(srcRowIndex, srcColumnIndex, arg1, areaEval, areaEval);
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x00088040 File Offset: 0x00086240
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			AreaEval aeRange;
			AreaEval aeSum;
			try
			{
				aeRange = Sumif.ConvertRangeArg(arg0);
				aeSum = Sumif.CreateSumRange(arg2, aeRange);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return Sumif.Eval(srcRowIndex, srcColumnIndex, arg1, aeRange, aeSum);
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x00088088 File Offset: 0x00086288
		private static ValueEval Eval(int srcRowIndex, int srcColumnIndex, ValueEval arg1, AreaEval aeRange, AreaEval aeSum)
		{
			IMatchPredicate mp = Countif.CreateCriteriaPredicate(arg1, srcRowIndex, srcColumnIndex);
			double value = Sumif.SumMatchingCells(aeRange, mp, aeSum);
			return new NumberEval(value);
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x000880B0 File Offset: 0x000862B0
		private static double SumMatchingCells(AreaEval aeRange, IMatchPredicate mp, AreaEval aeSum)
		{
			int height = aeRange.Height;
			int width = aeRange.Width;
			double num = 0.0;
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					num += Sumif.Accumulate(aeRange, mp, aeSum, i, j);
				}
			}
			return num;
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x00088100 File Offset: 0x00086300
		private static double Accumulate(AreaEval aeRange, IMatchPredicate mp, AreaEval aeSum, int relRowIndex, int relColIndex)
		{
			if (!mp.Matches(aeRange.GetRelativeValue(relRowIndex, relColIndex)))
			{
				return 0.0;
			}
			ValueEval relativeValue = aeSum.GetRelativeValue(relRowIndex, relColIndex);
			if (relativeValue is NumberEval)
			{
				return ((NumberEval)relativeValue).NumberValue;
			}
			return 0.0;
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x00088150 File Offset: 0x00086350
		private static AreaEval CreateSumRange(ValueEval eval, AreaEval aeRange)
		{
			if (eval is AreaEval)
			{
				return ((AreaEval)eval).Offset(0, aeRange.Height - 1, 0, aeRange.Width - 1);
			}
			if (eval is RefEval)
			{
				return ((RefEval)eval).Offset(0, aeRange.Height - 1, 0, aeRange.Width - 1);
			}
			throw new EvaluationException(ErrorEval.VALUE_INVALID);
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x000881B3 File Offset: 0x000863B3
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
