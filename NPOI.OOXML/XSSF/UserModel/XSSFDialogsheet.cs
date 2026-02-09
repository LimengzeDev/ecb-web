using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000058 RID: 88
	public class XSSFDialogsheet : XSSFSheet, ISheet
	{
		// Token: 0x06000534 RID: 1332 RVA: 0x00016429 File Offset: 0x00014629
		public XSSFDialogsheet(XSSFSheet sheet) : base(sheet.GetPackagePart(), sheet.GetPackageRelationship())
		{
			this.dialogsheet = new CT_Dialogsheet();
			this.worksheet = new CT_Worksheet();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00016453 File Offset: 0x00014653
		public override IRow CreateRow(int rowNum)
		{
			return null;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00016456 File Offset: 0x00014656
		protected CT_HeaderFooter GetSheetTypeHeaderFooter()
		{
			if (this.dialogsheet.headerFooter == null)
			{
				this.dialogsheet.headerFooter = new CT_HeaderFooter();
			}
			return this.dialogsheet.headerFooter;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00016480 File Offset: 0x00014680
		protected CT_SheetPr GetSheetTypeSheetPr()
		{
			if (this.dialogsheet.sheetPr == null)
			{
				this.dialogsheet.sheetPr = new CT_SheetPr();
			}
			return this.dialogsheet.sheetPr;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x000164AA File Offset: 0x000146AA
		protected CT_PageBreak GetSheetTypeColumnBreaks()
		{
			return null;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x000164AD File Offset: 0x000146AD
		protected CT_SheetFormatPr GetSheetTypeSheetFormatPr()
		{
			if (this.dialogsheet.sheetFormatPr == null)
			{
				this.dialogsheet.sheetFormatPr = new CT_SheetFormatPr();
			}
			return this.dialogsheet.sheetFormatPr;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x000164D7 File Offset: 0x000146D7
		protected CT_PageMargins GetSheetTypePageMargins()
		{
			if (this.dialogsheet.pageMargins == null)
			{
				this.dialogsheet.pageMargins = new CT_PageMargins();
			}
			return this.dialogsheet.pageMargins;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00016501 File Offset: 0x00014701
		protected CT_PageBreak GetSheetTypeRowBreaks()
		{
			return null;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00016504 File Offset: 0x00014704
		protected CT_SheetViews GetSheetTypeSheetViews()
		{
			if (this.dialogsheet.sheetViews == null)
			{
				this.dialogsheet.sheetViews = new CT_SheetViews();
				this.dialogsheet.sheetViews.AddNewSheetView();
			}
			return this.dialogsheet.sheetViews;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001653F File Offset: 0x0001473F
		protected CT_PrintOptions GetSheetTypePrintOptions()
		{
			if (this.dialogsheet.printOptions == null)
			{
				this.dialogsheet.printOptions = new CT_PrintOptions();
			}
			return this.dialogsheet.printOptions;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00016569 File Offset: 0x00014769
		protected CT_SheetProtection GetSheetTypeProtection()
		{
			if (this.dialogsheet.sheetProtection == null)
			{
				this.dialogsheet.sheetProtection = new CT_SheetProtection();
			}
			return this.dialogsheet.sheetProtection;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00016593 File Offset: 0x00014793
		public bool GetDialog()
		{
			return true;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00016596 File Offset: 0x00014796
		IRow ISheet.CreateRow(int rownum)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001659D File Offset: 0x0001479D
		void ISheet.RemoveRow(IRow row)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000165A4 File Offset: 0x000147A4
		IRow ISheet.GetRow(int rownum)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x000165AB File Offset: 0x000147AB
		int ISheet.PhysicalNumberOfRows
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x000165B2 File Offset: 0x000147B2
		int ISheet.FirstRowNum
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x000165B9 File Offset: 0x000147B9
		int ISheet.LastRowNum
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x000165C0 File Offset: 0x000147C0
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x000165C7 File Offset: 0x000147C7
		bool ISheet.ForceFormulaRecalculation
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000165CE File Offset: 0x000147CE
		void ISheet.SetColumnHidden(int columnIndex, bool hidden)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x000165D5 File Offset: 0x000147D5
		bool ISheet.IsColumnHidden(int columnIndex)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x000165DC File Offset: 0x000147DC
		void ISheet.SetColumnWidth(int columnIndex, int width)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x000165E3 File Offset: 0x000147E3
		int ISheet.GetColumnWidth(int columnIndex)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x000165EA File Offset: 0x000147EA
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x000165F1 File Offset: 0x000147F1
		int ISheet.DefaultColumnWidth
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x000165F8 File Offset: 0x000147F8
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x000165FF File Offset: 0x000147FF
		short ISheet.DefaultRowHeight
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00016606 File Offset: 0x00014806
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x0001660D File Offset: 0x0001480D
		float ISheet.DefaultRowHeightInPoints
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00016614 File Offset: 0x00014814
		ICellStyle ISheet.GetColumnStyle(int column)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0001661B File Offset: 0x0001481B
		int ISheet.AddMergedRegion(CellRangeAddress region)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00016622 File Offset: 0x00014822
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x00016629 File Offset: 0x00014829
		bool ISheet.HorizontallyCenter
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x00016630 File Offset: 0x00014830
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x00016637 File Offset: 0x00014837
		bool ISheet.VerticallyCenter
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001663E File Offset: 0x0001483E
		void ISheet.RemoveMergedRegion(int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00016645 File Offset: 0x00014845
		int ISheet.NumMergedRegions
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0001664C File Offset: 0x0001484C
		CellRangeAddress ISheet.GetMergedRegion(int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00016653 File Offset: 0x00014853
		IEnumerator ISheet.GetRowEnumerator()
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0001665A File Offset: 0x0001485A
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x00016661 File Offset: 0x00014861
		bool ISheet.DisplayZeros
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x00016668 File Offset: 0x00014868
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x0001666F File Offset: 0x0001486F
		bool ISheet.Autobreaks
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00016676 File Offset: 0x00014876
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x0001667D File Offset: 0x0001487D
		bool ISheet.DisplayGuts
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00016684 File Offset: 0x00014884
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x0001668B File Offset: 0x0001488B
		bool ISheet.FitToPage
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x00016692 File Offset: 0x00014892
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x00016699 File Offset: 0x00014899
		bool ISheet.RowSumsBelow
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x000166A0 File Offset: 0x000148A0
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x000166A7 File Offset: 0x000148A7
		bool ISheet.RowSumsRight
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x000166AE File Offset: 0x000148AE
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x000166B5 File Offset: 0x000148B5
		bool ISheet.IsPrintGridlines
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x000166BC File Offset: 0x000148BC
		IPrintSetup ISheet.PrintSetup
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x000166C3 File Offset: 0x000148C3
		IHeader ISheet.Header
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x000166CA File Offset: 0x000148CA
		IFooter ISheet.Footer
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x000166D1 File Offset: 0x000148D1
		double ISheet.GetMargin(MarginType margin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x000166D8 File Offset: 0x000148D8
		void ISheet.SetMargin(MarginType margin, double size)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x000166DF File Offset: 0x000148DF
		bool ISheet.Protect
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000166E6 File Offset: 0x000148E6
		void ISheet.ProtectSheet(string password)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x000166ED File Offset: 0x000148ED
		bool ISheet.ScenarioProtect
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x000166F4 File Offset: 0x000148F4
		// (set) Token: 0x06000573 RID: 1395 RVA: 0x000166FB File Offset: 0x000148FB
		short ISheet.TabColorIndex
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00016702 File Offset: 0x00014902
		IDrawing ISheet.DrawingPatriarch
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00016709 File Offset: 0x00014909
		void ISheet.SetZoom(int numerator, int denominator)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00016710 File Offset: 0x00014910
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x00016717 File Offset: 0x00014917
		short ISheet.TopRow
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x0001671E File Offset: 0x0001491E
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x00016725 File Offset: 0x00014925
		short ISheet.LeftCol
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001672C File Offset: 0x0001492C
		void ISheet.ShowInPane(short toprow, short leftcol)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00016733 File Offset: 0x00014933
		void ISheet.ShiftRows(int startRow, int endRow, int n)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001673A File Offset: 0x0001493A
		void ISheet.ShiftRows(int startRow, int endRow, int n, bool copyRowHeight, bool resetOriginalRowHeight)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00016741 File Offset: 0x00014941
		void ISheet.CreateFreezePane(int colSplit, int rowSplit, int leftmostColumn, int topRow)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00016748 File Offset: 0x00014948
		void ISheet.CreateFreezePane(int colSplit, int rowSplit)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001674F File Offset: 0x0001494F
		void ISheet.CreateSplitPane(int xSplitPos, int ySplitPos, int leftmostColumn, int topRow, PanePosition activePane)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00016756 File Offset: 0x00014956
		PaneInformation ISheet.PaneInformation
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0001675D File Offset: 0x0001495D
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x00016764 File Offset: 0x00014964
		bool ISheet.DisplayGridlines
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001676B File Offset: 0x0001496B
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x00016772 File Offset: 0x00014972
		bool ISheet.DisplayFormulas
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x00016779 File Offset: 0x00014979
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x00016780 File Offset: 0x00014980
		bool ISheet.DisplayRowColHeadings
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00016787 File Offset: 0x00014987
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0001678E File Offset: 0x0001498E
		bool ISheet.IsActive
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00016795 File Offset: 0x00014995
		bool ISheet.IsRowBroken(int row)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0001679C File Offset: 0x0001499C
		void ISheet.RemoveRowBreak(int row)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x000167A3 File Offset: 0x000149A3
		int[] ISheet.RowBreaks
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x000167AA File Offset: 0x000149AA
		int[] ISheet.ColumnBreaks
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x000167B1 File Offset: 0x000149B1
		void ISheet.SetActiveCell(int row, int column)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x000167B8 File Offset: 0x000149B8
		void ISheet.SetActiveCellRange(int firstRow, int lastRow, int firstColumn, int lastColumn)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x000167BF File Offset: 0x000149BF
		void ISheet.SetActiveCellRange(List<CellRangeAddress8Bit> cellranges, int activeRange, int activeRow, int activeColumn)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x000167C6 File Offset: 0x000149C6
		void ISheet.SetColumnBreak(int column)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x000167CD File Offset: 0x000149CD
		void ISheet.SetRowBreak(int row)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000167D4 File Offset: 0x000149D4
		bool ISheet.IsColumnBroken(int column)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x000167DB File Offset: 0x000149DB
		void ISheet.RemoveColumnBreak(int column)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x000167E2 File Offset: 0x000149E2
		void ISheet.SetColumnGroupCollapsed(int columnNumber, bool collapsed)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x000167E9 File Offset: 0x000149E9
		void ISheet.GroupColumn(int fromColumn, int toColumn)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x000167F0 File Offset: 0x000149F0
		void ISheet.UngroupColumn(int fromColumn, int toColumn)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x000167F7 File Offset: 0x000149F7
		void ISheet.GroupRow(int fromRow, int toRow)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x000167FE File Offset: 0x000149FE
		void ISheet.UngroupRow(int fromRow, int toRow)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00016805 File Offset: 0x00014A05
		void ISheet.SetRowGroupCollapsed(int row, bool collapse)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001680C File Offset: 0x00014A0C
		void ISheet.SetDefaultColumnStyle(int column, ICellStyle style)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00016813 File Offset: 0x00014A13
		void ISheet.AutoSizeColumn(int column)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001681A File Offset: 0x00014A1A
		void ISheet.AutoSizeColumn(int column, bool useMergedCells)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00016821 File Offset: 0x00014A21
		IComment ISheet.GetCellComment(int row, int column)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00016828 File Offset: 0x00014A28
		IDrawing ISheet.CreateDrawingPatriarch()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001682F File Offset: 0x00014A2F
		IWorkbook ISheet.Workbook
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00016836 File Offset: 0x00014A36
		string ISheet.SheetName
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001683D File Offset: 0x00014A3D
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x00016844 File Offset: 0x00014A44
		bool ISheet.IsSelected
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001684B File Offset: 0x00014A4B
		void ISheet.SetActive(bool sel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00016852 File Offset: 0x00014A52
		ICellRange<ICell> ISheet.SetArrayFormula(string formula, CellRangeAddress range)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00016859 File Offset: 0x00014A59
		ICellRange<ICell> ISheet.RemoveArrayFormula(ICell cell)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00016860 File Offset: 0x00014A60
		bool ISheet.IsMergedRegion(CellRangeAddress mergedRegion)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00016867 File Offset: 0x00014A67
		IDataValidationHelper ISheet.GetDataValidationHelper()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001686E File Offset: 0x00014A6E
		void ISheet.AddValidationData(IDataValidation dataValidation)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00016875 File Offset: 0x00014A75
		IAutoFilter ISheet.SetAutoFilter(CellRangeAddress range)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0001687C File Offset: 0x00014A7C
		ISheetConditionalFormatting ISheet.SheetConditionalFormatting
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00016883 File Offset: 0x00014A83
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0001688A File Offset: 0x00014A8A
		private new bool IsRightToLeft
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0400014D RID: 333
		protected CT_Dialogsheet dialogsheet;
	}
}
