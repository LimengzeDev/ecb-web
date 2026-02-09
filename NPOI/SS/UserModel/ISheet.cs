using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.SS.Util;

namespace NPOI.SS.UserModel
{
	// Token: 0x020003B6 RID: 950
	public interface ISheet
	{
		// Token: 0x060024F2 RID: 9458
		IRow CreateRow(int rownum);

		// Token: 0x060024F3 RID: 9459
		void RemoveRow(IRow row);

		// Token: 0x060024F4 RID: 9460
		IRow GetRow(int rownum);

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x060024F5 RID: 9461
		int PhysicalNumberOfRows { get; }

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x060024F6 RID: 9462
		int FirstRowNum { get; }

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x060024F7 RID: 9463
		int LastRowNum { get; }

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x060024F8 RID: 9464
		// (set) Token: 0x060024F9 RID: 9465
		bool ForceFormulaRecalculation { get; set; }

		// Token: 0x060024FA RID: 9466
		void SetColumnHidden(int columnIndex, bool hidden);

		// Token: 0x060024FB RID: 9467
		bool IsColumnHidden(int columnIndex);

		// Token: 0x060024FC RID: 9468
		IRow CopyRow(int sourceIndex, int targetIndex);

		// Token: 0x060024FD RID: 9469
		void SetColumnWidth(int columnIndex, int width);

		// Token: 0x060024FE RID: 9470
		int GetColumnWidth(int columnIndex);

		// Token: 0x060024FF RID: 9471
		float GetColumnWidthInPixels(int columnIndex);

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06002500 RID: 9472
		// (set) Token: 0x06002501 RID: 9473
		int DefaultColumnWidth { get; set; }

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06002502 RID: 9474
		// (set) Token: 0x06002503 RID: 9475
		short DefaultRowHeight { get; set; }

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06002504 RID: 9476
		// (set) Token: 0x06002505 RID: 9477
		float DefaultRowHeightInPoints { get; set; }

		// Token: 0x06002506 RID: 9478
		ICellStyle GetColumnStyle(int column);

		// Token: 0x06002507 RID: 9479
		int AddMergedRegion(CellRangeAddress region);

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06002508 RID: 9480
		// (set) Token: 0x06002509 RID: 9481
		bool HorizontallyCenter { get; set; }

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x0600250A RID: 9482
		// (set) Token: 0x0600250B RID: 9483
		bool VerticallyCenter { get; set; }

		// Token: 0x0600250C RID: 9484
		void RemoveMergedRegion(int index);

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x0600250D RID: 9485
		int NumMergedRegions { get; }

		// Token: 0x0600250E RID: 9486
		CellRangeAddress GetMergedRegion(int index);

		// Token: 0x0600250F RID: 9487
		IEnumerator GetRowEnumerator();

