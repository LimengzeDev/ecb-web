using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x0200012B RID: 299
	public abstract class AreaEvalBase : AreaEval, ValueEval
	{
		// Token: 0x06000A6E RID: 2670 RVA: 0x00018530 File Offset: 0x00016730
		protected AreaEvalBase(int firstRow, int firstColumn, int lastRow, int lastColumn)
		{
			this._firstColumn = firstColumn;
			this._firstRow = firstRow;
			this._lastColumn = lastColumn;
			this._lastRow = lastRow;
			this._nColumns = this._lastColumn - this._firstColumn + 1;
			this._nRows = this._lastRow - this._firstRow + 1;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0001858C File Offset: 0x0001678C
		protected AreaEvalBase(AreaI ptg)
		{
			this._firstRow = ptg.FirstRow;
			this._firstColumn = ptg.FirstColumn;
			this._lastRow = ptg.LastRow;
			this._lastColumn = ptg.LastColumn;
			this._nColumns = this._lastColumn - this._firstColumn + 1;
			this._nRows = this._lastRow - this._firstRow + 1;
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x000185F9 File Offset: 0x000167F9
		public int FirstColumn
		{
			get
			{
				return this._firstColumn;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x00018601 File Offset: 0x00016801
		public int FirstRow
		{
			get
			{
				return this._firstRow;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00018609 File Offset: 0x00016809
		public int LastColumn
		{
			get
			{
				return this._lastColumn;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00018611 File Offset: 0x00016811
		public int LastRow
		{
			get
			{
				return this._lastRow;
			}
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0001861C File Offset: 0x0001681C
		public ValueEval GetValueAt(int row, int col)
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

		// Token: 0x06000A75 RID: 2677 RVA: 0x00018708 File Offset: 0x00016908
		public bool Contains(int row, int col)
		{
			return this._firstRow <= row && this._lastRow >= row && this._firstColumn <= col && this._lastColumn >= col;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00018733 File Offset: 0x00016933
		public bool ContainsRow(int row)
		{
			return this._firstRow <= row && this._lastRow >= row;
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0001874C File Offset: 0x0001694C
		public bool ContainsColumn(int col)
		{
			return this._firstColumn <= col && this._lastColumn >= col;
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x00018765 File Offset: 0x00016965
		public bool IsColumn
		{
			get
			{
				return this._firstColumn == this._lastColumn;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00018775 File Offset: 0x00016975
		public bool IsRow
		{
			get
			{
				return this._firstRow == this._lastRow;
			}
		}

		// Token: 0x06000A7A RID: 2682
		public abstract ValueEval GetRelativeValue(int relativeRowIndex, int relativeColumnIndex);

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00018785 File Offset: 0x00016985
		public int Width
		{
			get
			{
				return this._lastColumn - this._firstColumn + 1;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000A7C RID: 2684 RVA: 0x00018796 File Offset: 0x00016996
		public int Height
		{
			get
			{
				return this._lastRow - this._firstRow + 1;
			}
		}

		// Token: 0x06000A7D RID: 2685
		public abstract AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx);

		// Token: 0x04000412 RID: 1042
		private int _firstColumn;

		// Token: 0x04000413 RID: 1043
		private int _firstRow;

		// Token: 0x04000414 RID: 1044
		private int _lastColumn;

		// Token: 0x04000415 RID: 1045
		private int _lastRow;

		// Token: 0x04000416 RID: 1046
		private int _nColumns;

		// Token: 0x04000417 RID: 1047
		private int _nRows;
	}
}
