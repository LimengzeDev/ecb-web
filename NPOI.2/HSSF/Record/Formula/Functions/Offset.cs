using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200013B RID: 315
	public class Offset : Function
	{
		// Token: 0x06000B59 RID: 2905 RVA: 0x0001B2EC File Offset: 0x000194EC
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			if (args.Length < 3 || args.Length > 5)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				Offset.BaseRef baseRef = Offset.EvaluateBaseRef(args[0]);
				int offset = Offset.EvaluateIntArg(args[1], srcCellRow, srcCellCol);
				int offset2 = Offset.EvaluateIntArg(args[2], srcCellRow, srcCellCol);
				int num = baseRef.Height;
				int num2 = baseRef.Width;
				switch (args.Length)
				{
				case 4:
					num = Offset.EvaluateIntArg(args[3], srcCellRow, srcCellCol);
					break;
				case 5:
					num2 = Offset.EvaluateIntArg(args[4], srcCellRow, srcCellCol);
					break;
				}
				if (num == 0 || num2 == 0)
				{
					result = ErrorEval.REF_INVALID;
				}
				else
				{
					Offset.LinearOffsetRange orRow = new Offset.LinearOffsetRange(offset, num);
					Offset.LinearOffsetRange orCol = new Offset.LinearOffsetRange(offset2, num2);
					result = Offset.CreateOffset(baseRef, orRow, orCol);
				}
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0001B3BC File Offset: 0x000195BC
		private static AreaEval CreateOffset(Offset.BaseRef baseRef, Offset.LinearOffsetRange orRow, Offset.LinearOffsetRange orCol)
		{
			Offset.LinearOffsetRange linearOffsetRange = orRow.NormaliseAndTranslate(baseRef.FirstRowIndex);
			Offset.LinearOffsetRange linearOffsetRange2 = orCol.NormaliseAndTranslate(baseRef.FirstColumnIndex);
			if (linearOffsetRange.IsOutOfBounds(0, Offset.LAST_VALID_ROW_INDEX))
			{
				throw new EvaluationException(ErrorEval.REF_INVALID);
			}
			if (linearOffsetRange2.IsOutOfBounds(0, Offset.LAST_VALID_COLUMN_INDEX))
			{
				throw new EvaluationException(ErrorEval.REF_INVALID);
			}
			return baseRef.Offset((int)orRow.FirstIndex, (int)orRow.LastIndex, (int)orCol.FirstIndex, (int)orCol.LastIndex);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0001B434 File Offset: 0x00019634
		private static Offset.BaseRef EvaluateBaseRef(ValueEval eval)
		{
			if (eval is RefEval)
			{
				return new Offset.BaseRef((RefEval)eval);
			}
			if (eval is AreaEval)
			{
				return new Offset.BaseRef((AreaEval)eval);
			}
			if (eval is ErrorEval)
			{
				throw new Offset.EvalEx((ErrorEval)eval);
			}
			throw new Offset.EvalEx(ErrorEval.VALUE_INVALID);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0001B488 File Offset: 0x00019688
		private static int EvaluateIntArg(ValueEval eval, int srcCellRow, int srcCellCol)
		{
			double d = Offset.EvaluateDoubleArg(eval, srcCellRow, srcCellCol);
			return Offset.ConvertDoubleToInt(d);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x0001B4A4 File Offset: 0x000196A4
		public static int ConvertDoubleToInt(double d)
		{
			return (int)Math.Floor(d);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0001B4B0 File Offset: 0x000196B0
		private static double EvaluateDoubleArg(ValueEval eval, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(eval, srcCellRow, srcCellCol);
			if (singleValue is NumericValueEval)
			{
				return ((NumericValueEval)singleValue).NumberValue;
			}
			if (singleValue is StringEval)
			{
				StringEval stringEval = (StringEval)singleValue;
				double num = OperandResolver.ParseDouble(stringEval.StringValue);
				if (double.IsNaN(num))
				{
					throw new Offset.EvalEx(ErrorEval.VALUE_INVALID);
				}
				return num;
			}
			else
			{
				if (!(singleValue is BoolEval))
				{
					throw new Exception("Unexpected eval type (" + singleValue.GetType().Name + ")");
				}
				if (((BoolEval)singleValue).BooleanValue)
				{
					return 1.0;
				}
				return 0.0;
			}
		}

		// Token: 0x04000446 RID: 1094
		private static int LAST_VALID_ROW_INDEX = 65535;

		// Token: 0x04000447 RID: 1095
		private static int LAST_VALID_COLUMN_INDEX = 255;

		// Token: 0x0200013C RID: 316
		private class EvalEx : Exception
		{
			// Token: 0x06000B61 RID: 2913 RVA: 0x0001B570 File Offset: 0x00019770
			public EvalEx(ErrorEval error)
			{
				this._error = error;
			}

			// Token: 0x06000B62 RID: 2914 RVA: 0x0001B57F File Offset: 0x0001977F
			public ErrorEval GetError()
			{
				return this._error;
			}

			// Token: 0x04000448 RID: 1096
			private ErrorEval _error;
		}

		// Token: 0x0200013D RID: 317
		public class LinearOffsetRange
		{
			// Token: 0x06000B63 RID: 2915 RVA: 0x0001B587 File Offset: 0x00019787
			public LinearOffsetRange(int offset, int length)
			{
				if (length == 0)
				{
					throw new ArgumentException("Length may not be zero");
				}
				this._offset = offset;
				this._Length = length;
			}

			// Token: 0x1700036A RID: 874
			// (get) Token: 0x06000B64 RID: 2916 RVA: 0x0001B5AB File Offset: 0x000197AB
			public short FirstIndex
			{
				get
				{
					return (short)this._offset;
				}
			}

			// Token: 0x1700036B RID: 875
			// (get) Token: 0x06000B65 RID: 2917 RVA: 0x0001B5B4 File Offset: 0x000197B4
			public short LastIndex
			{
				get
				{
					return (short)(this._offset + this._Length - 1);
				}
			}

			// Token: 0x06000B66 RID: 2918 RVA: 0x0001B5C8 File Offset: 0x000197C8
			public Offset.LinearOffsetRange NormaliseAndTranslate(int translationAmount)
			{
				if (this._Length <= 0)
				{
					return new Offset.LinearOffsetRange(translationAmount + this._offset + this._Length + 1, -this._Length);
				}
				if (translationAmount == 0)
				{
					return this;
				}
				return new Offset.LinearOffsetRange(translationAmount + this._offset, this._Length);
			}

			// Token: 0x06000B67 RID: 2919 RVA: 0x0001B614 File Offset: 0x00019814
			public bool IsOutOfBounds(int lowValidIx, int highValidIx)
			{
				return this._offset < lowValidIx || (int)this.LastIndex > highValidIx;
			}

			// Token: 0x06000B68 RID: 2920 RVA: 0x0001B630 File Offset: 0x00019830
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name).Append(" [");
				stringBuilder.Append(this._offset).Append("...").Append(this.LastIndex);
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x04000449 RID: 1097
			private int _offset;

			// Token: 0x0400044A RID: 1098
			private int _Length;
		}

		// Token: 0x0200013E RID: 318
		private class BaseRef
		{
			// Token: 0x06000B69 RID: 2921 RVA: 0x0001B695 File Offset: 0x00019895
			public BaseRef(RefEval re)
			{
				this._refEval = re;
				this._areaEval = null;
				this._firstRowIndex = re.Row;
				this._firstColumnIndex = re.Column;
				this._height = 1;
				this._width = 1;
			}

			// Token: 0x06000B6A RID: 2922 RVA: 0x0001B6D4 File Offset: 0x000198D4
			public BaseRef(AreaEval ae)
			{
				this._refEval = null;
				this._areaEval = ae;
				this._firstRowIndex = ae.FirstRow;
				this._firstColumnIndex = ae.FirstColumn;
				this._height = ae.LastRow - ae.FirstRow + 1;
				this._width = ae.LastColumn - ae.FirstColumn + 1;
			}

			// Token: 0x1700036C RID: 876
			// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0001B737 File Offset: 0x00019937
			public int Width
			{
				get
				{
					return this._width;
				}
			}

			// Token: 0x1700036D RID: 877
			// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0001B73F File Offset: 0x0001993F
			public int Height
			{
				get
				{
					return this._height;
				}
			}

			// Token: 0x1700036E RID: 878
			// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0001B747 File Offset: 0x00019947
			public int FirstRowIndex
			{
				get
				{
					return this._firstRowIndex;
				}
			}

			// Token: 0x1700036F RID: 879
			// (get) Token: 0x06000B6E RID: 2926 RVA: 0x0001B74F File Offset: 0x0001994F
			public int FirstColumnIndex
			{
				get
				{
					return this._firstColumnIndex;
				}
			}

			// Token: 0x06000B6F RID: 2927 RVA: 0x0001B757 File Offset: 0x00019957
			public AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx)
			{
				if (this._refEval == null)
				{
					return this._areaEval.Offset(relFirstRowIx, relLastRowIx, relFirstColIx, relLastColIx);
				}
				return this._refEval.Offset(relFirstRowIx, relLastRowIx, relFirstColIx, relLastColIx);
			}

			// Token: 0x0400044B RID: 1099
			private static int INVALID_SHEET_INDEX = -1;

			// Token: 0x0400044C RID: 1100
			private int _firstRowIndex;

			// Token: 0x0400044D RID: 1101
			private int _firstColumnIndex;

			// Token: 0x0400044E RID: 1102
			private int _width;

			// Token: 0x0400044F RID: 1103
			private int _height;

			// Token: 0x04000450 RID: 1104
			private RefEval _refEval;

			// Token: 0x04000451 RID: 1105
			private AreaEval _areaEval;
		}
	}
}
