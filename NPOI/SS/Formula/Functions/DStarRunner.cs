using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Util;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000A2 RID: 162
	public class DStarRunner : Function3Arg, Function
	{
		// Token: 0x060003B7 RID: 951 RVA: 0x0000E539 File Offset: 0x0000C739
		public DStarRunner(IDStarAlgorithm algorithm)
		{
			this.algorithm = algorithm;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000E548 File Offset: 0x0000C748
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length == 3)
			{
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2]);
			}
			return ErrorEval.VALUE_INVALID;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000E568 File Offset: 0x0000C768
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval database, ValueEval filterColumn, ValueEval conditionDatabase)
		{
			if (!(database is TwoDEval) || !(conditionDatabase is TwoDEval))
			{
				return ErrorEval.VALUE_INVALID;
			}
			TwoDEval twoDEval = (TwoDEval)database;
			TwoDEval cdb = (TwoDEval)conditionDatabase;
			int columnForName;
			try
			{
				columnForName = DStarRunner.GetColumnForName(filterColumn, twoDEval);
			}
			catch (EvaluationException)
			{
				return ErrorEval.VALUE_INVALID;
			}
			if (columnForName == -1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			this.algorithm.Reset();
			for (int i = 1; i < twoDEval.Height; i++)
			{
				bool flag = true;
				try
				{
					flag = DStarRunner.FullFillsConditions(twoDEval, i, cdb);
				}
				catch (EvaluationException)
				{
					return ErrorEval.VALUE_INVALID;
				}
				if (flag)
				{
					try
					{
						ValueEval eval = DStarRunner.solveReference(twoDEval.GetValue(i, columnForName));
						if (!this.algorithm.ProcessMatch(eval))
						{
							break;
						}
					}
					catch (EvaluationException ex)
					{
						return ex.GetErrorEval();
					}
				}
			}
			return this.algorithm.Result;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0000E660 File Offset: 0x0000C860
		private static ValueEval solveReference(ValueEval field)
		{
			if (!(field is RefEval))
			{
				return field;
			}
			RefEval refEval = (RefEval)field;
			if (refEval.NumberOfSheets > 1)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			return DStarRunner.solveReference(refEval.GetInnerValueEval(refEval.FirstSheetIndex));
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
		private static int GetColumnForTag(ValueEval nameValueEval, TwoDEval db)
		{
			int num;
			if (nameValueEval is NumericValueEval)
			{
				double numberValue = ((NumericValueEval)nameValueEval).NumberValue;
				num = (int)numberValue;
				if (numberValue - (double)num != 0.0)
				{
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
				num--;
			}
			else
			{
				num = DStarRunner.GetColumnForName(nameValueEval, db);
			}
			return num;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0000E6F4 File Offset: 0x0000C8F4
		private static int GetColumnForName(ValueEval nameValueEval, TwoDEval db)
		{
			string stringFromValueEval = DStarRunner.GetStringFromValueEval(nameValueEval);
			return DStarRunner.GetColumnForString(db, stringFromValueEval);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000E710 File Offset: 0x0000C910
		private static int GetColumnForString(TwoDEval db, string name)
		{
			int result = -1;
			for (int i = 0; i < db.Width; i++)
			{
				ValueEval value = db.GetValue(0, i);
				string stringFromValueEval = DStarRunner.GetStringFromValueEval(value);
				if (name.Equals(stringFromValueEval))
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0000E750 File Offset: 0x0000C950
		private static bool FullFillsConditions(TwoDEval db, int row, TwoDEval cdb)
		{
			for (int i = 1; i < cdb.Height; i++)
			{
				bool flag = true;
				for (int j = 0; j < cdb.Width; j++)
				{
					bool flag2 = true;
					ValueEval valueEval = null;
					try
					{
						valueEval = DStarRunner.solveReference(cdb.GetValue(i, j));
					}
					catch (Exception)
					{
						flag2 = false;
					}
					if (!(valueEval is BlankEval))
					{
						ValueEval valueEval2 = DStarRunner.solveReference(cdb.GetValue(0, j));
						valueEval2 = DStarRunner.solveReference(valueEval2);
						if (!(valueEval2 is StringValueEval))
						{
							flag2 = false;
						}
						else if (DStarRunner.GetColumnForName(valueEval2, db) == -1)
						{
							flag2 = false;
						}
						if (!flag2)
						{
							throw new NotImplementedException("D* function with formula conditions");
						}
						ValueEval value = db.GetValue(row, DStarRunner.GetColumnForName(valueEval2, db));
						string stringFromValueEval = DStarRunner.GetStringFromValueEval(valueEval);
						if (!DStarRunner.testNormalCondition(value, stringFromValueEval))
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000E830 File Offset: 0x0000CA30
		private static bool testNormalCondition(ValueEval value, string condition)
		{
			if (condition.StartsWith("<"))
			{
				string text = condition.Substring(1);
				if (text.StartsWith("="))
				{
					text = text.Substring(1);
					return DStarRunner.testNumericCondition(value, DStarRunner.Operator.smallerEqualThan, text);
				}
				return DStarRunner.testNumericCondition(value, DStarRunner.Operator.smallerThan, text);
			}
			else if (condition.StartsWith(">"))
			{
				string text2 = condition.Substring(1);
				if (text2.StartsWith("="))
				{
					text2 = text2.Substring(1);
					return DStarRunner.testNumericCondition(value, DStarRunner.Operator.largerEqualThan, text2);
				}
				return DStarRunner.testNumericCondition(value, DStarRunner.Operator.largerThan, text2);
			}
			else
			{
				if (!condition.StartsWith("="))
				{
					string stringFromValueEval = DStarRunner.GetStringFromValueEval(value);
					return stringFromValueEval.StartsWith(condition);
				}
				string text3 = condition.Substring(1);
				bool flag = false;
				try
				{
					int.Parse(text3);
					flag = true;
				}
				catch (FormatException)
				{
					try
					{
						double.Parse(text3);
						flag = true;
					}
					catch (FormatException)
					{
						flag = false;
					}
				}
				if (flag)
				{
					return DStarRunner.testNumericCondition(value, DStarRunner.Operator.equal, text3);
				}
				string stringFromValueEval2 = DStarRunner.GetStringFromValueEval(value);
				return text3.Equals(stringFromValueEval2);
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000E934 File Offset: 0x0000CB34
		private static bool testNumericCondition(ValueEval valueEval, DStarRunner.Operator op, string condition)
		{
			if (!(valueEval is NumericValueEval))
			{
				return false;
			}
			double numberValue = ((NumericValueEval)valueEval).NumberValue;
			double b = 0.0;
			try
			{
				int num = int.Parse(condition);
				b = (double)num;
			}
			catch (FormatException)
			{
				try
				{
					b = double.Parse(condition);
				}
				catch (FormatException)
				{
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
			}
			int num2 = NumberComparer.Compare(numberValue, b);
			switch (op)
			{
			case DStarRunner.Operator.largerThan:
				return num2 > 0;
			case DStarRunner.Operator.largerEqualThan:
				return num2 >= 0;
			case DStarRunner.Operator.smallerThan:
				return num2 < 0;
			case DStarRunner.Operator.smallerEqualThan:
				return num2 <= 0;
			case DStarRunner.Operator.equal:
				return num2 == 0;
			default:
				return false;
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0000E9EC File Offset: 0x0000CBEC
		private static string GetStringFromValueEval(ValueEval value)
		{
			value = DStarRunner.solveReference(value);
			if (value is BlankEval)
			{
				return "";
			}
			if (!(value is StringValueEval))
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			return ((StringValueEval)value).StringValue;
		}

		// Token: 0x04000312 RID: 786
		private IDStarAlgorithm algorithm;

		// Token: 0x020000A3 RID: 163
		private enum Operator
		{
			// Token: 0x04000314 RID: 788
			largerThan,
			// Token: 0x04000315 RID: 789
			largerEqualThan,
			// Token: 0x04000316 RID: 790
			smallerThan,
			// Token: 0x04000317 RID: 791
			smallerEqualThan,
			// Token: 0x04000318 RID: 792
			equal
		}
	}
}
