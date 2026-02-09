using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020002A2 RID: 674
	public abstract class RefEvalBase : RefEval, ValueEval
	{
		// Token: 0x0600181A RID: 6170 RVA: 0x000437AF File Offset: 0x000419AF
		protected RefEvalBase(int rowIndex, int columnIndex)
		{
			this._rowIndex = rowIndex;
			this._columnIndex = columnIndex;
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x0600181B RID: 6171 RVA: 0x000437C5 File Offset: 0x000419C5
		public int Row
		{
			get
			{
				return this._rowIndex;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x0600181C RID: 6172 RVA: 0x000437CD File Offset: 0x000419CD
		public int Column
		{
			get
			{
				return this._columnIndex;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x0600181D RID: 6173
		public abstract ValueEval InnerValueEval { get; }

		// Token: 0x0600181E RID: 6174
		public abstract AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx);

		// Token: 0x04000B7A RID: 2938
		private int _rowIndex;

		// Token: 0x04000B7B RID: 2939
		private int _columnIndex;
	}
}
