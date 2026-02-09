using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x020000AD RID: 173
	public interface Sheet : IDisposable
	{
		// Token: 0x0600053E RID: 1342
		Row CreateRow(int rownum);

		// Token: 0x0600053F RID: 1343
		void RemoveRow(Row row);

		// Token: 0x06000540 RID: 1344
		Row GetRow(int rownum);

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000541 RID: 1345
		int PhysicalNumberOfRows { get; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000542 RID: 1346
		int FirstRowNum { get; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000543 RID: 1347
		int LastRowNum { get; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000544 RID: 1348
		// (set) Token: 0x06000545 RID: 1349
		bool ForceFormulaRecalculation { get; set; }

		// Token: 0x06000546 RID: 1350
		void SetColumnHidden(int columnIndex, bool hidden);

		// Token: 0x06000547 RID: 1351
		bool IsColumnHidden(int columnIndex);

		// Token: 0x06000548 RID: 1352
		void SetColumnWidth(int columnIndex, int width);

		// Token: 0x06000549 RID: 1353
		int GetColumnWidth(int columnIndex);

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600054A RID: 1354
		// (set) Token: 0x0600054B RID: 1355
		int DefaultColumnWidth { get; set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600054C RID: 1356
		// (set) Token: 0x0600054D RID: 1357
		short DefaultRowHeight { get; set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600054E RID: 1358
		// (set) Token: 0x0600054F RID: 1359
		float DefaultRowHeightInPoints { get; set; }

		// Token: 0x06000550 RID: 1360
		CellStyle GetColumnStyle(int column);

		// Token: 0x06000551 RID: 1361
		int AddMergedRegion(CellRangeAddress region);

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000552 RID: 1362
		// (set) Token: 0x06000553 RID: 1363
		bool HorizontallyCenter { get; set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000554 RID: 1364
		// (set) Token: 0x06000555 RID: 1365
		bool VerticallyCenter { get; set; }

		// Token: 0x06000556 RID: 1366
		void RemoveMergedRegion(int index);

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000557 RID: 1367
		int NumMergedRegions { get; }

		// Token: 0x06000558 RID: 1368
		CellRangeAddress GetMergedRegion(int index);

		// Token: 0x06000559 RID: 1369
		IEnumerator GetRowEnumerator();

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600055A RID: 1370
		// (set) Token: 0x0600055B RID: 1371
		bool DisplayZeros { get; set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600055C RID: 1372
		// (set) Token: 0x0600055D RID: 1373
		bool Autobreaks { get; set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600055E RID: 1374
		// (set) Token: 0x0600055F RID: 1375
		bool DisplayGuts { get; set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000560 RID: 1376
		// (set) Token: 0x06000561 RID: 1377
		bool FitToPage { get; set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000562 RID: 1378
		// (set) Token: 0x06000563 RID: 1379
		bool RowSumsBelow { get; set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000564 RID: 1380
		// (set) Token: 0x06000565 RID: 1381
		bool RowSumsRight { get; set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000566 RID: 1382
		// (set) Token: 0x06000567 RID: 1383
		bool IsPrintGridlines { get; set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000568 RID: 1384
		PrintSetup PrintSetup { get; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000569 RID: 1385
		Header Header { get; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600056A RID: 1386
		Footer Footer { get; }

		// Token: 0x0600056B RID: 1387
		double GetMargin(MarginType margin);

		// Token: 0x0600056C RID: 1388
		void SetMargin(MarginType margin, double size);

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600056D RID: 1389
		bool Protect { get; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600056E RID: 1390
		bool ScenarioProtect { get; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600056F RID: 1391
		// (set) Token: 0x06000570 RID: 1392
		short TabColorIndex { get; set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000571 RID: 1393
		Drawing DrawingPatriarch { get; }

		// Token: 0x06000572 RID: 1394
		void SetZoom(int numerator, int denominator);

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000573 RID: 1395
		// (set) Token: 0x06000574 RID: 1396
		short TopRow { get; set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000575 RID: 1397
		// (set) Token: 0x06000576 RID: 1398
		short LeftCol { get; set; }

		// Token: 0x06000577 RID: 1399
		void ShowInPane(short toprow, short leftcol);

		// Token: 0x06000578 RID: 1400
		void ShiftRows(int startRow, int endRow, int n);

		// Token: 0x06000579 RID: 1401
		void ShiftRows(int startRow, int endRow, int n, bool copyRowHeight, bool reSetOriginalRowHeight);

		// Token: 0x0600057A RID: 1402
		void CreateFreezePane(int colSplit, int rowSplit, int leftmostColumn, int topRow);

		// Token: 0x0600057B RID: 1403
		void CreateFreezePane(int colSplit, int rowSplit);

		// Token: 0x0600057C RID: 1404
		void CreateSplitPane(int xSplitPos, int ySplitPos, int leftmostColumn, int topRow, PanePosition activePane);

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600057D RID: 1405
		PaneInformation PaneInformation { get; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600057E RID: 1406
		// (set) Token: 0x0600057F RID: 1407
		bool DisplayGridlines { get; set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000580 RID: 1408
		// (set) Token: 0x06000581 RID: 1409
		bool DisplayFormulas { get; set; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000582 RID: 1410
		// (set) Token: 0x06000583 RID: 1411
		bool DisplayRowColHeadings { get; set; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000584 RID: 1412
		// (set) Token: 0x06000585 RID: 1413
		bool IsActive { get; set; }

		// Token: 0x06000586 RID: 1414
		bool IsRowBroken(int row);

		// Token: 0x06000587 RID: 1415
		void RemoveRowBreak(int row);

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000588 RID: 1416
		int[] RowBreaks { get; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000589 RID: 1417
		int[] ColumnBreaks { get; }

		// Token: 0x0600058A RID: 1418
		void SetActiveCell(int row, int column);

		// Token: 0x0600058B RID: 1419
		void SetActiveCellRange(int firstRow, int lastRow, int firstColumn, int lastColumn);

		// Token: 0x0600058C RID: 1420
		void SetActiveCellRange(List<CellRangeAddress8Bit> cellranges, int activeRange, int activeRow, int activeColumn);

		// Token: 0x0600058D RID: 1421
		void SetColumnBreak(int column);

		// Token: 0x0600058E RID: 1422
		void SetRowBreak(int row);

		// Token: 0x0600058F RID: 1423
		bool IsColumnBroken(int column);

		// Token: 0x06000590 RID: 1424
		void RemoveColumnBreak(int column);

		// Token: 0x06000591 RID: 1425
		void SetColumnGroupCollapsed(int columnNumber, bool collapsed);

		// Token: 0x06000592 RID: 1426
		void GroupColumn(int fromColumn, int toColumn);

		// Token: 0x06000593 RID: 1427
		void UngroupColumn(int fromColumn, int toColumn);

		// Token: 0x06000594 RID: 1428
		void GroupRow(int fromRow, int toRow);

		// Token: 0x06000595 RID: 1429
		void UngroupRow(int fromRow, int toRow);

		// Token: 0x06000596 RID: 1430
		void SetRowGroupCollapsed(int row, bool collapse);

		// Token: 0x06000597 RID: 1431
		void SetDefaultColumnStyle(int column, CellStyle style);

		// Token: 0x06000598 RID: 1432
		void AutoSizeColumn(int column);

		// Token: 0x06000599 RID: 1433
		void AutoSizeColumn(int column, bool useMergedCells);

		// Token: 0x0600059A RID: 1434
		Comment GetCellComment(int row, int column);

		// Token: 0x0600059B RID: 1435
		Drawing CreateDrawingPatriarch();

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600059C RID: 1436
		Workbook Workbook { get; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600059D RID: 1437
		string SheetName { get; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600059E RID: 1438
		// (set) Token: 0x0600059F RID: 1439
		bool IsSelected { get; set; }
	}
}
