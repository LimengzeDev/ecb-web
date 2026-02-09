using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000B0 RID: 176
	public class LinearRegressionFunction : Fixed2ArgFunction
	{
		// Token: 0x060003F8 RID: 1016 RVA: 0x0000F729 File Offset: 0x0000D929
		public LinearRegressionFunction(LinearRegressionFunction.FUNCTION function)
		{
			this.function = function;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000F738 File Offset: 0x0000D938
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double num;
			try
			{
				ValueVector valueVector = this.CreateValueVector(arg0);
				ValueVector valueVector2 = this.CreateValueVector(arg1);
				int size = valueVector2.Size;
				if (size == 0 || valueVector.Size != size)
				{
					return ErrorEval.NA;
				}
				num = this.EvaluateInternal(valueVector2, valueVector, size);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			if (double.IsNaN(num) || double.IsInfinity(num))
			{
				return ErrorEval.NUM_ERROR;
			}
			return new NumberEval(num);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000F7BC File Offset: 0x0000D9BC
		private double EvaluateInternal(ValueVector x, ValueVector y, int size)
		{
			ErrorEval errorEval = null;
			ErrorEval errorEval2 = null;
			bool flag = false;
			double num = 0.0;
			double num2 = 0.0;
			for (int i = 0; i < size; i++)
			{
				ValueEval item = x.GetItem(i);
				ValueEval item2 = y.GetItem(i);
				if (item is ErrorEval && errorEval == null)
				{
					errorEval = (ErrorEval)item;
				}
				else if (item2 is ErrorEval && errorEval2 == null)
				{
					errorEval2 = (ErrorEval)item2;
				}
				else if (item is NumberEval && item2 is NumberEval)
				{
					flag = true;
					NumberEval numberEval = (NumberEval)item;
					NumberEval numberEval2 = (NumberEval)item2;
					num += numberEval.NumberValue;
					num2 += numberEval2.NumberValue;
				}
			}
			double num3 = num / (double)size;
			double num4 = num2 / (double)size;
			double num5 = 0.0;
			double num6 = 0.0;
			for (int j = 0; j < size; j++)
			{
				ValueEval item3 = x.GetItem(j);
				ValueEval item4 = y.GetItem(j);
				if (item3 is ErrorEval && errorEval == null)
				{
					errorEval = (ErrorEval)item3;
				}
				else if (item4 is ErrorEval && errorEval2 == null)
				{
					errorEval2 = (ErrorEval)item4;
				}
				else if (item3 is NumberEval && item4 is NumberEval)
				{
					NumberEval numberEval3 = (NumberEval)item3;
					NumberEval numberEval4 = (NumberEval)item4;
					num5 += (numberEval3.NumberValue - num3) * (numberEval3.NumberValue - num3);
					num6 += (numberEval3.NumberValue - num3) * (numberEval4.NumberValue - num4);
				}
			}
			double num7 = num6 / num5;
			double result = num4 - num7 * num3;
			if (errorEval != null)
			{
				throw new EvaluationException(errorEval);
			}
			if (errorEval2 != null)
			{
				throw new EvaluationException(errorEval2);
			}
			if (!flag)
			{
				throw new EvaluationException(ErrorEval.DIV_ZERO);
			}
			if (this.function == LinearRegressionFunction.FUNCTION.INTERCEPT)
			{
				return result;
			}
			return num7;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000F988 File Offset: 0x0000DB88
		private ValueVector CreateValueVector(ValueEval arg)
		{
			if (arg is ErrorEval)
			{
				throw new EvaluationException((ErrorEval)arg);
			}
			if (arg is TwoDEval)
			{
				return new LinearRegressionFunction.AreaValueArray((TwoDEval)arg);
			}
			if (arg is RefEval)
			{
				return new LinearRegressionFunction.RefValueArray((RefEval)arg);
			}
			return new LinearRegressionFunction.SingleCellValueArray(arg);
		}

		// Token: 0x04000354 RID: 852
		public LinearRegressionFunction.FUNCTION function;

		// Token: 0x020000B2 RID: 178
		private abstract class ValueArray : ValueVector
		{
			// Token: 0x060003FE RID: 1022 RVA: 0x0000F9D7 File Offset: 0x0000DBD7
			protected ValueArray(int size)
			{
				this._size = size;
			}

			// Token: 0x060003FF RID: 1023 RVA: 0x0000F9E8 File Offset: 0x0000DBE8
			public ValueEval GetItem(int index)
			{
				if (index < 0 || index > this._size)
				{
					throw new ArgumentException(string.Concat(new object[]
					{
						"Specified index ",
						index,
						" is outside range (0..",
						this._size - 1,
						")"
					}));
				}
				return this.GetItemInternal(index);
			}

			// Token: 0x06000400 RID: 1024
			protected abstract ValueEval GetItemInternal(int index);

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000FA4D File Offset: 0x0000DC4D
			public int Size
			{
				get
				{
					return this._size;
				}
			}

			// Token: 0x04000355 RID: 853
			private int _size;
		}

		// Token: 0x020000B3 RID: 179
		private class SingleCellValueArray : LinearRegressionFunction.ValueArray
		{
			// Token: 0x06000402 RID: 1026 RVA: 0x0000FA55 File Offset: 0x0000DC55
			public SingleCellValueArray(ValueEval value) : base(1)
			{
				this._value = value;
			}

			// Token: 0x06000403 RID: 1027 RVA: 0x0000FA65 File Offset: 0x0000DC65
			protected override ValueEval GetItemInternal(int index)
			{
				return this._value;
			}

			// Token: 0x04000356 RID: 854
			private ValueEval _value;
		}

		// Token: 0x020000B4 RID: 180
		private class RefValueArray : LinearRegressionFunction.ValueArray
		{
			// Token: 0x06000404 RID: 1028 RVA: 0x0000FA6D File Offset: 0x0000DC6D
			public RefValueArray(RefEval ref1) : base(ref1.NumberOfSheets)
			{
				this._ref = ref1;
				this._width = ref1.NumberOfSheets;
			}

			// Token: 0x06000405 RID: 1029 RVA: 0x0000FA90 File Offset: 0x0000DC90
			protected override ValueEval GetItemInternal(int index)
			{
				int sheetIndex = index % this._width + this._ref.FirstSheetIndex;
				return this._ref.GetInnerValueEval(sheetIndex);
			}

			// Token: 0x04000357 RID: 855
			private RefEval _ref;

			// Token: 0x04000358 RID: 856
			private int _width;
		}

		// Token: 0x020000B5 RID: 181
		private class AreaValueArray : LinearRegressionFunction.ValueArray
		{
			// Token: 0x06000406 RID: 1030 RVA: 0x0000FABE File Offset: 0x0000DCBE
			public AreaValueArray(TwoDEval ae) : base(ae.Width * ae.Height)
			{
				this._ae = ae;
				this._width = ae.Width;
			}

			// Token: 0x06000407 RID: 1031 RVA: 0x0000FAE8 File Offset: 0x0000DCE8
			protected override ValueEval GetItemInternal(int index)
			{
				int rowIndex = index / this._width;
				int columnIndex = index % this._width;
				return this._ae.GetValue(rowIndex, columnIndex);
			}

			// Token: 0x04000359 RID: 857
			private TwoDEval _ae;

			// Token: 0x0400035A RID: 858
			private int _width;
		}

		// Token: 0x020000B6 RID: 182
		public enum FUNCTION
		{
			// Token: 0x0400035C RID: 860
			INTERCEPT,
			// Token: 0x0400035D RID: 861
			SLOPE
		}
	}
}
