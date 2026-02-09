using System;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004DB RID: 1243
	public class OffsetArea : AreaI
	{
		// Token: 0x06002B2F RID: 11055 RVA: 0x0008BA80 File Offset: 0x00089C80
		public OffsetArea(int baseRow, int baseColumn, int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx)
		{
			this._firstRow = baseRow + Math.Min(relFirstRowIx, relLastRowIx);
			this._lastRow = baseRow + Math.Max(relFirstRowIx, relLastRowIx);
			this._firstColumn = baseColumn + Math.Min(relFirstColIx, relLastColIx);
			this._lastColumn = baseColumn + Math.Max(relFirstColIx, relLastColIx);
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x06002B30 RID: 11056 RVA: 0x0008BAD5 File Offset: 0x00089CD5
		public int FirstColumn
		{
			get
			{
				return this._firstColumn;
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x06002B31 RID: 11057 RVA: 0x0008BADD File Offset: 0x00089CDD
		public int FirstRow
		{
			get
			{
				return this._firstRow;
			}
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06002B32 RID: 11058 RVA: 0x0008BAE5 File Offset: 0x00089CE5
		public int LastColumn
		{
			get
			{
				return this._lastColumn;
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06002B33 RID: 11059 RVA: 0x0008BAED File Offset: 0x00089CED
		public int LastRow
		{
			get
			{
				return this._lastRow;
			}
		}

		// Token: 0x0400141A RID: 5146
		private int _firstColumn;

		// Token: 0x0400141B RID: 5147
		private int _firstRow;

		// Token: 0x0400141C RID: 5148
		private int _lastColumn;

		// Token: 0x0400141D RID: 5149
		private int _lastRow;
	}
}
