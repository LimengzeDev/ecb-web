using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000083 RID: 131
	public abstract class MultiOperandNumericFunction : Function
	{
		// Token: 0x060003F1 RID: 1009 RVA: 0x00009952 File Offset: 0x00007B52
		protected MultiOperandNumericFunction(bool isReferenceBoolCounted, bool isBlankCounted)
		{
			this._isReferenceBoolCounted = isReferenceBoolCounted;
			this._isBlankCounted = isBlankCounted;
		}

		// Token: 0x060003F2 RID: 1010
		protected abstract double Evaluate(double[] values);

		// Token: 0x060003F3 RID: 1011 RVA: 0x00009968 File Offset: 0x00007B68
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

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x000099C0 File Offset: 0x00007BC0
		protected int MaxNumOperands
		{
			get
			{
				return MultiOperandNumericFunction.DEFAULT_MAX_NUM_OPERANDS;
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000099C8 File Offset: 0x00007BC8
		private void CollectValues(ValueEval operand, MultiOperandNumericFunction.DoubleList temp)
		{
			if (operand is AreaEval)
			{
				AreaEval areaEval = (AreaEval)operand;
				int width = areaEval.Width;
				int height = areaEval.Height;
				for (int i = 0; i < height; i++)
				{
					for (int j = 0; j < width; j++)
					{
						ValueEval relativeValue = areaEval.GetRelativeValue(i, j);
						this.CollectValue(relativeValue, true, temp);
					}
				}
				return;
			}
			if (operand is RefEval)
			{
				RefEval refEval = (RefEval)operand;
				this.CollectValue(refEval.InnerValueEval, true, temp);
				return;
			}
			this.CollectValue(operand, false, temp);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00009A50 File Offset: 0x00007C50
		private void CollectValue(ValueEval ve, bool isViaReference, MultiOperandNumericFunction.DoubleList temp)
		{
			if (ve == null)
			{
				throw new ArgumentException("ve must not be null");
			}
			if (ve is NumberEval)
			{
				NumberEval numberEval = (NumberEval)ve;
				temp.Add(numberEval.NumberValue);
				return;
			}
			if (ve is ErrorEval)
			{
				throw new EvaluationException((ErrorEval)ve);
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
				if (ve is BoolEval)
				{
					if (!isViaReference || this._isReferenceBoolCounted)
					{
						BoolEval boolEval = (BoolEval)ve;
						temp.Add(boolEval.NumberValue);
					}
					return;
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

		// Token: 0x060003F7 RID: 1015 RVA: 0x00009B38 File Offset: 0x00007D38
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

		// Token: 0x060003F8 RID: 1016 RVA: 0x00009B7C File Offset: 0x00007D7C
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

		// Token: 0x040001CB RID: 459
		private static double[] EMPTY_DOUBLE_ARRAY = new double[0];

		// Token: 0x040001CC RID: 460
		private bool _isReferenceBoolCounted;

		// Token: 0x040001CD RID: 461
		private bool _isBlankCounted;

		// Token: 0x040001CE RID: 462
		private static int DEFAULT_MAX_NUM_OPERANDS = 30;

		// Token: 0x02000084 RID: 132
		private class DoubleList
		{
			// Token: 0x060003FA RID: 1018 RVA: 0x00009BD7 File Offset: 0x00007DD7
			public DoubleList()
			{
				this._array = new double[8];
				this._Count = 0;
			}

			// Token: 0x060003FB RID: 1019 RVA: 0x00009BF4 File Offset: 0x00007DF4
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

			// Token: 0x060003FC RID: 1020 RVA: 0x00009C34 File Offset: 0x00007E34
			public void Add(double[] values)
			{
				int num = values.Length;
				this.EnsureCapacity(this._Count + num);
				Array.Copy(values, 0, this._array, this._Count, num);
				this._Count += num;
			}

			// Token: 0x060003FD RID: 1021 RVA: 0x00009C78 File Offset: 0x00007E78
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

			// Token: 0x060003FE RID: 1022 RVA: 0x00009CB8 File Offset: 0x00007EB8
			public void Add(double value)
			{
				this.EnsureCapacity(this._Count + 1);
				this._array[this._Count] = value;
				this._Count++;
			}

			// Token: 0x040001CF RID: 463
			private double[] _array;

			// Token: 0x040001D0 RID: 464
			private int _Count;
		}
	}
}