		// Token: 0x06002510 RID: 9488
		IEnumerator GetEnumerator();

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06002511 RID: 9489
		// (set) Token: 0x06002512 RID: 9490
		bool DisplayZeros { get; set; }

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06002513 RID: 9491
		// (set) Token: 0x06002514 RID: 9492
		bool Autobreaks { get; set; }

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06002515 RID: 9493
		// (set) Token: 0x06002516 RID: 9494
		bool DisplayGuts { get; set; }

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06002517 RID: 9495
		// (set) Token: 0x06002518 RID: 9496
		bool FitToPage { get; set; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06002519 RID: 9497
		// (set) Token: 0x0600251A RID: 9498
		bool RowSumsBelow { get; set; }

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x0600251B RID: 9499
		// (set) Token: 0x0600251C RID: 9500
		bool RowSumsRight { get; set; }

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x0600251D RID: 9501
		// (set) Token: 0x0600251E RID: 9502
		bool IsPrintGridlines { get; set; }

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x0600251F RID: 9503
		IPrintSetup PrintSetup { get; }

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06002520 RID: 9504
		IHeader Header { get; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06002521 RID: 9505
		IFooter Footer { get; }

		// Token: 0x06002522 RID: 9506
		double GetMargin(MarginType margin);

		// Token: 0x06002523 RID: 9507
		void SetMargin(MarginType margin, double size);

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06002524 RID: 9508
		bool Protect { get; }

		// Token: 0x06002525 RID: 9509
		void ProtectSheet(string password);

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06002526 RID: 9510
		bool ScenarioProtect { get; }

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06002527 RID: 9511
		// (set) Token: 0x06002528 RID: 9512
		short TabColorIndex { get; set; }

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06002529 RID: 9513
		IDrawing DrawingPatriarch { get; }

		// Token: 0x0600252A RID: 9514
		void SetZoom(int numerator, int denominator);

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x0600252B RID: 9515
		// (set) Token: 0x0600252C RID: 9516
		short TopRow { get; set; }

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x0600252D RID: 9517
		// (set) Token: 0x0600252E RID: 9518
		short LeftCol { get; set; }

		// Token: 0x0600252F RID: 9519
		void ShowInPane(int toprow, int leftcol);

		// Token: 0x06002530 RID: 9520
		void ShowInPane(short toprow, short leftcol);

		// Token: 0x06002531 RID: 9521
		void ShiftRows(int startRow, int endRow, int n);

		// Token: 0x06002532 RID: 9522
		void ShiftRows(int startRow, int endRow, int n, bool copyRowHeight, bool resetOriginalRowHeight);

		// Token: 0x06002533 RID: 9523
		void CreateFreezePane(int colSplit, int rowSplit, int leftmostColumn, int topRow);

		// Token: 0x06002534 RID: 9524
		void CreateFreezePane(int colSplit, int rowSplit);

		// Token: 0x06002535 RID: 9525
		void CreateSplitPane(int xSplitPos, int ySplitPos, int leftmostColumn, int topRow, PanePosition activePane);

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06002536 RID: 9526
		PaneInformation PaneInformation { get; }

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06002537 RID: 9527
		// (set) Token: 0x06002538 RID: 9528
		bool DisplayGridlines { get; set; }

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06002539 RID: 9529
		// (set) Token: 0x0600253A RID: 9530
		bool DisplayFormulas { get; set; }

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x0600253B RID: 9531
		// (set) Token: 0x0600253C RID: 9532
		bool DisplayRowColHeadings { get; set; }

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x0600253D RID: 9533
		// (set) Token: 0x0600253E RID: 9534
		bool IsActive { get; set; }

		// Token: 0x0600253F RID: 9535
		bool IsRowBroken(int row);

		// Token: 0x06002540 RID: 9536
		void RemoveRowBreak(int row);

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002541 RID: 9537
		int[] RowBreaks { get; }

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002542 RID: 9538
		int[] ColumnBreaks { get; }

		// Token: 0x06002543 RID: 9539
		void SetActiveCell(int row, int column);

		// Token: 0x06002544 RID: 9540
		void SetActiveCellRange(int firstRow, int lastRow, int firstColumn, int lastColumn);

		// Token: 0x06002545 RID: 9541
		void SetActiveCellRange(List<CellRangeAddress8Bit> cellranges, int activeRange, int activeRow, int activeColumn);

		// Token: 0x06002546 RID: 9542
		void SetColumnBreak(int column);

		// Token: 0x06002547 RID: 9543
		void SetRowBreak(int row);

		// Token: 0x06002548 RID: 9544
		bool IsColumnBroken(int column);

		// Token: 0x06002549 RID: 9545
		void RemoveColumnBreak(int column);

		// Token: 0x0600254A RID: 9546
		void SetColumnGroupCollapsed(int columnNumber, bool collapsed);

		// Token: 0x0600254B RID: 9547
		void GroupColumn(int fromColumn, int toColumn);

		// Token: 0x0600254C RID: 9548
		void UngroupColumn(int fromColumn, int toColumn);

		// Token: 0x0600254D RID: 9549
		void GroupRow(int fromRow, int toRow);

		// Token: 0x0600254E RID: 9550
		void UngroupRow(int fromRow, int toRow);

		// Token: 0x0600254F RID: 9551
		void SetRowGroupCollapsed(int row, bool collapse);

		// Token: 0x06002550 RID: 9552
		void SetDefaultColumnStyle(int column, ICellStyle style);

		// Token: 0x06002551 RID: 9553
		void AutoSizeColumn(int column);

		// Token: 0x06002552 RID: 9554
		void AutoSizeColumn(int column, bool useMergedCells);

		// Token: 0x06002553 RID: 9555
		IComment GetCellComment(int row, int column);

		// Token: 0x06002554 RID: 9556
		IDrawing CreateDrawingPatriarch();

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002555 RID: 9557
		IWorkbook Workbook { get; }

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002556 RID: 9558
		string SheetName { get; }

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002557 RID: 9559
		// (set) Token: 0x06002558 RID: 9560
		bool IsSelected { get; set; }

		// Token: 0x06002559 RID: 9561
		void SetActive(bool value);

		// Token: 0x0600255A RID: 9562
		ICellRange<ICell> SetArrayFormula(string formula, CellRangeAddress range);

		// Token: 0x0600255B RID: 9563
		ICellRange<ICell> RemoveArrayFormula(ICell cell);

		// Token: 0x0600255C RID: 9564
		bool IsMergedRegion(CellRangeAddress mergedRegion);

		// Token: 0x0600255D RID: 9565
		IDataValidationHelper GetDataValidationHelper();

		// Token: 0x0600255E RID: 9566
		List<IDataValidation> GetDataValidations();

		// Token: 0x0600255F RID: 9567
		void AddValidationData(IDataValidation dataValidation);

		// Token: 0x06002560 RID: 9568
		IAutoFilter SetAutoFilter(CellRangeAddress range);

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002561 RID: 9569
		ISheetConditionalFormatting SheetConditionalFormatting { get; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002562 RID: 9570
		// (set) Token: 0x06002563 RID: 9571
		bool IsRightToLeft { get; set; }

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002564 RID: 9572
		// (set) Token: 0x06002565 RID: 9573
		CellRangeAddress RepeatingRows { get; set; }

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002566 RID: 9574
		// (set) Token: 0x06002567 RID: 9575
		CellRangeAddress RepeatingColumns { get; set; }

		// Token: 0x06002568 RID: 9576
		ISheet CopySheet(string Name);

		// Token: 0x06002569 RID: 9577
		ISheet CopySheet(string Name, bool copyStyle);

		// Token: 0x0600256A RID: 9578
		int GetColumnOutlineLevel(int columnIndex);
	}
}
