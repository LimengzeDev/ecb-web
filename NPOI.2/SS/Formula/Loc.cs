using System;

namespace NPOI.SS.Formula
{
	// Token: 0x02000379 RID: 889
	public class Loc
	{
		// Token: 0x060020E1 RID: 8417 RVA: 0x0005F520 File Offset: 0x0005D720
		public Loc(int bookIndex, int sheetIndex, int rowIndex, int columnIndex)
		{
			this._bookSheetColumn = Loc.ToBookSheetColumn(bookIndex, sheetIndex, columnIndex);
			this._rowIndex = rowIndex;
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x0005F53E File Offset: 0x0005D73E
		public static int ToBookSheetColumn(int bookIndex, int sheetIndex, int columnIndex)
		{
			return ((bookIndex & 255) << 24) + ((sheetIndex & 255) << 16) + (columnIndex & 65535);
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x0005F55D File Offset: 0x0005D75D
		public Loc(int bookSheetColumn, int rowIndex)
		{
			this._bookSheetColumn = bookSheetColumn;
			this._rowIndex = rowIndex;
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x0005F573 File Offset: 0x0005D773
		public override int GetHashCode()
		{
			return this._bookSheetColumn + 17 * this._rowIndex;
		}

		// Token: 0x060020E5 RID: 8421 RVA: 0x0005F588 File Offset: 0x0005D788
		public override bool Equals(object obj)
		{
			Loc loc = (Loc)obj;
			return this._bookSheetColumn == loc._bookSheetColumn && this._rowIndex == loc._rowIndex;
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x060020E6 RID: 8422 RVA: 0x0005F5BA File Offset: 0x0005D7BA
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x0005F5C2 File Offset: 0x0005D7C2
		public int ColumnIndex
		{
			get
			{
				return this._bookSheetColumn & 65535;
			}
		}

		// Token: 0x04000FB7 RID: 4023
		private int _bookSheetColumn;

		// Token: 0x04000FB8 RID: 4024
		private int _rowIndex;
	}
}
