using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004A1 RID: 1185
	public abstract class XYNumericFunction : Fixed2ArgFunction
	{
		// Token: 0x06002A12 RID: 10770 RVA: 0x000885CC File Offset: 0x000867CC
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double num;
			try
			{
				ValueVector valueVector = XYNumericFunction.CreateValueVector(arg0);
				ValueVector valueVector2 = XYNumericFunction.CreateValueVector(arg1);
				int size = valueVector.Size;
				if (size == 0 || valueVector2.Size != size)
				{
					return ErrorEval.NA;
				}
				num = this.EvaluateInternal(valueVector, valueVector2, size);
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

		// Token: 0x06002A13 RID: 10771
		public abstract Accumulator CreateAccumulator();

		// Token: 0x06002A14 RID: 10772 RVA: 0x0008864C File Offset: 0x0008684C
		private double EvaluateInternal(ValueVector x, ValueVector y, int size)
		{
			Accumulator accumulator = this.CreateAccumulator();
			ErrorEval errorEval = null;
			ErrorEval errorEval2 = null;
			bool flag = false;
			double num = 0.0;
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
					num += accumulator.Accumulate(numberEval.NumberValue, numberEval2.NumberValue);
				}
			}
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
			return num;
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x0008872C File Offset: 0x0008692C
		private static double[] TrimToSize(double[] arr, int len)
		{
			double[] array = arr;
			if (arr.Length > len)
			{
				array = new double[len];
				Array.Copy(arr, 0, array, 0, len);
			}
			return array;
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x00088753 File Offset: 0x00086953
		private static bool IsNumberEval(Eval eval)
		{
			throw new InvalidOperationException("not found in poi");
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x0008875F File Offset: 0x0008695F
		private static double GetDoubleValue(Eval eval)
		{
			throw new InvalidOperationException("not found in poi");
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x0008876C File Offset: 0x0008696C
		private static ValueVector CreateValueVector(ValueEval arg)
		{
			if (arg is ErrorEval)
			{
				throw new EvaluationException((ErrorEval)arg);
			}
			if (arg is TwoDEval)
			{
				return new XYNumericFunction.AreaValueArray((TwoDEval)arg);
			}
			if (arg is RefEval)
			{
				return new XYNumericFunction.RefValueArray((RefEval)arg);
			}
			return new XYNumericFunction.SingleCellValueArray(arg);
		}

		// Token: 0x040013BB RID: 5051
		protected static int X = 0;

		// Token: 0x040013BC RID: 5052
		protected static int Y = 1;

		// Token: 0x020004A2 RID: 1186
		private abstract class ValueArray : ValueVector
		{
			// Token: 0x06002A1B RID: 10779 RVA: 0x000887D1 File Offset: 0x000869D1
			protected ValueArray(int size)
			{
				this._size = size;
			}

			// Token: 0x06002A1C RID: 10780 RVA: 0x000887E0 File Offset: 0x000869E0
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

			// Token: 0x06002A1D RID: 10781
			protected abstract ValueEval GetItemInternal(int index);

			// Token: 0x17000BDE RID: 3038
			// (get) Token: 0x06002A1E RID: 10782 RVA: 0x00088845 File Offset: 0x00086A45
			public int Size
			{
				get
				{
					return this._size;
				}
			}

			// Token: 0x040013BD RID: 5053
			private int _size;
		}

		// Token: 0x020004A3 RID: 1187
		private class SingleCellValueArray : XYNumericFunction.ValueArray
		{
			// Token: 0x06002A1F RID: 10783 RVA: 0x0008884D File Offset: 0x00086A4D
			public SingleCellValueArray(ValueEval value) : base(1)
			{
				this._value = value;
			}

			// Token: 0x06002A20 RID: 10784 RVA: 0x0008885D File Offset: 0x00086A5D
			protected override ValueEval GetItemInternal(int index)
			{
				return this._value;
			}

			// Token: 0x040013BE RID: 5054
			private ValueEval _value;
		}

		// Token: 0x020004A4 RID: 1188
		private class RefValueArray : XYNumericFunction.ValueArray
		{
			// Token: 0x06002A21 RID: 10785 RVA: 0x00088865 File Offset: 0x00086A65
			public RefValueArray(RefEval ref1) : base(ref1.NumberOfSheets)
			{
				this._ref = ref1;
				this._width = ref1.NumberOfSheets;
			}

			// Token: 0x06002A22 RID: 10786 RVA: 0x00088888 File Offset: 0x00086A88
			protected override ValueEval GetItemInternal(int index)
			{
				int sheetIndex = index % this._width + this._ref.FirstSheetIndex;
				return this._ref.GetInnerValueEval(sheetIndex);
			}

			// Token: 0x040013BF RID: 5055
			private RefEval _ref;

			// Token: 0x040013C0 RID: 5056
			private int _width;
		}

		// Token: 0x020004A5 RID: 1189
		private class AreaValueArray : XYNumericFunction.ValueArray
		{
			// Token: 0x06002A23 RID: 10787 RVA: 0x000888B6 File Offset: 0x00086AB6
			public AreaValueArray(TwoDEval ae) : base(ae.Width * ae.Height)
			{
				this._ae = ae;
				this._width = ae.Width;
			}

			// Token: 0x06002A24 RID: 10788 RVA: 0x000888E0 File Offset: 0x00086AE0
			protected override ValueEval GetItemInternal(int index)
			{
				int rowIndex = index / this._width;
				int columnIndex = index % this._width;
				return this._ae.GetValue(rowIndex, columnIndex);
			}

			// Token: 0x040013C1 RID: 5057
			private TwoDEval _ae;

			// Token: 0x040013C2 RID: 5058
			private int _width;
		}

		// Token: 0x020004A6 RID: 1190
		protected class DoubleArrayPair
		{
			// Token: 0x06002A25 RID: 10789 RVA: 0x0008890C File Offset: 0x00086B0C
			public DoubleArrayPair(double[] xArray, double[] yArray)
			{
				this._xArray = xArray;
				this._yArray = yArray;
			}

			// Token: 0x06002A26 RID: 10790 RVA: 0x00088922 File Offset: 0x00086B22
			public double[] GetXArray()
			{
				return this._xArray;
			}

			// Token: 0x06002A27 RID: 10791 RVA: 0x0008892A File Offset: 0x00086B2A
			public double[] GetYArray()
			{
				return this._yArray;
			}

			// Token: 0x040013C3 RID: 5059
			private double[] _xArray;

			// Token: 0x040013C4 RID: 5060
			private double[] _yArray;
		}
	}
}
