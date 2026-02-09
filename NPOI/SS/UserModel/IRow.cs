using System;
using System.Collections;
using System.Collections.Generic;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003B3 RID: 947
	public interface IRow : IEnumerable<ICell>, IEnumerable
	{
		// Token: 0x06002490 RID: 9360
		ICell CreateCell(int column);

		// Token: 0x06002491 RID: 9361
		ICell CreateCell(int column, CellType type);

		// Token: 0x06002492 RID: 9362
		void RemoveCell(ICell cell);

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06002493 RID: 9363
		// (set) Token: 0x06002494 RID: 9364
		int RowNum { get; set; }

		// Token: 0x06002495 RID: 9365
		ICell GetCell(int cellnum);

		// Token: 0x06002496 RID: 9366
		ICell GetCell(int cellnum, MissingCellPolicy policy);

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06002497 RID: 9367
		short FirstCellNum { get; }

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06002498 RID: 9368
		short LastCellNum { get; }

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06002499 RID: 9369
		int PhysicalNumberOfCells { get; }

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x0600249A RID: 9370
		// (set) Token: 0x0600249B RID: 9371
		bool ZeroHeight { get; set; }

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x0600249C RID: 9372
		// (set) Token: 0x0600249D RID: 9373
		short Height { get; set; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x0600249E RID: 9374
		// (set) Token: 0x0600249F RID: 9375
		float HeightInPoints { get; set; }

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060024A0 RID: 9376
		bool IsFormatted { get; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060024A1 RID: 9377
		ISheet Sheet { get; }

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060024A2 RID: 9378
		// (set) Token: 0x060024A3 RID: 9379
		ICellStyle RowStyle { get; set; }

		// Token: 0x060024A4 RID: 9380
		void MoveCell(ICell cell, int newColumn);

		// Token: 0x060024A5 RID: 9381
		IRow CopyRowTo(int targetIndex);

		// Token: 0x060024A6 RID: 9382
		ICell CopyCell(int sourceIndex, int targetIndex);

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x060024A7 RID: 9383
		List<ICell> Cells { get; }

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x060024A8 RID: 9384
		int OutlineLevel { get; }
	}
}
