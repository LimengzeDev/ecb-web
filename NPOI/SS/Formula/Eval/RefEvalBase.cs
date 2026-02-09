using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003EC RID: 1004
	public abstract class RefEvalBase : RefEval, ValueEval, ISheetRange
	{
		// Token: 0x06002762 RID: 10082 RVA: 0x0007F2B7 File Offset: 0x0007D4B7
		protected RefEvalBase(ISheetRange sheetRange, int rowIndex, int columnIndex)
		{
			if (sheetRange == null)
			{
				throw new ArgumentException("sheetRange must not be null");
			}
			this._firstSheetIndex = sheetRange.FirstSheetIndex;
			this._lastSheetIndex = sheetRange.LastSheetIndex;
			this._rowIndex = rowIndex;
			this._columnIndex = columnIndex;
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x0007F2F3 File Offset: 0x0007D4F3
		protected RefEvalBase(int firstSheetIndex, int lastSheetIndex, int rowIndex, int columnIndex)
		{
			this._firstSheetIndex = firstSheetIndex;
			this._lastSheetIndex = lastSheetIndex;
			this._rowIndex = rowIndex;
			this._columnIndex = columnIndex;
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x0007F318 File Offset: 0x0007D518
		protected RefEvalBase(int onlySheetIndex, int rowIndex, int columnIndex) : this(onlySheetIndex, onlySheetIndex, rowIndex, columnIndex)
		{
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06002765 RID: 10085 RVA: 0x0007F324 File Offset: 0x0007D524
		public int NumberOfSheets
		{
			get
			{
				return this._lastSheetIndex - this._firstSheetIndex + 1;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06002766 RID: 10086 RVA: 0x0007F335 File Offset: 0x0007D535
		public int FirstSheetIndex
		{
			get
			{
				return this._firstSheetIndex;
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06002767 RID: 10087 RVA: 0x0007F33D File Offset: 0x0007D53D
		public int LastSheetIndex
		{
			get
			{
				return this._lastSheetIndex;
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06002768 RID: 10088 RVA: 0x0007F345 File Offset: 0x0007D545
		public int Row
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06002769 RID: 10089 RVA: 0x0007F34D File Offset: 0x0007D54D
		public int Column
		{
			get
			{
				return this._columnIndex;
			}
		}

		// Token: 0x0600276A RID: 10090
		public abstract ValueEval GetInnerValueEval(int sheetIndex);

		// Token: 0x0600276B RID: 10091
		public abstract AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx);

		// Token: 0x04001300 RID: 4864
		private int _firstSheetIndex;

		// Token: 0x04001301 RID: 4865
		private int _lastSheetIndex;

		// Token: 0x04001302 RID: 4866
		private int _rowIndex;

		// Token: 0x04001303 RID: 4867
		private int _columnIndex;
	}
}
