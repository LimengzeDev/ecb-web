using System;
using System.Collections;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200015D RID: 349
	public interface Row
	{
		// Token: 0x06000D1C RID: 3356
		Cell CreateCell(int column);

		// Token: 0x06000D1D RID: 3357
		Cell CreateCell(int column, CellType type);

		// Token: 0x06000D1E RID: 3358
		void RemoveCell(Cell cell);

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000D1F RID: 3359
		// (set) Token: 0x06000D20 RID: 3360
		int RowNum { get; set; }

		// Token: 0x06000D21 RID: 3361
		Cell GetCell(int cellnum);

		// Token: 0x06000D22 RID: 3362
		Cell GetCell(int cellnum, MissingCellPolicy policy);

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000D23 RID: 3363
		int FirstCellNum { get; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000D24 RID: 3364
		int LastCellNum { get; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000D25 RID: 3365
		int PhysicalNumberOfCells { get; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000D26 RID: 3366
		// (set) Token: 0x06000D27 RID: 3367
		bool ZeroHeight { get; set; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000D28 RID: 3368
		// (set) Token: 0x06000D29 RID: 3369
		short Height { get; set; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000D2A RID: 3370
		// (set) Token: 0x06000D2B RID: 3371
		float HeightInPoints { get; set; }

		// Token: 0x06000D2C RID: 3372
		IEnumerator GetCellEnumerator();

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000D2D RID: 3373
		Sheet Sheet { get; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000D2E RID: 3374
		// (set) Token: 0x06000D2F RID: 3375
		CellStyle RowStyle { get; set; }

		// Token: 0x06000D30 RID: 3376
		void MoveCell(Cell cell, int idx);
	}
}
