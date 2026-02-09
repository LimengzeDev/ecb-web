using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000254 RID: 596
	public abstract class XYNumericFunction : Fixed2ArgFunction
	{
		// Token: 0x06001617 RID: 5655 RVA: 0x0003C03C File Offset: 0x0003A23C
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

		// Token: 0x06001618 RID: 5656
		protected abstract Accumulator CreateAccumulator();

		// Token: 0x06001619 RID: 5657 RVA: 0x0003C0BC File Offset: 0x0003A2BC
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

		// Token: 0x0600161A RID: 5658 RVA: 0x0003C19C File Offset: 0x0003A39C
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

		// Token: 0x0600161B RID: 5659 RVA: 0x0003C1C4 File Offset: 0x0003A3C4
		private static bool IsNumberEval(Eval eval)
		{
			bool result = false;
			if (eval is NumberEval)
			{
				result = true;
			}
			else if (eval is RefEval)
			{
				RefEval refEval = (RefEval)eval;
				ValueEval innerValueEval = refEval.InnerValueEval;
				result = (innerValueEval is NumberEval);
			}
			return result;
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x0003C200 File Offset: 0x0003A400
		private static double GetDoubleValue(Eval eval)
		{
			double result = 0.0;
			if (eval is NumberEval)
			{
				NumberEval numberEval = (NumberEval)eval;
				result = numberEval.NumberValue;
			}
			else if (eval is RefEval)
			{
				RefEval refEval = (RefEval)eval;
				ValueEval innerValueEval = refEval.InnerValueEval;
				result = ((innerValueEval is NumberEval) ? ((NumberEval)innerValueEval).NumberValue : double.NaN);
			}
			else if (eval is ErrorEval)
			{
				result = double.NaN;
			}
			return result;
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x0003C27C File Offset: 0x0003A47C
		private static ValueVector CreateValueVector(ValueEval arg)
		{
			if (arg is ErrorEval)
			{
				throw new EvaluationException((ErrorEval)arg);
			}
			if (arg is AreaEval)
			{
				return new XYNumericFunction.AreaValueArray((AreaEval)arg);
			}
			if (arg is RefEval)
			{
				return new XYNumericFunction.RefValueArray((RefEval)arg);
			}
			return new XYNumericFunction.SingleCellValueArray(arg);
		}

		// Token: 0x040009D2 RID: 2514
		protected static int X = 0;

		// Token: 0x040009D3 RID: 2515
		protected static int Y = 1;

		// Token: 0x02000255 RID: 597
		private abstract class ValueArray : ValueVector
		{
			// Token: 0x06001620 RID: 5664 RVA: 0x0003C2E1 File Offset: 0x0003A4E1
			protected ValueArray(int size)
			{
				this._size = size;
			}

			// Token: 0x06001621 RID: 5665 RVA: 0x0003C2F0 File Offset: 0x0003A4F0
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

			// Token: 0x06001622 RID: 5666
			protected abstract ValueEval GetItemInternal(int index);

			// Token: 0x1700066A RID: 1642
			// (get) Token: 0x06001623 RID: 5667 RVA: 0x0003C355 File Offset: 0x0003A555
			public int Size
			{
				get
				{
					return this._size;
				}
			}

			// Token: 0x040009D4 RID: 2516
			private int _size;
		}

		// Token: 0x02000256 RID: 598
		private class SingleCellValueArray : XYNumericFunction.ValueArray
		{
			// Token: 0x06001624 RID: 5668 RVA: 0x0003C35D File Offset: 0x0003A55D
			public SingleCellValueArray(ValueEval value) : base(1)
			{
				this._value = value;
			}

			// Token: 0x06001625 RID: 5669 RVA: 0x0003C36D File Offset: 0x0003A56D
			protected override ValueEval GetItemInternal(int index)
			{
				return this._value;
			}

			// Token: 0x040009D5 RID: 2517
			private ValueEval _value;
		}

		// Token: 0x02000257 RID: 599
		private class RefValueArray : XYNumericFunction.ValueArray
		{
			// Token: 0x06001626 RID: 5670 RVA: 0x0003C375 File Offset: 0x0003A575
			public RefValueArray(RefEval ref1) : base(1)
			{
				this._ref = ref1;
			}

			// Token: 0x06001627 RID: 5671 RVA: 0x0003C385 File Offset: 0x0003A585
			protected override ValueEval GetItemInternal(int index)
			{
				return this._ref.InnerValueEval;
			}

			// Token: 0x040009D6 RID: 2518
			private RefEval _ref;
		}

		// Token: 0x02000258 RID: 600
		private class AreaValueArray : XYNumericFunction.ValueArray
		{
			// Token: 0x06001628 RID: 5672 RVA: 0x0003C392 File Offset: 0x0003A592
			public AreaValueArray(AreaEval ae) : base(ae.Width * ae.Height)
			{
				this._ae = ae;
				this._width = ae.Width;
			}

			// Token: 0x06001629 RID: 5673 RVA: 0x0003C3BC File Offset: 0x0003A5BC
			protected override ValueEval GetItemInternal(int index)
			{
				int relativeRowIndex = index / this._width;
				int relativeColumnIndex = index % this._width;
				return this._ae.GetRelativeValue(relativeRowIndex, relativeColumnIndex);
			}

			// Token: 0x040009D7 RID: 2519
			private AreaEval _ae;

			// Token: 0x040009D8 RID: 2520
			private int _width;
		}

		// Token: 0x02000259 RID: 601
		protected class DoubleArrayPair
		{
			// Token: 0x0600162A RID: 5674 RVA: 0x0003C3E8 File Offset: 0x0003A5E8
			public DoubleArrayPair(double[] xArray, double[] yArray)
			{
				this._xArray = xArray;
				this._yArray = yArray;
			}

			// Token: 0x0600162B RID: 5675 RVA: 0x0003C3FE File Offset: 0x0003A5FE
			public double[] GetXArray()
			{
				return this._xArray;
			}

			// Token: 0x0600162C RID: 5676 RVA: 0x0003C406 File Offset: 0x0003A606
			public double[] GetYArray()
			{
				return this._yArray;
			}

			// Token: 0x040009D9 RID: 2521
			private double[] _xArray;

			// Token: 0x040009DA RID: 2522
			private double[] _yArray;
		}
	}
}
