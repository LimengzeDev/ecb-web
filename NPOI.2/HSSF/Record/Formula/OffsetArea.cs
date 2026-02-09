using System;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020002CC RID: 716
	public class OffsetArea : AreaI
	{
		// Token: 0x060019F8 RID: 6648 RVA: 0x00048E8C File Offset: 0x0004708C
		public OffsetArea(int baseRow, int baseColumn, int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx)
		{
			this._firstRow = baseRow + Math.Min(relFirstRowIx, relLastRowIx);
			this._lastRow = baseRow + Math.Max(relFirstRowIx, relLastRowIx);
			this._firstColumn = baseColumn + Math.Min(relFirstColIx, relLastColIx);
			this._lastColumn = baseColumn + Math.Max(relFirstColIx, relLastColIx);
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060019F9 RID: 6649 RVA: 0x00048EE1 File Offset: 0x000470E1
		public int FirstColumn
		{
			get
			{
				return this._firstColumn;
			}
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060019FA RID: 6650 RVA: 0x00048EE9 File Offset: 0x000470E9
		public int FirstRow
		{
			get
			{
				return this._firstRow;
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x00048EF1 File Offset: 0x000470F1
		public int LastColumn
		{
			get
			{
				return this._lastColumn;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x00048EF9 File Offset: 0x000470F9
		public int LastRow
		{
			get
			{
				return this._lastRow;
			}
		}

		// Token: 0x04000C43 RID: 3139
		private int _firstColumn;

		// Token: 0x04000C44 RID: 3140
		private int _firstRow;

		// Token: 0x04000C45 RID: 3141
		private int _lastColumn;

		// Token: 0x04000C46 RID: 3142
		private int _lastRow;
	}
}
