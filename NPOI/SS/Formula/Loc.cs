using System;
using NPOI.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x020004D0 RID: 1232
	public class Loc
	{
		// Token: 0x06002AE4 RID: 10980 RVA: 0x0008B306 File Offset: 0x00089506
		public Loc(int bookIndex, int sheetIndex, int rowIndex, int columnIndex)
		{
			this._bookSheetColumn = Loc.ToBookSheetColumn(bookIndex, sheetIndex, columnIndex);
			this._rowIndex = rowIndex;
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x0008B324 File Offset: 0x00089524
		public static long ToBookSheetColumn(int bookIndex, int sheetIndex, int columnIndex)
		{
			return (((long)bookIndex & 65535L) << 48) + (((long)sheetIndex & 65535L) << 32) + ((long)columnIndex & 65535L);
		}

		// Token: 0x06002AE6 RID: 10982 RVA: 0x0008B349 File Offset: 0x00089549
		public Loc(int bookSheetColumn, int rowIndex)
		{
			this._bookSheetColumn = (long)bookSheetColumn;
			this._rowIndex = rowIndex;
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x0008B360 File Offset: 0x00089560
		public override int GetHashCode()
		{
			return (int)(this._bookSheetColumn ^ Operator.UnsignedRightShift(this._bookSheetColumn, 32)) + 17 * this._rowIndex;
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x0008B384 File Offset: 0x00089584
		public override bool Equals(object obj)
		{
			Loc loc = (Loc)obj;
			return this._bookSheetColumn == loc._bookSheetColumn && this._rowIndex == loc._rowIndex;
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06002AE9 RID: 10985 RVA: 0x0008B3B6 File Offset: 0x000895B6
		public int RowIndex
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06002AEA RID: 10986 RVA: 0x0008B3BE File Offset: 0x000895BE
		public int ColumnIndex
		{
			get
			{
				return (int)(this._bookSheetColumn & 65535L);
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x06002AEB RID: 10987 RVA: 0x0008B3CE File Offset: 0x000895CE
		public int SheetIndex
		{
			get
			{
				return (int)(this._bookSheetColumn >> 32 & 65535L);
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06002AEC RID: 10988 RVA: 0x0008B3E1 File Offset: 0x000895E1
		public int BookIndex
		{
			get
			{
				return (int)(this._bookSheetColumn >> 48 & 65535L);
			}
		}

		// Token: 0x04001402 RID: 5122
		private long _bookSheetColumn;

		// Token: 0x04001403 RID: 5123
		private int _rowIndex;
	}
}
