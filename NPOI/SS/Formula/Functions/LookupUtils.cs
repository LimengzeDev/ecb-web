using System;
using System.Globalization;
using System.Text.RegularExpressions;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000460 RID: 1120
	internal class LookupUtils
	{
		// Token: 0x0600291B RID: 10523 RVA: 0x000853D3 File Offset: 0x000835D3
		public static ValueVector CreateRowVector(TwoDEval tableArray, int relativeRowIndex)
		{
			return new LookupUtils.RowVector((AreaEval)tableArray, relativeRowIndex);
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x000853E1 File Offset: 0x000835E1
		public static ValueVector CreateColumnVector(TwoDEval tableArray, int relativeColumnIndex)
		{
			return new LookupUtils.ColumnVector((AreaEval)tableArray, relativeColumnIndex);
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x000853EF File Offset: 0x000835EF
		public static ValueVector CreateVector(TwoDEval ae)
		{
			if (ae.IsColumn)
			{
				return LookupUtils.CreateColumnVector(ae, 0);
			}
			if (ae.IsRow)
			{
				return LookupUtils.CreateRowVector(ae, 0);
			}
			return null;
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x00085412 File Offset: 0x00083612
		public static ValueVector CreateVector(RefEval re)
		{
			return new LookupUtils.SheetVector(re);
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x0008541C File Offset: 0x0008361C
		public static int ResolveRowOrColIndexArg(ValueEval rowColIndexArg, int srcCellRow, int srcCellCol)
		{
			if (rowColIndexArg == null)
			{
				throw new ArgumentException("argument must not be null");
			}
			ValueEval singleValue;
			try
			{
				singleValue = OperandResolver.GetSingleValue(rowColIndexArg, srcCellRow, (int)((short)srcCellCol));
			}
			catch (EvaluationException)
			{
				throw EvaluationException.InvalidRef();
			}
			if (singleValue is StringEval)
			{
				StringEval stringEval = (StringEval)singleValue;
				string stringValue = stringEval.StringValue;
				double d = OperandResolver.ParseDouble(stringValue);
				if (double.IsNaN(d))
				{
					throw EvaluationException.InvalidRef();
				}
			}
			int num = OperandResolver.CoerceValueToInt(singleValue);
			if (num < 1)
			{
				throw EvaluationException.InvalidValue();
			}
			return num - 1;
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x0008549C File Offset: 0x0008369C
		public static AreaEval ResolveTableArrayArg(ValueEval eval)
		{
			if (eval is AreaEval)
			{
				return (AreaEval)eval;
			}
			if (eval is RefEval)
			{
				RefEval refEval = (RefEval)eval;
				return refEval.Offset(0, 0, 0, 0);
			}
			throw EvaluationException.InvalidValue();
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x000854D8 File Offset: 0x000836D8
		public static bool ResolveRangeLookupArg(ValueEval rangeLookupArg, int srcCellRow, int srcCellCol)
		{
			if (rangeLookupArg == null)
			{
				return true;
			}
			ValueEval singleValue = OperandResolver.GetSingleValue(rangeLookupArg, srcCellRow, srcCellCol);
			if (singleValue is BlankEval)
			{
				return false;
			}
			if (singleValue is BoolEval)
			{
				BoolEval boolEval = (BoolEval)singleValue;
				return boolEval.BooleanValue;
			}
			if (singleValue is StringEval)
			{
				string stringValue = ((StringEval)singleValue).StringValue;
				if (stringValue.Length < 1)
				{
					throw EvaluationException.InvalidValue();
				}
				bool? flag = Countif.ParseBoolean(stringValue);
				if (flag != null)
				{
					return flag == true;
				}
				throw EvaluationException.InvalidValue();
			}
			else
			{
				if (singleValue is NumericValueEval)
				{
					NumericValueEval numericValueEval = (NumericValueEval)singleValue;
					return 0.0 != numericValueEval.NumberValue;
				}
				throw new Exception("Unexpected eval type (" + singleValue.GetType().Name + ")");
			}
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x000855B0 File Offset: 0x000837B0
		public static int LookupIndexOfValue(ValueEval lookupValue, ValueVector vector, bool isRangeLookup)
		{
			LookupValueComparer lookupComparer = LookupUtils.CreateLookupComparer(lookupValue, isRangeLookup, false);
			int num;
			if (isRangeLookup)
			{
				num = LookupUtils.PerformBinarySearch(vector, lookupComparer);
			}
			else
			{
				num = LookupUtils.LookupIndexOfExactValue(lookupComparer, vector);
			}
			if (num < 0)
			{
				throw new EvaluationException(ErrorEval.NA);
			}
			return num;
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x000855EC File Offset: 0x000837EC
		private static int LookupIndexOfExactValue(LookupValueComparer lookupComparer, ValueVector vector)
		{
			int size = vector.Size;
			for (int i = 0; i < size; i++)
			{
				if (lookupComparer.CompareTo(vector.GetItem(i)).IsEqual)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x00085624 File Offset: 0x00083824
		private static int PerformBinarySearch(ValueVector vector, LookupValueComparer lookupComparer)
		{
			BinarySearchIndexes binarySearchIndexes = new BinarySearchIndexes(vector.Size);
			int num;
			for (;;)
			{
				num = binarySearchIndexes.GetMidIx();
				if (num < 0)
				{
					break;
				}
				CompareResult compareResult = lookupComparer.CompareTo(vector.GetItem(num));
				if (compareResult.IsTypeMismatch)
				{
					int num2 = LookupUtils.HandleMidValueTypeMismatch(lookupComparer, vector, binarySearchIndexes, num);
					if (num2 < 0)
					{
						continue;
					}
					num = num2;
					compareResult = lookupComparer.CompareTo(vector.GetItem(num));
				}
				if (compareResult.IsEqual)
				{
					goto Block_4;
				}
				binarySearchIndexes.NarrowSearch(num, compareResult.IsLessThan);
			}
			return binarySearchIndexes.GetLowIx();
			Block_4:
			return LookupUtils.FindLastIndexInRunOfEqualValues(lookupComparer, vector, num, binarySearchIndexes.GetHighIx());
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x000856A8 File Offset: 0x000838A8
		private static int HandleMidValueTypeMismatch(LookupValueComparer lookupComparer, ValueVector vector, BinarySearchIndexes bsi, int midIx)
		{
			int num = midIx;
			int highIx = bsi.GetHighIx();
			CompareResult compareResult;
			for (;;)
			{
				num++;
				if (num == highIx)
				{
					break;
				}
				compareResult = lookupComparer.CompareTo(vector.GetItem(num));
				if (compareResult.IsLessThan && num == highIx - 1)
				{
					goto Block_3;
				}
				if (!compareResult.IsTypeMismatch)
				{
					goto Block_4;
				}
			}
			bsi.NarrowSearch(midIx, true);
			return -1;
			Block_3:
			bsi.NarrowSearch(midIx, true);
			return -1;
			Block_4:
			if (compareResult.IsEqual)
			{
				return num;
			}
			bsi.NarrowSearch(num, compareResult.IsLessThan);
			return -1;
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x00085718 File Offset: 0x00083918
		private static int FindLastIndexInRunOfEqualValues(LookupValueComparer lookupComparer, ValueVector vector, int firstFoundIndex, int maxIx)
		{
			for (int i = firstFoundIndex + 1; i < maxIx; i++)
			{
				if (!lookupComparer.CompareTo(vector.GetItem(i)).IsEqual)
				{
					return i - 1;
				}
			}
			return maxIx - 1;
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x00085750 File Offset: 0x00083950
		public static LookupValueComparer CreateLookupComparer(ValueEval lookupValue, bool matchExact, bool isMatchFunction)
		{
			if (lookupValue == BlankEval.instance)
			{
				return new LookupUtils.NumberLookupComparer(NumberEval.ZERO);
			}
			if (lookupValue is StringEval)
			{
				return new LookupUtils.StringLookupComparer((StringEval)lookupValue, matchExact, isMatchFunction);
			}
			if (lookupValue is NumberEval)
			{
				return new LookupUtils.NumberLookupComparer((NumberEval)lookupValue);
			}
			if (lookupValue is BoolEval)
			{
				return new BooleanLookupComparer((BoolEval)lookupValue);
			}
			throw new ArgumentException("Bad lookup value type (" + lookupValue.GetType().Name + ")");
		}

		// Token: 0x02000461 RID: 1121
		internal class RowVector : ValueVector
		{
			// Token: 0x06002929 RID: 10537 RVA: 0x000857D8 File Offset: 0x000839D8
			public RowVector(AreaEval tableArray, int rowIndex)
			{
				this._rowIndex = rowIndex;
				int row = tableArray.FirstRow + rowIndex;
				if (!tableArray.ContainsRow(row))
				{
					int num = tableArray.LastRow - tableArray.FirstRow;
					throw new ArgumentException(string.Concat(new object[]
					{
						"Specified row index (",
						rowIndex,
						") is outside the allowed range (0..",
						num,
						")"
					}));
				}
				this._tableArray = tableArray;
				this._size = tableArray.Width;
			}

			// Token: 0x0600292A RID: 10538 RVA: 0x00085864 File Offset: 0x00083A64
			public ValueEval GetItem(int index)
			{
				if (index > this._size)
				{
					throw new IndexOutOfRangeException(string.Concat(new object[]
					{
						"Specified index (",
						index,
						") is outside the allowed range (0..",
						this._size - 1,
						")"
					}));
				}
				return this._tableArray.GetRelativeValue(this._rowIndex, index);
			}

			// Token: 0x17000BCE RID: 3022
			// (get) Token: 0x0600292B RID: 10539 RVA: 0x000858D0 File Offset: 0x00083AD0
			public int Size
			{
				get
				{
					return this._size;
				}
			}

			// Token: 0x0400138D RID: 5005
			private AreaEval _tableArray;

			// Token: 0x0400138E RID: 5006
			private int _size;

			// Token: 0x0400138F RID: 5007
			private int _rowIndex;
		}

		// Token: 0x02000462 RID: 1122
		internal class ColumnVector : ValueVector
		{
			// Token: 0x0600292C RID: 10540 RVA: 0x000858D8 File Offset: 0x00083AD8
			public ColumnVector(AreaEval tableArray, int columnIndex)
			{
				this._columnIndex = columnIndex;
				int num = tableArray.FirstColumn + columnIndex;
				if (!tableArray.ContainsColumn((int)((short)num)))
				{
					int num2 = tableArray.LastColumn - tableArray.FirstColumn;
					throw new ArgumentException(string.Concat(new object[]
					{
						"Specified column index (",
						columnIndex,
						") is outside the allowed range (0..",
						num2,
						")"
					}));
				}
				this._tableArray = tableArray;
				this._size = this._tableArray.Height;
			}

			// Token: 0x0600292D RID: 10541 RVA: 0x00085968 File Offset: 0x00083B68
			public ValueEval GetItem(int index)
			{
				if (index > this._size)
				{
					throw new IndexOutOfRangeException(string.Concat(new object[]
					{
						"Specified index (",
						index,
						") is outside the allowed range (0..",
						this._size - 1,
						")"
					}));
				}
				return this._tableArray.GetRelativeValue(index, this._columnIndex);
			}

			// Token: 0x17000BCF RID: 3023
			// (get) Token: 0x0600292E RID: 10542 RVA: 0x000859D4 File Offset: 0x00083BD4
			public int Size
			{
				get
				{
					return this._size;
				}
			}

			// Token: 0x04001390 RID: 5008
			private AreaEval _tableArray;

			// Token: 0x04001391 RID: 5009
			private int _size;

			// Token: 0x04001392 RID: 5010
			private int _columnIndex;
		}

		// Token: 0x02000463 RID: 1123
		private class SheetVector : ValueVector
		{
			// Token: 0x0600292F RID: 10543 RVA: 0x000859DC File Offset: 0x00083BDC
			public SheetVector(RefEval re)
			{
				this._size = re.NumberOfSheets;
				this._re = re;
			}

			// Token: 0x06002930 RID: 10544 RVA: 0x000859F8 File Offset: 0x00083BF8
			public ValueEval GetItem(int index)
			{
				if (index >= this._size)
				{
					throw new IndexOutOfRangeException(string.Concat(new object[]
					{
						"Specified index (",
						index,
						") is outside the allowed range (0..",
						this._size - 1,
						")"
					}));
				}
				int sheetIndex = this._re.FirstSheetIndex + index;
				return this._re.GetInnerValueEval(sheetIndex);
			}

			// Token: 0x17000BD0 RID: 3024
			// (get) Token: 0x06002931 RID: 10545 RVA: 0x00085A6C File Offset: 0x00083C6C
			public int Size
			{
				get
				{
					return this._size;
				}
			}

			// Token: 0x04001393 RID: 5011
			private RefEval _re;

			// Token: 0x04001394 RID: 5012
			private int _size;
		}

		// Token: 0x02000466 RID: 1126
		private class StringLookupComparer : LookupValueComparerBase
		{
			// Token: 0x06002938 RID: 10552 RVA: 0x00085B18 File Offset: 0x00083D18
			public StringLookupComparer(StringEval se, bool matchExact, bool isMatchFunction) : base(se)
			{
				this._value = se.StringValue;
				this._wildCardPattern = Countif.StringMatcher.GetWildCardPattern(this._value);
				this._matchExact = matchExact;
				this._isMatchFunction = isMatchFunction;
			}

			// Token: 0x06002939 RID: 10553 RVA: 0x00085B4C File Offset: 0x00083D4C
			protected override CompareResult CompareSameType(ValueEval other)
			{
				StringEval stringEval = (StringEval)other;
				string stringValue = stringEval.StringValue;
				if (this._wildCardPattern != null)
				{
					MatchCollection matchCollection = this._wildCardPattern.Matches(stringValue);
					bool matches = matchCollection.Count > 0;
					if (this._isMatchFunction || !this._matchExact)
					{
						return CompareResult.ValueOf(matches);
					}
				}
				return CompareResult.ValueOf(string.Compare(this._value, stringValue, true));
			}

			// Token: 0x0600293A RID: 10554 RVA: 0x00085BAF File Offset: 0x00083DAF
			protected override string GetValueAsString()
			{
				return this._value;
			}

			// Token: 0x04001396 RID: 5014
			private string _value;

			// Token: 0x04001397 RID: 5015
			private Regex _wildCardPattern;

			// Token: 0x04001398 RID: 5016
			private bool _matchExact;

			// Token: 0x04001399 RID: 5017
			private bool _isMatchFunction;
		}

		// Token: 0x02000467 RID: 1127
		private class NumberLookupComparer : LookupValueComparerBase
		{
			// Token: 0x0600293B RID: 10555 RVA: 0x00085BB7 File Offset: 0x00083DB7
			public NumberLookupComparer(NumberEval ne) : base(ne)
			{
				this._value = ne.NumberValue;
			}

			// Token: 0x0600293C RID: 10556 RVA: 0x00085BCC File Offset: 0x00083DCC
			protected override CompareResult CompareSameType(ValueEval other)
			{
				NumberEval numberEval = (NumberEval)other;
				return CompareResult.ValueOf(this._value.CompareTo(numberEval.NumberValue));
			}

			// Token: 0x0600293D RID: 10557 RVA: 0x00085BF6 File Offset: 0x00083DF6
			protected override string GetValueAsString()
			{
				return this._value.ToString(CultureInfo.InvariantCulture);
			}

			// Token: 0x0400139A RID: 5018
			private double _value;
		}
	}
}
