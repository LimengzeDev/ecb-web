using System;
using NPOI.SS.Formula.PTG;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003D7 RID: 983
	public abstract class AreaEvalBase : AreaEval, ThreeDEval, TwoDEval, ValueEval, ISheetRange
	{
		// Token: 0x060026F3 RID: 9971 RVA: 0x0007CF34 File Offset: 0x0007B134
		protected AreaEvalBase(ISheetRange sheets, int firstRow, int firstColumn, int lastRow, int lastColumn)
		{
			this._firstColumn = firstColumn;
			this._firstRow = firstRow;
			this._lastColumn = lastColumn;
			this._lastRow = lastRow;
			this._nColumns = this._lastColumn - this._firstColumn + 1;
			this._nRows = this._lastRow - this._firstRow + 1;
			if (sheets != null)
			{
				this._firstSheet = sheets.FirstSheetIndex;
				this._lastSheet = sheets.LastSheetIndex;
				return;
			}
			this._firstSheet = -1;
			this._lastSheet = -1;
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x0007CFB9 File Offset: 0x0007B1B9
		protected AreaEvalBase(int firstRow, int firstColumn, int lastRow, int lastColumn) : this(null, firstRow, firstColumn, lastRow, lastColumn)
		{
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x0007CFC7 File Offset: 0x0007B1C7
		protected AreaEvalBase(AreaI ptg) : this(ptg, null)
		{
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x0007CFD1 File Offset: 0x0007B1D1
		protected AreaEvalBase(AreaI ptg, ISheetRange sheets) : this(sheets, ptg.FirstRow, ptg.FirstColumn, ptg.LastRow, ptg.LastColumn)
		{
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x060026F7 RID: 9975 RVA: 0x0007CFF2 File Offset: 0x0007B1F2
		public int FirstColumn
		{
			get
			{
				return this._firstColumn;
			}
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x060026F8 RID: 9976 RVA: 0x0007CFFA File Offset: 0x0007B1FA
		public int FirstRow
		{
			get
			{
				return this._firstRow;
			}
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x060026F9 RID: 9977 RVA: 0x0007D002 File Offset: 0x0007B202
		public int LastColumn
		{
			get
			{
				return this._lastColumn;
			}
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x060026FA RID: 9978 RVA: 0x0007D00A File Offset: 0x0007B20A
		public int LastRow
		{
			get
			{
				return this._lastRow;
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x060026FB RID: 9979 RVA: 0x0007D012 File Offset: 0x0007B212
		public int FirstSheetIndex
		{
			get
			{
				return this._firstSheet;
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x060026FC RID: 9980 RVA: 0x0007D01A File Offset: 0x0007B21A
		public int LastSheetIndex
		{
			get
			{
				return this._lastSheet;
			}
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x0007D022 File Offset: 0x0007B222
		public ValueEval GetValue(int row, int col)
		{
			return this.GetRelativeValue(row, col);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x0007D02C File Offset: 0x0007B22C
		public ValueEval GetValue(int sheetIndex, int row, int col)
		{
			return this.GetRelativeValue(sheetIndex, row, col);
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x0007D037 File Offset: 0x0007B237
		public bool Contains(int row, int col)
		{
			return this._firstRow <= row && this._lastRow >= row && this._firstColumn <= col && this._lastColumn >= col;
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x0007D062 File Offset: 0x0007B262
		public bool ContainsRow(int row)
		{
			return this._firstRow <= row && this._lastRow >= row;
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x0007D07B File Offset: 0x0007B27B
		public bool ContainsColumn(int col)
		{
			return this._firstColumn <= col && this._lastColumn >= col;
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06002702 RID: 9986 RVA: 0x0007D094 File Offset: 0x0007B294
		public bool IsColumn
		{
			get
			{
				return this._firstColumn == this._lastColumn;
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06002703 RID: 9987 RVA: 0x0007D0A4 File Offset: 0x0007B2A4
		public bool IsRow
		{
			get
			{
				return this._firstRow == this._lastRow;
			}
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x0007D0B4 File Offset: 0x0007B2B4
		public ValueEval GetAbsoluteValue(int row, int col)
		{
			int num = row - this._firstRow;
			int num2 = col - this._firstColumn;
			if (num < 0 || num >= this._nRows)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified row index (",
					row,
					") is outside the allowed range (",
					this._firstRow,
					"..",
					this._lastRow,
					")"
				}));
			}
			if (num2 < 0 || num2 >= this._nColumns)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Specified column index (",
					col,
					") is outside the allowed range (",
					this._firstColumn,
					"..",
					col,
					")"
				}));
			}
			return this.GetRelativeValue(num, num2);
		}

		// Token: 0x06002705 RID: 9989
		public abstract ValueEval GetRelativeValue(int relativeRowIndex, int relativeColumnIndex);

		// Token: 0x06002706 RID: 9990
		public abstract ValueEval GetRelativeValue(int sheetIndex, int relativeRowIndex, int relativeColumnIndex);

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06002707 RID: 9991 RVA: 0x0007D1A0 File Offset: 0x0007B3A0
		public int Width
		{
			get
			{
				return this._lastColumn - this._firstColumn + 1;
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06002708 RID: 9992 RVA: 0x0007D1B1 File Offset: 0x0007B3B1
		public int Height
		{
			get
			{
				return this._lastRow - this._firstRow + 1;
			}
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x0007D1C2 File Offset: 0x0007B3C2
		public virtual bool IsSubTotal(int rowIndex, int columnIndex)
		{
			return false;
		}

		// Token: 0x0600270A RID: 9994
		public abstract TwoDEval GetRow(int rowIndex);

		// Token: 0x0600270B RID: 9995
		public abstract TwoDEval GetColumn(int columnIndex);

		// Token: 0x0600270C RID: 9996
		public abstract AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx);

		// Token: 0x040012D2 RID: 4818
		private int _firstSheet;

		// Token: 0x040012D3 RID: 4819
		private int _firstColumn;

		// Token: 0x040012D4 RID: 4820
		private int _firstRow;

		// Token: 0x040012D5 RID: 4821
		private int _lastSheet;

		// Token: 0x040012D6 RID: 4822
		private int _lastColumn;

		// Token: 0x040012D7 RID: 4823
		private int _lastRow;

		// Token: 0x040012D8 RID: 4824
		private int _nColumns;

		// Token: 0x040012D9 RID: 4825
		private int _nRows;
	}
}
