using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x02000111 RID: 273
	public interface AreaEval : ValueEval
	{
		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000972 RID: 2418
		int FirstRow { get; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000973 RID: 2419
		int LastRow { get; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000974 RID: 2420
		int FirstColumn { get; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000975 RID: 2421
		int LastColumn { get; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000976 RID: 2422
		bool IsRow { get; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000977 RID: 2423
		bool IsColumn { get; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000978 RID: 2424
		int Width { get; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000979 RID: 2425
		int Height { get; }

		// Token: 0x0600097A RID: 2426
		ValueEval GetValueAt(int row, int col);

		// Token: 0x0600097B RID: 2427
		bool Contains(int row, int col);

		// Token: 0x0600097C RID: 2428
		bool ContainsColumn(int col);

		// Token: 0x0600097D RID: 2429
		bool ContainsRow(int row);

		// Token: 0x0600097E RID: 2430
		ValueEval GetRelativeValue(int relativeRowIndex, int relativeColumnIndex);

		// Token: 0x0600097F RID: 2431
		AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx);
	}
}
