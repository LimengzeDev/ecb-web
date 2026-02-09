using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000C2 RID: 194
	public class Sumifs : FreeRefFunction
	{
		// Token: 0x06000438 RID: 1080 RVA: 0x00010C88 File Offset: 0x0000EE88
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length < 3 || args.Length % 2 == 0)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				AreaEval areaEval = Sumifs.ConvertRangeArg(args[0]);
				AreaEval[] array = new AreaEval[(args.Length - 1) / 2];
				IMatchPredicate[] array2 = new IMatchPredicate[array.Length];
				int i = 1;
				int num = 0;
				while (i < args.Length)
				{
					array[num] = Sumifs.ConvertRangeArg(args[i]);
					array2[num] = Countif.CreateCriteriaPredicate(args[i + 1], ec.RowIndex, ec.ColumnIndex);
					i += 2;
					num++;
				}
				this.ValidateCriteriaRanges(array, areaEval);
				double value = Sumifs.SumMatchingCells(array, array2, areaEval);
				result = new NumberEval(value);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00010D40 File Offset: 0x0000EF40
		private void ValidateCriteriaRanges(AreaEval[] criteriaRanges, AreaEval sumRange)
		{
			foreach (AreaEval areaEval in criteriaRanges)
			{
				if (areaEval.Height != sumRange.Height || areaEval.Width != sumRange.Width)
				{
					throw EvaluationException.InvalidValue();
				}
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00010D84 File Offset: 0x0000EF84
		private static double SumMatchingCells(AreaEval[] ranges, IMatchPredicate[] predicates, AreaEval aeSum)
		{
			int height = aeSum.Height;
			int width = aeSum.Width;
			double num = 0.0;
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					bool flag = true;
					for (int k = 0; k < ranges.Length; k++)
					{
						AreaEval areaEval = ranges[k];
						IMatchPredicate matchPredicate = predicates[k];
						if (!matchPredicate.Matches(areaEval.GetRelativeValue(i, j)))
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						num += Sumifs.Accumulate(aeSum, i, j);
					}
				}
			}
			return num;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00010E10 File Offset: 0x0000F010
		private static double Accumulate(AreaEval aeSum, int relRowIndex, int relColIndex)
		{
			ValueEval relativeValue = aeSum.GetRelativeValue(relRowIndex, relColIndex);
			if (relativeValue is NumberEval)
			{
				return ((NumberEval)relativeValue).NumberValue;
			}
			return 0.0;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00010E43 File Offset: 0x0000F043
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

		// Token: 0x0400036B RID: 875
		public static FreeRefFunction instance = new Sumifs();
	}
}
