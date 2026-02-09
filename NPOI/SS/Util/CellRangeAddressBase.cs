using System;

namespace NPOI.SS.Util
{
	// Token: 0x0200054F RID: 1359
	public abstract class CellRangeAddressBase
	{
		// Token: 0x06002D97 RID: 11671 RVA: 0x000914D1 File Offset: 0x0008F6D1
		protected CellRangeAddressBase(int firstRow, int lastRow, int firstCol, int lastCol)
		{
			this._firstRow = firstRow;
			this._lastRow = lastRow;
			this._firstCol = firstCol;
			this._lastCol = lastCol;
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x000914F6 File Offset: 0x0008F6F6
		public void Validate(SpreadsheetVersion ssVersion)
		{
			CellRangeAddressBase.ValidateRow(this._firstRow, ssVersion);
			CellRangeAddressBase.ValidateRow(this._lastRow, ssVersion);
			CellRangeAddressBase.ValidateColumn(this._firstCol, ssVersion);
			CellRangeAddressBase.ValidateColumn(this._lastCol, ssVersion);
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x00091528 File Offset: 0x0008F728
		private static void ValidateRow(int row, SpreadsheetVersion ssVersion)
		{
			int lastRowIndex = ssVersion.LastRowIndex;
			if (row > lastRowIndex)
			{
				throw new ArgumentException("Maximum row number is " + lastRowIndex);
			}
			if (row < 0)
			{
				throw new ArgumentException("Minumum row number is 0");
			}
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x00091568 File Offset: 0x0008F768
		private static void ValidateColumn(int column, SpreadsheetVersion ssVersion)
		{
			int lastColumnIndex = ssVersion.LastColumnIndex;
			if (column > lastColumnIndex)
			{
				throw new ArgumentException("Maximum column number is " + lastColumnIndex);
			}
			if (column < 0)
			{
				throw new ArgumentException("Minimum column number is 0");
			}
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x000915A5 File Offset: 0x0008F7A5
		public bool IsInRange(int rowInd, int colInd)
		{
			return this._firstRow <= rowInd && rowInd <= this._lastRow && this._firstCol <= colInd && colInd <= this._lastCol;
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06002D9C RID: 11676 RVA: 0x000915D0 File Offset: 0x0008F7D0
		public bool IsFullColumnRange
		{
			get
			{
				return (this._firstRow == 0 && this._lastRow == SpreadsheetVersion.EXCEL97.LastRowIndex) || (this._firstRow == -1 && this._lastRow == -1);
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06002D9D RID: 11677 RVA: 0x00091602 File Offset: 0x0008F802
		public bool IsFullRowRange
		{
			get
			{
				return (this._firstCol == 0 && this._lastCol == SpreadsheetVersion.EXCEL97.LastColumnIndex) || (this._firstCol == -1 && this._lastCol == -1);
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06002D9E RID: 11678 RVA: 0x00091634 File Offset: 0x0008F834
		// (set) Token: 0x06002D9F RID: 11679 RVA: 0x0009163C File Offset: 0x0008F83C
		public int FirstColumn
		{
			get
			{
				return this._firstCol;
			}
			set
			{
				this._firstCol = value;
			}
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06002DA0 RID: 11680 RVA: 0x00091645 File Offset: 0x0008F845
		// (set) Token: 0x06002DA1 RID: 11681 RVA: 0x0009164D File Offset: 0x0008F84D
		public int FirstRow
		{
			get
			{
				return this._firstRow;
			}
			set
			{
				this._firstRow = value;
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x06002DA2 RID: 11682 RVA: 0x00091656 File Offset: 0x0008F856
		// (set) Token: 0x06002DA3 RID: 11683 RVA: 0x0009165E File Offset: 0x0008F85E
		public int LastColumn
		{
			get
			{
				return this._lastCol;
			}
			set
			{
				this._lastCol = value;
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06002DA4 RID: 11684 RVA: 0x00091667 File Offset: 0x0008F867
		// (set) Token: 0x06002DA5 RID: 11685 RVA: 0x0009166F File Offset: 0x0008F86F
		public int LastRow
		{
			get
			{
				return this._lastRow;
			}
			set
			{
				this._lastRow = value;
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x06002DA6 RID: 11686 RVA: 0x00091678 File Offset: 0x0008F878
		public int NumberOfCells
		{
			get
			{
				return (this._lastRow - this._firstRow + 1) * (this._lastCol - this._firstCol + 1);
			}
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x0009169C File Offset: 0x0008F89C
		public override string ToString()
		{
			CellReference cellReference = new CellReference(this._firstRow, this._firstCol);
			CellReference cellReference2 = new CellReference(this._lastRow, this._lastCol);
			return string.Concat(new string[]
			{
				base.GetType().Name,
				" [",
				cellReference.FormatAsString(),
				":",
				cellReference2.FormatAsString(),
				"]"
			});
		}

		// Token: 0x040016EB RID: 5867
		private int _firstRow;

		// Token: 0x040016EC RID: 5868
		private int _firstCol;

		// Token: 0x040016ED RID: 5869
		private int _lastRow;

		// Token: 0x040016EE RID: 5870
		private int _lastCol;
	}
}
