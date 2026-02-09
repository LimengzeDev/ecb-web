using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200025F RID: 607
	internal class LookupUtils
	{
		// Token: 0x06001639 RID: 5689 RVA: 0x0003C4E4 File Offset: 0x0003A6E4
		public static ValueVector CreateRowVector(AreaEval tableArray, int relativeRowIndex)
		{
			return new LookupUtils.RowVector(tableArray, relativeRowIndex);
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x0003C4ED File Offset: 0x0003A6ED
		public static ValueVector CreateColumnVector(AreaEval tableArray, int relativeColumnIndex)
		{
			return new LookupUtils.ColumnVector(tableArray, relativeColumnIndex);
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x0003C4F6 File Offset: 0x0003A6F6
		public static ValueVector CreateVector(AreaEval ae)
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

		// Token: 0x0600163C RID: 5692 RVA: 0x0003C51C File Offset: 0x0003A71C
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

		// Token: 0x0600163D RID: 5693 RVA: 0x0003C59C File Offset: 0x0003A79C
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

		// Token: 0x0600163E RID: 5694 RVA: 0x0003C5D8 File Offset: 0x0003A7D8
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

		// Token: 0x0600163F RID: 5695 RVA: 0x0003C6B0 File Offset: 0x0003A8B0
		public static int LookupIndexOfValue(ValueEval lookupValue, ValueVector vector, bool IsRangeLookup)
		{
			LookupValueComparer lookupComparer = LookupUtils.CreateLookupComparer(lookupValue);
			int num;
			if (IsRangeLookup)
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

		// Token: 0x06001640 RID: 5696 RVA: 0x0003C6EC File Offset: 0x0003A8EC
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

		// Token: 0x06001641 RID: 5697 RVA: 0x0003C724 File Offset: 0x0003A924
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
				binarySearchIndexes.narrowSearch(num, compareResult.IsLessThan);
			}
			return binarySearchIndexes.GetLowIx();
			Block_4:
			return LookupUtils.FindLastIndexInRunOfEqualValues(lookupComparer, vector, num, binarySearchIndexes.GetHighIx());
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x0003C7A8 File Offset: 0x0003A9A8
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
			bsi.narrowSearch(midIx, true);
			return -1;
			Block_3:
			bsi.narrowSearch(midIx, true);
			return -1;
			Block_4:
			if (compareResult.IsEqual)
			{
				return num;
			}
			bsi.narrowSearch(num, compareResult.IsLessThan);
			return -1;
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x0003C818 File Offset: 0x0003AA18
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

		// Token: 0x06001644 RID: 5700 RVA: 0x0003C850 File Offset: 0x0003AA50
		public static LookupValueComparer CreateLookupComparer(ValueEval lookupValue)
		{
			if (lookupValue == BlankEval.instance)
			{
				return new LookupUtils.NumberLookupComparer(NumberEval.ZERO);
			}
			if (lookupValue is StringEval)
			{
				return new LookupUtils.StringLookupComparer((StringEval)lookupValue);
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

		// Token: 0x02000260 RID: 608
		internal class RowVector : ValueVector
		{
			// Token: 0x06001646 RID: 5702 RVA: 0x0003C8D4 File Offset: 0x0003AAD4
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

			// Token: 0x06001647 RID: 5703 RVA: 0x0003C960 File Offset: 0x0003AB60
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

			// Token: 0x1700066B RID: 1643
			// (get) Token: 0x06001648 RID: 5704 RVA: 0x0003C9CC File Offset: 0x0003ABCC
			public int Size
			{
				get
				{
					return this._size;
				}
			}

			// Token: 0x040009DC RID: 2524
			private AreaEval _tableArray;

			// Token: 0x040009DD RID: 2525
			private int _size;

			// Token: 0x040009DE RID: 2526
			private int _rowIndex;
		}

		// Token: 0x02000261 RID: 609
		internal class ColumnVector : ValueVector
		{
			// Token: 0x06001649 RID: 5705 RVA: 0x0003C9D4 File Offset: 0x0003ABD4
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

			// Token: 0x0600164A RID: 5706 RVA: 0x0003CA64 File Offset: 0x0003AC64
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

			// Token: 0x1700066C RID: 1644
			// (get) Token: 0x0600164B RID: 5707 RVA: 0x0003CAD0 File Offset: 0x0003ACD0
			public int Size
			{
				get
				{
					return this._size;
				}
			}

			// Token: 0x040009DF RID: 2527
			private AreaEval _tableArray;

			// Token: 0x040009E0 RID: 2528
			private int _size;

			// Token: 0x040009E1 RID: 2529
			private int _columnIndex;
		}

		// Token: 0x02000264 RID: 612
		private class StringLookupComparer : LookupValueComparerBase
		{
			// Token: 0x06001652 RID: 5714 RVA: 0x0003CB88 File Offset: 0x0003AD88
			public StringLookupComparer(StringEval se) : base(se)
			{
				this._value = se.StringValue;
			}

			// Token: 0x06001653 RID: 5715 RVA: 0x0003CBA0 File Offset: 0x0003ADA0
			protected override CompareResult CompareSameType(ValueEval other)
			{
				StringEval stringEval = (StringEval)other;
				return CompareResult.ValueOf(string.Compare(this._value, stringEval.StringValue, true));
			}

			// Token: 0x06001654 RID: 5716 RVA: 0x0003CBCB File Offset: 0x0003ADCB
			protected override string GetValueAsString()
			{
				return this._value;
			}

			// Token: 0x040009E3 RID: 2531
			private string _value;
		}

		// Token: 0x02000265 RID: 613
		private class NumberLookupComparer : LookupValueComparerBase
		{
			// Token: 0x06001655 RID: 5717 RVA: 0x0003CBD3 File Offset: 0x0003ADD3
			public NumberLookupComparer(NumberEval ne) : base(ne)
			{
				this._value = ne.NumberValue;
			}

			// Token: 0x06001656 RID: 5718 RVA: 0x0003CBE8 File Offset: 0x0003ADE8
			protected override CompareResult CompareSameType(ValueEval other)
			{
				NumberEval numberEval = (NumberEval)other;
				return CompareResult.ValueOf(this._value.CompareTo(numberEval.NumberValue));
			}

			// Token: 0x06001657 RID: 5719 RVA: 0x0003CC12 File Offset: 0x0003AE12
			protected override string GetValueAsString()
			{
				return this._value.ToString();
			}

			// Token: 0x040009E4 RID: 2532
			private double _value;
		}
	}
}
