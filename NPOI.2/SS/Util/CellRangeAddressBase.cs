using System;

namespace NPOI.SS.Util
{
	// Token: 0x020000EC RID: 236
	public abstract class CellRangeAddressBase
	{
		// Token: 0x06000817 RID: 2071 RVA: 0x00012A80 File Offset: 0x00010C80
		protected CellRangeAddressBase(int firstRow, int lastRow, int firstCol, int lastCol)
		{
			if (!CellRangeAddressBase.IsValid(firstRow, lastRow, firstCol, lastCol))
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"invalid cell range (",
					firstRow,
					", ",
					lastRow,
					", ",
					firstCol,
					", ",
					lastCol,
					")"
				}));
			}
			this._firstRow = firstRow;
			this._lastRow = lastRow;
			this._firstCol = firstCol;
			this._lastCol = lastCol;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00012B1D File Offset: 0x00010D1D
		private static bool IsValid(int firstRow, int lastRow, int firstColumn, int lastColumn)
		{
			return lastRow >= 0 && lastRow <= 65535 && firstRow >= 0 && firstRow <= 65535 && lastColumn >= 0 && lastColumn <= 255 && firstColumn >= 0 && firstColumn <= 255;
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x00012B58 File Offset: 0x00010D58
		public bool IsFullColumnRange
		{
			get
			{
				return this._firstRow == 0 && this._lastRow == 65535;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x00012B71 File Offset: 0x00010D71
		public bool IsFullRowRange
		{
			get
			{
				return this._firstCol == 0 && this._lastCol == 255;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x00012B8A File Offset: 0x00010D8A
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x00012B92 File Offset: 0x00010D92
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

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x00012B9B File Offset: 0x00010D9B
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x00012BA3 File Offset: 0x00010DA3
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

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x00012BAC File Offset: 0x00010DAC
		// (set) Token: 0x06000820 RID: 2080 RVA: 0x00012BB4 File Offset: 0x00010DB4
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

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x00012BBD File Offset: 0x00010DBD
		// (set) Token: 0x06000822 RID: 2082 RVA: 0x00012BC5 File Offset: 0x00010DC5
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

		// Token: 0x06000823 RID: 2083 RVA: 0x00012BD0 File Offset: 0x00010DD0
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				base.GetType().Name,
				" [",
				this._firstRow,
				", ",
				this._lastRow,
				", ",
				this._firstCol,
				", ",
				this._lastCol,
				"]"
			});
		}

		// Token: 0x04000351 RID: 849
		private const int LAST_ROW_INDEX = 65535;

		// Token: 0x04000352 RID: 850
		private const int LAST_COLUMN_INDEX = 255;

		// Token: 0x04000353 RID: 851
		private int _firstRow;

		// Token: 0x04000354 RID: 852
		private int _firstCol;

		// Token: 0x04000355 RID: 853
		private int _lastRow;

		// Token: 0x04000356 RID: 854
		private int _lastCol;
	}
}
