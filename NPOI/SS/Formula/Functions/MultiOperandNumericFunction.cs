using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000B7 RID: 183
	public abstract class MultiOperandNumericFunction : Function
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x0000FB14 File Offset: 0x0000DD14
		protected MultiOperandNumericFunction(bool isReferenceBoolCounted, bool isBlankCounted)
		{
			this._isReferenceBoolCounted = isReferenceBoolCounted;
			this._isBlankCounted = isBlankCounted;
		}

		// Token: 0x06000409 RID: 1033
		protected internal abstract double Evaluate(double[] values);

		// Token: 0x0600040A RID: 1034 RVA: 0x0000FB2C File Offset: 0x0000DD2C
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			double num;
			try
			{
				double[] numberArray = this.GetNumberArray(args);
				num = this.Evaluate(numberArray);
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

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000FB84 File Offset: 0x0000DD84
		protected virtual int MaxNumOperands
		{
			get
			{
				return 30;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000FB88 File Offset: 0x0000DD88
		public virtual bool IsSubtotalCounted
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0000FB8C File Offset: 0x0000DD8C
		private void CollectValues(ValueEval operand, MultiOperandNumericFunction.DoubleList temp)
		{
			if (operand is ThreeDEval)
			{
				ThreeDEval threeDEval = (ThreeDEval)operand;
				for (int i = threeDEval.FirstSheetIndex; i <= threeDEval.LastSheetIndex; i++)
				{
					int width = threeDEval.Width;
					int height = threeDEval.Height;
					for (int j = 0; j < height; j++)
					{
						for (int k = 0; k < width; k++)
						{
							ValueEval value = threeDEval.GetValue(i, j, k);
							if (this.IsSubtotalCounted || !threeDEval.IsSubTotal(j, k))
							{
								this.CollectValue(value, true, temp);
							}
						}
					}
				}
				return;
			}
			if (operand is TwoDEval)
			{
				TwoDEval twoDEval = (TwoDEval)operand;
				int width2 = twoDEval.Width;
				int height2 = twoDEval.Height;
				for (int l = 0; l < height2; l++)
				{
					for (int m = 0; m < width2; m++)
					{
						ValueEval value2 = twoDEval.GetValue(l, m);
						if (this.IsSubtotalCounted || !twoDEval.IsSubTotal(l, m))
						{
							this.CollectValue(value2, true, temp);
						}
					}
				}
				return;
			}
			if (operand is RefEval)
			{
				RefEval refEval = (RefEval)operand;
				for (int n = refEval.FirstSheetIndex; n <= refEval.LastSheetIndex; n++)
				{
					this.CollectValue(refEval.GetInnerValueEval(n), true, temp);
				}
				return;
			}
			this.CollectValue(operand, false, temp);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000FCD0 File Offset: 0x0000DED0
		private void CollectValue(ValueEval ve, bool isViaReference, MultiOperandNumericFunction.DoubleList temp)
		{
			if (ve == null)
			{
				throw new ArgumentException("ve must not be null");
			}
			if (ve is BoolEval)
			{
				if (!isViaReference || this._isReferenceBoolCounted)
				{
					BoolEval boolEval = (BoolEval)ve;
					temp.Add(boolEval.NumberValue);
				}
				return;
			}
			if (ve is NumberEval)
			{
				NumberEval numberEval = (NumberEval)ve;
				temp.Add(numberEval.NumberValue);
				return;
			}
			if (ve is StringEval)
			{
				if (isViaReference)
				{
					return;
				}
				string stringValue = ((StringEval)ve).StringValue;
				double num = OperandResolver.ParseDouble(stringValue);
				if (double.IsNaN(num))
				{
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
				temp.Add(num);
				return;
			}
			else
			{
				if (ve is ErrorEval)
				{
					throw new EvaluationException((ErrorEval)ve);
				}
				if (ve == BlankEval.instance)
				{
					if (this._isBlankCounted)
					{
						temp.Add(0.0);
					}
					return;
				}
				throw new InvalidOperationException("Invalid ValueEval type passed for conversion: (" + ve.GetType() + ")");
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0000FDB8 File Offset: 0x0000DFB8
		protected double[] GetNumberArray(ValueEval[] operands)
		{
			if (operands.Length > this.MaxNumOperands)
			{
				throw EvaluationException.InvalidValue();
			}
			MultiOperandNumericFunction.DoubleList doubleList = new MultiOperandNumericFunction.DoubleList();
			int i = 0;
			int num = operands.Length;
			while (i < num)
			{
				this.CollectValues(operands[i], doubleList);
				i++;
			}
			return doubleList.ToArray();
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000FDFC File Offset: 0x0000DFFC
		protected static bool AreSubArraysConsistent(double[][] values)
		{
			if (values == null || values.Length < 1)
			{
				return true;
			}
			if (values[0] == null)
			{
				return false;
			}
			int num = values.Length;
			int num2 = values[0].Length;
			for (int i = 1; i < num; i++)
			{
				double[] array = values[i];
				if (array == null)
				{
					return false;
				}
				if (num2 != array.Length)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0400035E RID: 862
		private const int DEFAULT_MAX_NUM_OPERANDS = 30;

		// Token: 0x0400035F RID: 863
		private static double[] EMPTY_DOUBLE_ARRAY = new double[0];

		// Token: 0x04000360 RID: 864
		private bool _isReferenceBoolCounted;

		// Token: 0x04000361 RID: 865
		private bool _isBlankCounted;

		// Token: 0x020000B8 RID: 184
		private class DoubleList
		{
			// Token: 0x06000412 RID: 1042 RVA: 0x0000FE50 File Offset: 0x0000E050
			public DoubleList()
			{
				this._array = new double[8];
				this._Count = 0;
			}

			// Token: 0x06000413 RID: 1043 RVA: 0x0000FE6C File Offset: 0x0000E06C
			public double[] ToArray()
			{
				if (this._Count < 1)
				{
					return MultiOperandNumericFunction.EMPTY_DOUBLE_ARRAY;
				}
				double[] array = new double[this._Count];
				Array.Copy(this._array, 0, array, 0, this._Count);
				return array;
			}

			// Token: 0x06000414 RID: 1044 RVA: 0x0000FEAC File Offset: 0x0000E0AC
			public void Add(double[] values)
			{
				int num = values.Length;
				this.EnsureCapacity(this._Count + num);
				Array.Copy(values, 0, this._array, this._Count, num);
				this._Count += num;
			}

			// Token: 0x06000415 RID: 1045 RVA: 0x0000FEF0 File Offset: 0x0000E0F0
			private void EnsureCapacity(int reqSize)
			{
				if (reqSize > this._array.Length)
				{
					int num = reqSize * 3 / 2;
					double[] array = new double[num];
					Array.Copy(this._array, 0, array, 0, this._Count);
					this._array = array;
				}
			}

			// Token: 0x06000416 RID: 1046 RVA: 0x0000FF30 File Offset: 0x0000E130
			public void Add(double value)
			{
				this.EnsureCapacity(this._Count + 1);
				this._array[this._Count] = value;
				this._Count++;
			}

			// Token: 0x04000362 RID: 866
			private double[] _array;

			// Token: 0x04000363 RID: 867
			private int _Count;
		}
	}
}
