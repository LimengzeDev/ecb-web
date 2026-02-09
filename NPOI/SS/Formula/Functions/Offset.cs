using System;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000492 RID: 1170
	public class Offset : Function
	{
		// Token: 0x060029CF RID: 10703 RVA: 0x000875B0 File Offset: 0x000857B0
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

		// Token: 0x060029D0 RID: 10704 RVA: 0x00087680 File Offset: 0x00085880
		private static AreaEval CreateOffset(Offset.BaseRef baseRef, Offset.LinearOffsetRange orRow, Offset.LinearOffsetRange orCol)
		{
			Offset.LinearOffsetRange linearOffsetRange = orRow.NormaliseAndTranslate(baseRef.FirstRowIndex);
			Offset.LinearOffsetRange linearOffsetRange2 = orCol.NormaliseAndTranslate(baseRef.FirstColumnIndex);
			if (linearOffsetRange.IsOutOfBounds(0, 65535))
			{
				throw new EvaluationException(ErrorEval.REF_INVALID);
			}
			if (linearOffsetRange2.IsOutOfBounds(0, 255))
			{
				throw new EvaluationException(ErrorEval.REF_INVALID);
			}
			return baseRef.Offset((int)orRow.FirstIndex, (int)orRow.LastIndex, (int)orCol.FirstIndex, (int)orCol.LastIndex);
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x000876F8 File Offset: 0x000858F8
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

		// Token: 0x060029D2 RID: 10706 RVA: 0x0008774C File Offset: 0x0008594C
		public static int EvaluateIntArg(ValueEval eval, int srcCellRow, int srcCellCol)
		{
			double d = Offset.EvaluateDoubleArg(eval, srcCellRow, srcCellCol);
			return Offset.ConvertDoubleToInt(d);
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x00087768 File Offset: 0x00085968
		public static int ConvertDoubleToInt(double d)
		{
			return (int)Math.Floor(d);
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x00087774 File Offset: 0x00085974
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

		// Token: 0x040013AF RID: 5039
		private const int LAST_VALID_ROW_INDEX = 65535;

		// Token: 0x040013B0 RID: 5040
		private const int LAST_VALID_COLUMN_INDEX = 255;

		// Token: 0x02000493 RID: 1171
		[Serializable]
		private class EvalEx : Exception
		{
			// Token: 0x060029D6 RID: 10710 RVA: 0x0008781E File Offset: 0x00085A1E
			public EvalEx(ErrorEval error)
			{
				this._error = error;
			}

			// Token: 0x060029D7 RID: 10711 RVA: 0x0008782D File Offset: 0x00085A2D
			public ErrorEval GetError()
			{
				return this._error;
			}

			// Token: 0x040013B1 RID: 5041
			private ErrorEval _error;
		}

		// Token: 0x02000494 RID: 1172
		public class LinearOffsetRange
		{
			// Token: 0x060029D8 RID: 10712 RVA: 0x00087835 File Offset: 0x00085A35
			public LinearOffsetRange(int offset, int length)
			{
				if (length == 0)
				{
					throw new ArgumentException("Length may not be zero");
				}
				this._offset = offset;
				this._Length = length;
			}

			// Token: 0x17000BD8 RID: 3032
			// (get) Token: 0x060029D9 RID: 10713 RVA: 0x00087859 File Offset: 0x00085A59
			public short FirstIndex
			{
				get
				{
					return (short)this._offset;
				}
			}

			// Token: 0x17000BD9 RID: 3033
			// (get) Token: 0x060029DA RID: 10714 RVA: 0x00087862 File Offset: 0x00085A62
			public short LastIndex
			{
				get
				{
					return (short)(this._offset + this._Length - 1);
				}
			}

			// Token: 0x060029DB RID: 10715 RVA: 0x00087874 File Offset: 0x00085A74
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

			// Token: 0x060029DC RID: 10716 RVA: 0x000878C0 File Offset: 0x00085AC0
			public bool IsOutOfBounds(int lowValidIx, int highValidIx)
			{
				return this._offset < lowValidIx || (int)this.LastIndex > highValidIx;
			}

			// Token: 0x060029DD RID: 10717 RVA: 0x000878DC File Offset: 0x00085ADC
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder(64);
				stringBuilder.Append(base.GetType().Name).Append(" [");
				stringBuilder.Append(this._offset).Append("...").Append(this.LastIndex);
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}

			// Token: 0x040013B2 RID: 5042
			private int _offset;

			// Token: 0x040013B3 RID: 5043
			private int _Length;
		}

		// Token: 0x02000495 RID: 1173
		private class BaseRef
		{
			// Token: 0x060029DE RID: 10718 RVA: 0x00087941 File Offset: 0x00085B41
			public BaseRef(RefEval re)
			{
				this._refEval = re;
				this._areaEval = null;
				this._firstRowIndex = re.Row;
				this._firstColumnIndex = re.Column;
				this._height = 1;
				this._width = 1;
			}

			// Token: 0x060029DF RID: 10719 RVA: 0x00087980 File Offset: 0x00085B80
			public BaseRef(AreaEval ae)
			{
				this._refEval = null;
				this._areaEval = ae;
				this._firstRowIndex = ae.FirstRow;
				this._firstColumnIndex = ae.FirstColumn;
				this._height = ae.LastRow - ae.FirstRow + 1;
				this._width = ae.LastColumn - ae.FirstColumn + 1;
			}

			// Token: 0x17000BDA RID: 3034
			// (get) Token: 0x060029E0 RID: 10720 RVA: 0x000879E3 File Offset: 0x00085BE3
			public int Width
			{
				get
				{
					return this._width;
				}
			}

			// Token: 0x17000BDB RID: 3035
			// (get) Token: 0x060029E1 RID: 10721 RVA: 0x000879EB File Offset: 0x00085BEB
			public int Height
			{
				get
				{
					return this._height;
				}
			}

			// Token: 0x17000BDC RID: 3036
			// (get) Token: 0x060029E2 RID: 10722 RVA: 0x000879F3 File Offset: 0x00085BF3
			public int FirstRowIndex
			{
				get
				{
					return this._firstRowIndex;
				}
			}

			// Token: 0x17000BDD RID: 3037
			// (get) Token: 0x060029E3 RID: 10723 RVA: 0x000879FB File Offset: 0x00085BFB
			public int FirstColumnIndex
			{
				get
				{
					return this._firstColumnIndex;
				}
			}

			// Token: 0x060029E4 RID: 10724 RVA: 0x00087A03 File Offset: 0x00085C03
			public AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx)
			{
				if (this._refEval == null)
				{
					return this._areaEval.Offset(relFirstRowIx, relLastRowIx, relFirstColIx, relLastColIx);
				}
				return this._refEval.Offset(relFirstRowIx, relLastRowIx, relFirstColIx, relLastColIx);
			}

			// Token: 0x040013B4 RID: 5044
			private const int INVALID_SHEET_INDEX = -1;

			// Token: 0x040013B5 RID: 5045
			private int _firstRowIndex;

			// Token: 0x040013B6 RID: 5046
			private int _firstColumnIndex;

			// Token: 0x040013B7 RID: 5047
			private int _width;

			// Token: 0x040013B8 RID: 5048
			private int _height;

			// Token: 0x040013B9 RID: 5049
			private RefEval _refEval;

			// Token: 0x040013BA RID: 5050
			private AreaEval _areaEval;
		}
	}
}
