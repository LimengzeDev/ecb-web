using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using NPOI.DDF;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.HSSF.Record.AutoFilter;
using NPOI.HSSF.Util;
using NPOI.SS;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003B7 RID: 951
	[Serializable]
	public class HSSFSheet : ISheet
	{
		// Token: 0x0600256B RID: 9579 RVA: 0x00076DE0 File Offset: 0x00074FE0
		public HSSFSheet(HSSFWorkbook workbook)
		{
			this._sheet = InternalSheet.CreateSheet();
			this.rows = new Dictionary<int, IRow>();
			this._workbook = workbook;
			this.book = workbook.Workbook;
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x00076E11 File Offset: 0x00075011
		public HSSFSheet(HSSFWorkbook workbook, InternalSheet sheet)
		{
			this._sheet = sheet;
			this.rows = new Dictionary<int, IRow>();
			this._workbook = workbook;
			this.book = this._workbook.Workbook;
			this.SetPropertiesFromSheet(this._sheet);
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x00076E50 File Offset: 0x00075050
		public ISheet CloneSheet(HSSFWorkbook workbook)
		{
			IDrawing drawingPatriarch = this.DrawingPatriarch;
			HSSFSheet hssfsheet = new HSSFSheet(workbook, this._sheet.CloneSheet());
			int index = hssfsheet._sheet.FindFirstRecordLocBySid(236);
			DrawingRecord drawingRecord = (DrawingRecord)hssfsheet._sheet.FindFirstRecordBySid(236);
			if (drawingRecord != null)
			{
				hssfsheet._sheet.Records.Remove(drawingRecord);
			}
			if (this.DrawingPatriarch != null)
			{
				HSSFPatriarch hssfpatriarch = HSSFPatriarch.CreatePatriarch(this.DrawingPatriarch as HSSFPatriarch, hssfsheet);
				hssfsheet._sheet.Records.Insert(index, hssfpatriarch.GetBoundAggregate());
				hssfsheet._patriarch = hssfpatriarch;
			}
			return hssfsheet;
		}

		// Token: 0x0600256E RID: 9582 RVA: 0x00076EEB File Offset: 0x000750EB
		internal void PreSerialize()
		{
			if (this._patriarch != null)
			{
				this._patriarch.PreSerialize();
			}
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x00076F00 File Offset: 0x00075100
		public IRow CopyRow(int sourceIndex, int targetIndex)
		{
			return SheetUtil.CopyRow(this, sourceIndex, targetIndex);
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x00076F0C File Offset: 0x0007510C
		private void SetPropertiesFromSheet(InternalSheet sheet)
		{
			RowRecord nextRow = sheet.NextRow;
			bool flag = nextRow != null;
			while (nextRow != null)
			{
				this.CreateRowFromRecord(nextRow);
				nextRow = sheet.NextRow;
			}
			CellValueRecordInterface[] valueRecords = sheet.GetValueRecords();
			int millisecond = DateTime.Now.Millisecond;
			HSSFRow hssfrow = null;
			foreach (CellValueRecordInterface cellValueRecordInterface in valueRecords)
			{
				int millisecond2 = DateTime.Now.Millisecond;
				HSSFRow hssfrow2 = hssfrow;
				if (hssfrow == null || hssfrow.RowNum != cellValueRecordInterface.Row)
				{
					hssfrow2 = (HSSFRow)this.GetRow(cellValueRecordInterface.Row);
					if (hssfrow2 == null)
					{
						if (flag)
						{
							throw new Exception("Unexpected missing row when some rows already present, the file is wrong");
						}
						RowRecord row = new RowRecord(cellValueRecordInterface.Row);
						this._sheet.AddRow(row);
						hssfrow2 = this.CreateRowFromRecord(row);
					}
				}
				if (hssfrow2 != null)
				{
					hssfrow = hssfrow2;
					hssfrow2.CreateCellFromRecord(cellValueRecordInterface);
				}
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002571 RID: 9585 RVA: 0x00076FF7 File Offset: 0x000751F7
		// (set) Token: 0x06002572 RID: 9586 RVA: 0x00077009 File Offset: 0x00075209
		public bool DisplayZeros
		{
			get
			{
				return this._sheet.WindowTwo.DisplayZeros;
			}
			set
			{
				this._sheet.WindowTwo.DisplayZeros = value;
			}
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x0007701C File Offset: 0x0007521C
		public IRow CreateRow(int rownum)
		{
			HSSFRow hssfrow = new HSSFRow(this._workbook, this, rownum);
			hssfrow.Height = this.DefaultRowHeight;
			hssfrow.RowRecord.BadFontHeight = false;
			this.AddRow(hssfrow, true);
			return hssfrow;
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x00077058 File Offset: 0x00075258
		private HSSFRow CreateRowFromRecord(RowRecord row)
		{
			HSSFRow hssfrow = new HSSFRow(this._workbook, this, row);
			this.AddRow(hssfrow, false);
			return hssfrow;
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x0007707C File Offset: 0x0007527C
		public void RemoveRow(IRow row)
		{
			if (row.Sheet != this)
			{
				throw new ArgumentException("Specified row does not belong to this sheet");
			}
			foreach (ICell cell in row)
			{
				HSSFCell hssfcell = (HSSFCell)cell;
				if (hssfcell.IsPartOfArrayFormulaGroup)
				{
					string msg = "Row[rownum=" + row.RowNum + "] contains cell(s) included in a multi-cell array formula. You cannot change part of an array.";
					hssfcell.NotifyArrayFormulaChanging(msg);
				}
			}
			if (this.rows.Count > 0)
			{
				int rowNum = row.RowNum;
				HSSFRow hssfrow = (HSSFRow)this.rows[rowNum];
				this.rows.Remove(rowNum);
				if (hssfrow != row)
				{
					if (hssfrow != null)
					{
						this.rows[rowNum] = hssfrow;
					}
					throw new InvalidOperationException("Specified row does not belong to this _sheet");
				}
				if (row.RowNum == this.LastRowNum)
				{
					this.lastrow = this.FindLastRow(this.lastrow);
				}
				if (row.RowNum == this.FirstRowNum)
				{
					this.firstrow = this.FindFirstRow(this.firstrow);
				}
				CellValueRecordInterface[] valueRecords = this._sheet.GetValueRecords();
				for (int i = 0; i < valueRecords.Length; i++)
				{
					if (valueRecords[i].Row == rowNum)
					{
						this._sheet.RemoveValueRecord(rowNum, valueRecords[i]);
					}
				}
				this._sheet.RemoveRow(((HSSFRow)row).RowRecord);
			}
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x000771F8 File Offset: 0x000753F8
		private int FindLastRow(int lastrow)
		{
			if (lastrow < 1)
			{
				return 0;
			}
			int num = lastrow - 1;
			IRow row = this.GetRow(num);
			while (row == null && num > 0)
			{
				row = this.GetRow(--num);
			}
			if (row == null)
			{
				return 0;
			}
			return num;
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x00077234 File Offset: 0x00075434
		private int FindFirstRow(int firstrow)
		{
			int num = firstrow + 1;
			IRow row = this.GetRow(num);
			while (row == null && num <= this.LastRowNum)
			{
				row = this.GetRow(++num);
			}
			if (num > this.LastRowNum)
			{
				return 0;
			}
			return num;
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x00077274 File Offset: 0x00075474
		private void AddRow(HSSFRow row, bool addLow)
		{
			this.rows[row.RowNum] = row;
			if (addLow)
			{
				this._sheet.AddRow(row.RowRecord);
			}
			bool flag = this.rows.Count == 1;
			if (row.RowNum > this.LastRowNum || flag)
			{
				this.lastrow = row.RowNum;
			}
			if (row.RowNum < this.FirstRowNum || flag)
			{
				this.firstrow = row.RowNum;
			}
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x000772F0 File Offset: 0x000754F0
		public ICellStyle GetColumnStyle(int column)
		{
			short xfindexForColAt = this._sheet.GetXFIndexForColAt((short)column);
			if (xfindexForColAt == 15)
			{
				return null;
			}
			ExtendedFormatRecord exFormatAt = this.book.GetExFormatAt((int)xfindexForColAt);
			return new HSSFCellStyle(xfindexForColAt, exFormatAt, this.book);
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x0007732C File Offset: 0x0007552C
		public IRow GetRow(int rowIndex)
		{
			if (!this.rows.ContainsKey(rowIndex))
			{
				return null;
			}
			return (HSSFRow)this.rows[rowIndex];
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x0600257B RID: 9595 RVA: 0x0007734F File Offset: 0x0007554F
		public int PhysicalNumberOfRows
		{
			get
			{
				return this.rows.Count;
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x0600257C RID: 9596 RVA: 0x0007735C File Offset: 0x0007555C
		public int FirstRowNum
		{
			get
			{
				return this.firstrow;
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x0600257D RID: 9597 RVA: 0x00077364 File Offset: 0x00075564
		public int LastRowNum
		{
			get
			{
				return this.lastrow;
			}
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x0007736C File Offset: 0x0007556C
		public List<IDataValidation> GetDataValidations()
		{
			DataValidityTable orCreateDataValidityTable = this._sheet.GetOrCreateDataValidityTable();
			List<IDataValidation> list = new List<IDataValidation>();
			RecordVisitor rv = new HSSFSheet.RecordVisitor1(list, this.Workbook);
			orCreateDataValidityTable.VisitContainedRecords(rv);
			return list;
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x000773A0 File Offset: 0x000755A0
		public void AddValidationData(IDataValidation dataValidation)
		{
			if (dataValidation == null)
			{
				throw new ArgumentException("objValidation must not be null");
			}
			HSSFDataValidation hssfdataValidation = (HSSFDataValidation)dataValidation;
			DataValidityTable orCreateDataValidityTable = this._sheet.GetOrCreateDataValidityTable();
			DVRecord dvRecord = hssfdataValidation.CreateDVRecord(this);
			orCreateDataValidityTable.AddDataValidation(dvRecord);
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x000773DD File Offset: 0x000755DD
		public void SetColumnHidden(int column, bool hidden)
		{
			this._sheet.SetColumnHidden(column, hidden);
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x000773EC File Offset: 0x000755EC
		public bool IsColumnHidden(int column)
		{
			return this._sheet.IsColumnHidden(column);
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x000773FA File Offset: 0x000755FA
		public void SetColumnWidth(int column, int width)
		{
			this._sheet.SetColumnWidth(column, width);
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x00077409 File Offset: 0x00075609
		public int GetColumnWidth(int column)
		{
			return this._sheet.GetColumnWidth(column);
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x00077418 File Offset: 0x00075618
		public float GetColumnWidthInPixels(int column)
		{
			int columnWidth = this.GetColumnWidth(column);
			int num = this.DefaultColumnWidth * 256;
			float num2 = (columnWidth == num) ? HSSFSheet.PX_DEFAULT : HSSFSheet.PX_MODIFIED;
			return (float)columnWidth / num2;
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002585 RID: 9605 RVA: 0x0007744F File Offset: 0x0007564F
		// (set) Token: 0x06002586 RID: 9606 RVA: 0x0007745C File Offset: 0x0007565C
		public int DefaultColumnWidth
		{
			get
			{
				return this._sheet.DefaultColumnWidth;
			}
			set
			{
				this._sheet.DefaultColumnWidth = value;
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002587 RID: 9607 RVA: 0x0007746A File Offset: 0x0007566A
		// (set) Token: 0x06002588 RID: 9608 RVA: 0x00077477 File Offset: 0x00075677
		public short DefaultRowHeight
		{
			get
			{
				return this._sheet.DefaultRowHeight;
			}
			set
			{
				this._sheet.DefaultRowHeight = value;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002589 RID: 9609 RVA: 0x00077485 File Offset: 0x00075685
		// (set) Token: 0x0600258A RID: 9610 RVA: 0x0007749E File Offset: 0x0007569E
		public float DefaultRowHeightInPoints
		{
			get
			{
				return (float)((double)this._sheet.DefaultRowHeight / 20.0);
			}
			set
			{
				this._sheet.DefaultRowHeight = (short)((double)value * 20.0);
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x0600258B RID: 9611 RVA: 0x000774B8 File Offset: 0x000756B8
		// (set) Token: 0x0600258C RID: 9612 RVA: 0x000774C5 File Offset: 0x000756C5
		[Obsolete("Please use IsPrintGridlines instead")]
		public bool IsGridsPrinted
		{
			get
			{
				return this._sheet.IsGridsPrinted;
			}
			set
			{
				this._sheet.IsGridsPrinted = value;
			}
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x000774D3 File Offset: 0x000756D3
		[Obsolete]
		public int AddMergedRegion(NPOI.SS.Util.Region region)
		{
			return this._sheet.AddMergedRegion(region.RowFrom, region.ColumnFrom, region.RowTo, region.ColumnTo);
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x000774F8 File Offset: 0x000756F8
		public int AddMergedRegion(CellRangeAddress region)
		{
			region.Validate(SpreadsheetVersion.EXCEL97);
			this.ValidateArrayFormulas(region);
			return this._sheet.AddMergedRegion(region.FirstRow, region.FirstColumn, region.LastRow, region.LastColumn);
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x00077530 File Offset: 0x00075730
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
					HSSFRow hssfrow = (HSSFRow)this.GetRow(i);
					if (hssfrow != null)
					{
						HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(j);
						if (hssfcell != null && hssfcell.IsPartOfArrayFormulaGroup)
						{
							CellRangeAddress arrayFormulaRange = hssfcell.ArrayFormulaRange;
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

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06002590 RID: 9616 RVA: 0x00077611 File Offset: 0x00075811
		// (set) Token: 0x06002591 RID: 9617 RVA: 0x0007761E File Offset: 0x0007581E
		public bool ForceFormulaRecalculation
		{
			get
			{
				return this._sheet.IsUncalced;
			}
			set
			{
				this._sheet.IsUncalced = value;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06002592 RID: 9618 RVA: 0x0007762C File Offset: 0x0007582C
		// (set) Token: 0x06002593 RID: 9619 RVA: 0x00077643 File Offset: 0x00075843
		public bool VerticallyCenter
		{
			get
			{
				return this._sheet.PageSettings.VCenter.VCenter;
			}
			set
			{
				this._sheet.PageSettings.VCenter.VCenter = value;
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06002594 RID: 9620 RVA: 0x0007765B File Offset: 0x0007585B
		// (set) Token: 0x06002595 RID: 9621 RVA: 0x00077672 File Offset: 0x00075872
		public bool HorizontallyCenter
		{
			get
			{
				return this._sheet.PageSettings.HCenter.HCenter;
			}
			set
			{
				this._sheet.PageSettings.HCenter.HCenter = value;
			}
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x0007768A File Offset: 0x0007588A
		public void RemoveMergedRegion(int index)
		{
			this._sheet.RemoveMergedRegion(index);
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06002597 RID: 9623 RVA: 0x00077698 File Offset: 0x00075898
		public int NumMergedRegions
		{
			get
			{
				return this._sheet.NumMergedRegions;
			}
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x000776A5 File Offset: 0x000758A5
		public IEnumerator GetRowEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x000776AD File Offset: 0x000758AD
		public IEnumerator GetEnumerator()
		{
			return this.rows.Values.GetEnumerator();
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x0600259A RID: 9626 RVA: 0x000776C4 File Offset: 0x000758C4
		public InternalSheet Sheet
		{
			get
			{
				return this._sheet;
			}
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x000776CC File Offset: 0x000758CC
		public void SetActiveCell(int row, int column)
		{
			this._sheet.SetActiveCellRange(row, row, column, column);
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x000776DD File Offset: 0x000758DD
		public void SetActiveCellRange(int firstRow, int lastRow, int firstColumn, int lastColumn)
		{
			this._sheet.SetActiveCellRange(firstRow, lastRow, firstColumn, lastColumn);
		}

		// Token: 0x0600259D RID: 9629 RVA: 0x000776EF File Offset: 0x000758EF
		public void SetActiveCellRange(List<CellRangeAddress8Bit> cellranges, int activeRange, int activeRow, int activeColumn)
		{
			this._sheet.SetActiveCellRange(cellranges, activeRange, activeRow, activeColumn);
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x0600259E RID: 9630 RVA: 0x00077701 File Offset: 0x00075901
		// (set) Token: 0x0600259F RID: 9631 RVA: 0x00077720 File Offset: 0x00075920
		public bool AlternativeExpression
		{
			get
			{
				return ((WSBoolRecord)this._sheet.FindFirstRecordBySid(129)).AlternateExpression;
			}
			set
			{
				WSBoolRecord wsboolRecord = (WSBoolRecord)this._sheet.FindFirstRecordBySid(129);
				wsboolRecord.AlternateExpression = value;
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060025A0 RID: 9632 RVA: 0x0007774A File Offset: 0x0007594A
		// (set) Token: 0x060025A1 RID: 9633 RVA: 0x00077768 File Offset: 0x00075968
		public bool AlternativeFormula
		{
			get
			{
				return ((WSBoolRecord)this._sheet.FindFirstRecordBySid(129)).AlternateFormula;
			}
			set
			{
				WSBoolRecord wsboolRecord = (WSBoolRecord)this._sheet.FindFirstRecordBySid(129);
				wsboolRecord.AlternateFormula = value;
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060025A2 RID: 9634 RVA: 0x00077792 File Offset: 0x00075992
		// (set) Token: 0x060025A3 RID: 9635 RVA: 0x000777B0 File Offset: 0x000759B0
		public bool Autobreaks
		{
			get
			{
				return ((WSBoolRecord)this._sheet.FindFirstRecordBySid(129)).Autobreaks;
			}
			set
			{
				WSBoolRecord wsboolRecord = (WSBoolRecord)this._sheet.FindFirstRecordBySid(129);
				wsboolRecord.Autobreaks = value;
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060025A4 RID: 9636 RVA: 0x000777DA File Offset: 0x000759DA
		// (set) Token: 0x060025A5 RID: 9637 RVA: 0x000777F8 File Offset: 0x000759F8
		public bool Dialog
		{
			get
			{
				return ((WSBoolRecord)this._sheet.FindFirstRecordBySid(129)).Dialog;
			}
			set
			{
				WSBoolRecord wsboolRecord = (WSBoolRecord)this._sheet.FindFirstRecordBySid(129);
				wsboolRecord.Dialog = value;
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060025A6 RID: 9638 RVA: 0x00077822 File Offset: 0x00075A22
		// (set) Token: 0x060025A7 RID: 9639 RVA: 0x00077840 File Offset: 0x00075A40
		public bool DisplayGuts
		{
			get
			{
				return ((WSBoolRecord)this._sheet.FindFirstRecordBySid(129)).DisplayGuts;
			}
			set
			{
				WSBoolRecord wsboolRecord = (WSBoolRecord)this._sheet.FindFirstRecordBySid(129);
				wsboolRecord.DisplayGuts = value;
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060025A8 RID: 9640 RVA: 0x0007786A File Offset: 0x00075A6A
		// (set) Token: 0x060025A9 RID: 9641 RVA: 0x00077888 File Offset: 0x00075A88
		public bool FitToPage
		{
			get
			{
				return ((WSBoolRecord)this._sheet.FindFirstRecordBySid(129)).FitToPage;
			}
			set
			{
				WSBoolRecord wsboolRecord = (WSBoolRecord)this._sheet.FindFirstRecordBySid(129);
				wsboolRecord.FitToPage = value;
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060025AA RID: 9642 RVA: 0x000778B2 File Offset: 0x00075AB2
		// (set) Token: 0x060025AB RID: 9643 RVA: 0x000778D0 File Offset: 0x00075AD0
		public bool RowSumsBelow
		{
			get
			{
				return ((WSBoolRecord)this._sheet.FindFirstRecordBySid(129)).RowSumsBelow;
			}
			set
			{
				WSBoolRecord wsboolRecord = (WSBoolRecord)this._sheet.FindFirstRecordBySid(129);
				wsboolRecord.RowSumsBelow = value;
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060025AC RID: 9644 RVA: 0x000778FA File Offset: 0x00075AFA
		// (set) Token: 0x060025AD RID: 9645 RVA: 0x00077918 File Offset: 0x00075B18
		public bool RowSumsRight
		{
			get
			{
				return ((WSBoolRecord)this._sheet.FindFirstRecordBySid(129)).RowSumsRight;
			}
			set
			{
				WSBoolRecord wsboolRecord = (WSBoolRecord)this._sheet.FindFirstRecordBySid(129);
				wsboolRecord.RowSumsRight = value;
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060025AE RID: 9646 RVA: 0x00077942 File Offset: 0x00075B42
		// (set) Token: 0x060025AF RID: 9647 RVA: 0x00077954 File Offset: 0x00075B54
		public bool IsPrintGridlines
		{
			get
			{
				return this.Sheet.PrintGridlines.PrintGridlines;
			}
			set
			{
				this.Sheet.PrintGridlines.PrintGridlines = value;
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060025B0 RID: 9648 RVA: 0x00077967 File Offset: 0x00075B67
		public IPrintSetup PrintSetup
		{
			get
			{
				return new HSSFPrintSetup(this._sheet.PageSettings.PrintSetup);
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x0007797E File Offset: 0x00075B7E
		public IHeader Header
		{
			get
			{
				return new HSSFHeader(this._sheet.PageSettings);
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060025B2 RID: 9650 RVA: 0x00077990 File Offset: 0x00075B90
		public IFooter Footer
		{
			get
			{
				return new HSSFFooter(this._sheet.PageSettings);
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060025B3 RID: 9651 RVA: 0x000779A2 File Offset: 0x00075BA2
		// (set) Token: 0x060025B4 RID: 9652 RVA: 0x000779B4 File Offset: 0x00075BB4
		public bool IsRightToLeft
		{
			get
			{
				return this._sheet.WindowTwo.Arabic;
			}
			set
			{
				this._sheet.WindowTwo.Arabic = value;
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x000779C7 File Offset: 0x00075BC7
		// (set) Token: 0x060025B6 RID: 9654 RVA: 0x000779D9 File Offset: 0x00075BD9
		public bool IsSelected
		{
			get
			{
				return this.Sheet.GetWindowTwo().IsSelected;
			}
			set
			{
				this.Sheet.GetWindowTwo().IsSelected = value;
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x000779EC File Offset: 0x00075BEC
		// (set) Token: 0x060025B8 RID: 9656 RVA: 0x000779FE File Offset: 0x00075BFE
		public bool IsActive
		{
			get
			{
				return this.Sheet.GetWindowTwo().IsActive;
			}
			set
			{
				this.Sheet.GetWindowTwo().IsActive = value;
			}
		}

		// Token: 0x060025B9 RID: 9657 RVA: 0x00077A11 File Offset: 0x00075C11
		public void SetActive(bool sel)
		{
			this.Sheet.WindowTwo.IsActive = sel;
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x00077A24 File Offset: 0x00075C24
		private WorksheetProtectionBlock ProtectionBlock
		{
			get
			{
				return this._sheet.ProtectionBlock;
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060025BB RID: 9659 RVA: 0x00077A31 File Offset: 0x00075C31
		public bool Protect
		{
			get
			{
				return this.ProtectionBlock.IsSheetProtected;
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x00077A3E File Offset: 0x00075C3E
		public int Password
		{
			get
			{
				return this.ProtectionBlock.PasswordHash;
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060025BD RID: 9661 RVA: 0x00077A4B File Offset: 0x00075C4B
		public bool ObjectProtect
		{
			get
			{
				return this.ProtectionBlock.IsObjectProtected;
			}
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x00077A58 File Offset: 0x00075C58
		public bool ScenarioProtect
		{
			get
			{
				return this.ProtectionBlock.IsScenarioProtected;
			}
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x00077A65 File Offset: 0x00075C65
		public void ProtectSheet(string password)
		{
			this.ProtectionBlock.ProtectSheet(password, true, true);
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x00077A78 File Offset: 0x00075C78
		public void SetZoom(int numerator, int denominator)
		{
			if (numerator < 1 || numerator > 65535)
			{
				throw new ArgumentException("Numerator must be greater than 0 and less than 65536");
			}
			if (denominator < 1 || denominator > 65535)
			{
				throw new ArgumentException("Denominator must be greater than 0 and less than 65536");
			}
			SCLRecord sclrecord = new SCLRecord();
			sclrecord.Numerator = (short)numerator;
			sclrecord.Denominator = (short)denominator;
			this.Sheet.SetSCLRecord(sclrecord);
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x00077AD8 File Offset: 0x00075CD8
		public void SetEnclosedBorderOfRegion(CellRangeAddress region, BorderStyle borderType, short color)
		{
			HSSFRegionUtil.SetRightBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderRight(borderType, region, this, this._workbook);
			HSSFRegionUtil.SetLeftBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderLeft(borderType, region, this, this._workbook);
			HSSFRegionUtil.SetTopBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderTop(borderType, region, this, this._workbook);
			HSSFRegionUtil.SetBottomBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderBottom(borderType, region, this, this._workbook);
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x00077B55 File Offset: 0x00075D55
		public void SetBorderRightOfRegion(CellRangeAddress region, BorderStyle borderType, short color)
		{
			HSSFRegionUtil.SetRightBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderRight(borderType, region, this, this._workbook);
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x00077B73 File Offset: 0x00075D73
		public void SetBorderLeftOfRegion(CellRangeAddress region, BorderStyle borderType, short color)
		{
			HSSFRegionUtil.SetLeftBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderLeft(borderType, region, this, this._workbook);
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x00077B91 File Offset: 0x00075D91
		public void SetBorderTopOfRegion(CellRangeAddress region, BorderStyle borderType, short color)
		{
			HSSFRegionUtil.SetTopBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderTop(borderType, region, this, this._workbook);
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x00077BAF File Offset: 0x00075DAF
		public void SetBorderBottomOfRegion(CellRangeAddress region, BorderStyle borderType, short color)
		{
			HSSFRegionUtil.SetBottomBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderBottom(borderType, region, this, this._workbook);
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060025C6 RID: 9670 RVA: 0x00077BCD File Offset: 0x00075DCD
		// (set) Token: 0x060025C7 RID: 9671 RVA: 0x00077BDA File Offset: 0x00075DDA
		public short TopRow
		{
			get
			{
				return this._sheet.TopRow;
			}
			set
			{
				this._sheet.TopRow = value;
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x060025C8 RID: 9672 RVA: 0x00077BE8 File Offset: 0x00075DE8
		// (set) Token: 0x060025C9 RID: 9673 RVA: 0x00077BF5 File Offset: 0x00075DF5
		public short LeftCol
		{
			get
			{
				return this._sheet.LeftCol;
			}
			set
			{
				this._sheet.LeftCol = value;
			}
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x00077C04 File Offset: 0x00075E04
		public void ShowInPane(int toprow, int leftcol)
		{
			int lastRowIndex = SpreadsheetVersion.EXCEL97.LastRowIndex;
			if (toprow > lastRowIndex)
			{
				throw new ArgumentException("Maximum row number is " + lastRowIndex);
			}
			this.ShowInPane((short)toprow, (short)leftcol);
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x00077C40 File Offset: 0x00075E40
		public void ShowInPane(short toprow, short leftcol)
		{
			this._sheet.TopRow = toprow;
			this._sheet.LeftCol = leftcol;
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x00077C5C File Offset: 0x00075E5C
		protected void ShiftMerged(int startRow, int endRow, int n, bool IsRow)
		{
			List<CellRangeAddress> list = new List<CellRangeAddress>();
			for (int i = 0; i < this.NumMergedRegions; i++)
			{
				CellRangeAddress mergedRegion = this.GetMergedRegion(i);
				bool flag = mergedRegion.FirstRow >= startRow || mergedRegion.LastRow >= startRow;
				bool flag2 = mergedRegion.FirstRow <= endRow || mergedRegion.LastRow <= endRow;
				if (flag && flag2 && !SheetUtil.ContainsCell(mergedRegion, startRow - 1, 0) && !SheetUtil.ContainsCell(mergedRegion, endRow + 1, 0))
				{
					mergedRegion.FirstRow += n;
					mergedRegion.LastRow += n;
					list.Add(mergedRegion);
					this.RemoveMergedRegion(i);
					i--;
				}
			}
			foreach (object obj in list)
			{
				CellRangeAddress region = (CellRangeAddress)obj;
				this.AddMergedRegion(region);
			}
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x00077D3D File Offset: 0x00075F3D
		[Obsolete]
		private static bool ContainsCell(CellRangeAddress cr, int rowIx, int colIx)
		{
			return cr.FirstRow <= rowIx && cr.LastRow >= rowIx && cr.FirstColumn <= colIx && cr.LastColumn >= colIx;
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x00077D66 File Offset: 0x00075F66
		public void ShiftRows(int startRow, int endRow, int n)
		{
			this.ShiftRows(startRow, endRow, n, false, false);
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x00077D73 File Offset: 0x00075F73
		public void ShiftRows(int startRow, int endRow, int n, bool copyRowHeight, bool resetOriginalRowHeight)
		{
			this.ShiftRows(startRow, endRow, n, copyRowHeight, resetOriginalRowHeight, true);
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x00077D84 File Offset: 0x00075F84
		public void ShiftRows(int startRow, int endRow, int n, bool copyRowHeight, bool resetOriginalRowHeight, bool moveComments)
		{
			int num;
			int num2;
			if (n < 0)
			{
				num = startRow;
				num2 = 1;
			}
			else
			{
				if (n <= 0)
				{
					return;
				}
				num = endRow;
				num2 = -1;
			}
			if (moveComments)
			{
				this._sheet.GetNoteRecords();
			}
			else
			{
				NoteRecord[] empty_ARRAY = NoteRecord.EMPTY_ARRAY;
			}
			this.ShiftMerged(startRow, endRow, n, true);
			this._sheet.PageSettings.ShiftRowBreaks(startRow, endRow, n);
			int num3 = num;
			while (num3 >= startRow && num3 <= endRow && num3 >= 0 && num3 < 65536)
			{
				HSSFRow hssfrow = (HSSFRow)this.GetRow(num3);
				if (hssfrow != null)
				{
					this.NotifyRowShifting(hssfrow);
				}
				HSSFRow hssfrow2 = (HSSFRow)this.GetRow(num3 + n);
				if (hssfrow2 == null)
				{
					hssfrow2 = (HSSFRow)this.CreateRow(num3 + n);
				}
				hssfrow2.RemoveAllCells();
				if (hssfrow != null)
				{
					if (copyRowHeight)
					{
						hssfrow2.Height = hssfrow.Height;
					}
					if (resetOriginalRowHeight)
					{
						hssfrow.Height = 255;
					}
					List<ICell> cells = hssfrow.Cells;
					foreach (ICell cell in cells)
					{
						hssfrow.RemoveCell(cell);
						CellValueRecordInterface cellValueRecord = ((HSSFCell)cell).CellValueRecord;
						cellValueRecord.Row = num3 + n;
						hssfrow2.CreateCellFromRecord(cellValueRecord);
						this._sheet.AddValueRecord(num3 + n, cellValueRecord);
						IHyperlink hyperlink = cell.Hyperlink;
						if (hyperlink != null)
						{
							hyperlink.FirstRow += n;
							hyperlink.LastRow += n;
						}
					}
					hssfrow.RemoveAllCells();
					if (moveComments)
					{
						HSSFPatriarch hssfpatriarch = this.CreateDrawingPatriarch() as HSSFPatriarch;
						for (int i = hssfpatriarch.Children.Count - 1; i >= 0; i--)
						{
							HSSFShape hssfshape = hssfpatriarch.Children[i];
							if (hssfshape is HSSFComment)
							{
								HSSFComment hssfcomment = (HSSFComment)hssfshape;
								if (hssfcomment.Row == num3)
								{
									hssfcomment.Row = num3 + n;
								}
							}
						}
					}
				}
				num3 += num2;
			}
			if (n > 0)
			{
				if (startRow == this.firstrow)
				{
					this.firstrow = Math.Max(startRow + n, 0);
					for (int j = startRow + 1; j < startRow + n; j++)
					{
						if (this.GetRow(j) != null)
						{
							this.firstrow = j;
							break;
						}
					}
				}
				if (endRow + n > this.lastrow)
				{
					this.lastrow = Math.Min(endRow + n, SpreadsheetVersion.EXCEL97.LastRowIndex);
				}
			}
			else
			{
				if (startRow + n < this.firstrow)
				{
					this.firstrow = Math.Max(startRow + n, 0);
				}
				if (endRow == this.lastrow)
				{
					this.lastrow = Math.Min(endRow + n, SpreadsheetVersion.EXCEL97.LastRowIndex);
					for (int k = endRow - 1; k > endRow + n; k++)
					{
						if (this.GetRow(k) != null)
						{
							this.lastrow = k;
							break;
						}
					}
				}
			}
			int sheetIndex = this._workbook.GetSheetIndex(this);
			string sheetName = this._workbook.GetSheetName(sheetIndex);
			int externSheetIndex = this.book.CheckExternSheet(sheetIndex);
			FormulaShifter shifter = FormulaShifter.CreateForRowShift(externSheetIndex, sheetName, startRow, endRow, n);
			this._sheet.UpdateFormulasAfterCellShift(shifter, externSheetIndex);
			int numberOfSheets = this._workbook.NumberOfSheets;
			for (int l = 0; l < numberOfSheets; l++)
			{
				InternalSheet sheet = ((HSSFSheet)this._workbook.GetSheetAt(l)).Sheet;
				if (sheet != this._sheet)
				{
					int externSheetIndex2 = this.book.CheckExternSheet(l);
					sheet.UpdateFormulasAfterCellShift(shifter, externSheetIndex2);
				}
			}
			this._workbook.Workbook.UpdateNamesAfterCellShift(shifter);
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x00078100 File Offset: 0x00076300
		public void InsertChartRecords(List<RecordBase> records)
		{
			int index = this._sheet.FindFirstRecordLocBySid(574);
			this._sheet.Records.InsertRange(index, records);
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x00078130 File Offset: 0x00076330
		private void NotifyRowShifting(HSSFRow row)
		{
			string msg = "Row[rownum=" + row.RowNum + "] contains cell(s) included in a multi-cell array formula. You cannot change part of an array.";
			foreach (ICell cell in row.Cells)
			{
				HSSFCell hssfcell = (HSSFCell)cell;
				if (hssfcell.IsPartOfArrayFormulaGroup)
				{
					hssfcell.NotifyArrayFormulaChanging(msg);
				}
			}
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x000781B0 File Offset: 0x000763B0
		public void CreateFreezePane(int colSplit, int rowSplit, int leftmostColumn, int topRow)
		{
			this.ValidateColumn(colSplit);
			this.ValidateRow(rowSplit);
			if (leftmostColumn < colSplit)
			{
				throw new ArgumentException("leftmostColumn parameter must not be less than colSplit parameter");
			}
			if (topRow < rowSplit)
			{
				throw new ArgumentException("topRow parameter must not be less than leftmostColumn parameter");
			}
			this.Sheet.CreateFreezePane(colSplit, rowSplit, topRow, leftmostColumn);
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x000781EF File Offset: 0x000763EF
		public void CreateFreezePane(int colSplit, int rowSplit)
		{
			this.CreateFreezePane(colSplit, rowSplit, colSplit, rowSplit);
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x000781FB File Offset: 0x000763FB
		public void CreateSplitPane(int xSplitPos, int ySplitPos, int leftmostColumn, int topRow, PanePosition activePane)
		{
			this.Sheet.CreateSplitPane(xSplitPos, ySplitPos, topRow, leftmostColumn, activePane);
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x0007820F File Offset: 0x0007640F
		public PaneInformation PaneInformation
		{
			get
			{
				return this.Sheet.PaneInformation;
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x060025D7 RID: 9687 RVA: 0x0007821C File Offset: 0x0007641C
		// (set) Token: 0x060025D8 RID: 9688 RVA: 0x00078229 File Offset: 0x00076429
		public bool DisplayGridlines
		{
			get
			{
				return this._sheet.DisplayGridlines;
			}
			set
			{
				this._sheet.DisplayGridlines = value;
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x060025D9 RID: 9689 RVA: 0x00078237 File Offset: 0x00076437
		// (set) Token: 0x060025DA RID: 9690 RVA: 0x00078244 File Offset: 0x00076444
		public bool DisplayFormulas
		{
			get
			{
				return this._sheet.DisplayFormulas;
			}
			set
			{
				this._sheet.DisplayFormulas = value;
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x060025DB RID: 9691 RVA: 0x00078252 File Offset: 0x00076452
		// (set) Token: 0x060025DC RID: 9692 RVA: 0x0007825F File Offset: 0x0007645F
		public bool DisplayRowColHeadings
		{
			get
			{
				return this._sheet.DisplayRowColHeadings;
			}
			set
			{
				this._sheet.DisplayRowColHeadings = value;
			}
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x00078270 File Offset: 0x00076470
		public double GetMargin(MarginType margin)
		{
			switch (margin)
			{
			case MarginType.HeaderMargin:
				return this._sheet.PageSettings.PrintSetup.HeaderMargin;
			case MarginType.FooterMargin:
				return this._sheet.PageSettings.PrintSetup.FooterMargin;
			default:
				return this._sheet.PageSettings.GetMargin(margin);
			}
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x000782D0 File Offset: 0x000764D0
		public void SetMargin(MarginType margin, double size)
		{
			switch (margin)
			{
			case MarginType.HeaderMargin:
				this._sheet.PageSettings.PrintSetup.HeaderMargin = size;
				return;
			case MarginType.FooterMargin:
				this._sheet.PageSettings.PrintSetup.FooterMargin = size;
				return;
			default:
				this._sheet.PageSettings.SetMargin(margin, size);
				return;
			}
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x00078331 File Offset: 0x00076531
		public void SetRowBreak(int row)
		{
			this.ValidateRow(row);
			this._sheet.PageSettings.SetRowBreak(row, 0, 255);
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x00078351 File Offset: 0x00076551
		public bool IsRowBroken(int row)
		{
			return this._sheet.PageSettings.IsRowBroken(row);
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x00078364 File Offset: 0x00076564
		public void RemoveRowBreak(int row)
		{
			this._sheet.PageSettings.RemoveRowBreak(row);
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x060025E2 RID: 9698 RVA: 0x00078377 File Offset: 0x00076577
		public int[] RowBreaks
		{
			get
			{
				return this._sheet.PageSettings.RowBreaks;
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x060025E3 RID: 9699 RVA: 0x00078389 File Offset: 0x00076589
		public int[] ColumnBreaks
		{
			get
			{
				return this._sheet.PageSettings.ColumnBreaks;
			}
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x0007839B File Offset: 0x0007659B
		public void SetColumnBreak(int column)
		{
			this.ValidateColumn(column);
			this._sheet.PageSettings.SetColumnBreak(column, 0, -1);
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x000783B7 File Offset: 0x000765B7
		public bool IsColumnBroken(int column)
		{
			return this._sheet.PageSettings.IsColumnBroken(column);
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x000783CA File Offset: 0x000765CA
		public void RemoveColumnBreak(int column)
		{
			this._sheet.PageSettings.RemoveColumnBreak(column);
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x000783E0 File Offset: 0x000765E0
		protected void ValidateRow(int row)
		{
			int lastRowIndex = SpreadsheetVersion.EXCEL97.LastRowIndex;
			if (row > lastRowIndex)
			{
				throw new ArgumentException("Maximum row number is " + lastRowIndex.ToString(CultureInfo.CurrentCulture));
			}
			if (row < 0)
			{
				throw new ArgumentException("Minumum row number is 0");
			}
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x00078428 File Offset: 0x00076628
		protected void ValidateColumn(int column)
		{
			int lastColumnIndex = SpreadsheetVersion.EXCEL97.LastColumnIndex;
			if (column > lastColumnIndex)
			{
				throw new ArgumentException("Maximum column number is " + lastColumnIndex.ToString(CultureInfo.CurrentCulture));
			}
			if (column < 0)
			{
				throw new ArgumentException("Minimum column number is 0");
			}
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x00078470 File Offset: 0x00076670
		public void DumpDrawingRecords(bool fat)
		{
			this._sheet.AggregateDrawingRecords(this.book.DrawingManager, false);
			EscherAggregate escherAggregate = (EscherAggregate)this.Sheet.FindFirstRecordBySid(9876);
			IList escherRecords = escherAggregate.EscherRecords;
			foreach (object obj in escherRecords)
			{
				EscherRecord escherRecord = (EscherRecord)obj;
				if (fat)
				{
					Console.WriteLine(escherRecord.ToString());
				}
				else
				{
					escherRecord.Display(0);
				}
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x060025EA RID: 9706 RVA: 0x000784E8 File Offset: 0x000766E8
		public EscherAggregate DrawingEscherAggregate
		{
			get
			{
				this.book.FindDrawingGroup();
				if (this.book.DrawingManager == null)
				{
					return null;
				}
				int num = this._sheet.AggregateDrawingRecords(this.book.DrawingManager, false);
				if (num == -1)
				{
					return null;
				}
				return (EscherAggregate)this._sheet.FindFirstRecordBySid(9876);
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x060025EB RID: 9707 RVA: 0x00078545 File Offset: 0x00076745
		public IDrawing DrawingPatriarch
		{
			get
			{
				this._patriarch = this.GetPatriarch(false);
				return this._patriarch;
			}
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x0007855A File Offset: 0x0007675A
		public IDrawing CreateDrawingPatriarch()
		{
			this._patriarch = this.GetPatriarch(true);
			return this._patriarch;
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x00078570 File Offset: 0x00076770
		private HSSFPatriarch GetPatriarch(bool createIfMissing)
		{
			if (this._patriarch != null)
			{
				return this._patriarch;
			}
			DrawingManager2 drawingManager = this.book.FindDrawingGroup();
			if (drawingManager == null)
			{
				if (!createIfMissing)
				{
					return null;
				}
				this.book.CreateDrawingGroup();
				drawingManager = this.book.DrawingManager;
			}
			EscherAggregate escherAggregate = (EscherAggregate)this._sheet.FindFirstRecordBySid(9876);
			if (escherAggregate == null || escherAggregate.GetEscherContainer() == null)
			{
				int num = this._sheet.AggregateDrawingRecords(drawingManager, false);
				if (-1 == num || (escherAggregate = (EscherAggregate)this._sheet.Records[num]) == null || escherAggregate.GetEscherContainer() == null)
				{
					if (createIfMissing)
					{
						num = this._sheet.AggregateDrawingRecords(drawingManager, true);
						escherAggregate = (EscherAggregate)this._sheet.Records[num];
						HSSFPatriarch hssfpatriarch = new HSSFPatriarch(this, escherAggregate);
						hssfpatriarch.AfterCreate();
						return hssfpatriarch;
					}
					return null;
				}
			}
			return new HSSFPatriarch(this, escherAggregate);
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x0007864F File Offset: 0x0007684F
		// (set) Token: 0x060025EF RID: 9711 RVA: 0x0007865C File Offset: 0x0007685C
		public short TabColorIndex
		{
			get
			{
				return this._sheet.TabColorIndex;
			}
			set
			{
				this._sheet.TabColorIndex = value;
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x060025F0 RID: 9712 RVA: 0x0007866A File Offset: 0x0007686A
		// (set) Token: 0x060025F1 RID: 9713 RVA: 0x00078677 File Offset: 0x00076877
		public bool IsAutoTabColor
		{
			get
			{
				return this._sheet.IsAutoTabColor;
			}
			set
			{
				this._sheet.IsAutoTabColor = value;
			}
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x00078685 File Offset: 0x00076885
		public void SetColumnGroupCollapsed(int columnNumber, bool collapsed)
		{
			this._sheet.SetColumnGroupCollapsed(columnNumber, collapsed);
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x00078694 File Offset: 0x00076894
		public void GroupColumn(int fromColumn, int toColumn)
		{
			this._sheet.GroupColumnRange(fromColumn, toColumn, true);
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x000786A4 File Offset: 0x000768A4
		public void UngroupColumn(int fromColumn, int toColumn)
		{
			this._sheet.GroupColumnRange(fromColumn, toColumn, false);
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x000786B4 File Offset: 0x000768B4
		public void GroupRow(int fromRow, int toRow)
		{
			this._sheet.GroupRowRange(fromRow, toRow, true);
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x000786C4 File Offset: 0x000768C4
		public ICellRange<ICell> RemoveArrayFormula(ICell cell)
		{
			if (cell.Sheet != this)
			{
				throw new ArgumentException("Specified cell does not belong to this sheet.");
			}
			CellValueRecordInterface cellValueRecord = ((HSSFCell)cell).CellValueRecord;
			if (!(cellValueRecord is FormulaRecordAggregate))
			{
				string str = new CellReference(cell).FormatAsString();
				throw new ArgumentException("Cell " + str + " is not part of an array formula.");
			}
			FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)cellValueRecord;
			CellRangeAddress range = formulaRecordAggregate.RemoveArrayFormula(cell.RowIndex, cell.ColumnIndex);
			ICellRange<ICell> cellRange = this.GetCellRange(range);
			foreach (ICell cell2 in cellRange)
			{
				cell2.SetCellType(CellType.Blank);
			}
			return cellRange;
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x00078784 File Offset: 0x00076984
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
			return SSCellRange<ICell>.Create(firstRow, firstColumn, num, num2, list, typeof(HSSFCell));
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x0007883C File Offset: 0x00076A3C
		public ICellRange<ICell> SetArrayFormula(string formula, CellRangeAddress range)
		{
			int sheetIndex = this._workbook.GetSheetIndex(this);
			Ptg[] ptgs = HSSFFormulaParser.Parse(formula, this._workbook, FormulaType.Array, sheetIndex);
			ICellRange<ICell> cellRange = this.GetCellRange(range);
			foreach (ICell cell in cellRange)
			{
				HSSFCell hssfcell = (HSSFCell)cell;
				hssfcell.SetCellArrayFormula(range);
			}
			HSSFCell hssfcell2 = (HSSFCell)cellRange.TopLeftCell;
			FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)hssfcell2.CellValueRecord;
			formulaRecordAggregate.SetArrayFormula(range, ptgs);
			return cellRange;
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x000788D8 File Offset: 0x00076AD8
		public void UngroupRow(int fromRow, int toRow)
		{
			this._sheet.GroupRowRange(fromRow, toRow, false);
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x000788E8 File Offset: 0x00076AE8
		public void SetRowGroupCollapsed(int row, bool collapse)
		{
			if (collapse)
			{
				this._sheet.RowsAggregate.CollapseRow(row);
				return;
			}
			this._sheet.RowsAggregate.ExpandRow(row);
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x00078910 File Offset: 0x00076B10
		public void SetDefaultColumnStyle(int column, ICellStyle style)
		{
			this._sheet.SetDefaultColumnStyle(column, (int)style.Index);
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x00078924 File Offset: 0x00076B24
		public void AutoSizeColumn(int column)
		{
			this.AutoSizeColumn(column, false);
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x00078930 File Offset: 0x00076B30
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
			}
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x00078978 File Offset: 0x00076B78
		public bool IsMergedRegion(CellRangeAddress mergedRegion)
		{
			foreach (CellRangeAddress cellRangeAddress in this._sheet.MergedRecords.MergedRegions)
			{
				if (cellRangeAddress.FirstColumn <= mergedRegion.FirstColumn && cellRangeAddress.LastColumn >= mergedRegion.LastColumn && cellRangeAddress.FirstRow <= mergedRegion.FirstRow && cellRangeAddress.LastRow >= mergedRegion.LastRow)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x00078A10 File Offset: 0x00076C10
		public CellRangeAddress GetMergedRegion(int index)
		{
			return this._sheet.GetMergedRegionAt(index);
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x00078A1E File Offset: 0x00076C1E
		public Font HSSFFont2Font(HSSFFont font1)
		{
			return new Font(font1.FontName, (float)font1.FontHeightInPoints);
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x00078A32 File Offset: 0x00076C32
		public IComment GetCellComment(int row, int column)
		{
			return this.FindCellComment(row, column);
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x00078A3C File Offset: 0x00076C3C
		public ISheetConditionalFormatting SheetConditionalFormatting
		{
			get
			{
				return new HSSFSheetConditionalFormatting(this);
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06002603 RID: 9731 RVA: 0x00078A44 File Offset: 0x00076C44
		public IList DVRecords
		{
			get
			{
				IList list = new ArrayList();
				IList records = this._sheet.Records;
				for (int i = 0; i < records.Count; i++)
				{
					if (records[i] is DVRecord)
					{
						list.Add(records[i]);
					}
				}
				return list;
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06002604 RID: 9732 RVA: 0x00078A91 File Offset: 0x00076C91
		public IWorkbook Workbook
		{
			get
			{
				return this._workbook;
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002605 RID: 9733 RVA: 0x00078A9C File Offset: 0x00076C9C
		public string SheetName
		{
			get
			{
				IWorkbook workbook = this.Workbook;
				int sheetIndex = workbook.GetSheetIndex(this);
				return workbook.GetSheetName(sheetIndex);
			}
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x00078ABF File Offset: 0x00076CBF
		public IDataValidationHelper GetDataValidationHelper()
		{
			return new HSSFDataValidationHelper(this);
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x00078AC8 File Offset: 0x00076CC8
		public IAutoFilter SetAutoFilter(CellRangeAddress range)
		{
			InternalWorkbook workbook = this._workbook.Workbook;
			int sheetIndex = this._workbook.GetSheetIndex(this);
			NameRecord nameRecord = workbook.GetSpecificBuiltinRecord(13, sheetIndex + 1);
			if (nameRecord == null)
			{
				nameRecord = workbook.CreateBuiltInName(13, sheetIndex + 1);
			}
			int num = range.FirstRow;
			if (num == -1)
			{
				num = 0;
			}
			Area3DPtg area3DPtg = new Area3DPtg(num, range.LastRow, range.FirstColumn, range.LastColumn, false, false, false, false, sheetIndex);
			nameRecord.NameDefinition = new Ptg[]
			{
				area3DPtg
			};
			AutoFilterInfoRecord autoFilterInfoRecord = new AutoFilterInfoRecord();
			int num2 = 1 + range.LastColumn - range.FirstColumn;
			autoFilterInfoRecord.NumEntries = (short)num2;
			int index = this._sheet.FindFirstRecordLocBySid(512);
			this._sheet.Records.Insert(index, autoFilterInfoRecord);
			HSSFPatriarch hssfpatriarch = (HSSFPatriarch)this.CreateDrawingPatriarch();
			for (int i = range.FirstColumn; i <= range.LastColumn; i++)
			{
				hssfpatriarch.CreateComboBox(new HSSFClientAnchor(0, 0, 0, 0, (int)((short)i), num, (int)((short)(i + 1)), num + 1));
			}
			return new HSSFAutoFilter(this);
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x00078BE0 File Offset: 0x00076DE0
		protected internal HSSFComment FindCellComment(int row, int column)
		{
			HSSFPatriarch hssfpatriarch = this.DrawingPatriarch as HSSFPatriarch;
			if (hssfpatriarch == null)
			{
				hssfpatriarch = (this.CreateDrawingPatriarch() as HSSFPatriarch);
			}
			return this.LookForComment(hssfpatriarch, row, column);
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x00078C14 File Offset: 0x00076E14
		private HSSFComment LookForComment(HSSFShapeContainer container, int row, int column)
		{
			foreach (object obj in container.Children)
			{
				HSSFShape hssfshape = (HSSFShape)obj;
				if (hssfshape is HSSFShapeGroup)
				{
					HSSFShape hssfshape2 = this.LookForComment((HSSFShapeContainer)hssfshape, row, column);
					if (hssfshape2 != null)
					{
						return (HSSFComment)hssfshape2;
					}
				}
				else if (hssfshape is HSSFComment)
				{
					HSSFComment hssfcomment = (HSSFComment)hssfshape;
					if (hssfcomment.HasPosition && hssfcomment.Column == column && hssfcomment.Row == row)
					{
						return hssfcomment;
					}
				}
			}
			return null;
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x00078CBC File Offset: 0x00076EBC
		// (set) Token: 0x0600260B RID: 9739 RVA: 0x00078CC8 File Offset: 0x00076EC8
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

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x0600260C RID: 9740 RVA: 0x00078CE4 File Offset: 0x00076EE4
		// (set) Token: 0x0600260D RID: 9741 RVA: 0x00078CF0 File Offset: 0x00076EF0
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

		// Token: 0x0600260E RID: 9742 RVA: 0x00078D0C File Offset: 0x00076F0C
		private void SetRepeatingRowsAndColumns(CellRangeAddress rowDef, CellRangeAddress colDef)
		{
			int sheetIndex = this._workbook.GetSheetIndex(this);
			int lastRowIndex = SpreadsheetVersion.EXCEL97.LastRowIndex;
			int lastColumnIndex = SpreadsheetVersion.EXCEL97.LastColumnIndex;
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			int num4 = -1;
			if (rowDef != null)
			{
				num3 = rowDef.FirstRow;
				num4 = rowDef.LastRow;
				if ((num3 == -1 && num4 != -1) || num3 > num4 || num3 < 0 || num3 > lastRowIndex || num4 < 0 || num4 > lastRowIndex)
				{
					throw new ArgumentException("Invalid row range specification");
				}
			}
			if (colDef != null)
			{
				num = colDef.FirstColumn;
				num2 = colDef.LastColumn;
				if ((num == -1 && num2 != -1) || num > num2 || num < 0 || num > lastColumnIndex || num2 < 0 || num2 > lastColumnIndex)
				{
					throw new ArgumentException("Invalid column range specification");
				}
			}
			short externalSheetIndex = (short)this._workbook.Workbook.CheckExternSheet(sheetIndex);
			bool flag = rowDef != null && colDef != null;
			bool flag2 = rowDef == null && colDef == null;
			HSSFName hssfname = this._workbook.GetBuiltInName(7, sheetIndex);
			if (flag2)
			{
				if (hssfname != null)
				{
					this._workbook.RemoveName(hssfname);
				}
				return;
			}
			if (hssfname == null)
			{
				hssfname = this._workbook.CreateBuiltInName(7, sheetIndex);
			}
			List<Ptg> list = new List<Ptg>();
			if (flag)
			{
				int subExprLen = 23;
				list.Add(new MemFuncPtg(subExprLen));
			}
			if (colDef != null)
			{
				Area3DPtg item = new Area3DPtg(0, lastRowIndex, num, num2, false, false, false, false, (int)externalSheetIndex);
				list.Add(item);
			}
			if (rowDef != null)
			{
				Area3DPtg item2 = new Area3DPtg(num3, num4, 0, lastColumnIndex, false, false, false, false, (int)externalSheetIndex);
				list.Add(item2);
			}
			if (flag)
			{
				list.Add(UnionPtg.instance);
			}
			Ptg[] nameDefinition = list.ToArray();
			hssfname.SetNameDefinition(nameDefinition);
			HSSFPrintSetup hssfprintSetup = (HSSFPrintSetup)this.PrintSetup;
			hssfprintSetup.ValidSettings = false;
			this.SetActive(true);
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x00078EC8 File Offset: 0x000770C8
		private CellRangeAddress GetRepeatingRowsOrColums(bool rows)
		{
			NameRecord builtinNameRecord = this.GetBuiltinNameRecord(7);
			if (builtinNameRecord == null)
			{
				return null;
			}
			Ptg[] nameDefinition = builtinNameRecord.NameDefinition;
			if (builtinNameRecord.NameDefinition == null)
			{
				return null;
			}
			int lastRowIndex = SpreadsheetVersion.EXCEL97.LastRowIndex;
			int lastColumnIndex = SpreadsheetVersion.EXCEL97.LastColumnIndex;
			foreach (Ptg ptg in nameDefinition)
			{
				if (ptg is Area3DPtg)
				{
					Area3DPtg area3DPtg = (Area3DPtg)ptg;
					CellRangeAddress result;
					if (area3DPtg.FirstColumn == 0 && area3DPtg.LastColumn == lastColumnIndex)
					{
						if (!rows)
						{
							goto IL_BE;
						}
						CellRangeAddress cellRangeAddress = new CellRangeAddress(area3DPtg.FirstRow, area3DPtg.LastRow, -1, -1);
						result = cellRangeAddress;
					}
					else
					{
						if (area3DPtg.FirstRow != 0 || area3DPtg.LastRow != lastRowIndex || rows)
						{
							goto IL_BE;
						}
						CellRangeAddress cellRangeAddress2 = new CellRangeAddress(-1, -1, area3DPtg.FirstColumn, area3DPtg.LastColumn);
						result = cellRangeAddress2;
					}
					return result;
				}
				IL_BE:;
			}
			return null;
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x00078FA8 File Offset: 0x000771A8
		private NameRecord GetBuiltinNameRecord(byte builtinCode)
		{
			int sheetIndex = this._workbook.GetSheetIndex(this);
			int num = this._workbook.FindExistingBuiltinNameRecordIdx(sheetIndex, builtinCode);
			if (num == -1)
			{
				return null;
			}
			return this._workbook.GetNameRecord(num);
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x00078FE2 File Offset: 0x000771E2
		public int GetColumnOutlineLevel(int columnIndex)
		{
			return this._sheet.GetColumnOutlineLevel(columnIndex);
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x00078FF0 File Offset: 0x000771F0
		public ISheet CopySheet()
		{
			return this.CopySheet(this.SheetName + " - Copy", true);
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x00079009 File Offset: 0x00077209
		public ISheet CopySheet(bool CopyStyle)
		{
			return this.CopySheet(this.SheetName + " - Copy", CopyStyle);
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x00079022 File Offset: 0x00077222
		public ISheet CopySheet(string Name)
		{
			return this.CopySheet(Name, true);
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x0007902C File Offset: 0x0007722C
		public ISheet CopySheet(string Name, bool copyStyle)
		{
			int num = 0;
			HSSFSheet hssfsheet = (HSSFSheet)this.Workbook.CreateSheet(Name);
			hssfsheet._sheet = this.Sheet.CloneSheet();
			IDictionary<int, HSSFCellStyle> styleMap = copyStyle ? new Dictionary<int, HSSFCellStyle>() : null;
			for (int i = this.FirstRowNum; i <= this.LastRowNum; i++)
			{
				HSSFRow hssfrow = (HSSFRow)this.GetRow(i);
				HSSFRow destRow = (HSSFRow)hssfsheet.CreateRow(i);
				if (hssfrow != null)
				{
					HSSFSheet.CopyRow(this, hssfsheet, hssfrow, destRow, styleMap, new Dictionary<short, short>(), true);
					if ((int)hssfrow.LastCellNum > num)
					{
						num = (int)hssfrow.LastCellNum;
					}
				}
			}
			for (int j = 0; j <= num; j++)
			{
				hssfsheet.SetColumnWidth(j, this.GetColumnWidth(j));
			}
			hssfsheet.ForceFormulaRecalculation = true;
			hssfsheet.PrintSetup.Landscape = this.PrintSetup.Landscape;
			hssfsheet.PrintSetup.HResolution = this.PrintSetup.HResolution;
			hssfsheet.PrintSetup.VResolution = this.PrintSetup.VResolution;
			hssfsheet.SetMargin(MarginType.LeftMargin, this.GetMargin(MarginType.LeftMargin));
			hssfsheet.SetMargin(MarginType.RightMargin, this.GetMargin(MarginType.RightMargin));
			hssfsheet.SetMargin(MarginType.TopMargin, this.GetMargin(MarginType.TopMargin));
			hssfsheet.SetMargin(MarginType.BottomMargin, this.GetMargin(MarginType.BottomMargin));
			hssfsheet.PrintSetup.HeaderMargin = this.PrintSetup.HeaderMargin;
			hssfsheet.PrintSetup.FooterMargin = this.PrintSetup.FooterMargin;
			hssfsheet.Header.Left = this.Header.Left;
			hssfsheet.Header.Center = this.Header.Center;
			hssfsheet.Header.Right = this.Header.Right;
			hssfsheet.Footer.Left = this.Footer.Left;
			hssfsheet.Footer.Center = this.Footer.Center;
			hssfsheet.Footer.Right = this.Footer.Right;
			hssfsheet.PrintSetup.Scale = this.PrintSetup.Scale;
			hssfsheet.PrintSetup.FitHeight = this.PrintSetup.FitHeight;
			hssfsheet.PrintSetup.FitWidth = this.PrintSetup.FitWidth;
			return hssfsheet;
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x00079258 File Offset: 0x00077458
		public void CopyTo(HSSFWorkbook dest, string name, bool copyStyle, bool keepFormulas)
		{
			int num = 0;
			HSSFSheet hssfsheet = (HSSFSheet)dest.CreateSheet(name);
			hssfsheet._sheet = this.Sheet.CloneSheet();
			Dictionary<short, short> paletteMap = new Dictionary<short, short>();
			if (dest.NumberOfSheets == 1)
			{
				dest.Workbook.CustomPalette.ClearColors();
				paletteMap = HSSFSheet.MergePalettes(this.Workbook as HSSFWorkbook, dest);
			}
			else if (dest != this.Workbook)
			{
				paletteMap = HSSFSheet.MergePalettes(this.Workbook as HSSFWorkbook, dest);
			}
			IDictionary<int, HSSFCellStyle> styleMap = copyStyle ? new Dictionary<int, HSSFCellStyle>() : null;
			for (int i = this.FirstRowNum; i <= this.LastRowNum; i++)
			{
				HSSFRow hssfrow = (HSSFRow)this.GetRow(i);
				HSSFRow destRow = (HSSFRow)hssfsheet.CreateRow(i);
				if (hssfrow != null)
				{
					HSSFSheet.CopyRow(this, hssfsheet, hssfrow, destRow, styleMap, paletteMap, keepFormulas);
					if ((int)hssfrow.LastCellNum > num)
					{
						num = (int)hssfrow.LastCellNum;
					}
				}
			}
			for (int j = 0; j < num; j++)
			{
				hssfsheet.SetColumnWidth(j, this.GetColumnWidth(j));
			}
			hssfsheet.ForceFormulaRecalculation = true;
			hssfsheet.PrintSetup.Landscape = this.PrintSetup.Landscape;
			hssfsheet.PrintSetup.HResolution = this.PrintSetup.HResolution;
			hssfsheet.PrintSetup.VResolution = this.PrintSetup.VResolution;
			hssfsheet.SetMargin(MarginType.LeftMargin, this.GetMargin(MarginType.LeftMargin));
			hssfsheet.SetMargin(MarginType.RightMargin, this.GetMargin(MarginType.RightMargin));
			hssfsheet.SetMargin(MarginType.TopMargin, this.GetMargin(MarginType.TopMargin));
			hssfsheet.SetMargin(MarginType.BottomMargin, this.GetMargin(MarginType.BottomMargin));
			hssfsheet.PrintSetup.HeaderMargin = this.PrintSetup.HeaderMargin;
			hssfsheet.PrintSetup.FooterMargin = this.PrintSetup.FooterMargin;
			hssfsheet.Header.Left = this.Header.Left;
			hssfsheet.Header.Center = this.Header.Center;
			hssfsheet.Header.Right = this.Header.Right;
			hssfsheet.Footer.Left = this.Footer.Left;
			hssfsheet.Footer.Center = this.Footer.Center;
			hssfsheet.Footer.Right = this.Footer.Right;
			hssfsheet.PrintSetup.Scale = this.PrintSetup.Scale;
			hssfsheet.PrintSetup.FitHeight = this.PrintSetup.FitHeight;
			hssfsheet.PrintSetup.FitWidth = this.PrintSetup.FitWidth;
			EscherAggregate drawingEscherAggregate = this.DrawingEscherAggregate;
			if (drawingEscherAggregate != null)
			{
				if (dest.Workbook.DrawingManager == null)
				{
					dest.Workbook.CreateDrawingGroup();
				}
				EscherAggregate drawingEscherAggregate2 = hssfsheet.DrawingEscherAggregate;
				IEnumerable<int> enumerable = this.FindUsedPictures(drawingEscherAggregate.EscherRecords);
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				IList allPictures = this.Workbook.GetAllPictures();
				foreach (int num2 in enumerable)
				{
					if (num2 <= allPictures.Count)
					{
						HSSFPictureData hssfpictureData = (HSSFPictureData)allPictures[num2 - 1];
						int value = dest.AddPicture(hssfpictureData.Data, (PictureType)hssfpictureData.Format);
						dictionary.Add(num2, value);
					}
				}
				foreach (EscherRecord parent in drawingEscherAggregate2.EscherRecords)
				{
					this.ApplyEscherRemap(parent, dictionary);
				}
			}
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x000795E4 File Offset: 0x000777E4
		private IEnumerable<int> FindUsedPictures(IEnumerable<EscherRecord> escherRecords)
		{
			List<int> list = new List<int>();
			foreach (EscherRecord parent in escherRecords)
			{
				this.GetSheetImageIds(parent, list);
			}
			return list;
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x00079634 File Offset: 0x00077834
		private void GetSheetImageIds(EscherRecord parent, List<int> usedIds)
		{
			foreach (EscherRecord escherRecord in parent.ChildRecords)
			{
				if (escherRecord is EscherOptRecord)
				{
					EscherOptRecord escherOptRecord = (EscherOptRecord)escherRecord;
					foreach (EscherProperty escherProperty in escherOptRecord.EscherProperties)
					{
						if (escherProperty.PropertyNumber == 260)
						{
							int propertyValue = ((EscherSimpleProperty)escherProperty).PropertyValue;
							if (!usedIds.Contains(propertyValue))
							{
								usedIds.Add(propertyValue);
								break;
							}
							break;
						}
					}
				}
				if (escherRecord.ChildRecords.Count > 0)
				{
					foreach (EscherRecord parent2 in escherRecord.ChildRecords)
					{
						this.GetSheetImageIds(parent2, usedIds);
					}
				}
			}
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x00079754 File Offset: 0x00077954
		private void ApplyEscherRemap(EscherRecord parent, Dictionary<int, int> mappings)
		{
			foreach (EscherRecord escherRecord in parent.ChildRecords)
			{
				if (escherRecord is EscherOptRecord)
				{
					EscherOptRecord escherOptRecord = (EscherOptRecord)escherRecord;
					foreach (EscherProperty escherProperty in escherOptRecord.EscherProperties)
					{
						if (escherProperty.PropertyNumber == 260)
						{
							int propertyValue = ((EscherSimpleProperty)escherProperty).PropertyValue;
							if (mappings.ContainsKey(propertyValue))
							{
								((EscherSimpleProperty)escherProperty).PropertyValue = mappings[propertyValue];
								break;
							}
							break;
						}
					}
				}
				if (escherRecord.ChildRecords.Count > 0)
				{
					foreach (EscherRecord parent2 in escherRecord.ChildRecords)
					{
						this.ApplyEscherRemap(parent2, mappings);
					}
				}
			}
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x0007987C File Offset: 0x00077A7C
		private static Dictionary<short, short> MergePalettes(HSSFWorkbook source, HSSFWorkbook dest)
		{
			Dictionary<short, short> dictionary = new Dictionary<short, short>();
			for (short num = 0; num < source.Workbook.CustomPalette.NumColors; num += 1)
			{
				byte[] color = source.Workbook.CustomPalette.GetColor(num + 8);
				bool flag = false;
				for (short num2 = 0; num2 < dest.Workbook.CustomPalette.NumColors; num2 += 1)
				{
					byte[] color2 = dest.Workbook.CustomPalette.GetColor(num2 + 8);
					if (color[0] == color2[0] && color[1] == color2[1] && color[2] == color2[2])
					{
						flag = true;
						dictionary.Add(num + 8, num2 + 8);
						break;
					}
				}
				if (!flag)
				{
					short numColors = dest.Workbook.CustomPalette.NumColors;
					dest.Workbook.CustomPalette.SetColor(numColors + 8, color[0], color[1], color[2]);
					dictionary.Add(num + 8, numColors + 8);
				}
			}
			return dictionary;
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x00079970 File Offset: 0x00077B70
		private static void CopyRow(HSSFSheet srcSheet, HSSFSheet destSheet, HSSFRow srcRow, HSSFRow destRow, IDictionary<int, HSSFCellStyle> styleMap, Dictionary<short, short> paletteMap, bool keepFormulas)
		{
			List<CellRangeAddress> mergedRegions = destSheet.Sheet.MergedRecords.MergedRegions;
			destRow.Height = srcRow.Height;
			destRow.IsHidden = srcRow.IsHidden;
			destRow.RowRecord.OptionFlags = srcRow.RowRecord.OptionFlags;
			for (int i = (int)srcRow.FirstCellNum; i <= (int)srcRow.LastCellNum; i++)
			{
				HSSFCell hssfcell = (HSSFCell)srcRow.GetCell(i);
				HSSFCell hssfcell2 = (HSSFCell)destRow.GetCell(i);
				if (srcSheet.Workbook == destSheet.Workbook)
				{
					hssfcell2 = (HSSFCell)destRow.GetCell(i);
				}
				if (hssfcell != null)
				{
					if (hssfcell2 == null)
					{
						hssfcell2 = (HSSFCell)destRow.CreateCell(i);
					}
					HSSFCellUtil.CopyCell(hssfcell, hssfcell2, styleMap, paletteMap, keepFormulas);
					CellRangeAddress mergedRegion = HSSFSheet.GetMergedRegion(srcSheet, srcRow.RowNum, (short)hssfcell.ColumnIndex);
					if (mergedRegion != null)
					{
						CellRangeAddress cellRangeAddress = new CellRangeAddress(mergedRegion.FirstRow, mergedRegion.LastRow, mergedRegion.FirstColumn, mergedRegion.LastColumn);
						if (HSSFSheet.IsNewMergedRegion(cellRangeAddress, mergedRegions))
						{
							mergedRegions.Add(cellRangeAddress);
						}
					}
				}
			}
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x00079A7C File Offset: 0x00077C7C
		public static CellRangeAddress GetMergedRegion(HSSFSheet sheet, int rowNum, short cellNum)
		{
			for (int i = 0; i < sheet.NumMergedRegions; i++)
			{
				CellRangeAddress mergedRegion = sheet.GetMergedRegion(i);
				if (rowNum >= mergedRegion.FirstRow && rowNum <= mergedRegion.LastRow && (int)cellNum >= mergedRegion.FirstColumn && (int)cellNum <= mergedRegion.LastColumn)
				{
					return mergedRegion;
				}
			}
			return null;
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x00079ACC File Offset: 0x00077CCC
		private static bool AreAllTrue(params bool[] values)
		{
			for (int i = 0; i < values.Length; i++)
			{
				if (!values[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x00079AF0 File Offset: 0x00077CF0
		private static bool IsNewMergedRegion(CellRangeAddress newMergedRegion, List<CellRangeAddress> mergedRegions)
		{
			bool result = true;
			foreach (CellRangeAddress cellRangeAddress in mergedRegions)
			{
				bool flag = cellRangeAddress.FirstRow == newMergedRegion.FirstRow;
				bool flag2 = cellRangeAddress.LastRow == newMergedRegion.LastRow;
				bool flag3 = cellRangeAddress.FirstColumn == newMergedRegion.FirstColumn;
				bool flag4 = cellRangeAddress.LastColumn == newMergedRegion.LastColumn;
				if (HSSFSheet.AreAllTrue(new bool[]
				{
					flag,
					flag2,
					flag3,
					flag4
				}))
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x0400127B RID: 4731
		public const int INITIAL_CAPACITY = 20;

		// Token: 0x0400127C RID: 4732
		private static float PX_DEFAULT = 32f;

		// Token: 0x0400127D RID: 4733
		private static float PX_MODIFIED = 36.56f;

		// Token: 0x0400127E RID: 4734
		private InternalSheet _sheet;

		// Token: 0x0400127F RID: 4735
		private Dictionary<int, IRow> rows;

		// Token: 0x04001280 RID: 4736
		public InternalWorkbook book;

		// Token: 0x04001281 RID: 4737
		protected HSSFWorkbook _workbook;

		// Token: 0x04001282 RID: 4738
		private int firstrow;

		// Token: 0x04001283 RID: 4739
		private int lastrow;

		// Token: 0x04001284 RID: 4740
		[NonSerialized]
		private HSSFPatriarch _patriarch;

		// Token: 0x020003B8 RID: 952
		private class RecordVisitor1 : RecordVisitor
		{
			// Token: 0x06002620 RID: 9760 RVA: 0x00079BBA File Offset: 0x00077DBA
			public RecordVisitor1(List<IDataValidation> hssfValidations, IWorkbook workbook)
			{
				this.hssfValidations = hssfValidations;
				this.workbook = workbook;
				this.book = HSSFEvaluationWorkbook.Create(workbook);
			}

			// Token: 0x06002621 RID: 9761 RVA: 0x00079BDC File Offset: 0x00077DDC
			public void VisitRecord(Record r)
			{
				if (!(r is DVRecord))
				{
					return;
				}
				DVRecord dvrecord = (DVRecord)r;
				CellRangeAddressList regions = dvrecord.CellRangeAddress.Copy();
				DVConstraint constraint = DVConstraint.CreateDVConstraint(dvrecord, this.book);
				HSSFDataValidation hssfdataValidation = new HSSFDataValidation(regions, constraint);
				hssfdataValidation.ErrorStyle = dvrecord.ErrorStyle;
				hssfdataValidation.EmptyCellAllowed = dvrecord.EmptyCellAllowed;
				hssfdataValidation.SuppressDropDownArrow = dvrecord.SuppressDropdownArrow;
				hssfdataValidation.CreatePromptBox(dvrecord.PromptTitle, dvrecord.PromptText);
				hssfdataValidation.ShowPromptBox = dvrecord.ShowPromptOnCellSelected;
				hssfdataValidation.CreateErrorBox(dvrecord.ErrorTitle, dvrecord.ErrorText);
				hssfdataValidation.ShowErrorBox = dvrecord.ShowErrorOnInvalidValue;
				this.hssfValidations.Add(hssfdataValidation);
			}

			// Token: 0x04001285 RID: 4741
			private List<IDataValidation> hssfValidations;

			// Token: 0x04001286 RID: 4742
			private IWorkbook workbook;

			// Token: 0x04001287 RID: 4743
			private HSSFEvaluationWorkbook book;
		}
	}
}
