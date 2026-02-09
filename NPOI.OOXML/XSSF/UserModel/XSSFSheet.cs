using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using NPOI.HSSF.Record;
using NPOI.OpenXml4Net.Exceptions;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.Collections;
using NPOI.XSSF.Model;
using NPOI.XSSF.UserModel.Helpers;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000048 RID: 72
	public class XSSFSheet : POIXMLDocumentPart, ISheet
	{
		// Token: 0x06000363 RID: 867 RVA: 0x0000FA50 File Offset: 0x0000DC50
		public XSSFSheet()
		{
			this.dataValidationHelper = new XSSFDataValidationHelper(this);
			this.OnDocumentCreate();
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000FA6A File Offset: 0x0000DC6A
		internal XSSFSheet(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			this.dataValidationHelper = new XSSFDataValidationHelper(this);
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000365 RID: 869 RVA: 0x0000FA80 File Offset: 0x0000DC80
		public IWorkbook Workbook
		{
			get
			{
				return (XSSFWorkbook)base.GetParent();
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000FA90 File Offset: 0x0000DC90
		internal override void OnDocumentRead()
		{
			try
			{
				this.Read(base.GetPackagePart().GetInputStream());
			}
			catch (IOException ex)
			{
				throw new POIXMLException(ex);
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000FAC8 File Offset: 0x0000DCC8
		internal virtual void Read(Stream is1)
		{
			try
			{
				XmlDocument xmldoc = POIXMLDocumentPart.ConvertStreamToXml(is1);
				this.worksheet = WorksheetDocument.Parse(xmldoc, POIXMLDocumentPart.NamespaceManager).GetWorksheet();
			}
			catch (XmlException ex)
			{
				throw new POIXMLException(ex);
			}
			this.InitRows(this.worksheet);
			this.columnHelper = new ColumnHelper(this.worksheet);
			foreach (POIXMLDocumentPart poixmldocumentPart in base.GetRelations())
			{
				if (poixmldocumentPart is CommentsTable)
				{
					this.sheetComments = (CommentsTable)poixmldocumentPart;
				}
				if (poixmldocumentPart is XSSFTable)
				{
					this.tables[poixmldocumentPart.GetPackageRelationship().Id] = (XSSFTable)poixmldocumentPart;
				}
				if (poixmldocumentPart is XSSFPivotTable)
				{
					this.GetWorkbook().PivotTables.Add((XSSFPivotTable)poixmldocumentPart);
				}
			}
			this.InitHyperlinks();
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000FBC0 File Offset: 0x0000DDC0
		internal override void OnDocumentCreate()
		{
			this.worksheet = XSSFSheet.NewSheet();
			this.InitRows(this.worksheet);
			this.columnHelper = new ColumnHelper(this.worksheet);
			this.hyperlinks = new List<XSSFHyperlink>();
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000FBF8 File Offset: 0x0000DDF8
		private void InitRows(CT_Worksheet worksheetParam)
		{
			this._rows = new SortedList<int, XSSFRow>();
			this.tables = new Dictionary<string, XSSFTable>();
			this.sharedFormulas = new Dictionary<int, CT_CellFormula>();
			this.arrayFormulas = new List<CellRangeAddress>();
			if (0 < worksheetParam.sheetData.SizeOfRowArray())
			{
				foreach (CT_Row row in worksheetParam.sheetData.row)
				{
					XSSFRow xssfrow = new XSSFRow(row, this);
					if (!this._rows.ContainsKey(xssfrow.RowNum))
					{
						this._rows.Add(xssfrow.RowNum, xssfrow);
					}
				}
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000FCB0 File Offset: 0x0000DEB0
		private void InitHyperlinks()
		{
			this.hyperlinks = new List<XSSFHyperlink>();
			if (!this.worksheet.IsSetHyperlinks())
			{
				return;
			}
			try
			{
				PackageRelationshipCollection relationshipsByType = base.GetPackagePart().GetRelationshipsByType(XSSFRelation.SHEET_HYPERLINKS.Relation);
				foreach (CT_Hyperlink ct_Hyperlink in this.worksheet.hyperlinks.hyperlink)
				{
					PackageRelationship hyperlinkRel = null;
					if (ct_Hyperlink.id != null)
					{
						hyperlinkRel = relationshipsByType.GetRelationshipByID(ct_Hyperlink.id);
					}
					this.hyperlinks.Add(new XSSFHyperlink(ct_Hyperlink, hyperlinkRel));
				}
			}
			catch (InvalidFormatException ex)
			{
				throw new POIXMLException(ex);
			}
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000FD78 File Offset: 0x0000DF78
		private static CT_Worksheet NewSheet()
		{
			CT_Worksheet ct_Worksheet = new CT_Worksheet();
			CT_SheetFormatPr ct_SheetFormatPr = ct_Worksheet.AddNewSheetFormatPr();
			ct_SheetFormatPr.defaultRowHeight = 15.0;
			CT_SheetView ct_SheetView = ct_Worksheet.AddNewSheetViews().AddNewSheetView();
			ct_SheetView.workbookViewId = 0U;
			ct_Worksheet.AddNewDimension().@ref = "A1";
			ct_Worksheet.AddNewSheetData();
			CT_PageMargins ct_PageMargins = ct_Worksheet.AddNewPageMargins();
			ct_PageMargins.bottom = 0.75;
			ct_PageMargins.footer = 0.3;
			ct_PageMargins.header = 0.3;
			ct_PageMargins.left = 0.7;
			ct_PageMargins.right = 0.7;
			ct_PageMargins.top = 0.75;
			return ct_Worksheet;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000FE2D File Offset: 0x0000E02D
		internal CT_Worksheet GetCTWorksheet()
		{
			return this.worksheet;
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000FE35 File Offset: 0x0000E035
		public ColumnHelper GetColumnHelper()
		{
			return this.columnHelper;
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000FE3D File Offset: 0x0000E03D
		public string SheetName
		{
			get
			{
				return this.sheet.name;
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000FE4C File Offset: 0x0000E04C
		public int AddMergedRegion(CellRangeAddress region)
		{
			region.Validate(SpreadsheetVersion.EXCEL2007);
			this.ValidateArrayFormulas(region);
			CT_MergeCells ct_MergeCells = this.worksheet.IsSetMergeCells() ? this.worksheet.mergeCells : this.worksheet.AddNewMergeCells();
			CT_MergeCell ct_MergeCell = ct_MergeCells.AddNewMergeCell();
			ct_MergeCell.@ref = region.FormatAsString();
			return ct_MergeCells.sizeOfMergeCellArray();
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000FEAC File Offset: 0x0000E0AC
		private void ValidateArrayFormulas(CellRangeAddress region)
		{
			int firstRow = region.FirstRow;
			int firstColumn = region.FirstColumn;
			int lastRow = region.LastRow;
			int lastColumn = region.LastColumn;
			for (int i = firstRow; i <= lastRow; i++)
			{
				for (int j = firstColumn; j <= lastColumn; j++)
				{
					IRow row = this.GetRow(i);
					if (row != null)
					{
						ICell cell = row.GetCell(j);
						if (cell != null && cell.IsPartOfArrayFormulaGroup)
						{
							CellRangeAddress arrayFormulaRange = cell.ArrayFormulaRange;
							if (arrayFormulaRange.NumberOfCells > 1 && (arrayFormulaRange.IsInRange(region.FirstRow, region.FirstColumn) || arrayFormulaRange.IsInRange(region.FirstRow, region.FirstColumn)))
							{
								string message = "The range " + region.FormatAsString() + " intersects with a multi-cell array formula. You cannot merge cells of an array.";
								throw new InvalidOperationException(message);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000FF83 File Offset: 0x0000E183
		public void AutoSizeColumn(int column)
		{
			this.AutoSizeColumn(column, false);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000FF90 File Offset: 0x0000E190
		public void AutoSizeColumn(int column, bool useMergedCells)
		{
			double num = SheetUtil.GetColumnWidth(this, column, useMergedCells);
			if (num != -1.0)
			{
				num *= 256.0;
				int num2 = 65280;
				if (num > (double)num2)
				{
					num = (double)num2;
				}
				this.SetColumnWidth(column, (int)num);
				this.columnHelper.SetColBestFit((long)column, true);
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000FFE4 File Offset: 0x0000E1E4
		public XSSFDrawing GetDrawingPatriarch()
		{
			CT_Drawing ctdrawing = this.GetCTDrawing();
			if (ctdrawing != null)
			{
				foreach (POIXMLDocumentPart poixmldocumentPart in base.GetRelations())
				{
					if (poixmldocumentPart is XSSFDrawing)
					{
						XSSFDrawing xssfdrawing = (XSSFDrawing)poixmldocumentPart;
						string id = xssfdrawing.GetPackageRelationship().Id;
						if (id.Equals(ctdrawing.id))
						{
							return xssfdrawing;
						}
						break;
					}
				}
				XSSFSheet.logger.Log(7, "Can't find Drawing with id=" + ctdrawing.id + " in the list of the sheet's relationships");
			}
			return null;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00010090 File Offset: 0x0000E290
		public IDrawing CreateDrawingPatriarch()
		{
			CT_Drawing ct_Drawing = this.GetCTDrawing();
			if (ct_Drawing != null)
			{
				return this.GetDrawingPatriarch();
			}
			int idx = base.GetPackagePart().Package.GetPartsByContentType(XSSFRelation.DRAWINGS.ContentType).Count + 1;
			XSSFDrawing xssfdrawing = (XSSFDrawing)base.CreateRelationship(XSSFRelation.DRAWINGS, XSSFFactory.GetInstance(), idx);
			string id = xssfdrawing.GetPackageRelationship().Id;
			ct_Drawing = this.worksheet.AddNewDrawing();
			ct_Drawing.id = id;
			return xssfdrawing;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00010108 File Offset: 0x0000E308
		internal XSSFVMLDrawing GetVMLDrawing(bool autoCreate)
		{
			XSSFVMLDrawing xssfvmldrawing = null;
			CT_LegacyDrawing ct_LegacyDrawing = this.GetCTLegacyDrawing();
			if (ct_LegacyDrawing == null)
			{
				if (autoCreate)
				{
					int idx = base.GetPackagePart().Package.GetPartsByContentType(XSSFRelation.VML_DRAWINGS.ContentType).Count + 1;
					xssfvmldrawing = (XSSFVMLDrawing)base.CreateRelationship(XSSFRelation.VML_DRAWINGS, XSSFFactory.GetInstance(), idx);
					string id = xssfvmldrawing.GetPackageRelationship().Id;
					ct_LegacyDrawing = this.worksheet.AddNewLegacyDrawing();
					ct_LegacyDrawing.id = id;
				}
			}
			else
			{
				foreach (POIXMLDocumentPart poixmldocumentPart in base.GetRelations())
				{
					if (poixmldocumentPart is XSSFVMLDrawing)
					{
						XSSFVMLDrawing xssfvmldrawing2 = (XSSFVMLDrawing)poixmldocumentPart;
						string id2 = xssfvmldrawing2.GetPackageRelationship().Id;
						if (id2.Equals(ct_LegacyDrawing.id))
						{
							xssfvmldrawing = xssfvmldrawing2;
							break;
						}
						break;
					}
				}
				if (xssfvmldrawing == null)
				{
					XSSFSheet.logger.Log(7, "Can't find VML drawing with id=" + ct_LegacyDrawing.id + " in the list of the sheet's relationships");
				}
			}
			return xssfvmldrawing;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00010220 File Offset: 0x0000E420
		protected virtual CT_Drawing GetCTDrawing()
		{
			return this.worksheet.drawing;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0001022D File Offset: 0x0000E42D
		protected virtual CT_LegacyDrawing GetCTLegacyDrawing()
		{
			return this.worksheet.legacyDrawing;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0001023A File Offset: 0x0000E43A
		public void CreateFreezePane(int colSplit, int rowSplit)
		{
			this.CreateFreezePane(colSplit, rowSplit, colSplit, rowSplit);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00010248 File Offset: 0x0000E448
		public void CreateFreezePane(int colSplit, int rowSplit, int leftmostColumn, int topRow)
		{
			CT_SheetView defaultSheetView = this.GetDefaultSheetView();
			if (colSplit == 0 && rowSplit == 0)
			{
				if (defaultSheetView.IsSetPane())
				{
					defaultSheetView.UnsetPane();
				}
				defaultSheetView.SetSelectionArray(null);
				return;
			}
			if (!defaultSheetView.IsSetPane())
			{
				defaultSheetView.AddNewPane();
			}
			CT_Pane pane = defaultSheetView.pane;
			if (colSplit > 0)
			{
				pane.xSplit = (double)colSplit;
			}
			else if (pane.IsSetXSplit())
			{
				pane.UnsetXSplit();
			}
			if (rowSplit > 0)
			{
				pane.ySplit = (double)rowSplit;
			}
			else if (pane.IsSetYSplit())
			{
				pane.UnsetYSplit();
			}
			pane.state = ST_PaneState.frozen;
			if (rowSplit == 0)
			{
				pane.topLeftCell = new CellReference(0, leftmostColumn).FormatAsString();
				pane.activePane = ST_Pane.topRight;
			}
			else if (colSplit == 0)
			{
				pane.topLeftCell = new CellReference(topRow, 0).FormatAsString();
				pane.activePane = ST_Pane.bottomLeft;
			}
			else
			{
				pane.topLeftCell = new CellReference(topRow, leftmostColumn).FormatAsString();
				pane.activePane = ST_Pane.bottomRight;
			}
			defaultSheetView.selection = null;
			CT_Selection ct_Selection = defaultSheetView.AddNewSelection();
			ct_Selection.pane = pane.activePane;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0001033E File Offset: 0x0000E53E
		public IComment CreateComment()
		{
			return this.CreateDrawingPatriarch().CreateCellComment(new XSSFClientAnchor());
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00010350 File Offset: 0x0000E550
		private int GetLastKey(IList<int> keys)
		{
			int count = keys.Count;
			return keys[keys.Count - 1];
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00010368 File Offset: 0x0000E568
		private SortedList<int, XSSFRow> HeadMap(SortedList<int, XSSFRow> rows, int rownum)
		{
			SortedList<int, XSSFRow> sortedList = new SortedList<int, XSSFRow>();
			foreach (int num in rows.Keys)
			{
				if (num < rownum)
				{
					sortedList.Add(num, rows[num]);
				}
			}
			return sortedList;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x000103C8 File Offset: 0x0000E5C8
		public virtual IRow CreateRow(int rownum)
		{
			XSSFRow xssfrow = this._rows.ContainsKey(rownum) ? this._rows[rownum] : null;
			CT_Row ct_Row;
			if (xssfrow != null)
			{
				ct_Row = xssfrow.GetCTRow();
				ct_Row.Set(new CT_Row());
			}
			else if (this._rows.Count == 0 || rownum > this.GetLastKey(this._rows.Keys))
			{
				ct_Row = this.worksheet.sheetData.AddNewRow();
			}
			else
			{
				int count = this.HeadMap(this._rows, rownum).Count;
				ct_Row = this.worksheet.sheetData.InsertNewRow(count);
			}
			XSSFRow xssfrow2 = new XSSFRow(ct_Row, this);
			xssfrow2.RowNum = rownum;
			this._rows[rownum] = xssfrow2;
			return xssfrow2;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00010480 File Offset: 0x0000E680
		public void CreateSplitPane(int xSplitPos, int ySplitPos, int leftmostColumn, int topRow, PanePosition activePane)
		{
			this.CreateFreezePane(xSplitPos, ySplitPos, leftmostColumn, topRow);
			this.GetPane().state = ST_PaneState.split;
			this.GetPane().activePane = (ST_Pane)activePane;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000104A8 File Offset: 0x0000E6A8
		public IComment GetCellComment(int row, int column)
		{
			if (this.sheetComments == null)
			{
				return null;
			}
			string cellRef = new CellReference(row, column).FormatAsString();
			CT_Comment ctcomment = this.sheetComments.GetCTComment(cellRef);
			if (ctcomment == null)
			{
				return null;
			}
			XSSFVMLDrawing vmldrawing = this.GetVMLDrawing(false);
			return new XSSFComment(this.sheetComments, ctcomment, (vmldrawing == null) ? null : vmldrawing.FindCommentShape(row, column));
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00010500 File Offset: 0x0000E700
		public XSSFHyperlink GetHyperlink(int row, int column)
		{
			string value = new CellReference(row, column).FormatAsString();
			foreach (XSSFHyperlink xssfhyperlink in this.hyperlinks)
			{
				if (xssfhyperlink.GetCellRef().Equals(value))
				{
					return xssfhyperlink;
				}
			}
			return null;
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00010570 File Offset: 0x0000E770
		public int[] ColumnBreaks
		{
			get
			{
				if (!this.worksheet.IsSetColBreaks() || this.worksheet.colBreaks.sizeOfBrkArray() == 0)
				{
					return new int[0];
				}
				List<CT_Break> brk = this.worksheet.colBreaks.brk;
				int[] array = new int[brk.Count];
				for (int i = 0; i < brk.Count; i++)
				{
					CT_Break ct_Break = brk[i];
					array[i] = (int)(ct_Break.id - 1U);
				}
				return array;
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000105E8 File Offset: 0x0000E7E8
		public int GetColumnWidth(int columnIndex)
		{
			CT_Col column = this.columnHelper.GetColumn((long)columnIndex, false);
			double num = (column == null || !column.IsSetWidth()) ? ((double)this.DefaultColumnWidth) : column.width;
			return (int)(num * 256.0);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0001062C File Offset: 0x0000E82C
		public float GetColumnWidthInPixels(int columnIndex)
		{
			float num = (float)this.GetColumnWidth(columnIndex);
			return (float)((double)num / 256.0 * (double)XSSFWorkbook.DEFAULT_CHARACTER_WIDTH);
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00010658 File Offset: 0x0000E858
		// (set) Token: 0x06000385 RID: 901 RVA: 0x0001067C File Offset: 0x0000E87C
		public int DefaultColumnWidth
		{
			get
			{
				CT_SheetFormatPr sheetFormatPr = this.worksheet.sheetFormatPr;
				if (sheetFormatPr != null)
				{
					return (int)sheetFormatPr.baseColWidth;
				}
				return 8;
			}
			set
			{
				this.GetSheetTypeSheetFormatPr().baseColWidth = (uint)value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0001068A File Offset: 0x0000E88A
		// (set) Token: 0x06000387 RID: 903 RVA: 0x000106A9 File Offset: 0x0000E8A9
		public short DefaultRowHeight
		{
			get
			{
				return (short)((decimal)this.DefaultRowHeightInPoints * 20m);
			}
			set
			{
				this.DefaultRowHeightInPoints = (float)value / 20f;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000388 RID: 904 RVA: 0x000106BC File Offset: 0x0000E8BC
		// (set) Token: 0x06000389 RID: 905 RVA: 0x000106EC File Offset: 0x0000E8EC
		public float DefaultRowHeightInPoints
		{
			get
			{
				CT_SheetFormatPr sheetFormatPr = this.worksheet.sheetFormatPr;
				return (float)((sheetFormatPr == null) ? 0.0 : sheetFormatPr.defaultRowHeight);
			}
			set
			{
				CT_SheetFormatPr sheetTypeSheetFormatPr = this.GetSheetTypeSheetFormatPr();
				sheetTypeSheetFormatPr.defaultRowHeight = (double)value;
				sheetTypeSheetFormatPr.customHeight = true;
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0001070F File Offset: 0x0000E90F
		private CT_SheetFormatPr GetSheetTypeSheetFormatPr()
		{
			if (!this.worksheet.IsSetSheetFormatPr())
			{
				return this.worksheet.AddNewSheetFormatPr();
			}
			return this.worksheet.sheetFormatPr;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00010738 File Offset: 0x0000E938
		public ICellStyle GetColumnStyle(int column)
		{
			int colDefaultStyle = this.columnHelper.GetColDefaultStyle((long)column);
			return this.Workbook.GetCellStyleAt((short)((colDefaultStyle == -1) ? 0 : colDefaultStyle));
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00010768 File Offset: 0x0000E968
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00010788 File Offset: 0x0000E988
		public bool RightToLeft
		{
			get
			{
				CT_SheetView defaultSheetView = this.GetDefaultSheetView();
				return defaultSheetView != null && defaultSheetView.rightToLeft;
			}
			set
			{
				CT_SheetView defaultSheetView = this.GetDefaultSheetView();
				defaultSheetView.rightToLeft = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600038E RID: 910 RVA: 0x000107A4 File Offset: 0x0000E9A4
		// (set) Token: 0x0600038F RID: 911 RVA: 0x000107D4 File Offset: 0x0000E9D4
		public bool DisplayGuts
		{
			get
			{
				CT_SheetPr sheetTypeSheetPr = this.GetSheetTypeSheetPr();
				CT_OutlinePr ct_OutlinePr = (sheetTypeSheetPr.outlinePr == null) ? new CT_OutlinePr() : sheetTypeSheetPr.outlinePr;
				return ct_OutlinePr.showOutlineSymbols;
			}
			set
			{
				CT_SheetPr sheetTypeSheetPr = this.GetSheetTypeSheetPr();
				CT_OutlinePr ct_OutlinePr = (sheetTypeSheetPr.outlinePr == null) ? sheetTypeSheetPr.AddNewOutlinePr() : sheetTypeSheetPr.outlinePr;
				ct_OutlinePr.showOutlineSymbols = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00010808 File Offset: 0x0000EA08
		// (set) Token: 0x06000391 RID: 913 RVA: 0x00010828 File Offset: 0x0000EA28
		public bool DisplayZeros
		{
			get
			{
				CT_SheetView defaultSheetView = this.GetDefaultSheetView();
				return defaultSheetView == null || defaultSheetView.showZeros;
			}
			set
			{
				CT_SheetView sheetTypeSheetView = this.GetSheetTypeSheetView();
				sheetTypeSheetView.showZeros = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00010844 File Offset: 0x0000EA44
		public int FirstRowNum
		{
			get
			{
				if (this._rows.Count == 0)
				{
					return 0;
				}
				using (IEnumerator<int> enumerator = this._rows.Keys.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						return enumerator.Current;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000393 RID: 915 RVA: 0x000108AC File Offset: 0x0000EAAC
		// (set) Token: 0x06000394 RID: 916 RVA: 0x000108DF File Offset: 0x0000EADF
		public bool FitToPage
		{
			get
			{
				CT_SheetPr sheetTypeSheetPr = this.GetSheetTypeSheetPr();
				CT_PageSetUpPr ct_PageSetUpPr = (sheetTypeSheetPr == null || !sheetTypeSheetPr.IsSetPageSetUpPr()) ? new CT_PageSetUpPr() : sheetTypeSheetPr.pageSetUpPr;
				return ct_PageSetUpPr.fitToPage;
			}
			set
			{
				this.GetSheetTypePageSetUpPr().fitToPage = value;
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x000108ED File Offset: 0x0000EAED
		private CT_SheetPr GetSheetTypeSheetPr()
		{
			if (this.worksheet.sheetPr == null)
			{
				this.worksheet.sheetPr = new CT_SheetPr();
			}
			return this.worksheet.sheetPr;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00010917 File Offset: 0x0000EB17
		private CT_HeaderFooter GetSheetTypeHeaderFooter()
		{
			if (this.worksheet.headerFooter == null)
			{
				this.worksheet.headerFooter = new CT_HeaderFooter();
			}
			return this.worksheet.headerFooter;
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00010941 File Offset: 0x0000EB41
		public IFooter Footer
		{
			get
			{
				return this.OddFooter;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00010949 File Offset: 0x0000EB49
		public IHeader Header
		{
			get
			{
				return this.OddHeader;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00010951 File Offset: 0x0000EB51
		public IFooter OddFooter
		{
			get
			{
				return new XSSFOddFooter(this.GetSheetTypeHeaderFooter());
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0001095E File Offset: 0x0000EB5E
		public IFooter EvenFooter
		{
			get
			{
				return new XSSFEvenFooter(this.GetSheetTypeHeaderFooter());
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0001096B File Offset: 0x0000EB6B
		public IFooter FirstFooter
		{
			get
			{
				return new XSSFFirstFooter(this.GetSheetTypeHeaderFooter());
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00010978 File Offset: 0x0000EB78
		public IHeader OddHeader
		{
			get
			{
				return new XSSFOddHeader(this.GetSheetTypeHeaderFooter());
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00010985 File Offset: 0x0000EB85
		public IHeader EvenHeader
		{
			get
			{
				return new XSSFEvenHeader(this.GetSheetTypeHeaderFooter());
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00010992 File Offset: 0x0000EB92
		public IHeader FirstHeader
		{
			get
			{
				return new XSSFFirstHeader(this.GetSheetTypeHeaderFooter());
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600039F RID: 927 RVA: 0x000109A0 File Offset: 0x0000EBA0
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x000109C4 File Offset: 0x0000EBC4
		public bool HorizontallyCenter
		{
			get
			{
				CT_PrintOptions printOptions = this.worksheet.printOptions;
				return printOptions != null && printOptions.horizontalCentered;
			}
			set
			{
				CT_PrintOptions ct_PrintOptions = this.worksheet.IsSetPrintOptions() ? this.worksheet.printOptions : this.worksheet.AddNewPrintOptions();
				ct_PrintOptions.horizontalCentered = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x000109FE File Offset: 0x0000EBFE
		public int LastRowNum
		{
			get
			{
				if (this._rows.Count != 0)
				{
					return this.GetLastKey(this._rows.Keys);
				}
				return 0;
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00010A20 File Offset: 0x0000EC20
		public double GetMargin(MarginType margin)
		{
			if (!this.worksheet.IsSetPageMargins())
			{
				return 0.0;
			}
			CT_PageMargins pageMargins = this.worksheet.pageMargins;
			switch (margin)
			{
			case MarginType.LeftMargin:
				return pageMargins.left;
			case MarginType.RightMargin:
				return pageMargins.right;
			case MarginType.TopMargin:
				return pageMargins.top;
			case MarginType.BottomMargin:
				return pageMargins.bottom;
			case (MarginType)4:
				return pageMargins.header;
			case (MarginType)5:
				return pageMargins.footer;
			default:
				throw new ArgumentException("Unknown margin constant:  " + margin);
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00010AB4 File Offset: 0x0000ECB4
		public void SetMargin(MarginType margin, double size)
		{
			CT_PageMargins ct_PageMargins = this.worksheet.IsSetPageMargins() ? this.worksheet.pageMargins : this.worksheet.AddNewPageMargins();
			switch (margin)
			{
			case MarginType.LeftMargin:
				ct_PageMargins.left = size;
				return;
			case MarginType.RightMargin:
				ct_PageMargins.right = size;
				return;
			case MarginType.TopMargin:
				ct_PageMargins.top = size;
				return;
			case MarginType.BottomMargin:
				ct_PageMargins.bottom = size;
				return;
			case (MarginType)4:
				ct_PageMargins.header = size;
				return;
			case (MarginType)5:
				ct_PageMargins.footer = size;
				return;
			default:
				throw new InvalidOperationException("Unknown margin constant:  " + margin);
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00010B50 File Offset: 0x0000ED50
		public CellRangeAddress GetMergedRegion(int index)
		{
			CT_MergeCells mergeCells = this.worksheet.mergeCells;
			if (mergeCells == null)
			{
				throw new InvalidOperationException("This worksheet does not contain merged regions");
			}
			CT_MergeCell mergeCellArray = mergeCells.GetMergeCellArray(index);
			string @ref = mergeCellArray.@ref;
			return CellRangeAddress.ValueOf(@ref);
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00010B8C File Offset: 0x0000ED8C
		public int NumMergedRegions
		{
			get
			{
				CT_MergeCells mergeCells = this.worksheet.mergeCells;
				if (mergeCells != null)
				{
					return mergeCells.sizeOfMergeCellArray();
				}
				return 0;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00010BB0 File Offset: 0x0000EDB0
		public int NumHyperlinks
		{
			get
			{
				return this.hyperlinks.Count;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00010BC0 File Offset: 0x0000EDC0
		public PaneInformation PaneInformation
		{
			get
			{
				CT_Pane pane = this.GetDefaultSheetView().pane;
				if (pane == null)
				{
					return null;
				}
				CellReference cellReference = pane.IsSetTopLeftCell() ? new CellReference(pane.topLeftCell) : null;
				return new PaneInformation((short)pane.xSplit, (short)pane.ySplit, (cellReference == null) ? 0 : ((short)cellReference.Row), (cellReference == null) ? 0 : cellReference.Col, (byte)pane.activePane, pane.state == ST_PaneState.frozen);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00010C31 File Offset: 0x0000EE31
		public int PhysicalNumberOfRows
		{
			get
			{
				return this._rows.Count;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00010C3E File Offset: 0x0000EE3E
		public IPrintSetup PrintSetup
		{
			get
			{
				return new XSSFPrintSetup(this.worksheet);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00010C4B File Offset: 0x0000EE4B
		public bool Protect
		{
			get
			{
				return this.worksheet.IsSetSheetProtection() && this.sheetProtectionEnabled();
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00010C64 File Offset: 0x0000EE64
		public void ProtectSheet(string password)
		{
			if (password != null)
			{
				CT_SheetProtection ct_SheetProtection = this.worksheet.AddNewSheetProtection();
				ct_SheetProtection.password = this.StringToExcelPassword(password);
				ct_SheetProtection.sheet = true;
				ct_SheetProtection.scenarios = true;
				ct_SheetProtection.objects = true;
				return;
			}
			this.worksheet.UnsetSheetProtection();
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00010CB0 File Offset: 0x0000EEB0
		private string StringToExcelPassword(string password)
		{
			return PasswordRecord.HashPassword(password).ToString("x");
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00010CD0 File Offset: 0x0000EED0
		public IRow GetRow(int rownum)
		{
			if (this._rows.ContainsKey(rownum))
			{
				return this._rows[rownum];
			}
			return null;
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00010CF0 File Offset: 0x0000EEF0
		public int[] RowBreaks
		{
			get
			{
				if (!this.worksheet.IsSetRowBreaks() || this.worksheet.rowBreaks.sizeOfBrkArray() == 0)
				{
					return new int[0];
				}
				List<CT_Break> brk = this.worksheet.rowBreaks.brk;
				int[] array = new int[brk.Count];
				for (int i = 0; i < brk.Count; i++)
				{
					CT_Break ct_Break = brk[i];
					array[i] = (int)(ct_Break.id - 1U);
				}
				return array;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00010D68 File Offset: 0x0000EF68
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00010DA1 File Offset: 0x0000EFA1
		public bool RowSumsBelow
		{
			get
			{
				CT_SheetPr sheetPr = this.worksheet.sheetPr;
				CT_OutlinePr ct_OutlinePr = (sheetPr != null && sheetPr.IsSetOutlinePr()) ? sheetPr.outlinePr : null;
				return ct_OutlinePr == null || ct_OutlinePr.summaryBelow;
			}
			set
			{
				this.ensureOutlinePr().summaryBelow = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00010DB0 File Offset: 0x0000EFB0
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00010DE8 File Offset: 0x0000EFE8
		public bool RowSumsRight
		{
			get
			{
				CT_SheetPr sheetPr = this.worksheet.sheetPr;
				CT_OutlinePr ct_OutlinePr = (sheetPr != null && sheetPr.IsSetOutlinePr()) ? sheetPr.outlinePr : new CT_OutlinePr();
				return ct_OutlinePr.summaryRight;
			}
			set
			{
				this.ensureOutlinePr().summaryRight = value;
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00010DF8 File Offset: 0x0000EFF8
		private CT_OutlinePr ensureOutlinePr()
		{
			CT_SheetPr ct_SheetPr = this.worksheet.IsSetSheetPr() ? this.worksheet.sheetPr : this.worksheet.AddNewSheetPr();
			if (!ct_SheetPr.IsSetOutlinePr())
			{
				return ct_SheetPr.AddNewOutlinePr();
			}
			return ct_SheetPr.outlinePr;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00010E40 File Offset: 0x0000F040
		public bool ScenarioProtect
		{
			get
			{
				return this.worksheet.IsSetSheetProtection() && this.worksheet.sheetProtection.scenarios;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00010E64 File Offset: 0x0000F064
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00010E8F File Offset: 0x0000F08F
		public short LeftCol
		{
			get
			{
				string topLeftCell = this.GetPane().topLeftCell;
				if (topLeftCell == null)
				{
					return 0;
				}
				CellReference cellReference = new CellReference(topLeftCell);
				return cellReference.Col;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00010E98 File Offset: 0x0000F098
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00010EC4 File Offset: 0x0000F0C4
		public short TopRow
		{
			get
			{
				string topLeftCell = this.GetSheetTypeSheetView().topLeftCell;
				if (topLeftCell == null)
				{
					return 0;
				}
				CellReference cellReference = new CellReference(topLeftCell);
				return (short)cellReference.Row;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00010ECC File Offset: 0x0000F0CC
		// (set) Token: 0x060003BA RID: 954 RVA: 0x00010EF0 File Offset: 0x0000F0F0
		public bool VerticallyCenter
		{
			get
			{
				CT_PrintOptions printOptions = this.worksheet.printOptions;
				return printOptions != null && printOptions.verticalCentered;
			}
			set
			{
				CT_PrintOptions ct_PrintOptions = this.worksheet.IsSetPrintOptions() ? this.worksheet.printOptions : this.worksheet.AddNewPrintOptions();
				ct_PrintOptions.verticalCentered = value;
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00010F2A File Offset: 0x0000F12A
		public void GroupColumn(int fromColumn, int toColumn)
		{
			this.GroupColumn1Based(fromColumn + 1, toColumn + 1);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00010F38 File Offset: 0x0000F138
		private void GroupColumn1Based(int fromColumn, int toColumn)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			CT_Col ct_Col = new CT_Col();
			CT_Col ct_Col2 = this.columnHelper.GetColumn1Based((long)toColumn, false);
			if (ct_Col2 != null)
			{
				ct_Col2 = ct_Col2.Copy();
			}
			ct_Col.min = (uint)fromColumn;
			ct_Col.max = (uint)toColumn;
			this.columnHelper.AddCleanColIntoCols(colsArray, ct_Col);
			CT_Col column1Based = this.columnHelper.GetColumn1Based((long)toColumn, false);
			if (ct_Col2 != null && column1Based != null)
			{
				this.columnHelper.SetColumnAttributes(ct_Col2, column1Based);
			}
			for (int i = fromColumn; i <= toColumn; i++)
			{
				CT_Col column1Based2 = this.columnHelper.GetColumn1Based((long)i, false);
				short outlineLevel = (short)column1Based2.outlineLevel;
				column1Based2.outlineLevel = (byte)(outlineLevel + 1);
				i = (int)column1Based2.max;
			}
			this.worksheet.SetColsArray(0, colsArray);
			this.SetSheetFormatPrOutlineLevelCol();
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00011004 File Offset: 0x0000F204
		private void SetColWidthAttribute(CT_Cols ctCols)
		{
			foreach (CT_Col ct_Col in ctCols.GetColList())
			{
				if (!ct_Col.IsSetWidth())
				{
					ct_Col.width = (double)this.DefaultColumnWidth;
					ct_Col.customWidth = false;
				}
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001106C File Offset: 0x0000F26C
		public void GroupRow(int fromRow, int toRow)
		{
			for (int i = fromRow; i <= toRow; i++)
			{
				XSSFRow xssfrow = (XSSFRow)this.GetRow(i);
				if (xssfrow == null)
				{
					xssfrow = (XSSFRow)this.CreateRow(i);
				}
				CT_Row ctrow = xssfrow.GetCTRow();
				short outlineLevel = (short)ctrow.outlineLevel;
				ctrow.outlineLevel = (byte)(outlineLevel + 1);
			}
			this.SetSheetFormatPrOutlineLevelRow();
		}

		// Token: 0x060003BF RID: 959 RVA: 0x000110C0 File Offset: 0x0000F2C0
		private short GetMaxOutlineLevelRows()
		{
			short num = 0;
			foreach (XSSFRow xssfrow in this._rows.Values)
			{
				num = (((short)xssfrow.GetCTRow().outlineLevel > num) ? ((short)xssfrow.GetCTRow().outlineLevel) : num);
			}
			return num;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001112C File Offset: 0x0000F32C
		[Obsolete]
		private short GetMaxOutlineLevelCols()
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			short num = 0;
			foreach (CT_Col ct_Col in colsArray.GetColList())
			{
				num = (((short)ct_Col.outlineLevel > num) ? ((short)ct_Col.outlineLevel) : num);
			}
			return num;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0001119C File Offset: 0x0000F39C
		public bool IsColumnBroken(int column)
		{
			int[] columnBreaks = this.ColumnBreaks;
			for (int i = 0; i < columnBreaks.Length; i++)
			{
				if (columnBreaks[i] == column)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000111C8 File Offset: 0x0000F3C8
		public bool IsColumnHidden(int columnIndex)
		{
			CT_Col column = this.columnHelper.GetColumn((long)columnIndex, false);
			return column != null && column.hidden;
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x000111EF File Offset: 0x0000F3EF
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x000111FC File Offset: 0x0000F3FC
		public bool DisplayFormulas
		{
			get
			{
				return this.GetSheetTypeSheetView().showFormulas;
			}
			set
			{
				this.GetSheetTypeSheetView().showFormulas = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0001120A File Offset: 0x0000F40A
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00011217 File Offset: 0x0000F417
		public bool DisplayGridlines
		{
			get
			{
				return this.GetSheetTypeSheetView().showGridLines;
			}
			set
			{
				this.GetSheetTypeSheetView().showGridLines = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00011225 File Offset: 0x0000F425
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x00011232 File Offset: 0x0000F432
		public bool DisplayRowColHeadings
		{
			get
			{
				return this.GetSheetTypeSheetView().showRowColHeaders;
			}
			set
			{
				this.GetSheetTypeSheetView().showRowColHeaders = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00011240 File Offset: 0x0000F440
		// (set) Token: 0x060003CA RID: 970 RVA: 0x00011264 File Offset: 0x0000F464
		public bool IsPrintGridlines
		{
			get
			{
				CT_PrintOptions printOptions = this.worksheet.printOptions;
				return printOptions != null && printOptions.gridLines;
			}
			set
			{
				CT_PrintOptions ct_PrintOptions = this.worksheet.IsSetPrintOptions() ? this.worksheet.printOptions : this.worksheet.AddNewPrintOptions();
				ct_PrintOptions.gridLines = value;
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000112A0 File Offset: 0x0000F4A0
		public bool IsRowBroken(int row)
		{
			int[] rowBreaks = this.RowBreaks;
			for (int i = 0; i < rowBreaks.Length; i++)
			{
				if (rowBreaks[i] == row)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000112CC File Offset: 0x0000F4CC
		public void SetRowBreak(int row)
		{
			CT_PageBreak ct_PageBreak = this.worksheet.IsSetRowBreaks() ? this.worksheet.rowBreaks : this.worksheet.AddNewRowBreaks();
			if (!this.IsRowBroken(row))
			{
				CT_Break ct_Break = ct_PageBreak.AddNewBrk();
				ct_Break.id = (uint)(row + 1);
				ct_Break.man = true;
				ct_Break.max = (uint)SpreadsheetVersion.EXCEL2007.LastColumnIndex;
				ct_PageBreak.count = (uint)ct_PageBreak.sizeOfBrkArray();
				ct_PageBreak.manualBreakCount = (uint)ct_PageBreak.sizeOfBrkArray();
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00011348 File Offset: 0x0000F548
		public void RemoveColumnBreak(int column)
		{
			if (!this.worksheet.IsSetColBreaks())
			{
				return;
			}
			CT_PageBreak colBreaks = this.worksheet.colBreaks;
			List<CT_Break> brk = colBreaks.brk;
			for (int i = 0; i < brk.Count; i++)
			{
				if ((ulong)brk[i].id == (ulong)((long)(column + 1)))
				{
					colBreaks.RemoveBrk(i);
				}
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000113A4 File Offset: 0x0000F5A4
		public void RemoveMergedRegion(int index)
		{
			CT_MergeCells mergeCells = this.worksheet.mergeCells;
			int num = mergeCells.sizeOfMergeCellArray();
			CT_MergeCell[] array = new CT_MergeCell[num - 1];
			for (int i = 0; i < num; i++)
			{
				if (i < index)
				{
					array[i] = mergeCells.GetMergeCellArray(i);
				}
				else if (i > index)
				{
					array[i - 1] = mergeCells.GetMergeCellArray(i);
				}
			}
			if (array.Length > 0)
			{
				mergeCells.SetMergeCellArray(array);
				return;
			}
			this.worksheet.UnsetMergeCells();
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00011414 File Offset: 0x0000F614
		public void RemoveMergedRegions(HashSet<int> indices)
		{
			CT_MergeCells mergeCells = this.worksheet.mergeCells;
			int num = mergeCells.sizeOfMergeCellArray();
			List<CT_MergeCell> list = new List<CT_MergeCell>(mergeCells.sizeOfMergeCellArray());
			int i = 0;
			int num2 = 0;
			while (i < num)
			{
				if (!indices.Contains(i))
				{
					list[num2] = mergeCells.GetMergeCellArray(i);
					num2++;
				}
				i++;
			}
			if (this.ListIsEmpty(list))
			{
				this.worksheet.UnsetMergeCells();
				return;
			}
			mergeCells.SetMergeCellArray(list.ToArray());
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00011490 File Offset: 0x0000F690
		private bool ListIsEmpty(List<CT_MergeCell> list)
		{
			foreach (CT_MergeCell ct_MergeCell in list)
			{
				if (ct_MergeCell != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000114E4 File Offset: 0x0000F6E4
		public void RemoveRow(IRow row)
		{
			if (row.Sheet != this)
			{
				throw new ArgumentException("Specified row does not belong to this sheet");
			}
			List<XSSFCell> list = new List<XSSFCell>();
			foreach (ICell cell in row)
			{
				list.Add((XSSFCell)cell);
			}
			foreach (XSSFCell xssfcell in list)
			{
				row.RemoveCell(xssfcell);
			}
			this._rows.Remove(row.RowNum);
			this.worksheet.sheetData.RemoveRow(row.RowNum + 1);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x000115B4 File Offset: 0x0000F7B4
		public void RemoveRowBreak(int row)
		{
			if (!this.worksheet.IsSetRowBreaks())
			{
				return;
			}
			CT_PageBreak rowBreaks = this.worksheet.rowBreaks;
			List<CT_Break> brk = rowBreaks.brk;
			for (int i = 0; i < brk.Count; i++)
			{
				if ((ulong)brk[i].id == (ulong)((long)(row + 1)))
				{
					rowBreaks.RemoveBrk(i);
				}
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00011610 File Offset: 0x0000F810
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00011640 File Offset: 0x0000F840
		public bool ForceFormulaRecalculation
		{
			get
			{
				if (this.worksheet.IsSetSheetCalcPr())
				{
					CT_SheetCalcPr sheetCalcPr = this.worksheet.sheetCalcPr;
					return sheetCalcPr.fullCalcOnLoad;
				}
				return false;
			}
			set
			{
				CT_CalcPr calcPr = (this.Workbook as XSSFWorkbook).GetCTWorkbook().calcPr;
				if (this.worksheet.IsSetSheetCalcPr())
				{
					CT_SheetCalcPr sheetCalcPr = this.worksheet.sheetCalcPr;
					sheetCalcPr.fullCalcOnLoad = value;
				}
				else if (value)
				{
					CT_SheetCalcPr ct_SheetCalcPr = this.worksheet.AddNewSheetCalcPr();
					ct_SheetCalcPr.fullCalcOnLoad = value;
				}
				if (value && calcPr != null && calcPr.calcMode == ST_CalcMode.manual)
				{
					calcPr.calcMode = ST_CalcMode.auto;
				}
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x000116B0 File Offset: 0x0000F8B0
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x000116E4 File Offset: 0x0000F8E4
		public bool Autobreaks
		{
			get
			{
				CT_SheetPr sheetTypeSheetPr = this.GetSheetTypeSheetPr();
				CT_PageSetUpPr ct_PageSetUpPr = (sheetTypeSheetPr == null || !sheetTypeSheetPr.IsSetPageSetUpPr()) ? new CT_PageSetUpPr() : sheetTypeSheetPr.pageSetUpPr;
				return ct_PageSetUpPr.autoPageBreaks;
			}
			set
			{
				CT_SheetPr sheetTypeSheetPr = this.GetSheetTypeSheetPr();
				CT_PageSetUpPr ct_PageSetUpPr = sheetTypeSheetPr.IsSetPageSetUpPr() ? sheetTypeSheetPr.pageSetUpPr : sheetTypeSheetPr.AddNewPageSetUpPr();
				ct_PageSetUpPr.autoPageBreaks = value;
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00011718 File Offset: 0x0000F918
		public void SetColumnBreak(int column)
		{
			if (!this.IsColumnBroken(column))
			{
				CT_PageBreak ct_PageBreak = this.worksheet.IsSetColBreaks() ? this.worksheet.colBreaks : this.worksheet.AddNewColBreaks();
				CT_Break ct_Break = ct_PageBreak.AddNewBrk();
				ct_Break.id = (uint)(column + 1);
				ct_Break.man = true;
				ct_Break.max = (uint)SpreadsheetVersion.EXCEL2007.LastRowIndex;
				ct_PageBreak.count = (uint)ct_PageBreak.sizeOfBrkArray();
				ct_PageBreak.manualBreakCount = (uint)ct_PageBreak.sizeOfBrkArray();
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00011793 File Offset: 0x0000F993
		public void SetColumnGroupCollapsed(int columnNumber, bool collapsed)
		{
			if (collapsed)
			{
				this.CollapseColumn(columnNumber);
				return;
			}
			this.ExpandColumn(columnNumber);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x000117A8 File Offset: 0x0000F9A8
		private void CollapseColumn(int columnNumber)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			CT_Col column = this.columnHelper.GetColumn((long)columnNumber, false);
			int indexOfColumn = this.columnHelper.GetIndexOfColumn(colsArray, column);
			if (indexOfColumn == -1)
			{
				return;
			}
			int num = this.FindStartOfColumnOutlineGroup(indexOfColumn);
			CT_Col colArray = colsArray.GetColArray(num);
			int num2 = this.SetGroupHidden(num, (int)colArray.outlineLevel, true);
			this.SetColumn(num2 + 1, null, new int?(0), null, null, new bool?(true));
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0001183C File Offset: 0x0000FA3C
		private void SetColumn(int targetColumnIx, short? xfIndex, int? style, int? level, bool? hidden, bool? collapsed)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			CT_Col ct_Col = null;
			int i;
			for (i = 0; i < colsArray.sizeOfColArray(); i++)
			{
				CT_Col colArray = colsArray.GetColArray(i);
				if ((ulong)colArray.min >= (ulong)((long)targetColumnIx) && (ulong)colArray.max <= (ulong)((long)targetColumnIx))
				{
					ct_Col = colArray;
					break;
				}
				if ((ulong)colArray.min > (ulong)((long)targetColumnIx))
				{
					break;
				}
			}
			if (ct_Col == null)
			{
				CT_Col ct_Col2 = new CT_Col();
				ct_Col2.min = (uint)targetColumnIx;
				ct_Col2.max = (uint)targetColumnIx;
				this.UnsetCollapsed(collapsed.Value, ct_Col2);
				this.columnHelper.AddCleanColIntoCols(colsArray, ct_Col2);
				return;
			}
			bool flag;
			if (style != null)
			{
				uint? style2 = ct_Col.style;
				int? num = style;
				flag = ((ulong)style2.GetValueOrDefault() != (ulong)((long)num.GetValueOrDefault()) || style2 != null != (num != null));
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			bool flag3 = level != null && (int)ct_Col.outlineLevel != level;
			bool flag4 = hidden != null && ct_Col.hidden != hidden;
			bool flag5 = collapsed != null && ct_Col.collapsed != collapsed;
			if (!flag3 && !flag4 && !flag5 && !flag2)
			{
				return;
			}
			if ((ulong)ct_Col.min == (ulong)((long)targetColumnIx) && (ulong)ct_Col.max == (ulong)((long)targetColumnIx))
			{
				this.UnsetCollapsed(collapsed.Value, ct_Col);
				return;
			}
			if ((ulong)ct_Col.min == (ulong)((long)targetColumnIx) || (ulong)ct_Col.max == (ulong)((long)targetColumnIx))
			{
				if ((ulong)ct_Col.min == (ulong)((long)targetColumnIx))
				{
					ct_Col.min = (uint)(targetColumnIx + 1);
				}
				else
				{
					ct_Col.max = (uint)(targetColumnIx - 1);
					i++;
				}
				CT_Col ct_Col3 = this.columnHelper.CloneCol(colsArray, ct_Col);
				ct_Col3.min = (uint)targetColumnIx;
				this.UnsetCollapsed(collapsed.Value, ct_Col3);
				this.columnHelper.AddCleanColIntoCols(colsArray, ct_Col3);
				return;
			}
			CT_Col ct_Col4 = ct_Col;
			CT_Col ct_Col5 = this.columnHelper.CloneCol(colsArray, ct_Col);
			CT_Col ct_Col6 = this.columnHelper.CloneCol(colsArray, ct_Col);
			int max = (int)ct_Col.max;
			ct_Col4.max = (uint)(targetColumnIx - 1);
			ct_Col5.min = (uint)targetColumnIx;
			ct_Col5.max = (uint)targetColumnIx;
			this.UnsetCollapsed(collapsed.Value, ct_Col5);
			this.columnHelper.AddCleanColIntoCols(colsArray, ct_Col5);
			ct_Col6.min = (uint)(targetColumnIx + 1);
			ct_Col6.max = (uint)max;
			this.columnHelper.AddCleanColIntoCols(colsArray, ct_Col6);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00011AD7 File Offset: 0x0000FCD7
		private void UnsetCollapsed(bool collapsed, CT_Col ci)
		{
			if (collapsed)
			{
				ci.collapsed = collapsed;
				return;
			}
			ci.UnsetCollapsed();
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00011AEC File Offset: 0x0000FCEC
		private int SetGroupHidden(int pIdx, int level, bool hidden)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			int i = pIdx;
			CT_Col ct_Col = colsArray.GetColArray(i);
			while (i < colsArray.sizeOfColArray())
			{
				ct_Col.hidden = hidden;
				if (i + 1 < colsArray.sizeOfColArray())
				{
					CT_Col colArray = colsArray.GetColArray(i + 1);
					if (!this.IsAdjacentBefore(ct_Col, colArray) || (int)colArray.outlineLevel < level)
					{
						break;
					}
					ct_Col = colArray;
				}
				i++;
			}
			return (int)ct_Col.max;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00011B56 File Offset: 0x0000FD56
		private bool IsAdjacentBefore(CT_Col col, CT_Col other_col)
		{
			return col.max == other_col.min - 1U;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00011B68 File Offset: 0x0000FD68
		private int FindStartOfColumnOutlineGroup(int pIdx)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			CT_Col ct_Col = colsArray.GetColArray(pIdx);
			int outlineLevel = (int)ct_Col.outlineLevel;
			int num = pIdx;
			while (num != 0)
			{
				CT_Col colArray = colsArray.GetColArray(num - 1);
				if (!this.IsAdjacentBefore(colArray, ct_Col) || (int)colArray.outlineLevel < outlineLevel)
				{
					break;
				}
				num--;
				ct_Col = colArray;
			}
			return num;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00011BC0 File Offset: 0x0000FDC0
		private int FindEndOfColumnOutlineGroup(int colInfoIndex)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			CT_Col ct_Col = colsArray.GetColArray(colInfoIndex);
			int outlineLevel = (int)ct_Col.outlineLevel;
			int i = colInfoIndex;
			while (i < colsArray.sizeOfColArray() - 1)
			{
				CT_Col colArray = colsArray.GetColArray(i + 1);
				if (!this.IsAdjacentBefore(ct_Col, colArray) || (int)colArray.outlineLevel < outlineLevel)
				{
					break;
				}
				i++;
				ct_Col = colArray;
			}
			return i;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00011C20 File Offset: 0x0000FE20
		private void ExpandColumn(int columnIndex)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			CT_Col column = this.columnHelper.GetColumn((long)columnIndex, false);
			int indexOfColumn = this.columnHelper.GetIndexOfColumn(colsArray, column);
			int num = this.FindColInfoIdx((int)column.max, indexOfColumn);
			if (num == -1)
			{
				return;
			}
			if (!this.IsColumnGroupCollapsed(num))
			{
				return;
			}
			int num2 = this.FindStartOfColumnOutlineGroup(num);
			int num3 = this.FindEndOfColumnOutlineGroup(num);
			CT_Col colArray = colsArray.GetColArray(num3);
			if (!this.IsColumnGroupHiddenByParent(num))
			{
				int outlineLevel = (int)colArray.outlineLevel;
				bool flag = false;
				for (int i = num2; i <= num3; i++)
				{
					CT_Col colArray2 = colsArray.GetColArray(i);
					if (outlineLevel == (int)colArray2.outlineLevel)
					{
						colArray2.UnsetHidden();
						if (flag)
						{
							flag = false;
							colArray2.collapsed = true;
						}
					}
					else
					{
						flag = true;
					}
				}
			}
			this.SetColumn((int)(colArray.max + 1U), null, null, null, new bool?(false), new bool?(false));
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00011D20 File Offset: 0x0000FF20
		private bool IsColumnGroupHiddenByParent(int idx)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			int num = 0;
			bool result = false;
			int num2 = this.FindEndOfColumnOutlineGroup(idx);
			if (num2 < colsArray.sizeOfColArray())
			{
				CT_Col colArray = colsArray.GetColArray(num2 + 1);
				if (this.IsAdjacentBefore(colsArray.GetColArray(num2), colArray))
				{
					num = (int)colArray.outlineLevel;
					result = colArray.hidden;
				}
			}
			int num3 = 0;
			bool result2 = false;
			int num4 = this.FindStartOfColumnOutlineGroup(idx);
			if (num4 > 0)
			{
				CT_Col colArray2 = colsArray.GetColArray(num4 - 1);
				if (this.IsAdjacentBefore(colArray2, colsArray.GetColArray(num4)))
				{
					num3 = (int)colArray2.outlineLevel;
					result2 = colArray2.hidden;
				}
			}
			if (num > num3)
			{
				return result;
			}
			return result2;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00011DC8 File Offset: 0x0000FFC8
		private int FindColInfoIdx(int columnValue, int fromColInfoIdx)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			if (columnValue < 0)
			{
				throw new ArgumentException("column parameter out of range: " + columnValue);
			}
			if (fromColInfoIdx < 0)
			{
				throw new ArgumentException("fromIdx parameter out of range: " + fromColInfoIdx);
			}
			for (int i = fromColInfoIdx; i < colsArray.sizeOfColArray(); i++)
			{
				CT_Col colArray = colsArray.GetColArray(i);
				if (this.ContainsColumn(colArray, columnValue))
				{
					return i;
				}
				if ((ulong)colArray.min > (ulong)((long)fromColInfoIdx))
				{
					break;
				}
			}
			return -1;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00011E47 File Offset: 0x00010047
		private bool ContainsColumn(CT_Col col, int columnIndex)
		{
			return (ulong)col.min <= (ulong)((long)columnIndex) && (long)columnIndex <= (long)((ulong)col.max);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00011E64 File Offset: 0x00010064
		private bool IsColumnGroupCollapsed(int idx)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			int num = this.FindEndOfColumnOutlineGroup(idx);
			int num2 = num + 1;
			if (num2 >= colsArray.sizeOfColArray())
			{
				return false;
			}
			CT_Col colArray = colsArray.GetColArray(num2);
			CT_Col colArray2 = colsArray.GetColArray(num);
			return this.IsAdjacentBefore(colArray2, colArray) && colArray.collapsed;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00011EB9 File Offset: 0x000100B9
		public void SetColumnHidden(int columnIndex, bool hidden)
		{
			this.columnHelper.SetColHidden((long)columnIndex, hidden);
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00011EC9 File Offset: 0x000100C9
		public void SetColumnWidth(int columnIndex, int width)
		{
			if (width > 65280)
			{
				throw new ArgumentException("The maximum column width for an individual cell is 255 characters.");
			}
			this.columnHelper.SetColWidth((long)columnIndex, (double)width / 256.0);
			this.columnHelper.SetCustomWidth((long)columnIndex, true);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00011F05 File Offset: 0x00010105
		public void SetDefaultColumnStyle(int column, ICellStyle style)
		{
			this.columnHelper.SetColDefaultStyle((long)column, style);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00011F15 File Offset: 0x00010115
		private CT_SheetView GetSheetTypeSheetView()
		{
			if (this.GetDefaultSheetView() == null)
			{
				this.GetSheetTypeSheetViews().SetSheetViewArray(0, new CT_SheetView());
			}
			return this.GetDefaultSheetView();
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00011F36 File Offset: 0x00010136
		public void SetRowGroupCollapsed(int rowIndex, bool collapse)
		{
			if (collapse)
			{
				this.CollapseRow(rowIndex);
				return;
			}
			this.ExpandRow(rowIndex);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00011F4C File Offset: 0x0001014C
		private void CollapseRow(int rowIndex)
		{
			XSSFRow xssfrow = (XSSFRow)this.GetRow(rowIndex);
			if (xssfrow != null)
			{
				int rowIndex2 = this.FindStartOfRowOutlineGroup(rowIndex);
				int rownum = this.WriteHidden(xssfrow, rowIndex2, true);
				if (this.GetRow(rownum) != null)
				{
					((XSSFRow)this.GetRow(rownum)).GetCTRow().collapsed = true;
					return;
				}
				XSSFRow xssfrow2 = (XSSFRow)this.CreateRow(rownum);
				xssfrow2.GetCTRow().collapsed = true;
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00011FB8 File Offset: 0x000101B8
		private int FindStartOfRowOutlineGroup(int rowIndex)
		{
			int outlineLevel = (int)((XSSFRow)this.GetRow(rowIndex)).GetCTRow().outlineLevel;
			int num = rowIndex;
			while (this.GetRow(num) != null)
			{
				if ((int)((XSSFRow)this.GetRow(num)).GetCTRow().outlineLevel < outlineLevel)
				{
					return num + 1;
				}
				num--;
			}
			return num;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0001200C File Offset: 0x0001020C
		private int WriteHidden(XSSFRow xRow, int rowIndex, bool hidden)
		{
			int outlineLevel = (int)xRow.GetCTRow().outlineLevel;
			IEnumerator rowEnumerator = this.GetRowEnumerator();
			while (rowEnumerator.MoveNext())
			{
				object obj = rowEnumerator.Current;
				xRow = (XSSFRow)obj;
				if ((int)xRow.GetCTRow().outlineLevel >= outlineLevel)
				{
					xRow.GetCTRow().hidden = hidden;
					rowIndex++;
				}
			}
			return rowIndex;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00012064 File Offset: 0x00010264
		private void ExpandRow(int rowNumber)
		{
			if (rowNumber == -1)
			{
				return;
			}
			XSSFRow xssfrow = (XSSFRow)this.GetRow(rowNumber);
			if (!xssfrow.GetCTRow().IsSetHidden())
			{
				return;
			}
			int num = this.FindStartOfRowOutlineGroup(rowNumber);
			int num2 = this.FindEndOfRowOutlineGroup(rowNumber);
			if (!this.IsRowGroupHiddenByParent(rowNumber))
			{
				for (int i = num; i < num2; i++)
				{
					if (xssfrow.GetCTRow().outlineLevel == ((XSSFRow)this.GetRow(i)).GetCTRow().outlineLevel)
					{
						((XSSFRow)this.GetRow(i)).GetCTRow().unsetHidden();
					}
					else if (!this.IsRowGroupCollapsed(i))
					{
						((XSSFRow)this.GetRow(i)).GetCTRow().unsetHidden();
					}
				}
			}
			xssfrow = (this.GetRow(num2) as XSSFRow);
			if (xssfrow != null)
			{
				CT_Row ctrow = xssfrow.GetCTRow();
				if (ctrow.collapsed)
				{
					ctrow.UnsetCollapsed();
				}
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00012138 File Offset: 0x00010338
		public int FindEndOfRowOutlineGroup(int row)
		{
			int outlineLevel = (int)((XSSFRow)this.GetRow(row)).GetCTRow().outlineLevel;
			int num = row;
			while (num < this.LastRowNum && this.GetRow(num) != null && (int)((XSSFRow)this.GetRow(num)).GetCTRow().outlineLevel >= outlineLevel)
			{
				num++;
			}
			return num;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00012190 File Offset: 0x00010390
		private bool IsRowGroupHiddenByParent(int row)
		{
			int rownum = this.FindEndOfRowOutlineGroup(row);
			int num;
			bool result;
			if (this.GetRow(rownum) == null)
			{
				num = 0;
				result = false;
			}
			else
			{
				num = (int)((XSSFRow)this.GetRow(rownum)).GetCTRow().outlineLevel;
				result = ((XSSFRow)this.GetRow(rownum)).GetCTRow().hidden;
			}
			int num2 = this.FindStartOfRowOutlineGroup(row);
			int num3;
			bool result2;
			if (num2 < 0 || this.GetRow(num2) == null)
			{
				num3 = 0;
				result2 = false;
			}
			else
			{
				num3 = (int)((XSSFRow)this.GetRow(num2)).GetCTRow().outlineLevel;
				result2 = ((XSSFRow)this.GetRow(num2)).GetCTRow().hidden;
			}
			if (num > num3)
			{
				return result;
			}
			return result2;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0001223C File Offset: 0x0001043C
		private bool IsRowGroupCollapsed(int row)
		{
			int rownum = this.FindEndOfRowOutlineGroup(row) + 1;
			return this.GetRow(rownum) != null && ((XSSFRow)this.GetRow(rownum)).GetCTRow().collapsed;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00012274 File Offset: 0x00010474
		public void SetZoom(int numerator, int denominator)
		{
			int zoom = 100 * numerator / denominator;
			this.SetZoom(zoom);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0001228F File Offset: 0x0001048F
		public void SetZoom(int scale)
		{
			if (scale < 10 || scale > 400)
			{
				throw new ArgumentException("Valid scale values range from 10 to 400");
			}
			this.GetSheetTypeSheetView().zoomScale = (uint)scale;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x000122B5 File Offset: 0x000104B5
		public void ShiftRows(int startRow, int endRow, int n)
		{
			this.ShiftRows(startRow, endRow, n, false, false);
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x000122C4 File Offset: 0x000104C4
		public void ShiftRows(int startRow, int endRow, int n, bool copyRowHeight, bool resetOriginalRowHeight)
		{
			XSSFVMLDrawing vmldrawing = this.GetVMLDrawing(false);
			List<int> list = new List<int>();
			List<CT_Comment> list2 = new List<CT_Comment>();
			List<CT_Row> list3 = new List<CT_Row>();
			foreach (KeyValuePair<int, XSSFRow> keyValuePair in this._rows)
			{
				XSSFRow value = keyValuePair.Value;
				int rowNum = value.RowNum;
				if (this.ShouldRemoveRow(startRow, endRow, n, rowNum))
				{
					int index = this._rows.IndexOfValue(value);
					list3.Add(this.worksheet.sheetData.GetRowArray(index));
					list.Add(keyValuePair.Key);
					list2.Clear();
					if (this.sheetComments != null)
					{
						CT_CommentList commentList = this.sheetComments.GetCTComments().commentList;
						foreach (CT_Comment ct_Comment in commentList.comment)
						{
							string @ref = ct_Comment.@ref;
							CellReference cellReference = new CellReference(@ref);
							if (cellReference.Row == rowNum)
							{
								list2.Add(ct_Comment);
							}
						}
					}
					foreach (CT_Comment ct_Comment2 in list2)
					{
						this.sheetComments.RemoveComment(ct_Comment2.@ref);
						CellReference cellReference2 = new CellReference(ct_Comment2.@ref);
						vmldrawing.RemoveCommentShape(cellReference2.Row, (int)cellReference2.Col);
					}
				}
			}
			foreach (int key in list)
			{
				this._rows.Remove(key);
			}
			this.worksheet.sheetData.RemoveRows(list3);
			SortedDictionary<XSSFComment, int> sortedDictionary = new SortedDictionary<XSSFComment, int>(new XSSFSheet.ShiftCommentComparator(n));
			foreach (KeyValuePair<int, XSSFRow> keyValuePair2 in this._rows)
			{
				XSSFRow value2 = keyValuePair2.Value;
				int rowNum2 = value2.RowNum;
				if (this.sheetComments != null)
				{
					int num = this.ShiftedRowNum(startRow, endRow, n, rowNum2);
					if (num != rowNum2)
					{
						CT_CommentList commentList2 = this.sheetComments.GetCTComments().commentList;
						foreach (CT_Comment ct_Comment3 in commentList2.comment)
						{
							string ref2 = ct_Comment3.@ref;
							CellReference cellReference3 = new CellReference(ref2);
							if (cellReference3.Row == rowNum2)
							{
								XSSFComment key2 = new XSSFComment(this.sheetComments, ct_Comment3, (vmldrawing == null) ? null : vmldrawing.FindCommentShape(rowNum2, (int)cellReference3.Col));
								if (sortedDictionary.ContainsKey(key2))
								{
									sortedDictionary[key2] = num;
								}
								else
								{
									sortedDictionary.Add(key2, num);
								}
							}
						}
					}
				}
				if (rowNum2 >= startRow && rowNum2 <= endRow)
				{
					if (!copyRowHeight)
					{
						value2.Height = -1;
					}
					value2.Shift(n);
				}
			}
			foreach (KeyValuePair<XSSFComment, int> keyValuePair3 in sortedDictionary)
			{
				keyValuePair3.Key.Row = keyValuePair3.Value;
			}
			XSSFRowShifter xssfrowShifter = new XSSFRowShifter(this);
			int sheetIndex = this.Workbook.GetSheetIndex(this);
			string sheetName = this.Workbook.GetSheetName(sheetIndex);
			FormulaShifter shifter = FormulaShifter.CreateForRowShift(sheetIndex, sheetName, startRow, endRow, n);
			xssfrowShifter.UpdateNamedRanges(shifter);
			xssfrowShifter.UpdateFormulas(shifter);
			xssfrowShifter.ShiftMerged(startRow, endRow, n);
			xssfrowShifter.UpdateConditionalFormatting(shifter);
			SortedList<int, XSSFRow> sortedList = new SortedList<int, XSSFRow>();
			foreach (XSSFRow xssfrow in this._rows.Values)
			{
				sortedList.Add(xssfrow.RowNum, xssfrow);
			}
			this._rows = sortedList;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00012788 File Offset: 0x00010988
		private int ShiftedRowNum(int startRow, int endRow, int n, int rownum)
		{
			if (rownum < startRow && (n > 0 || startRow - rownum > n))
			{
				return rownum;
			}
			if (rownum > endRow && (n < 0 || rownum - endRow > n))
			{
				return rownum;
			}
			if (rownum < startRow)
			{
				return rownum + (endRow - startRow);
			}
			if (rownum > endRow)
			{
				return rownum - (endRow - startRow);
			}
			return rownum + n;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000127D8 File Offset: 0x000109D8
		public void ShowInPane(short toprow, short leftcol)
		{
			CellReference cellReference = new CellReference((int)toprow, leftcol);
			string topLeftCell = cellReference.FormatAsString();
			this.GetPane().topLeftCell = topLeftCell;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00012800 File Offset: 0x00010A00
		public void UngroupColumn(int fromColumn, int toColumn)
		{
			CT_Cols colsArray = this.worksheet.GetColsArray(0);
			for (int i = fromColumn; i <= toColumn; i++)
			{
				CT_Col column = this.columnHelper.GetColumn((long)i, false);
				if (column != null)
				{
					short outlineLevel = (short)column.outlineLevel;
					column.outlineLevel = (byte)(outlineLevel - 1);
					i = (int)column.max;
					if (column.outlineLevel <= 0)
					{
						int indexOfColumn = this.columnHelper.GetIndexOfColumn(colsArray, column);
						this.worksheet.GetColsArray(0).RemoveCol(indexOfColumn);
					}
				}
			}
			this.worksheet.SetColsArray(0, colsArray);
			this.SetSheetFormatPrOutlineLevelCol();
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00012890 File Offset: 0x00010A90
		public void UngroupRow(int fromRow, int toRow)
		{
			for (int i = fromRow; i <= toRow; i++)
			{
				XSSFRow xssfrow = (XSSFRow)this.GetRow(i);
				if (xssfrow != null)
				{
					CT_Row ctrow = xssfrow.GetCTRow();
					short outlineLevel = (short)ctrow.outlineLevel;
					ctrow.outlineLevel = (byte)(outlineLevel - 1);
					if (ctrow.outlineLevel == 0 && xssfrow.FirstCellNum == -1)
					{
						this.RemoveRow(xssfrow);
					}
				}
			}
			this.SetSheetFormatPrOutlineLevelRow();
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x000128F0 File Offset: 0x00010AF0
		private void SetSheetFormatPrOutlineLevelRow()
		{
			short maxOutlineLevelRows = this.GetMaxOutlineLevelRows();
			this.GetSheetTypeSheetFormatPr().outlineLevelRow = (byte)maxOutlineLevelRows;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00012914 File Offset: 0x00010B14
		private void SetSheetFormatPrOutlineLevelCol()
		{
			short maxOutlineLevelCols = this.GetMaxOutlineLevelCols();
			this.GetSheetTypeSheetFormatPr().outlineLevelCol = (byte)maxOutlineLevelCols;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00012935 File Offset: 0x00010B35
		private CT_SheetViews GetSheetTypeSheetViews()
		{
			if (this.worksheet.sheetViews == null)
			{
				this.worksheet.sheetViews = new CT_SheetViews();
				this.worksheet.sheetViews.AddNewSheetView();
			}
			return this.worksheet.sheetViews;
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00012970 File Offset: 0x00010B70
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00012990 File Offset: 0x00010B90
		public bool IsSelected
		{
			get
			{
				CT_SheetView defaultSheetView = this.GetDefaultSheetView();
				return defaultSheetView != null && defaultSheetView.tabSelected;
			}
			set
			{
				CT_SheetViews sheetTypeSheetViews = this.GetSheetTypeSheetViews();
				foreach (CT_SheetView ct_SheetView in sheetTypeSheetViews.sheetView)
				{
					ct_SheetView.tabSelected = value;
				}
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x000129EC File Offset: 0x00010BEC
		public static void SetCellComment(string cellRef, XSSFComment comment)
		{
			CellReference cellReference = new CellReference(cellRef);
			comment.Row = cellReference.Row;
			comment.Column = (int)cellReference.Col;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00012A18 File Offset: 0x00010C18
		public void AddHyperlink(XSSFHyperlink hyperlink)
		{
			this.hyperlinks.Add(hyperlink);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00012A28 File Offset: 0x00010C28
		public void RemoveHyperlink(int row, int column)
		{
			string value = new CellReference(row, column).FormatAsString();
			for (int i = 0; i < this.hyperlinks.Count; i++)
			{
				XSSFHyperlink xssfhyperlink = this.hyperlinks[i];
				if (xssfhyperlink.GetCellRef().Equals(value))
				{
					this.hyperlinks.RemoveAt(i);
					return;
				}
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00012A80 File Offset: 0x00010C80
		public string ActiveCell
		{
			get
			{
				return this.GetSheetTypeSelection().activeCell;
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00012A90 File Offset: 0x00010C90
		public void SetActiveCell(string cellref)
		{
			CT_Selection sheetTypeSelection = this.GetSheetTypeSelection();
			sheetTypeSelection.activeCell = cellref;
			sheetTypeSelection.SetSqref(new string[]
			{
				cellref
			});
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00012AC0 File Offset: 0x00010CC0
		public void SetActiveCell(int row, int column)
		{
			CellReference cellReference = new CellReference(row, column);
			this.SetActiveCell(cellReference.FormatAsString());
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00012AE1 File Offset: 0x00010CE1
		public bool HasComments
		{
			get
			{
				return this.sheetComments != null && this.sheetComments.GetNumberOfComments() > 0;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00012AFB File Offset: 0x00010CFB
		internal int NumberOfComments
		{
			get
			{
				if (this.sheetComments == null)
				{
					return 0;
				}
				return this.sheetComments.GetNumberOfComments();
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00012B12 File Offset: 0x00010D12
		private CT_Selection GetSheetTypeSelection()
		{
			if (this.GetSheetTypeSheetView().SizeOfSelectionArray() == 0)
			{
				this.GetSheetTypeSheetView().InsertNewSelection(0);
			}
			return this.GetSheetTypeSheetView().GetSelectionArray(0);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00012B3C File Offset: 0x00010D3C
		private CT_SheetView GetDefaultSheetView()
		{
			CT_SheetViews sheetTypeSheetViews = this.GetSheetTypeSheetViews();
			int num = (sheetTypeSheetViews == null) ? 0 : sheetTypeSheetViews.sizeOfSheetViewArray();
			if (num == 0)
			{
				return null;
			}
			return sheetTypeSheetViews.GetSheetViewArray(num - 1);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00012B6C File Offset: 0x00010D6C
		protected internal CommentsTable GetCommentsTable(bool create)
		{
			if (this.sheetComments == null && create)
			{
				try
				{
					this.sheetComments = (CommentsTable)base.CreateRelationship(XSSFRelation.SHEET_COMMENTS, XSSFFactory.GetInstance(), (int)this.sheet.sheetId);
				}
				catch (PartAlreadyExistsException)
				{
					this.sheetComments = (CommentsTable)base.CreateRelationship(XSSFRelation.SHEET_COMMENTS, XSSFFactory.GetInstance(), -1);
				}
			}
			return this.sheetComments;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00012BE4 File Offset: 0x00010DE4
		private CT_PageSetUpPr GetSheetTypePageSetUpPr()
		{
			CT_SheetPr sheetTypeSheetPr = this.GetSheetTypeSheetPr();
			if (!sheetTypeSheetPr.IsSetPageSetUpPr())
			{
				return sheetTypeSheetPr.AddNewPageSetUpPr();
			}
			return sheetTypeSheetPr.pageSetUpPr;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00012C0D File Offset: 0x00010E0D
		private bool ShouldRemoveRow(int startRow, int endRow, int n, int rownum)
		{
			if (rownum >= startRow + n && rownum <= endRow + n)
			{
				if (n > 0 && rownum > endRow)
				{
					return true;
				}
				if (n < 0 && rownum < startRow)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00012C34 File Offset: 0x00010E34
		private CT_Pane GetPane()
		{
			if (this.GetDefaultSheetView().pane == null)
			{
				this.GetDefaultSheetView().AddNewPane();
			}
			return this.GetDefaultSheetView().pane;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00012C5A File Offset: 0x00010E5A
		internal CT_CellFormula GetSharedFormula(int sid)
		{
			return this.sharedFormulas[sid];
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00012C68 File Offset: 0x00010E68
		internal void OnReadCell(XSSFCell cell)
		{
			CT_Cell ctcell = cell.GetCTCell();
			CT_CellFormula f = ctcell.f;
			if (f != null && f.t == ST_CellFormulaType.shared && f.isSetRef() && f.Value != null)
			{
				CT_CellFormula ct_CellFormula = f.Copy();
				CellRangeAddress cellRangeAddress = CellRangeAddress.ValueOf(ct_CellFormula.@ref);
				CellReference cellReference = new CellReference(cell);
				if ((int)cellReference.Col > cellRangeAddress.FirstColumn || cellReference.Row > cellRangeAddress.FirstRow)
				{
					string @ref = new CellRangeAddress(Math.Max(cellReference.Row, cellRangeAddress.FirstRow), cellRangeAddress.LastRow, Math.Max((int)cellReference.Col, cellRangeAddress.FirstColumn), cellRangeAddress.LastColumn).FormatAsString();
					ct_CellFormula.@ref = @ref;
				}
				this.sharedFormulas[(int)f.si] = ct_CellFormula;
			}
			if (f != null && f.t == ST_CellFormulaType.array && f.@ref != null)
			{
				this.arrayFormulas.Add(CellRangeAddress.ValueOf(f.@ref));
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00012D64 File Offset: 0x00010F64
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.Write(outputStream);
			outputStream.Close();
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00012D8C File Offset: 0x00010F8C
		internal virtual void Write(Stream stream)
		{
			bool flag = false;
			if (this.worksheet.sizeOfColsArray() == 1)
			{
				CT_Cols colsArray = this.worksheet.GetColsArray(0);
				if (colsArray.sizeOfColArray() == 0)
				{
					flag = true;
					this.worksheet.SetColsArray(null);
				}
				else
				{
					this.SetColWidthAttribute(colsArray);
				}
			}
			if (this.hyperlinks.Count > 0)
			{
				if (this.worksheet.hyperlinks == null)
				{
					this.worksheet.AddNewHyperlinks();
				}
				CT_Hyperlink[] array = new CT_Hyperlink[this.hyperlinks.Count];
				for (int i = 0; i < array.Length; i++)
				{
					XSSFHyperlink xssfhyperlink = this.hyperlinks[i];
					xssfhyperlink.GenerateRelationIfNeeded(base.GetPackagePart());
					array[i] = xssfhyperlink.GetCTHyperlink();
				}
				this.worksheet.hyperlinks.SetHyperlinkArray(array);
			}
			foreach (XSSFRow xssfrow in this._rows.Values)
			{
				xssfrow.OnDocumentWrite();
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary[ST_RelationshipId.NamespaceURI] = "r";
			new WorksheetDocument(this.worksheet).Save(stream);
			if (flag)
			{
				this.worksheet.AddNewCols();
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00012ED4 File Offset: 0x000110D4
		public bool IsAutoFilterLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.autoFilter;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00012EF6 File Offset: 0x000110F6
		public bool IsDeleteColumnsLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.deleteColumns;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00012F18 File Offset: 0x00011118
		public bool IsDeleteRowsLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.deleteRows;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00012F3A File Offset: 0x0001113A
		public bool IsFormatCellsLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.formatCells;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x00012F5C File Offset: 0x0001115C
		public bool IsFormatColumnsLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.formatColumns;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00012F7E File Offset: 0x0001117E
		public bool IsFormatRowsLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.formatRows;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00012FA0 File Offset: 0x000111A0
		public bool IsInsertColumnsLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.insertColumns;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00012FC2 File Offset: 0x000111C2
		public bool IsInsertHyperlinksLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.insertHyperlinks;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00012FE4 File Offset: 0x000111E4
		public bool IsInsertRowsLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.insertRows;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00013006 File Offset: 0x00011206
		public bool IsPivotTablesLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.pivotTables;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00013028 File Offset: 0x00011228
		public bool IsSortLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.sort;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0001304A File Offset: 0x0001124A
		public bool IsObjectsLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.objects;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x0001306C File Offset: 0x0001126C
		public bool IsScenariosLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.scenarios;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0001308E File Offset: 0x0001128E
		public bool IsSelectLockedCellsLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.selectLockedCells;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x000130B0 File Offset: 0x000112B0
		public bool IsSelectUnlockedCellsLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.selectUnlockedCells;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x000130D2 File Offset: 0x000112D2
		public bool IsSheetLocked
		{
			get
			{
				this.CreateProtectionFieldIfNotPresent();
				return this.sheetProtectionEnabled() && this.worksheet.sheetProtection.sheet;
			}
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x000130F4 File Offset: 0x000112F4
		public void EnableLocking()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.sheet = true;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0001310D File Offset: 0x0001130D
		public void DisableLocking()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.sheet = false;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00013126 File Offset: 0x00011326
		public void LockAutoFilter()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.autoFilter = true;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0001313F File Offset: 0x0001133F
		public void UnlockAutoFilter()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.autoFilter = false;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00013158 File Offset: 0x00011358
		public void LockDeleteColumns()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.deleteColumns = true;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00013171 File Offset: 0x00011371
		public void UnlockDeleteColumns()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.deleteColumns = false;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001318A File Offset: 0x0001138A
		public void LockDeleteRows()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.deleteRows = true;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000131A3 File Offset: 0x000113A3
		public void UnlockDeleteRows()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.deleteRows = false;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x000131BC File Offset: 0x000113BC
		public void LockFormatCells()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.formatCells = true;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x000131D5 File Offset: 0x000113D5
		public void UnlockFormatCells()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.formatCells = false;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x000131EE File Offset: 0x000113EE
		public void LockFormatColumns()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.formatColumns = true;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00013207 File Offset: 0x00011407
		public void UnlockFormatColumns()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.formatColumns = false;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00013220 File Offset: 0x00011420
		public void LockFormatRows()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.formatRows = true;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00013239 File Offset: 0x00011439
		public void UnlockFormatRows()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.formatRows = false;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00013252 File Offset: 0x00011452
		public void LockInsertColumns()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.insertColumns = true;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001326B File Offset: 0x0001146B
		public void UnlockInsertColumns()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.insertColumns = false;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00013284 File Offset: 0x00011484
		public void LockInsertHyperlinks()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.insertHyperlinks = true;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001329D File Offset: 0x0001149D
		public void UnlockInsertHyperlinks()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.insertHyperlinks = false;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x000132B6 File Offset: 0x000114B6
		public void LockInsertRows()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.insertRows = true;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x000132CF File Offset: 0x000114CF
		public void UnlockInsertRows()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.insertRows = false;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x000132E8 File Offset: 0x000114E8
		public void LockPivotTables()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.pivotTables = true;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00013301 File Offset: 0x00011501
		public void UnlockPivotTables()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.pivotTables = false;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0001331A File Offset: 0x0001151A
		public void LockSort()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.sort = true;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00013333 File Offset: 0x00011533
		public void UnlockSort()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.sort = false;
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0001334C File Offset: 0x0001154C
		public void LockObjects()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.objects = true;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00013365 File Offset: 0x00011565
		public void UnlockObjects()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.objects = false;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001337E File Offset: 0x0001157E
		public void LockScenarios()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.scenarios = true;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00013397 File Offset: 0x00011597
		public void UnlockScenarios()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.scenarios = false;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x000133B0 File Offset: 0x000115B0
		public void LockSelectLockedCells()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.selectLockedCells = true;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000133C9 File Offset: 0x000115C9
		public void UnlockSelectLockedCells()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.selectLockedCells = false;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x000133E2 File Offset: 0x000115E2
		public void LockSelectUnlockedCells()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.selectUnlockedCells = true;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000133FB File Offset: 0x000115FB
		public void UnlockSelectUnlockedCells()
		{
			this.CreateProtectionFieldIfNotPresent();
			this.worksheet.sheetProtection.selectUnlockedCells = false;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00013414 File Offset: 0x00011614
		private void CreateProtectionFieldIfNotPresent()
		{
			if (this.worksheet.sheetProtection == null)
			{
				this.worksheet.sheetProtection = new CT_SheetProtection();
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00013433 File Offset: 0x00011633
		private bool sheetProtectionEnabled()
		{
			return this.worksheet.sheetProtection.sheet;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00013448 File Offset: 0x00011648
		internal bool IsCellInArrayFormulaContext(ICell cell)
		{
			foreach (CellRangeAddress cellRangeAddress in this.arrayFormulas)
			{
				if (cellRangeAddress.IsInRange(cell.RowIndex, cell.ColumnIndex))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000134B0 File Offset: 0x000116B0
		internal XSSFCell GetFirstCellInArrayFormula(ICell cell)
		{
			foreach (CellRangeAddress cellRangeAddress in this.arrayFormulas)
			{
				if (cellRangeAddress.IsInRange(cell.RowIndex, cell.ColumnIndex))
				{
					return (XSSFCell)this.GetRow(cellRangeAddress.FirstRow).GetCell(cellRangeAddress.FirstColumn);
				}
			}
			return null;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00013534 File Offset: 0x00011734
		private ICellRange<ICell> GetCellRange(CellRangeAddress range)
		{
			int firstRow = range.FirstRow;
			int firstColumn = range.FirstColumn;
			int lastRow = range.LastRow;
			int lastColumn = range.LastColumn;
			int num = lastRow - firstRow + 1;
			int num2 = lastColumn - firstColumn + 1;
			List<ICell> list = new List<ICell>(num * num2);
			for (int i = firstRow; i <= lastRow; i++)
			{
				for (int j = firstColumn; j <= lastColumn; j++)
				{
					IRow row = this.GetRow(i);
					if (row == null)
					{
						row = this.CreateRow(i);
					}
					ICell cell = row.GetCell(j);
					if (cell == null)
					{
						cell = row.CreateCell(j);
					}
					list.Add(cell);
				}
			}
			return SSCellRange<ICell>.Create(firstRow, firstColumn, num, num2, list, typeof(ICell));
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x000135EC File Offset: 0x000117EC
		public ICellRange<ICell> SetArrayFormula(string formula, CellRangeAddress range)
		{
			ICellRange<ICell> cellRange = this.GetCellRange(range);
			ICell topLeftCell = cellRange.TopLeftCell;
			((XSSFCell)topLeftCell).SetCellArrayFormula(formula, range);
			this.arrayFormulas.Add(range);
			return cellRange;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00013624 File Offset: 0x00011824
		public ICellRange<ICell> RemoveArrayFormula(ICell cell)
		{
			if (cell.Sheet != this)
			{
				throw new ArgumentException("Specified cell does not belong to this sheet.");
			}
			foreach (CellRangeAddress cellRangeAddress in this.arrayFormulas)
			{
				if (cellRangeAddress.IsInRange(cell.RowIndex, cell.ColumnIndex))
				{
					this.arrayFormulas.Remove(cellRangeAddress);
					ICellRange<ICell> cellRange = this.GetCellRange(cellRangeAddress);
					foreach (ICell cell2 in cellRange)
					{
						cell2.SetCellType(CellType.BLANK);
					}
					return cellRange;
				}
			}
			string r = ((XSSFCell)cell).GetCTCell().r;
			throw new ArgumentException("Cell " + r + " is not part of an array formula.");
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00013718 File Offset: 0x00011918
		public IDataValidationHelper GetDataValidationHelper()
		{
			return this.dataValidationHelper;
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00013720 File Offset: 0x00011920
		public List<IDataValidation> GetDataValidations()
		{
			List<IDataValidation> list = new List<IDataValidation>();
			CT_DataValidations dataValidations = this.worksheet.dataValidations;
			if (dataValidations != null && dataValidations.count > 0U)
			{
				foreach (CT_DataValidation ct_DataValidation in dataValidations.dataValidation)
				{
					CellRangeAddressList cellRangeAddressList = new CellRangeAddressList();
					string[] array = ct_DataValidation.sqref.Split(new char[]
					{
						' '
					});
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i].Length != 0)
						{
							string[] array2 = array[i].Split(new char[]
							{
								':'
							});
							CellReference cellReference = new CellReference(array2[0]);
							CellReference cellReference2 = (array2.Length > 1) ? new CellReference(array2[1]) : cellReference;
							CellRangeAddress cra = new CellRangeAddress(cellReference.Row, cellReference2.Row, (int)cellReference.Col, (int)cellReference2.Col);
							cellRangeAddressList.AddCellRangeAddress(cra);
						}
					}
					XSSFDataValidation item = new XSSFDataValidation(cellRangeAddressList, ct_DataValidation);
					list.Add(item);
				}
			}
			return list;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00013858 File Offset: 0x00011A58
		public void AddValidationData(IDataValidation dataValidation)
		{
			XSSFDataValidation xssfdataValidation = (XSSFDataValidation)dataValidation;
			CT_DataValidations ct_DataValidations = this.worksheet.dataValidations;
			if (ct_DataValidations == null)
			{
				ct_DataValidations = this.worksheet.AddNewDataValidations();
			}
			int num = ct_DataValidations.sizeOfDataValidationArray();
			CT_DataValidation ct_DataValidation = ct_DataValidations.AddNewDataValidation();
			ct_DataValidation.Set(xssfdataValidation.GetCTDataValidation());
			ct_DataValidations.count = (uint)(num + 1);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000138AC File Offset: 0x00011AAC
		public IAutoFilter SetAutoFilter(CellRangeAddress range)
		{
			CT_AutoFilter ct_AutoFilter = this.worksheet.autoFilter;
			if (ct_AutoFilter == null)
			{
				ct_AutoFilter = this.worksheet.AddNewAutoFilter();
			}
			CellRangeAddress cellRangeAddress = new CellRangeAddress(range.FirstRow, range.LastRow, range.FirstColumn, range.LastColumn);
			string @ref = cellRangeAddress.FormatAsString();
			ct_AutoFilter.@ref = @ref;
			XSSFWorkbook xssfworkbook = (XSSFWorkbook)this.Workbook;
			int sheetIndex = this.Workbook.GetSheetIndex(this);
			XSSFName xssfname = xssfworkbook.GetBuiltInName(XSSFName.BUILTIN_FILTER_DB, sheetIndex);
			if (xssfname == null)
			{
				xssfname = xssfworkbook.CreateBuiltInName(XSSFName.BUILTIN_FILTER_DB, sheetIndex);
			}
			xssfname.GetCTName().hidden = true;
			CellReference cellReference = new CellReference(this.SheetName, range.FirstRow, range.FirstColumn, true, true);
			CellReference cellReference2 = new CellReference(null, range.LastRow, range.LastColumn, true, true);
			string refersToFormula = cellReference.FormatAsString() + ":" + cellReference2.FormatAsString();
			xssfname.RefersToFormula = refersToFormula;
			return new XSSFAutoFilter(this);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x000139A4 File Offset: 0x00011BA4
		public XSSFTable CreateTable()
		{
			if (!this.worksheet.IsSetTableParts())
			{
				this.worksheet.AddNewTableParts();
			}
			CT_TableParts tableParts = this.worksheet.tableParts;
			CT_TablePart ct_TablePart = tableParts.AddNewTablePart();
			int idx = base.GetPackagePart().Package.GetPartsByContentType(XSSFRelation.TABLE.ContentType).Count + 1;
			XSSFTable xssftable = (XSSFTable)base.CreateRelationship(XSSFRelation.TABLE, XSSFFactory.GetInstance(), idx);
			ct_TablePart.id = xssftable.GetPackageRelationship().Id;
			this.tables[ct_TablePart.id] = xssftable;
			return xssftable;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00013A3C File Offset: 0x00011C3C
		public List<XSSFTable> GetTables()
		{
			return new List<XSSFTable>(this.tables.Values);
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00013A5B File Offset: 0x00011C5B
		public ISheetConditionalFormatting SheetConditionalFormatting
		{
			get
			{
				return new XSSFSheetConditionalFormatting(this);
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00013A64 File Offset: 0x00011C64
		public void SetTabColor(int colorIndex)
		{
			CT_SheetPr ct_SheetPr = this.worksheet.sheetPr;
			if (ct_SheetPr == null)
			{
				ct_SheetPr = this.worksheet.AddNewSheetPr();
			}
			ct_SheetPr.tabColor = new CT_Color
			{
				indexed = (uint)colorIndex
			};
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00013AA0 File Offset: 0x00011CA0
		public IDrawing DrawingPatriarch
		{
			get
			{
				if (this.drawing == null)
				{
					CT_Drawing ctdrawing = this.GetCTDrawing();
					if (ctdrawing == null)
					{
						return null;
					}
					foreach (POIXMLDocumentPart poixmldocumentPart in base.GetRelations())
					{
						if (poixmldocumentPart is XSSFDrawing)
						{
							XSSFDrawing xssfdrawing = (XSSFDrawing)poixmldocumentPart;
							string id = xssfdrawing.GetPackageRelationship().Id;
							if (id.Equals(ctdrawing.id))
							{
								this.drawing = xssfdrawing;
								break;
							}
							break;
						}
					}
				}
				return this.drawing;
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00013B3C File Offset: 0x00011D3C
		public IEnumerator GetEnumerator()
		{
			return this._rows.Values.GetEnumerator();
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00013B4E File Offset: 0x00011D4E
		public IEnumerator GetRowEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00013B56 File Offset: 0x00011D56
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00013B5E File Offset: 0x00011D5E
		public bool IsActive
		{
			get
			{
				return this.IsSelected;
			}
			set
			{
				this.IsSelected = value;
			}
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00013B68 File Offset: 0x00011D68
		public bool IsMergedRegion(CellRangeAddress mergedRegion)
		{
			if (this.worksheet.mergeCells == null || this.worksheet.mergeCells.mergeCell == null)
			{
				return false;
			}
			foreach (CT_MergeCell ct_MergeCell in this.worksheet.mergeCells.mergeCell)
			{
				if (!string.IsNullOrEmpty(ct_MergeCell.@ref))
				{
					CellRangeAddress cellRangeAddress = CellRangeAddress.ValueOf(ct_MergeCell.@ref);
					if (cellRangeAddress.FirstColumn <= mergedRegion.FirstColumn && cellRangeAddress.LastColumn >= mergedRegion.LastColumn && cellRangeAddress.FirstRow <= mergedRegion.FirstRow && cellRangeAddress.LastRow >= mergedRegion.LastRow)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00013C38 File Offset: 0x00011E38
		public void SetActive(bool value)
		{
			this.IsSelected = value;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00013C41 File Offset: 0x00011E41
		public void SetActiveCellRange(List<CellRangeAddress8Bit> cellranges, int activeRange, int activeRow, int activeColumn)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00013C48 File Offset: 0x00011E48
		public void SetActiveCellRange(int firstRow, int lastRow, int firstColumn, int lastColumn)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00013C4F File Offset: 0x00011E4F
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00013C56 File Offset: 0x00011E56
		public short TabColorIndex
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

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00013C60 File Offset: 0x00011E60
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00013C80 File Offset: 0x00011E80
		public bool IsRightToLeft
		{
			get
			{
				CT_SheetView defaultSheetView = this.GetDefaultSheetView();
				return defaultSheetView != null && defaultSheetView.rightToLeft;
			}
			set
			{
				CT_SheetView defaultSheetView = this.GetDefaultSheetView();
				defaultSheetView.rightToLeft = value;
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00013C9B File Offset: 0x00011E9B
		public IRow CopyRow(int sourceIndex, int targetIndex)
		{
			return SheetUtil.CopyRow(this, sourceIndex, targetIndex);
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00013CA5 File Offset: 0x00011EA5
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00013CB0 File Offset: 0x00011EB0
		public CellRangeAddress RepeatingRows
		{
			get
			{
				return this.GetRepeatingRowsOrColums(true);
			}
			set
			{
				CellRangeAddress repeatingColumns = this.RepeatingColumns;
				this.SetRepeatingRowsAndColumns(value, repeatingColumns);
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00013CCC File Offset: 0x00011ECC
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x00013CD8 File Offset: 0x00011ED8
		public CellRangeAddress RepeatingColumns
		{
			get
			{
				return this.GetRepeatingRowsOrColums(false);
			}
			set
			{
				CellRangeAddress repeatingRows = this.RepeatingRows;
				this.SetRepeatingRowsAndColumns(repeatingRows, value);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x00013CF4 File Offset: 0x00011EF4
		private CT_Pane Pane
		{
			get
			{
				if (this.GetDefaultSheetView().pane == null)
				{
					this.GetDefaultSheetView().AddNewPane();
				}
				return this.GetDefaultSheetView().pane;
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00013D1C File Offset: 0x00011F1C
		public void ShowInPane(int toprow, int leftcol)
		{
			CellReference cellReference = new CellReference(toprow, leftcol);
			string topLeftCell = cellReference.FormatAsString();
			this.Pane.topLeftCell = topLeftCell;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00013D44 File Offset: 0x00011F44
		private void SetRepeatingRowsAndColumns(CellRangeAddress rowDef, CellRangeAddress colDef)
		{
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			int num4 = -1;
			if (rowDef != null)
			{
				num3 = rowDef.FirstRow;
				num4 = rowDef.LastRow;
				if ((num3 == -1 && num4 != -1) || num3 < -1 || num4 < -1 || num3 > num4)
				{
					throw new ArgumentException("Invalid row range specification");
				}
			}
			if (colDef != null)
			{
				num = colDef.FirstColumn;
				num2 = colDef.LastColumn;
				if ((num == -1 && num2 != -1) || num < -1 || num2 < -1 || num > num2)
				{
					throw new ArgumentException("Invalid column range specification");
				}
			}
			int sheetIndex = this.Workbook.GetSheetIndex(this);
			bool flag = rowDef == null && colDef == null;
			XSSFWorkbook xssfworkbook = this.Workbook as XSSFWorkbook;
			if (xssfworkbook == null)
			{
				throw new RuntimeException("Workbook should not be null");
			}
			XSSFName xssfname = xssfworkbook.GetBuiltInName(XSSFName.BUILTIN_PRINT_TITLE, sheetIndex);
			if (flag)
			{
				if (xssfname != null)
				{
					xssfworkbook.RemoveName(xssfname);
				}
				return;
			}
			if (xssfname == null)
			{
				xssfname = xssfworkbook.CreateBuiltInName(XSSFName.BUILTIN_PRINT_TITLE, sheetIndex);
			}
			string referenceBuiltInRecord = XSSFSheet.GetReferenceBuiltInRecord(xssfname.SheetName, num, num2, num3, num4);
			xssfname.RefersToFormula = referenceBuiltInRecord;
			if (this.worksheet.IsSetPageSetup() && this.worksheet.IsSetPageMargins())
			{
				return;
			}
			this.PrintSetup.ValidSettings = false;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00013E68 File Offset: 0x00012068
		private static string GetReferenceBuiltInRecord(string sheetName, int startC, int endC, int startR, int endR)
		{
			CellReference cellReference = new CellReference(sheetName, 0, startC, true, true);
			CellReference cellReference2 = new CellReference(sheetName, 0, endC, true, true);
			CellReference cellReference3 = new CellReference(sheetName, startR, 0, true, true);
			CellReference cellReference4 = new CellReference(sheetName, endR, 0, true, true);
			string text = SheetNameFormatter.Format(sheetName);
			string value = "";
			string text2 = "";
			if (startC != -1 || endC != -1)
			{
				value = string.Concat(new string[]
				{
					text,
					"!$",
					cellReference.CellRefParts[2],
					":$",
					cellReference2.CellRefParts[2]
				});
			}
			if ((startR != -1 || endR != -1) && !cellReference3.CellRefParts[1].Equals("0") && !cellReference4.CellRefParts[1].Equals("0"))
			{
				text2 = string.Concat(new string[]
				{
					text,
					"!$",
					cellReference3.CellRefParts[1],
					":$",
					cellReference4.CellRefParts[1]
				});
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(value);
			if (stringBuilder.Length > 0 && text2.Length > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(text2);
			return stringBuilder.ToString();
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00013FB4 File Offset: 0x000121B4
		private CellRangeAddress GetRepeatingRowsOrColums(bool rows)
		{
			int sheetIndex = this.Workbook.GetSheetIndex(this);
			XSSFWorkbook xssfworkbook = this.Workbook as XSSFWorkbook;
			if (xssfworkbook == null)
			{
				throw new RuntimeException("Workbook should not be null");
			}
			XSSFName builtInName = xssfworkbook.GetBuiltInName(XSSFName.BUILTIN_PRINT_TITLE, sheetIndex);
			if (builtInName == null)
			{
				return null;
			}
			string refersToFormula = builtInName.RefersToFormula;
			if (refersToFormula == null)
			{
				return null;
			}
			string[] array = refersToFormula.Split(",".ToCharArray());
			int lastRowIndex = SpreadsheetVersion.EXCEL2007.LastRowIndex;
			int lastColumnIndex = SpreadsheetVersion.EXCEL2007.LastColumnIndex;
			foreach (string text in array)
			{
				CellRangeAddress cellRangeAddress = CellRangeAddress.ValueOf(text);
				if ((cellRangeAddress.FirstColumn == 0 && cellRangeAddress.LastColumn == lastColumnIndex) || (cellRangeAddress.FirstColumn == -1 && cellRangeAddress.LastColumn == -1))
				{
					if (rows)
					{
						return cellRangeAddress;
					}
				}
				else if (((cellRangeAddress.FirstRow == 0 && cellRangeAddress.LastRow == lastRowIndex) || (cellRangeAddress.FirstRow == -1 && cellRangeAddress.LastRow == -1)) && !rows)
				{
					return cellRangeAddress;
				}
			}
			return null;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x000140BD File Offset: 0x000122BD
		public ISheet CopySheet(string Name)
		{
			return this.CopySheet(Name, true);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000140C8 File Offset: 0x000122C8
		public ISheet CopySheet(string name, bool copyStyle)
		{
			string uniqueSheetName = SheetUtil.GetUniqueSheetName(this.Workbook, name);
			XSSFSheet xssfsheet = (XSSFSheet)this.Workbook.CreateSheet(uniqueSheetName);
			try
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					this.Write(memoryStream);
					xssfsheet.Read(new MemoryStream(memoryStream.ToArray()));
				}
			}
			catch (IOException ex)
			{
				throw new POIXMLException("Failed to clone sheet", ex);
			}
			CT_Worksheet ctworksheet = xssfsheet.GetCTWorksheet();
			if (ctworksheet.IsSetLegacyDrawing())
			{
				XSSFSheet.logger.Log(5, "Cloning sheets with comments is not yet supported.");
				ctworksheet.UnsetLegacyDrawing();
			}
			xssfsheet.IsSelected = false;
			List<POIXMLDocumentPart> relations = base.GetRelations();
			XSSFDrawing xssfdrawing = null;
			foreach (POIXMLDocumentPart poixmldocumentPart in relations)
			{
				if (poixmldocumentPart is XSSFDrawing)
				{
					xssfdrawing = (XSSFDrawing)poixmldocumentPart;
				}
				else
				{
					PackageRelationship packageRelationship = poixmldocumentPart.GetPackageRelationship();
					xssfsheet.GetPackagePart().AddRelationship(packageRelationship.TargetUri, packageRelationship.TargetMode.Value, packageRelationship.RelationshipType);
					xssfsheet.AddRelation(packageRelationship.Id, poixmldocumentPart);
				}
			}
			xssfsheet.hyperlinks = new List<XSSFHyperlink>(this.hyperlinks);
			if (xssfdrawing != null)
			{
				if (ctworksheet.IsSetDrawing())
				{
					ctworksheet.UnsetDrawing();
				}
				XSSFDrawing xssfdrawing2 = xssfsheet.CreateDrawingPatriarch() as XSSFDrawing;
				xssfdrawing2.GetCTDrawing().Set(xssfdrawing.GetCTDrawing());
				xssfdrawing2 = (xssfsheet.CreateDrawingPatriarch() as XSSFDrawing);
				List<POIXMLDocumentPart> relations2 = xssfdrawing.GetRelations();
				foreach (POIXMLDocumentPart poixmldocumentPart2 in relations2)
				{
					PackageRelationship packageRelationship2 = poixmldocumentPart2.GetPackageRelationship();
					xssfdrawing2.AddRelation(packageRelationship2.Id, poixmldocumentPart2);
					xssfdrawing2.GetPackagePart().AddRelationship(packageRelationship2.TargetUri, packageRelationship2.TargetMode.Value, packageRelationship2.RelationshipType, packageRelationship2.Id);
				}
			}
			return xssfsheet;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x000142F8 File Offset: 0x000124F8
		public XSSFWorkbook GetWorkbook()
		{
			return (XSSFWorkbook)base.GetParent();
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00014308 File Offset: 0x00012508
		private XSSFPivotTable CreatePivotTable()
		{
			XSSFWorkbook workbook = this.GetWorkbook();
			List<XSSFPivotTable> pivotTables = workbook.PivotTables;
			int idx = this.GetWorkbook().PivotTables.Count + 1;
			XSSFPivotTable xssfpivotTable = (XSSFPivotTable)base.CreateRelationship(XSSFRelation.PIVOT_TABLE, XSSFFactory.GetInstance(), idx);
			xssfpivotTable.SetParentSheet(this);
			pivotTables.Add(xssfpivotTable);
			XSSFWorkbook workbook2 = this.GetWorkbook();
			XSSFPivotCacheDefinition xssfpivotCacheDefinition = (XSSFPivotCacheDefinition)workbook2.CreateRelationship(XSSFRelation.PIVOT_CACHE_DEFINITION, XSSFFactory.GetInstance(), idx);
			string relationId = workbook2.GetRelationId(xssfpivotCacheDefinition);
			PackagePart packagePart = xssfpivotTable.GetPackagePart();
			packagePart.AddRelationship(xssfpivotCacheDefinition.GetPackagePart().PartName, TargetMode.Internal, XSSFRelation.PIVOT_CACHE_DEFINITION.Relation);
			xssfpivotTable.SetPivotCacheDefinition(xssfpivotCacheDefinition);
			xssfpivotTable.SetPivotCache(new XSSFPivotCache(workbook2.AddPivotCache(relationId)));
			XSSFPivotCacheRecords part = (XSSFPivotCacheRecords)xssfpivotCacheDefinition.CreateRelationship(XSSFRelation.PIVOT_CACHE_RECORDS, XSSFFactory.GetInstance(), idx);
			xssfpivotTable.GetPivotCacheDefinition().GetCTPivotCacheDefInition().id = xssfpivotCacheDefinition.GetRelationId(part);
			workbook.PivotTables = pivotTables;
			return xssfpivotTable;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00014404 File Offset: 0x00012604
		public XSSFPivotTable CreatePivotTable(AreaReference source, CellReference position, ISheet sourceSheet)
		{
			if (source.FirstCell.SheetName != null && !source.FirstCell.SheetName.Equals(sourceSheet.SheetName))
			{
				throw new ArgumentException("The area is referenced in another sheet than the defined source sheet " + sourceSheet.SheetName + ".");
			}
			XSSFPivotTable xssfpivotTable = this.CreatePivotTable();
			xssfpivotTable.SetDefaultPivotTableDefinition();
			xssfpivotTable.CreateSourceReferences(source, position, sourceSheet);
			xssfpivotTable.GetPivotCacheDefinition().CreateCacheFields(sourceSheet);
			xssfpivotTable.CreateDefaultDataColumns();
			return xssfpivotTable;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001447C File Offset: 0x0001267C
		public XSSFPivotTable CreatePivotTable(AreaReference source, CellReference position)
		{
			if (source.FirstCell.SheetName != null && !source.FirstCell.SheetName.Equals(this.SheetName))
			{
				return this.CreatePivotTable(source, position, this.GetWorkbook().GetSheet(source.FirstCell.SheetName));
			}
			return this.CreatePivotTable(source, position, this);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000144D8 File Offset: 0x000126D8
		public List<XSSFPivotTable> GetPivotTables()
		{
			List<XSSFPivotTable> list = new List<XSSFPivotTable>();
			foreach (XSSFPivotTable xssfpivotTable in this.GetWorkbook().PivotTables)
			{
				if (xssfpivotTable.GetParent() == this)
				{
					list.Add(xssfpivotTable);
				}
			}
			return list;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00014540 File Offset: 0x00012740
		public int GetColumnOutlineLevel(int columnIndex)
		{
			CT_Col column = this.columnHelper.GetColumn((long)columnIndex, false);
			if (column == null)
			{
				return 0;
			}
			return (int)column.outlineLevel;
		}

		// Token: 0x04000118 RID: 280
		private static POILogger logger = POILogFactory.GetLogger(typeof(XSSFSheet));

		// Token: 0x04000119 RID: 281
		internal CT_Sheet sheet;

		// Token: 0x0400011A RID: 282
		internal CT_Worksheet worksheet;

		// Token: 0x0400011B RID: 283
		private SortedList<int, XSSFRow> _rows;

		// Token: 0x0400011C RID: 284
		private List<XSSFHyperlink> hyperlinks;

		// Token: 0x0400011D RID: 285
		private ColumnHelper columnHelper;

		// Token: 0x0400011E RID: 286
		private CommentsTable sheetComments;

		// Token: 0x0400011F RID: 287
		private Dictionary<int, CT_CellFormula> sharedFormulas;

		// Token: 0x04000120 RID: 288
		private Dictionary<string, XSSFTable> tables;

		// Token: 0x04000121 RID: 289
		private List<CellRangeAddress> arrayFormulas;

		// Token: 0x04000122 RID: 290
		private XSSFDataValidationHelper dataValidationHelper;

		// Token: 0x04000123 RID: 291
		private XSSFDrawing drawing;

		// Token: 0x02000049 RID: 73
		private class ShiftCommentComparator : IComparer<XSSFComment>
		{
			// Token: 0x0600046F RID: 1135 RVA: 0x0001457D File Offset: 0x0001277D
			public ShiftCommentComparator(int shiftDir)
			{
				this.shiftDir = shiftDir;
			}

			// Token: 0x06000470 RID: 1136 RVA: 0x0001458C File Offset: 0x0001278C
			public int Compare(XSSFComment o1, XSSFComment o2)
			{
				int row = o1.Row;
				int row2 = o2.Row;
				if (row == row2)
				{
					return o1.GetHashCode() - o2.GetHashCode();
				}
				if (this.shiftDir > 0)
				{
					if (row >= row2)
					{
						return -1;
					}
					return 1;
				}
				else
				{
					if (row <= row2)
					{
						return -1;
					}
					return 1;
				}
			}

			// Token: 0x04000124 RID: 292
			private int shiftDir;
		}
	}
}
