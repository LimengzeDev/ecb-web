using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200046C RID: 1132
	public class Match : Function
	{
		// Token: 0x06002953 RID: 10579 RVA: 0x00085E6C File Offset: 0x0008406C
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			double num = 1.0;
			switch (args.Length)
			{
			case 2:
				goto IL_3F;
			case 3:
				try
				{
					num = Match.EvaluateMatchTypeArg(args[2], srcCellRow, srcCellCol);
					goto IL_3F;
				}
				catch (EvaluationException)
				{
					return ErrorEval.REF_INVALID;
				}
				break;
			}
			return ErrorEval.VALUE_INVALID;
			IL_3F:
			bool matchExact = num == 0.0;
			bool findLargestLessThanOrEqual = num > 0.0;
			ValueEval result;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(args[0], srcCellRow, srcCellCol);
				ValueVector lookupRange = Match.EvaluateLookupRange(args[1]);
				int num2 = Match.FindIndexOfValue(singleValue, lookupRange, matchExact, findLargestLessThanOrEqual);
				result = new NumberEval((double)(num2 + 1));
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x00085F2C File Offset: 0x0008412C
		private static ValueVector EvaluateLookupRange(ValueEval eval)
		{
			if (eval is RefEval)
			{
				RefEval refEval = (RefEval)eval;
				if (refEval.NumberOfSheets == 1)
				{
					return new SingleValueVector(refEval.GetInnerValueEval(refEval.FirstSheetIndex));
				}
				return LookupUtils.CreateVector(refEval);
			}
			else if (eval is TwoDEval)
			{
				ValueVector valueVector = LookupUtils.CreateVector((TwoDEval)eval);
				if (valueVector == null)
				{
					throw new EvaluationException(ErrorEval.NA);
				}
				return valueVector;
			}
			else
			{
				if (eval is NumericValueEval)
				{
					throw new EvaluationException(ErrorEval.NA);
				}
				if (!(eval is StringEval))
				{
					throw new Exception("Unexpected eval type (" + eval.GetType().Name + ")");
				}
				StringEval stringEval = (StringEval)eval;
				double d = OperandResolver.ParseDouble(stringEval.StringValue);
				if (double.IsNaN(d))
				{
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
				throw new EvaluationException(ErrorEval.NA);
			}
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x00085FFC File Offset: 0x000841FC
		private static double EvaluateMatchTypeArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			if (singleValue is ErrorEval)
			{
				throw new EvaluationException((ErrorEval)singleValue);
			}
			if (singleValue is NumericValueEval)
			{
				NumericValueEval numericValueEval = (NumericValueEval)singleValue;
				return numericValueEval.NumberValue;
			}
			if (!(singleValue is StringEval))
			{
				throw new Exception("Unexpected match_type type (" + singleValue.GetType().Name + ")");
			}
			StringEval stringEval = (StringEval)singleValue;
			double num = OperandResolver.ParseDouble(stringEval.StringValue);
			if (double.IsNaN(num))
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			return num;
		}

		// Token: 0x06002956 RID: 10582 RVA: 0x0008608C File Offset: 0x0008428C
		private static int FindIndexOfValue(ValueEval lookupValue, ValueVector lookupRange, bool matchExact, bool FindLargestLessThanOrEqual)
		{
			LookupValueComparer lookupValueComparer = Match.CreateLookupComparer(lookupValue, matchExact);
			if (matchExact)
			{
				for (int i = 0; i < lookupRange.Size; i++)
				{
					if (lookupValueComparer.CompareTo(lookupRange.GetItem(i)).IsEqual)
					{
						return i;
					}
				}
				throw new EvaluationException(ErrorEval.NA);
			}
			if (FindLargestLessThanOrEqual)
			{
				for (int j = lookupRange.Size - 1; j >= 0; j--)
				{
					CompareResult compareResult = lookupValueComparer.CompareTo(lookupRange.GetItem(j));
					if (!compareResult.IsTypeMismatch && !compareResult.IsLessThan)
					{
						return j;
					}
				}
				throw new EvaluationException(ErrorEval.NA);
			}
			int k = 0;
			while (k < lookupRange.Size)
			{
				CompareResult compareResult2 = lookupValueComparer.CompareTo(lookupRange.GetItem(k));
				if (compareResult2.IsEqual)
				{
					return k;
				}
				if (compareResult2.IsGreaterThan)
				{
					if (k < 1)
					{
						throw new EvaluationException(ErrorEval.NA);
					}
					return k - 1;
				}
				else
				{
					k++;
				}
			}
			throw new EvaluationException(ErrorEval.NA);
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x00086170 File Offset: 0x00084370
		private static LookupValueComparer CreateLookupComparer(ValueEval lookupValue, bool matchExact)
		{
			return LookupUtils.CreateLookupComparer(lookupValue, matchExact, true);
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x0008617A File Offset: 0x0008437A
		private static bool IsLookupValueWild(string stringValue)
		{
			return stringValue.IndexOf('?') >= 0 || stringValue.IndexOf('*') >= 0;
		}
	}
}
