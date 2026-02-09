using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using NPOI.DDF;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.UserModel.Contrib;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000194 RID: 404
	[Serializable]
	public class HSSFSheet : Sheet, IDisposable
	{
		// Token: 0x06000EEC RID: 3820 RVA: 0x00027F98 File Offset: 0x00026198
		public HSSFSheet(HSSFWorkbook _workbook)
		{
			this._sheet = InternalSheet.CreateSheet();
			this.rows = new Dictionary<int, Row>();
			this._workbook = _workbook;
			this.book = _workbook.Workbook;
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x00027FC9 File Offset: 0x000261C9
		public void Dispose()
		{
			if (this._sheet != null)
			{
				this._sheet.Dispose();
			}
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x00027FDE File Offset: 0x000261DE
		public HSSFSheet(HSSFWorkbook workbook, InternalSheet sheet)
		{
			this._sheet = sheet;
			this.rows = new Dictionary<int, Row>();
			this._workbook = workbook;
			this.book = this._workbook.Workbook;
			this.SetPropertiesFromSheet(this._sheet);
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0002801C File Offset: 0x0002621C
		public HSSFSheet CloneSheet(HSSFWorkbook workbook)
		{
			return new HSSFSheet(workbook, this._sheet.CloneSheet());
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00028030 File Offset: 0x00026230
		private void SetPropertiesFromSheet(InternalSheet sheet)
		{
			RowRecord nextRow = this._sheet.NextRow;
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
							throw new Exception("Unexpected missing row when some rows already present");
						}
						RowRecord row = new RowRecord(cellValueRecordInterface.Row);
						this._sheet.AddRow(row);
						hssfrow2 = this.CreateRowFromRecord(row);
					}
				}
				if (hssfrow2 != null)
				{
					hssfrow = hssfrow2;
					Record record = cellValueRecordInterface as Record;
					hssfrow2.CreateCellFromRecord(cellValueRecordInterface);
				}
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x00028128 File Offset: 0x00026328
		// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x0002813A File Offset: 0x0002633A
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

		// Token: 0x06000EF3 RID: 3827 RVA: 0x00028150 File Offset: 0x00026350
		public Row CreateRow(int rownum)
		{
			HSSFRow hssfrow = new HSSFRow(this._workbook, this, rownum);
			this.AddRow(hssfrow, true);
			return hssfrow;
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x00028174 File Offset: 0x00026374
		private HSSFRow CreateRowFromRecord(RowRecord row)
		{
			HSSFRow hssfrow = new HSSFRow(this._workbook, this, row);
			this.AddRow(hssfrow, false);
			return hssfrow;
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x00028198 File Offset: 0x00026398
		public void RemoveRow(Row row)
		{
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

		// Token: 0x06000EF6 RID: 3830 RVA: 0x00028288 File Offset: 0x00026488
		private int FindLastRow(int lastrow)
		{
			if (lastrow < 1)
			{
				return 0;
			}
			int num = lastrow - 1;
			Row row = this.GetRow(num);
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

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000282C4 File Offset: 0x000264C4
		private int FindFirstRow(int firstrow)
		{
			int num = firstrow + 1;
			Row row = this.GetRow(num);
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

		// Token: 0x06000EF8 RID: 3832 RVA: 0x00028304 File Offset: 0x00026504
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

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00028380 File Offset: 0x00026580
		public CellStyle GetColumnStyle(int column)
		{
			short xfindexForColAt = this._sheet.GetXFIndexForColAt((short)column);
			if (xfindexForColAt == 15)
			{
				return null;
			}
			ExtendedFormatRecord exFormatAt = this.book.GetExFormatAt((int)xfindexForColAt);
			return new HSSFCellStyle(xfindexForColAt, exFormatAt, this.book);
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x000283BC File Offset: 0x000265BC
		public Row GetRow(int rowIndex)
		{
			if (!this.rows.ContainsKey(rowIndex))
			{
				return null;
			}
			return (HSSFRow)this.rows[rowIndex];
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x000283DF File Offset: 0x000265DF
		public int PhysicalNumberOfRows
		{
			get
			{
				return this.rows.Count;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x000283EC File Offset: 0x000265EC
		public int FirstRowNum
		{
			get
			{
				return this.firstrow;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x000283F4 File Offset: 0x000265F4
		public int LastRowNum
		{
			get
			{
				return this.lastrow;
			}
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x000283FC File Offset: 0x000265FC
		public void AddValidationData(HSSFDataValidation dataValidation)
		{
			if (dataValidation == null)
			{
				throw new ArgumentException("objValidation must not be null");
			}
			DataValidityTable orCreateDataValidityTable = this._sheet.GetOrCreateDataValidityTable();
			DVRecord dvRecord = dataValidation.CreateDVRecord(this._workbook);
			orCreateDataValidityTable.AddDataValidation(dvRecord);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00028437 File Offset: 0x00026637
		public void SetColumnHidden(int column, bool hidden)
		{
			this._sheet.SetColumnHidden(column, hidden);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00028446 File Offset: 0x00026646
		public bool IsColumnHidden(int column)
		{
			return this._sheet.IsColumnHidden(column);
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00028454 File Offset: 0x00026654
		public void SetColumnWidth(int column, int width)
		{
			this._sheet.SetColumnWidth(column, width);
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x00028463 File Offset: 0x00026663
		public int GetColumnWidth(int column)
		{
			return this._sheet.GetColumnWidth(column);
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x00028471 File Offset: 0x00026671
		// (set) Token: 0x06000F04 RID: 3844 RVA: 0x0002847E File Offset: 0x0002667E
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

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x0002848C File Offset: 0x0002668C
		// (set) Token: 0x06000F06 RID: 3846 RVA: 0x00028499 File Offset: 0x00026699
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

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x000284A7 File Offset: 0x000266A7
		// (set) Token: 0x06000F08 RID: 3848 RVA: 0x000284B8 File Offset: 0x000266B8
		public float DefaultRowHeightInPoints
		{
			get
			{
				return (float)(this._sheet.DefaultRowHeight / 20);
			}
			set
			{
				this._sheet.DefaultRowHeight = (short)(value * 20f);
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x000284CD File Offset: 0x000266CD
		// (set) Token: 0x06000F0A RID: 3850 RVA: 0x000284DA File Offset: 0x000266DA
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

		// Token: 0x06000F0B RID: 3851 RVA: 0x000284E8 File Offset: 0x000266E8
		public int AddMergedRegion(NPOI.SS.Util.Region region)
		{
			return this._sheet.AddMergedRegion(region.RowFrom, region.ColumnFrom, region.RowTo, region.ColumnTo);
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x0002850D File Offset: 0x0002670D
		public int AddMergedRegion(CellRangeAddress region)
		{
			return this._sheet.AddMergedRegion(region.FirstRow, region.FirstColumn, region.LastRow, region.LastColumn);
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x00028532 File Offset: 0x00026732
		// (set) Token: 0x06000F0E RID: 3854 RVA: 0x0002853F File Offset: 0x0002673F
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

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x0002854D File Offset: 0x0002674D
		// (set) Token: 0x06000F10 RID: 3856 RVA: 0x00028564 File Offset: 0x00026764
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

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x0002857C File Offset: 0x0002677C
		// (set) Token: 0x06000F12 RID: 3858 RVA: 0x00028593 File Offset: 0x00026793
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

		// Token: 0x06000F13 RID: 3859 RVA: 0x000285AB File Offset: 0x000267AB
		public void RemoveMergedRegion(int index)
		{
			this._sheet.RemoveMergedRegion(index);
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x000285B9 File Offset: 0x000267B9
		public int NumMergedRegions
		{
			get
			{
				return this._sheet.NumMergedRegions;
			}
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x000285C8 File Offset: 0x000267C8
		public NPOI.SS.Util.Region GetMergedRegionAt(int index)
		{
			CellRangeAddress mergedRegion = this.GetMergedRegion(index);
			return new NPOI.SS.Util.Region(mergedRegion.FirstRow, (int)((short)mergedRegion.FirstColumn), mergedRegion.LastRow, (int)((short)mergedRegion.LastColumn));
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000285FC File Offset: 0x000267FC
		public IEnumerator GetRowEnumerator()
		{
			return this.rows.Values.GetEnumerator();
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x00028613 File Offset: 0x00026813
		public InternalSheet Sheet
		{
			get
			{
				return this._sheet;
			}
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x0002861B File Offset: 0x0002681B
		public void SetActiveCell(int row, int column)
		{
			this._sheet.SetActiveCellRange(row, row, column, column);
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x0002862C File Offset: 0x0002682C
		public void SetActiveCellRange(int firstRow, int lastRow, int firstColumn, int lastColumn)
		{
			this._sheet.SetActiveCellRange(firstRow, lastRow, firstColumn, lastColumn);
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x0002863E File Offset: 0x0002683E
		public void SetActiveCellRange(List<CellRangeAddress8Bit> cellranges, int activeRange, int activeRow, int activeColumn)
		{
			this._sheet.SetActiveCellRange(cellranges, activeRange, activeRow, activeColumn);
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x00028650 File Offset: 0x00026850
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x0002866C File Offset: 0x0002686C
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

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x00028696 File Offset: 0x00026896
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x000286B4 File Offset: 0x000268B4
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

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x000286DE File Offset: 0x000268DE
		// (set) Token: 0x06000F20 RID: 3872 RVA: 0x000286FC File Offset: 0x000268FC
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

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x00028726 File Offset: 0x00026926
		// (set) Token: 0x06000F22 RID: 3874 RVA: 0x00028744 File Offset: 0x00026944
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

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0002876E File Offset: 0x0002696E
		// (set) Token: 0x06000F24 RID: 3876 RVA: 0x0002878C File Offset: 0x0002698C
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

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x000287B6 File Offset: 0x000269B6
		// (set) Token: 0x06000F26 RID: 3878 RVA: 0x000287D4 File Offset: 0x000269D4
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

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000F27 RID: 3879 RVA: 0x000287FE File Offset: 0x000269FE
		// (set) Token: 0x06000F28 RID: 3880 RVA: 0x0002881C File Offset: 0x00026A1C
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

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x00028846 File Offset: 0x00026A46
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x00028864 File Offset: 0x00026A64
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

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x0002888E File Offset: 0x00026A8E
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x000288A0 File Offset: 0x00026AA0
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

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x000288B3 File Offset: 0x00026AB3
		public PrintSetup PrintSetup
		{
			get
			{
				return new HSSFPrintSetup(this._sheet.PageSettings.PrintSetup);
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000F2E RID: 3886 RVA: 0x000288CA File Offset: 0x00026ACA
		public Header Header
		{
			get
			{
				return new HSSFHeader(this._sheet.PageSettings);
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x000288DC File Offset: 0x00026ADC
		public Footer Footer
		{
			get
			{
				return new HSSFFooter(this._sheet.PageSettings);
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000F30 RID: 3888 RVA: 0x000288EE File Offset: 0x00026AEE
		// (set) Token: 0x06000F31 RID: 3889 RVA: 0x00028900 File Offset: 0x00026B00
		public bool IsArabic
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

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x00028913 File Offset: 0x00026B13
		// (set) Token: 0x06000F33 RID: 3891 RVA: 0x00028925 File Offset: 0x00026B25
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

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x00028938 File Offset: 0x00026B38
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x0002894A File Offset: 0x00026B4A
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

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x0002895D File Offset: 0x00026B5D
		private WorksheetProtectionBlock ProtectionBlock
		{
			get
			{
				return this._sheet.ProtectionBlock;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x0002896A File Offset: 0x00026B6A
		public bool Protect
		{
			get
			{
				return this.ProtectionBlock.IsSheetProtected;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x00028977 File Offset: 0x00026B77
		public int Password
		{
			get
			{
				return this.ProtectionBlock.PasswordHash;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x00028984 File Offset: 0x00026B84
		public bool ObjectProtect
		{
			get
			{
				return this.ProtectionBlock.IsObjectProtected;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x00028991 File Offset: 0x00026B91
		public bool ScenarioProtect
		{
			get
			{
				return this.ProtectionBlock.IsScenarioProtected;
			}
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0002899E File Offset: 0x00026B9E
		public void ProtectSheet(string password)
		{
			this.ProtectionBlock.ProtectSheet(password, true, true);
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x000289B0 File Offset: 0x00026BB0
		public void SetZoom(int numerator, int denominator)
		{
			if (numerator < 1 || numerator > 65535)
			{
				throw new ArgumentException("Numerator must be greater than 1 and less than 65536");
			}
			if (denominator < 1 || denominator > 65535)
			{
				throw new ArgumentException("Denominator must be greater than 1 and less than 65536");
			}
			SCLRecord sclrecord = new SCLRecord();
			sclrecord.Numerator = (short)numerator;
			sclrecord.Denominator = (short)denominator;
			this.Sheet.SetSCLRecord(sclrecord);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x00028A10 File Offset: 0x00026C10
		public void SetEnclosedBorderOfRegion(CellRangeAddress region, CellBorderType borderType, short color)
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

		// Token: 0x06000F3E RID: 3902 RVA: 0x00028A8D File Offset: 0x00026C8D
		public void SetBorderRightOfRegion(CellRangeAddress region, CellBorderType borderType, short color)
		{
			HSSFRegionUtil.SetRightBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderRight(borderType, region, this, this._workbook);
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00028AAB File Offset: 0x00026CAB
		public void SetBorderLeftOfRegion(CellRangeAddress region, CellBorderType borderType, short color)
		{
			HSSFRegionUtil.SetLeftBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderLeft(borderType, region, this, this._workbook);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00028AC9 File Offset: 0x00026CC9
		public void SetBorderTopOfRegion(CellRangeAddress region, CellBorderType borderType, short color)
		{
			HSSFRegionUtil.SetTopBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderTop(borderType, region, this, this._workbook);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00028AE7 File Offset: 0x00026CE7
		public void SetBorderBottomOfRegion(CellRangeAddress region, CellBorderType borderType, short color)
		{
			HSSFRegionUtil.SetBottomBorderColor((int)color, region, this, this._workbook);
			HSSFRegionUtil.SetBorderBottom(borderType, region, this, this._workbook);
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x00028B05 File Offset: 0x00026D05
		// (set) Token: 0x06000F43 RID: 3907 RVA: 0x00028B12 File Offset: 0x00026D12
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

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x00028B20 File Offset: 0x00026D20
		// (set) Token: 0x06000F45 RID: 3909 RVA: 0x00028B2D File Offset: 0x00026D2D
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

		// Token: 0x06000F46 RID: 3910 RVA: 0x00028B3B File Offset: 0x00026D3B
		public void ShowInPane(short toprow, short leftcol)
		{
			this._sheet.TopRow = toprow;
			this._sheet.LeftCol = leftcol;
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00028B58 File Offset: 0x00026D58
		protected void ShiftMerged(int startRow, int endRow, int n, bool IsRow)
		{
			List<CellRangeAddress> list = new List<CellRangeAddress>();
			for (int i = 0; i < this.NumMergedRegions; i++)
			{
				CellRangeAddress mergedRegion = this.GetMergedRegion(i);
				bool flag = mergedRegion.FirstRow >= startRow || mergedRegion.LastRow >= startRow;
				bool flag2 = mergedRegion.FirstRow <= endRow || mergedRegion.LastRow <= endRow;
				if (flag && flag2 && !HSSFSheet.ContainsCell(mergedRegion, startRow - 1, 0) && !HSSFSheet.ContainsCell(mergedRegion, endRow + 1, 0))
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

		// Token: 0x06000F48 RID: 3912 RVA: 0x00028C39 File Offset: 0x00026E39
		private static bool ContainsCell(CellRangeAddress cr, int rowIx, int colIx)
		{
			return cr.FirstRow <= rowIx && cr.LastRow >= rowIx && cr.FirstColumn <= colIx && cr.LastColumn >= colIx;
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x00028C62 File Offset: 0x00026E62
		public void ShiftRows(int startRow, int endRow, int n)
		{
			this.ShiftRows(startRow, endRow, n, false, false);
		}

		// Token: 0x06000F4A RID: 3914 RVA: 0x00028C6F File Offset: 0x00026E6F
		public void ShiftRows(int startRow, int endRow, int n, bool copyRowHeight, bool resetOriginalRowHeight)
		{
			this.ShiftRows(startRow, endRow, n, copyRowHeight, resetOriginalRowHeight, true);
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00028C80 File Offset: 0x00026E80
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
				num = endRow;
				num2 = -1;
			}
			NoteRecord[] array;
			if (moveComments)
			{
				array = this._sheet.GetNoteRecords();
			}
			else
			{
				array = NoteRecord.EMPTY_ARRAY;
			}
			this.ShiftMerged(startRow, endRow, n, true);
			this._sheet.PageSettings.ShiftRowBreaks(startRow, endRow, n);
			int num3 = num;
			while (num3 >= startRow && num3 <= endRow && num3 >= 0 && num3 < 65536)
			{
				HSSFRow hssfrow = (HSSFRow)this.GetRow(num3);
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
					List<Cell> cells = hssfrow.Cells;
					foreach (Cell cell in cells)
					{
						hssfrow.RemoveCell(cell);
						CellValueRecordInterface cellValueRecord = ((HSSFCell)cell).CellValueRecord;
						cellValueRecord.Row = num3 + n;
						hssfrow2.CreateCellFromRecord(cellValueRecord);
						this._sheet.AddValueRecord(num3 + n, cellValueRecord);
						Hyperlink hyperlink = cell.Hyperlink;
						if (hyperlink != null)
						{
							hyperlink.FirstRow += n;
							hyperlink.LastRow += n;
						}
					}
					hssfrow.RemoveAllCells();
					if (moveComments)
					{
						for (int i = array.Length - 1; i >= 0; i--)
						{
							NoteRecord noteRecord = array[i];
							if (noteRecord.Row == num3)
							{
								Comment cellComment = this.GetCellComment(num3, noteRecord.Column);
								if (cellComment != null)
								{
									cellComment.Row = num3 + n;
								}
							}
						}
					}
				}
				num3 += num2;
			}
			if (endRow == this.lastrow || endRow + n > this.lastrow)
			{
				this.lastrow = Math.Min(endRow + n, 65535);
			}
			if (startRow == this.firstrow || startRow + n < this.firstrow)
			{
				this.firstrow = Math.Max(startRow + n, 0);
			}
			int sheetIndex = this._workbook.GetSheetIndex(this);
			int externSheetIndex = this.book.CheckExternSheet(sheetIndex);
			FormulaShifter shifter = FormulaShifter.CreateForRowShift(externSheetIndex, startRow, endRow, n);
			this._sheet.UpdateFormulasAfterCellShift(shifter, externSheetIndex);
			int numberOfSheets = this._workbook.NumberOfSheets;
			for (int j = 0; j < numberOfSheets; j++)
			{
				InternalSheet sheet = ((HSSFSheet)this._workbook.GetSheetAt(j)).Sheet;
				if (sheet != this._sheet)
				{
					int externSheetIndex2 = this.book.CheckExternSheet(j);
					sheet.UpdateFormulasAfterCellShift(shifter, externSheetIndex2);
				}
			}
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00028F2C File Offset: 0x0002712C
		public void InsertChartRecords(IList records)
		{
			int num = this._sheet.FindFirstRecordLocBySid(574);
			int num2 = 0;
			foreach (object obj in records)
			{
				Record record = (Record)obj;
				this._sheet.Records.Insert(num + num2, records);
				num2++;
			}
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00028FA4 File Offset: 0x000271A4
		public void CreateFreezePane(int colSplit, int rowSplit, int leftmostColumn, int topRow)
		{
			if (colSplit < 0 || colSplit > 255)
			{
				throw new ArgumentException("Column must be between 0 and 255");
			}
			if (rowSplit < 0 || rowSplit > 65535)
			{
				throw new ArgumentException("Row must be between 0 and 65535");
			}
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

		// Token: 0x06000F4E RID: 3918 RVA: 0x0002900E File Offset: 0x0002720E
		public void CreateFreezePane(int colSplit, int rowSplit)
		{
			this.CreateFreezePane(colSplit, rowSplit, colSplit, rowSplit);
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x0002901A File Offset: 0x0002721A
		public void CreateSplitPane(int xSplitPos, int ySplitPos, int leftmostColumn, int topRow, PanePosition activePane)
		{
			this.Sheet.CreateSplitPane(xSplitPos, ySplitPos, topRow, leftmostColumn, activePane);
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000F50 RID: 3920 RVA: 0x0002902E File Offset: 0x0002722E
		public PaneInformation PaneInformation
		{
			get
			{
				return this.Sheet.PaneInformation;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x0002903B File Offset: 0x0002723B
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x00029048 File Offset: 0x00027248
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

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x00029056 File Offset: 0x00027256
		// (set) Token: 0x06000F54 RID: 3924 RVA: 0x00029063 File Offset: 0x00027263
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

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x00029071 File Offset: 0x00027271
		// (set) Token: 0x06000F56 RID: 3926 RVA: 0x0002907E File Offset: 0x0002727E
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

		// Token: 0x06000F57 RID: 3927 RVA: 0x0002908C File Offset: 0x0002728C
		public double GetMargin(MarginType margin)
		{
			return this._sheet.PageSettings.GetMargin(margin);
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x0002909F File Offset: 0x0002729F
		public void SetMargin(MarginType margin, double size)
		{
			this._sheet.PageSettings.SetMargin(margin, size);
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x000290B3 File Offset: 0x000272B3
		public void SetRowBreak(int row)
		{
			this.ValidateRow(row);
			this._sheet.PageSettings.SetRowBreak(row, 0, 255);
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x000290D3 File Offset: 0x000272D3
		public bool IsRowBroken(int row)
		{
			return this._sheet.PageSettings.IsRowBroken(row);
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x000290E6 File Offset: 0x000272E6
		public void RemoveRowBreak(int row)
		{
			this._sheet.PageSettings.RemoveRowBreak(row);
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x000290F9 File Offset: 0x000272F9
		public int[] RowBreaks
		{
			get
			{
				return this._sheet.PageSettings.RowBreaks;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x0002910B File Offset: 0x0002730B
		public int[] ColumnBreaks
		{
			get
			{
				return this._sheet.PageSettings.ColumnBreaks;
			}
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x0002911D File Offset: 0x0002731D
		public void SetColumnBreak(int column)
		{
			this.ValidateColumn(column);
			this._sheet.PageSettings.SetColumnBreak(column, 0, -1);
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00029139 File Offset: 0x00027339
		public bool IsColumnBroken(int column)
		{
			return this._sheet.PageSettings.IsColumnBroken(column);
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x0002914C File Offset: 0x0002734C
		public void RemoveColumnBreak(int column)
		{
			this._sheet.PageSettings.RemoveColumnBreak(column);
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0002915F File Offset: 0x0002735F
		protected void ValidateRow(int row)
		{
			if (row > 65535)
			{
				throw new ArgumentException("Maximum row number is 65535");
			}
			if (row < 0)
			{
				throw new ArgumentException("Minumum row number is 0");
			}
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00029183 File Offset: 0x00027383
		protected void ValidateColumn(int column)
		{
			if (column > 255)
			{
				throw new ArgumentException("Maximum column number is 255");
			}
			if (column < 0)
			{
				throw new ArgumentException("Minimum column number is 0");
			}
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x000291A8 File Offset: 0x000273A8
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

		// Token: 0x06000F64 RID: 3940 RVA: 0x00029220 File Offset: 0x00027420
		public Drawing CreateDrawingPatriarch()
		{
			this.book.CreateDrawingGroup();
			this._sheet.AggregateDrawingRecords(this.book.DrawingManager, true);
			EscherAggregate escherAggregate = (EscherAggregate)this._sheet.FindFirstRecordBySid(9876);
			this._patriarch = new HSSFPatriarch(this, escherAggregate);
			escherAggregate.Clear();
			escherAggregate.Patriarch = this._patriarch;
			return this._patriarch;
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0002928C File Offset: 0x0002748C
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

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x000292E8 File Offset: 0x000274E8
		public Drawing DrawingPatriarch
		{
			get
			{
				if (this._patriarch != null)
				{
					return this._patriarch;
				}
				EscherAggregate drawingEscherAggregate = this.DrawingEscherAggregate;
				if (drawingEscherAggregate == null)
				{
					return null;
				}
				this._patriarch = new HSSFPatriarch(this, drawingEscherAggregate);
				drawingEscherAggregate.Patriarch = this._patriarch;
				drawingEscherAggregate.ConvertRecordsToUserModel();
				return this._patriarch;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x00029335 File Offset: 0x00027535
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x00029342 File Offset: 0x00027542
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

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x00029350 File Offset: 0x00027550
		// (set) Token: 0x06000F6A RID: 3946 RVA: 0x0002935D File Offset: 0x0002755D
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

		// Token: 0x06000F6B RID: 3947 RVA: 0x0002936B File Offset: 0x0002756B
		public void SetColumnGroupCollapsed(int columnNumber, bool collapsed)
		{
			this._sheet.SetColumnGroupCollapsed(columnNumber, collapsed);
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x0002937A File Offset: 0x0002757A
		public void GroupColumn(int fromColumn, int toColumn)
		{
			this._sheet.GroupColumnRange(fromColumn, toColumn, true);
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x0002938A File Offset: 0x0002758A
		public void UngroupColumn(int fromColumn, int toColumn)
		{
			this._sheet.GroupColumnRange(fromColumn, toColumn, false);
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x0002939A File Offset: 0x0002759A
		public void GroupRow(int fromRow, int toRow)
		{
			this._sheet.GroupRowRange(fromRow, toRow, true);
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x000293AA File Offset: 0x000275AA
		public void UngroupRow(int fromRow, int toRow)
		{
			this._sheet.GroupRowRange(fromRow, toRow, false);
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x000293BA File Offset: 0x000275BA
		public void SetRowGroupCollapsed(int row, bool collapse)
		{
			if (collapse)
			{
				this._sheet.RowsAggregate.CollapseRow(row);
				return;
			}
			this._sheet.RowsAggregate.ExpandRow(row);
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x000293E2 File Offset: 0x000275E2
		public void SetDefaultColumnStyle(int column, CellStyle style)
		{
			this._sheet.SetDefaultColumnStyle(column, (int)style.Index);
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x000293F6 File Offset: 0x000275F6
		public void AutoSizeColumn(int column)
		{
			this.AutoSizeColumn(column, false);
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00029400 File Offset: 0x00027600
		public void AutoSizeColumn(int column, bool useMergedCells)
		{
			char c = '0';
			HSSFWorkbook hssfworkbook = new HSSFWorkbook(this.book);
			NPOI.SS.UserModel.Font fontAt = hssfworkbook.GetFontAt(0);
			System.Drawing.Font font = this.HSSFFont2Font((HSSFFont)fontAt);
			int width = TextRenderer.MeasureText(new string(c, 1) ?? "", font).Width;
			double num = -1.0;
			bool flag = false;
			foreach (object obj in this.rows.Values)
			{
				HSSFRow hssfrow = (HSSFRow)obj;
				Cell cell = (HSSFCell)hssfrow.GetCell(column);
				if (cell != null)
				{
					int num2 = 1;
					for (int i = 0; i < this.NumMergedRegions; i++)
					{
						CellRangeAddress mergedRegion = this.GetMergedRegion(i);
						if (HSSFSheet.ContainsCell(mergedRegion, hssfrow.RowNum, column))
						{
							if (!useMergedCells)
							{
								flag = true;
							}
							cell = hssfrow.GetCell(mergedRegion.FirstColumn);
							num2 = 1 + mergedRegion.LastColumn - mergedRegion.FirstColumn;
						}
					}
					if (!flag)
					{
						CellStyle cellStyle = cell.CellStyle;
						hssfworkbook.GetFontAt(cellStyle.FontIndex);
						if (cell.CellType == CellType.STRING)
						{
							HSSFRichTextString hssfrichTextString = (HSSFRichTextString)cell.RichStringCellValue;
							string[] array = hssfrichTextString.String.Split(new char[]
							{
								'\n'
							});
							for (int j = 0; j < array.Length; j++)
							{
								string text = array[j] + c;
								if (hssfrichTextString.NumFormattingRuns > 0)
								{
									for (int k = 0; k < array[j].Length; k++)
									{
										int fontAtIndex = (int)hssfrichTextString.GetFontAtIndex(k);
										if (fontAtIndex != 0)
										{
											hssfworkbook.GetFontAt((short)fontAtIndex);
										}
									}
								}
								if (cellStyle.Rotation != 0)
								{
									double num3 = (double)cellStyle.Rotation * 2.0 * 3.141592653589793 / 360.0;
									num = Math.Max(num, (double)TextRenderer.MeasureText(text, font).Width * 1.0 / (double)num2 / (double)width + (double)cell.CellStyle.Indention);
									throw new NotImplementedException();
								}
								num = Math.Max(num, (double)TextRenderer.MeasureText(text, font).Width * 1.0 / (double)num2 / (double)width * 2.0 + (double)cell.CellStyle.Indention);
							}
						}
						else
						{
							string text2 = null;
							if (cell.CellType == CellType.NUMERIC)
							{
								DataFormat dataFormat = hssfworkbook.CreateDataFormat();
								short dataFormat2 = cellStyle.DataFormat;
								string value = "General";
								if (dataFormat2 >= 0)
								{
									value = dataFormat.GetFormat(dataFormat2).Replace("\"", "");
								}
								double numericCellValue = cell.NumericCellValue;
								try
								{
									if ("General".Equals(value))
									{
										text2 = string.Concat(numericCellValue);
									}
									else
									{
										text2 = numericCellValue.ToString("F");
									}
									goto IL_30F;
								}
								catch (Exception)
								{
									text2 = string.Concat(numericCellValue);
									goto IL_30F;
								}
								goto IL_2F3;
							}
							goto IL_2F3;
							IL_30F:
							if (text2 == null)
							{
								continue;
							}
							string text3 = text2 + c;
							if (cellStyle.Rotation != 0)
							{
								throw new NotImplementedException();
							}
							num = Math.Max(num, (double)TextRenderer.MeasureText(text3, font).Width * 1.0 / (double)num2 / (double)width * 2.0 + (double)cell.CellStyle.Indention);
							continue;
							IL_2F3:
							if (cell.CellType == CellType.BOOLEAN)
							{
								text2 = cell.BooleanCellValue.ToString();
								goto IL_30F;
							}
							goto IL_30F;
						}
					}
				}
			}
			if (num != -1.0)
			{
				if (num > 32767.0)
				{
					num = 32767.0;
				}
				this._sheet.SetColumnWidth(column, (int)((short)(num * 256.0)));
			}
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x000297E0 File Offset: 0x000279E0
		public CellRangeAddress GetMergedRegion(int index)
		{
			return this._sheet.GetMergedRegionAt(index);
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x000297EE File Offset: 0x000279EE
		public System.Drawing.Font HSSFFont2Font(HSSFFont font1)
		{
			return new System.Drawing.Font(font1.FontName, (float)font1.FontHeightInPoints);
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x00029804 File Offset: 0x00027A04
		public Comment GetCellComment(int row, int column)
		{
			HSSFRow hssfrow = (HSSFRow)this.GetRow(row);
			if (hssfrow == null)
			{
				return null;
			}
			Cell cell = hssfrow.GetCell(column);
			if (cell != null)
			{
				return cell.CellComment;
			}
			return HSSFCell.FindCellComment(this._sheet, row, column);
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x00029842 File Offset: 0x00027A42
		public HSSFSheetConditionalFormatting SheetConditionalFormatting
		{
			get
			{
				return new HSSFSheetConditionalFormatting(this._workbook, this._sheet);
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x00029858 File Offset: 0x00027A58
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

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x000298A5 File Offset: 0x00027AA5
		public Workbook Workbook
		{
			get
			{
				return this._workbook;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x000298B0 File Offset: 0x00027AB0
		public string SheetName
		{
			get
			{
				Workbook workbook = this.Workbook;
				int sheetIndex = workbook.GetSheetIndex(this);
				return workbook.GetSheetName(sheetIndex);
			}
		}

		// Token: 0x040006B1 RID: 1713
		public static int INITIAL_CAPACITY = 20;

		// Token: 0x040006B2 RID: 1714
		private InternalSheet _sheet;

		// Token: 0x040006B3 RID: 1715
		private Dictionary<int, Row> rows;

		// Token: 0x040006B4 RID: 1716
		public InternalWorkbook book;

		// Token: 0x040006B5 RID: 1717
		protected HSSFWorkbook _workbook;

		// Token: 0x040006B6 RID: 1718
		private int firstrow;

		// Token: 0x040006B7 RID: 1719
		private int lastrow;

		// Token: 0x040006B8 RID: 1720
		private HSSFPatriarch _patriarch;
	}
}
