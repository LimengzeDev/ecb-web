using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.HSSF.Record.Formula;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020000F6 RID: 246
	[Serializable]
	public class HSSFCell : Cell
	{
		// Token: 0x06000891 RID: 2193 RVA: 0x00013784 File Offset: 0x00011984
		public HSSFCell(HSSFWorkbook book, HSSFSheet sheet, int row, short col) : this(book, sheet, row, col, CellType.BLANK)
		{
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00013794 File Offset: 0x00011994
		public HSSFCell(HSSFWorkbook book, HSSFSheet sheet, int row, short col, CellType type)
		{
			this.encoding = -1;
			base..ctor();
			this.CheckBounds((int)col);
			this.cellType = CellType.Unknown;
			this.stringValue = null;
			this.book = book;
			this.sheet = sheet;
			short xfindexForColAt = sheet.Sheet.GetXFIndexForColAt(col);
			this.SetCellType(type, false, row, (int)col, xfindexForColAt);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x000137F0 File Offset: 0x000119F0
		public HSSFCell(HSSFWorkbook book, HSSFSheet sheet, CellValueRecordInterface cval)
		{
			this.encoding = -1;
			base..ctor();
			this.record = cval;
			this.cellType = this.DetermineType(cval);
			this.stringValue = null;
			this.book = book;
			this.sheet = sheet;
			switch (this.cellType)
			{
			case CellType.STRING:
				this.stringValue = new HSSFRichTextString(book.Workbook, (LabelSSTRecord)cval);
				break;
			case CellType.FORMULA:
				this.stringValue = new HSSFRichTextString(((FormulaRecordAggregate)cval).StringValue);
				break;
			}
			ExtendedFormatRecord exFormatAt = book.Workbook.GetExFormatAt((int)cval.XFIndex);
			this.CellStyle = new HSSFCellStyle(cval.XFIndex, exFormatAt, book);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x000138A4 File Offset: 0x00011AA4
		private HSSFCell()
		{
			this.encoding = -1;
			base..ctor();
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x000138B4 File Offset: 0x00011AB4
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x00013910 File Offset: 0x00011B10
		public byte CellErrorValue
		{
			get
			{
				CellType cellType = this.cellType;
				if (cellType == CellType.FORMULA)
				{
					FormulaRecord formulaRecord = ((FormulaRecordAggregate)this.record).FormulaRecord;
					this.CheckFormulaCachedValueType(CellType.ERROR, formulaRecord);
					return (byte)formulaRecord.CachedErrorValue;
				}
				if (cellType == CellType.ERROR)
				{
					return ((BoolErrRecord)this.record).ErrorValue;
				}
				throw this.TypeMismatch(CellType.ERROR, this.cellType, false);
			}
			set
			{
				int row = this.record.Row;
				int column = this.record.Column;
				short xfindex = this.record.XFIndex;
				CellType cellType = this.cellType;
				if (cellType == CellType.FORMULA)
				{
					((FormulaRecordAggregate)this.record).SetCachedErrorResult((int)value);
					return;
				}
				if (cellType == CellType.ERROR)
				{
					((BoolErrRecord)this.record).SetValue(value);
					return;
				}
				this.SetCellType(CellType.ERROR, false, row, column, xfindex);
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00013980 File Offset: 0x00011B80
		private CellType DetermineType(CellValueRecordInterface cval)
		{
			if (cval is FormulaRecordAggregate)
			{
				return CellType.FORMULA;
			}
			Record record = (Record)cval;
			int sid = (int)record.Sid;
			int num = sid;
			if (num == -2000)
			{
				return CellType.FORMULA;
			}
			if (num != 253)
			{
				switch (num)
				{
				case 513:
					return CellType.BLANK;
				case 515:
					return CellType.NUMERIC;
				case 517:
				{
					BoolErrRecord boolErrRecord = (BoolErrRecord)record;
					if (!boolErrRecord.IsBoolean)
					{
						return CellType.ERROR;
					}
					return CellType.BOOLEAN;
				}
				}
				throw new Exception("Bad cell value rec (" + cval.GetType().Name + ")");
			}
			return CellType.STRING;
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00013A13 File Offset: 0x00011C13
		public InternalWorkbook BoundWorkbook
		{
			get
			{
				return this.book.Workbook;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x00013A20 File Offset: 0x00011C20
		public Sheet Sheet
		{
			get
			{
				return this.sheet;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x00013A28 File Offset: 0x00011C28
		public Row Row
		{
			get
			{
				int rowIndex = this.RowIndex;
				return this.sheet.GetRow(rowIndex);
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00013A48 File Offset: 0x00011C48
		public void SetCellType(CellType cellType)
		{
			this.NotifyFormulaChanging();
			int row = this.record.Row;
			int column = this.record.Column;
			short xfindex = this.record.XFIndex;
			this.SetCellType(cellType, true, row, column, xfindex);
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00013A8C File Offset: 0x00011C8C
		private void SetCellType(CellType cellType, bool setValue, int row, int col, short styleIndex)
		{
			if (cellType > CellType.ERROR)
			{
				throw new Exception("I have no idea what type that Is!");
			}
			switch (cellType)
			{
			case CellType.NUMERIC:
			{
				NumberRecord numberRecord;
				if (cellType != this.cellType)
				{
					numberRecord = new NumberRecord();
				}
				else
				{
					numberRecord = (NumberRecord)this.record;
				}
				numberRecord.Column = col;
				if (setValue)
				{
					numberRecord.Value = this.NumericCellValue;
				}
				numberRecord.XFIndex = styleIndex;
				numberRecord.Row = row;
				this.record = numberRecord;
				break;
			}
			case CellType.STRING:
			{
				LabelSSTRecord labelSSTRecord;
				if (cellType != this.cellType)
				{
					labelSSTRecord = new LabelSSTRecord();
				}
				else
				{
					labelSSTRecord = (LabelSSTRecord)this.record;
				}
				labelSSTRecord.Column = col;
				labelSSTRecord.Row = row;
				labelSSTRecord.XFIndex = styleIndex;
				if (setValue)
				{
					string str = this.ConvertCellValueToString();
					int num = this.book.Workbook.AddSSTString(new UnicodeString(str));
					labelSSTRecord.SSTIndex = num;
					UnicodeString sststring = this.book.Workbook.GetSSTString(num);
					this.stringValue = new HSSFRichTextString();
					this.stringValue.UnicodeString = sststring;
				}
				this.record = labelSSTRecord;
				break;
			}
			case CellType.FORMULA:
			{
				FormulaRecordAggregate formulaRecordAggregate;
				if (cellType != this.cellType)
				{
					formulaRecordAggregate = this.sheet.Sheet.RowsAggregate.CreateFormula(row, col);
				}
				else
				{
					formulaRecordAggregate = (FormulaRecordAggregate)this.record;
				}
				formulaRecordAggregate.Column = col;
				if (setValue)
				{
					formulaRecordAggregate.FormulaRecord.Value = this.NumericCellValue;
				}
				formulaRecordAggregate.XFIndex = styleIndex;
				formulaRecordAggregate.Row = row;
				this.record = formulaRecordAggregate;
				break;
			}
			case CellType.BLANK:
			{
				BlankRecord blankRecord;
				if (cellType != this.cellType)
				{
					blankRecord = new BlankRecord();
				}
				else
				{
					blankRecord = (BlankRecord)this.record;
				}
				blankRecord.Column = col;
				blankRecord.XFIndex = styleIndex;
				blankRecord.Row = row;
				this.record = blankRecord;
				break;
			}
			case CellType.BOOLEAN:
			{
				BoolErrRecord boolErrRecord;
				if (cellType != this.cellType)
				{
					boolErrRecord = new BoolErrRecord();
				}
				else
				{
					boolErrRecord = (BoolErrRecord)this.record;
				}
				boolErrRecord.Column = col;
				if (setValue)
				{
					boolErrRecord.SetValue(this.ConvertCellValueToBoolean());
				}
				boolErrRecord.XFIndex = styleIndex;
				boolErrRecord.Row = row;
				this.record = boolErrRecord;
				break;
			}
			case CellType.ERROR:
			{
				BoolErrRecord boolErrRecord2;
				if (cellType != this.cellType)
				{
					boolErrRecord2 = new BoolErrRecord();
				}
				else
				{
					boolErrRecord2 = (BoolErrRecord)this.record;
				}
				boolErrRecord2.Column = col;
				if (setValue)
				{
					boolErrRecord2.SetValue(15);
				}
				boolErrRecord2.XFIndex = styleIndex;
				boolErrRecord2.Row = row;
				this.record = boolErrRecord2;
				break;
			}
			}
			if (cellType != this.cellType && this.cellType != CellType.Unknown)
			{
				this.sheet.Sheet.ReplaceValueRecord(this.record);
			}
			this.cellType = cellType;
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x00013D3F File Offset: 0x00011F3F
		public CellType CellType
		{
			get
			{
				return this.cellType;
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00013D48 File Offset: 0x00011F48
		private string ConvertCellValueToString()
		{
			switch (this.cellType)
			{
			case CellType.NUMERIC:
				return ((NumberRecord)this.record).Value.ToString();
			case CellType.STRING:
			{
				int sstindex = ((LabelSSTRecord)this.record).SSTIndex;
				return this.book.Workbook.GetSSTString(sstindex).String;
			}
			case CellType.FORMULA:
			{
				FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)this.record;
				FormulaRecord formulaRecord = formulaRecordAggregate.FormulaRecord;
				switch (formulaRecord.CachedResultType)
				{
				case CellType.NUMERIC:
					return formulaRecord.Value.ToString();
				case CellType.STRING:
					return formulaRecordAggregate.StringValue;
				case CellType.BOOLEAN:
					if (!formulaRecord.CachedBooleanValue)
					{
						return "FALSE";
					}
					return "TRUE";
				case CellType.ERROR:
					return HSSFErrorConstants.GetText(formulaRecord.CachedErrorValue);
				}
				throw new InvalidDataException("Unexpected formula result type (" + this.cellType + ")");
			}
			case CellType.BLANK:
				return "";
			case CellType.BOOLEAN:
				if (!((BoolErrRecord)this.record).BooleanValue)
				{
					return "FALSE";
				}
				return "TRUE";
			case CellType.ERROR:
				return HSSFErrorConstants.GetText((int)((BoolErrRecord)this.record).ErrorValue);
			default:
				throw new InvalidDataException("Unexpected cell type (" + this.cellType + ")");
			}
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00013EAC File Offset: 0x000120AC
		public void SetCellValue(double value)
		{
			int row = this.record.Row;
			int column = this.record.Column;
			short xfindex = this.record.XFIndex;
			switch (this.cellType)
			{
			case CellType.NUMERIC:
				((NumberRecord)this.record).Value = value;
				return;
			case CellType.FORMULA:
				((FormulaRecordAggregate)this.record).SetCachedDoubleResult(value);
				return;
			}
			this.SetCellType(CellType.NUMERIC, false, row, column, xfindex);
			((NumberRecord)this.record).Value = value;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00013F38 File Offset: 0x00012138
		public void SetCellValue(DateTime value)
		{
			this.SetCellValue(DateUtil.GetExcelDate(value, this.book.Workbook.IsUsing1904DateWindowing));
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00013F58 File Offset: 0x00012158
		public void SetCellValue(string value)
		{
			HSSFRichTextString cellValue = new HSSFRichTextString(value);
			this.SetCellValue(cellValue);
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00013F74 File Offset: 0x00012174
		public void SetCellErrorValue(byte errorCode)
		{
			int row = this.record.Row;
			int column = this.record.Column;
			short xfindex = this.record.XFIndex;
			CellType cellType = this.cellType;
			if (cellType == CellType.FORMULA)
			{
				((FormulaRecordAggregate)this.record).SetCachedErrorResult((int)errorCode);
				return;
			}
			if (cellType == CellType.ERROR)
			{
				((BoolErrRecord)this.record).SetValue(errorCode);
				return;
			}
			this.SetCellType(CellType.ERROR, false, row, column, xfindex);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00013FE4 File Offset: 0x000121E4
		public void SetCellValue(RichTextString value)
		{
			HSSFRichTextString hssfrichTextString = (HSSFRichTextString)value;
			int row = this.record.Row;
			int column = this.record.Column;
			short xfindex = this.record.XFIndex;
			if (hssfrichTextString == null)
			{
				this.NotifyFormulaChanging();
				this.SetCellType(CellType.BLANK, false, row, column, xfindex);
				return;
			}
			if (hssfrichTextString.Length > SpreadsheetVersion.EXCEL97.MaxTextLength)
			{
				throw new ArgumentException("The maximum length of cell contents (text) is 32,767 characters");
			}
			if (this.cellType == CellType.FORMULA)
			{
				FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)this.record;
				formulaRecordAggregate.SetCachedStringResult(value.String);
				this.stringValue = new HSSFRichTextString(value.String);
				return;
			}
			if (this.cellType != CellType.STRING)
			{
				this.SetCellType(CellType.STRING, false, row, column, xfindex);
			}
			UnicodeString unicodeString = hssfrichTextString.UnicodeString;
			int num = this.book.Workbook.AddSSTString(unicodeString);
			((LabelSSTRecord)this.record).SSTIndex = num;
			this.stringValue = hssfrichTextString;
			this.stringValue.SetWorkbookReferences(this.book.Workbook, (LabelSSTRecord)this.record);
			this.stringValue.UnicodeString = this.book.Workbook.GetSSTString(num);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0001410D File Offset: 0x0001230D
		private void NotifyFormulaChanging()
		{
			if (this.record is FormulaRecordAggregate)
			{
				((FormulaRecordAggregate)this.record).NotifyFormulaChanging();
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0001412C File Offset: 0x0001232C
		// (set) Token: 0x060008A6 RID: 2214 RVA: 0x00014164 File Offset: 0x00012364
		public string CellFormula
		{
			get
			{
				if (this.record is FormulaRecordAggregate)
				{
					return HSSFFormulaParser.ToFormulaString(this.book, ((FormulaRecordAggregate)this.record).FormulaRecord.ParsedExpression);
				}
				return "";
			}
			set
			{
				int row = this.record.Row;
				int column = this.record.Column;
				short xfindex = this.record.XFIndex;
				if (string.IsNullOrEmpty(value))
				{
					this.NotifyFormulaChanging();
					this.SetCellType(CellType.BLANK, false, row, column, xfindex);
					return;
				}
				int sheetIndex = this.book.GetSheetIndex(this.sheet);
				Ptg[] parsedExpression = HSSFFormulaParser.Parse(value, this.book, FormulaType.CELL, sheetIndex);
				this.SetCellType(CellType.FORMULA, false, row, column, xfindex);
				FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)this.record;
				FormulaRecord formulaRecord = formulaRecordAggregate.FormulaRecord;
				formulaRecord.Options = 2;
				formulaRecord.Value = 0.0;
				if (formulaRecordAggregate.XFIndex == 0)
				{
					formulaRecordAggregate.XFIndex = 15;
				}
				formulaRecordAggregate.SetParsedExpression(parsedExpression);
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00014228 File Offset: 0x00012428
		public double NumericCellValue
		{
			get
			{
				switch (this.cellType)
				{
				case CellType.NUMERIC:
					return ((NumberRecord)this.record).Value;
				case CellType.FORMULA:
				{
					FormulaRecord formulaRecord = ((FormulaRecordAggregate)this.record).FormulaRecord;
					this.CheckFormulaCachedValueType(CellType.NUMERIC, formulaRecord);
					return formulaRecord.Value;
				}
				case CellType.BLANK:
					return 0.0;
				}
				throw this.TypeMismatch(CellType.NUMERIC, this.cellType, false);
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x000142A0 File Offset: 0x000124A0
		private string GetCellTypeName(CellType cellTypeCode)
		{
			switch (cellTypeCode)
			{
			case CellType.NUMERIC:
				return "numeric";
			case CellType.STRING:
				return "text";
			case CellType.FORMULA:
				return "formula";
			case CellType.BLANK:
				return "blank";
			case CellType.BOOLEAN:
				return "boolean";
			case CellType.ERROR:
				return "error";
			default:
				return "#unknown cell type (" + cellTypeCode + ")#";
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00014308 File Offset: 0x00012508
		private Exception TypeMismatch(CellType expectedTypeCode, CellType actualTypeCode, bool isFormulaCell)
		{
			string message = string.Concat(new string[]
			{
				"Cannot get a ",
				this.GetCellTypeName(expectedTypeCode),
				" value from a ",
				this.GetCellTypeName(actualTypeCode),
				" ",
				isFormulaCell ? "formula " : "",
				"cell"
			});
			return new InvalidOperationException(message);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00014370 File Offset: 0x00012570
		private void CheckFormulaCachedValueType(CellType expectedTypeCode, FormulaRecord fr)
		{
			CellType cachedResultType = fr.CachedResultType;
			if (cachedResultType != expectedTypeCode)
			{
				throw this.TypeMismatch(expectedTypeCode, cachedResultType, true);
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x00014394 File Offset: 0x00012594
		public DateTime DateCellValue
		{
			get
			{
				if (this.cellType == CellType.BLANK)
				{
					return DateTime.MaxValue;
				}
				if (this.cellType == CellType.STRING)
				{
					throw new InvalidDataException("You cannot Get a date value from a String based cell");
				}
				if (this.cellType == CellType.BOOLEAN)
				{
					throw new InvalidDataException("You cannot Get a date value from a bool cell");
				}
				if (this.cellType == CellType.ERROR)
				{
					throw new InvalidDataException("You cannot Get a date value from an error cell");
				}
				double numericCellValue = this.NumericCellValue;
				if (this.book.Workbook.IsUsing1904DateWindowing)
				{
					return DateUtil.GetJavaDate(numericCellValue, true);
				}
				return DateUtil.GetJavaDate(numericCellValue, false);
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x00014414 File Offset: 0x00012614
		public string StringCellValue
		{
			get
			{
				RichTextString richStringCellValue = this.RichStringCellValue;
				return richStringCellValue.String;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x00014430 File Offset: 0x00012630
		public RichTextString RichStringCellValue
		{
			get
			{
				switch (this.cellType)
				{
				case CellType.STRING:
					return this.stringValue;
				case CellType.FORMULA:
				{
					FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)this.record;
					this.CheckFormulaCachedValueType(CellType.STRING, formulaRecordAggregate.FormulaRecord);
					string text = formulaRecordAggregate.StringValue;
					return new HSSFRichTextString((text == null) ? "" : text);
				}
				case CellType.BLANK:
					return new HSSFRichTextString("");
				default:
					throw this.TypeMismatch(CellType.STRING, this.cellType, false);
				}
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x000144AC File Offset: 0x000126AC
		public void SetCellValue(bool value)
		{
			int row = this.record.Row;
			int column = this.record.Column;
			short xfindex = this.record.XFIndex;
			switch (this.cellType)
			{
			case CellType.FORMULA:
				((FormulaRecordAggregate)this.record).SetCachedBooleanResult(value);
				return;
			case CellType.BOOLEAN:
				((BoolErrRecord)this.record).SetValue(value);
				return;
			}
			this.SetCellType(CellType.BOOLEAN, false, row, column, xfindex);
			((BoolErrRecord)this.record).SetValue(value);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0001453C File Offset: 0x0001273C
		private bool ConvertCellValueToBoolean()
		{
			switch (this.cellType)
			{
			case CellType.NUMERIC:
				return ((NumberRecord)this.record).Value != 0.0;
			case CellType.STRING:
				return ((StringRecord)this.record).String.ToLower() == "true";
			case CellType.FORMULA:
			{
				FormulaRecord formulaRecord = ((FormulaRecordAggregate)this.record).FormulaRecord;
				this.CheckFormulaCachedValueType(CellType.BOOLEAN, formulaRecord);
				return formulaRecord.CachedBooleanValue;
			}
			case CellType.BLANK:
			case CellType.ERROR:
				return false;
			case CellType.BOOLEAN:
				return ((BoolErrRecord)this.record).BooleanValue;
			default:
				throw new Exception("Unexpected cell type (" + this.cellType + ")");
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00014608 File Offset: 0x00012808
		public bool BooleanCellValue
		{
			get
			{
				switch (this.cellType)
				{
				case CellType.FORMULA:
				{
					FormulaRecord formulaRecord = ((FormulaRecordAggregate)this.record).FormulaRecord;
					this.CheckFormulaCachedValueType(CellType.BOOLEAN, formulaRecord);
					return formulaRecord.CachedBooleanValue;
				}
				case CellType.BLANK:
					return false;
				case CellType.BOOLEAN:
					return ((BoolErrRecord)this.record).BooleanValue;
				default:
					throw this.TypeMismatch(CellType.BOOLEAN, this.cellType, false);
				}
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00014674 File Offset: 0x00012874
		public byte ErrorCellValue
		{
			get
			{
				CellType cellType = this.cellType;
				if (cellType == CellType.FORMULA)
				{
					FormulaRecord formulaRecord = ((FormulaRecordAggregate)this.record).FormulaRecord;
					this.CheckFormulaCachedValueType(CellType.ERROR, formulaRecord);
					return (byte)formulaRecord.CachedErrorValue;
				}
				if (cellType == CellType.ERROR)
				{
					return ((BoolErrRecord)this.record).ErrorValue;
				}
				throw this.TypeMismatch(CellType.ERROR, this.cellType, false);
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x000146D0 File Offset: 0x000128D0
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x00014708 File Offset: 0x00012908
		public CellStyle CellStyle
		{
			get
			{
				short xfindex = this.record.XFIndex;
				ExtendedFormatRecord exFormatAt = this.book.Workbook.GetExFormatAt((int)xfindex);
				return new HSSFCellStyle(xfindex, exFormatAt, this.book);
			}
			set
			{
				((HSSFCellStyle)value).VerifyBelongsToWorkbook(this.book);
				this.record.XFIndex = value.Index;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x0001472C File Offset: 0x0001292C
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x00014734 File Offset: 0x00012934
		[Obsolete("deprecated As of 3-Jan-06 POI now automatically handles Unicode without forcing the encoding.")]
		public short Encoding
		{
			get
			{
				return this.encoding;
			}
			set
			{
				this.encoding = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x0001473D File Offset: 0x0001293D
		public CellValueRecordInterface CellValueRecord
		{
			get
			{
				return this.record;
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00014745 File Offset: 0x00012945
		private void CheckBounds(int cellNum)
		{
			if (cellNum > 255)
			{
				throw new Exception("You cannot have more than 255 columns in a given row (IV).  Because Excel can't handle it");
			}
			if (cellNum < 0)
			{
				throw new Exception("You cannot reference columns with an index of less then 0.");
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0001476C File Offset: 0x0001296C
		public void SetAsActiveCell()
		{
			int row = this.record.Row;
			int column = this.record.Column;
			this.sheet.Sheet.SetActiveCell(row, column);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x000147A4 File Offset: 0x000129A4
		public override string ToString()
		{
			switch (this.CellType)
			{
			case CellType.NUMERIC:
			{
				this.CellStyle.GetDataFormatString();
				DataFormatter dataFormatter = new DataFormatter();
				return dataFormatter.FormatCellValue(this);
			}
			case CellType.STRING:
				return this.StringCellValue;
			case CellType.FORMULA:
				return this.CellFormula;
			case CellType.BLANK:
				return "";
			case CellType.BOOLEAN:
				if (!this.BooleanCellValue)
				{
					return "FALSE";
				}
				return "TRUE";
			case CellType.ERROR:
				return ErrorEval.GetText((int)((BoolErrRecord)this.record).ErrorValue);
			default:
				return "Unknown Cell Type: " + this.CellType;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x00014845 File Offset: 0x00012A45
		// (set) Token: 0x060008BB RID: 2235 RVA: 0x00014881 File Offset: 0x00012A81
		public Comment CellComment
		{
			get
			{
				if (this.comment == null)
				{
					this.comment = HSSFCell.FindCellComment(this.sheet.Sheet, this.record.Row, this.record.Column);
				}
				return this.comment;
			}
			set
			{
				if (value == null)
				{
					this.RemoveCellComment();
					return;
				}
				value.Row = this.record.Row;
				value.Column = this.record.Column;
				this.comment = value;
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x000148B8 File Offset: 0x00012AB8
		public void RemoveCellComment()
		{
			HSSFComment hssfcomment = HSSFCell.FindCellComment(this.sheet.Sheet, this.record.Row, this.record.Column);
			this.comment = null;
			if (hssfcomment == null)
			{
				return;
			}
			IList records = this.sheet.Sheet.Records;
			records.Remove(hssfcomment.NoteRecord);
			if (hssfcomment.TextObjectRecord != null)
			{
				TextObjectRecord textObjectRecord = hssfcomment.TextObjectRecord;
				int num = records.IndexOf(textObjectRecord);
				if (!(records[num - 3] is DrawingRecord) || !(records[num - 2] is ObjRecord) || !(records[num - 1] is DrawingRecord))
				{
					throw new InvalidOperationException("Found the wrong records before the TextObjectRecord, can't Remove comment");
				}
				records.RemoveAt(num - 1);
				records.RemoveAt(num - 2);
				records.RemoveAt(num - 3);
				records.Remove(textObjectRecord);
			}
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x0001498C File Offset: 0x00012B8C
		public static HSSFComment FindCellComment(InternalSheet sheet, int row, int column)
		{
			HSSFComment hssfcomment = null;
			Dictionary<short, TextObjectRecord> dictionary = new Dictionary<short, TextObjectRecord>();
			int num = 0;
			foreach (object obj in sheet.Records)
			{
				RecordBase recordBase = (RecordBase)obj;
				if (recordBase is NoteRecord)
				{
					NoteRecord noteRecord = (NoteRecord)recordBase;
					if (noteRecord.Row == row && noteRecord.Column == column && num < dictionary.Count)
					{
						TextObjectRecord textObjectRecord = dictionary[noteRecord.ShapeId];
						hssfcomment = new HSSFComment(noteRecord, textObjectRecord);
						hssfcomment.Row = noteRecord.Row;
						hssfcomment.Column = noteRecord.Column;
						hssfcomment.Author = noteRecord.Author;
						hssfcomment.Visible = (noteRecord.Flags == NoteRecord.NOTE_VISIBLE);
						hssfcomment.String = textObjectRecord.Str;
						break;
					}
				}
				else if (recordBase is ObjRecord)
				{
					ObjRecord objRecord = (ObjRecord)recordBase;
					SubRecord subRecord = (SubRecord)objRecord.GetSubRecords()[0];
					if (subRecord is CommonObjectDataSubRecord)
					{
						CommonObjectDataSubRecord commonObjectDataSubRecord = (CommonObjectDataSubRecord)subRecord;
						if (commonObjectDataSubRecord.ObjectType == CommonObjectType.COMMENT)
						{
							IEnumerator enumerator;
							while (enumerator.MoveNext())
							{
								object obj2 = enumerator.Current;
								recordBase = (Record)obj2;
								if (recordBase is TextObjectRecord)
								{
									dictionary.Add(commonObjectDataSubRecord.ObjectId, (TextObjectRecord)recordBase);
									break;
								}
							}
						}
					}
				}
			}
			return hssfcomment;
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x00014AE7 File Offset: 0x00012CE7
		// (set) Token: 0x060008BF RID: 2239 RVA: 0x00014AFA File Offset: 0x00012CFA
		public int ColumnIndex
		{
			get
			{
				return this.record.Column & 65535;
			}
			set
			{
				this.record.Column = value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x00014B08 File Offset: 0x00012D08
		public int RowIndex
		{
			get
			{
				return this.record.Row;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x00014B18 File Offset: 0x00012D18
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x00014B90 File Offset: 0x00012D90
		public Hyperlink Hyperlink
		{
			get
			{
				foreach (object obj in this.sheet.Sheet.Records)
				{
					RecordBase recordBase = (RecordBase)obj;
					if (recordBase is HyperlinkRecord)
					{
						HyperlinkRecord hyperlinkRecord = (HyperlinkRecord)recordBase;
						if (hyperlinkRecord.FirstColumn == this.record.Column && hyperlinkRecord.FirstRow == this.record.Row)
						{
							return new HSSFHyperlink(hyperlinkRecord);
						}
					}
				}
				return null;
			}
			set
			{
				value.FirstRow = this.record.Row;
				value.LastRow = this.record.Row;
				value.FirstColumn = this.record.Column;
				value.LastColumn = this.record.Column;
				switch (value.Type)
				{
				case HyperlinkType.URL:
				case HyperlinkType.EMAIL:
					value.Label = "url";
					break;
				case HyperlinkType.DOCUMENT:
					value.Label = "place";
					break;
				case HyperlinkType.FILE:
					value.Label = "file";
					break;
				}
				int index = this.sheet.Sheet.FindFirstRecordLocBySid(10);
				this.sheet.Sheet.Records.Insert(index, ((HSSFHyperlink)value).record);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00014C5B File Offset: 0x00012E5B
		public CellType CachedFormulaResultType
		{
			get
			{
				if (this.cellType != CellType.FORMULA)
				{
					throw new InvalidOperationException("Only formula cells have cached results");
				}
				return ((FormulaRecordAggregate)this.record).FormulaRecord.CachedResultType;
			}
		}

		// Token: 0x04000391 RID: 913
		public const short ENCODING_UNCHANGED = -1;

		// Token: 0x04000392 RID: 914
		public const short ENCODING_COMPRESSED_UNICODE = 0;

		// Token: 0x04000393 RID: 915
		public const short ENCODING_UTF_16 = 1;

		// Token: 0x04000394 RID: 916
		private CellType cellType;

		// Token: 0x04000395 RID: 917
		private HSSFRichTextString stringValue;

		// Token: 0x04000396 RID: 918
		private short encoding;

		// Token: 0x04000397 RID: 919
		private HSSFWorkbook book;

		// Token: 0x04000398 RID: 920
		private HSSFSheet sheet;

		// Token: 0x04000399 RID: 921
		private CellValueRecordInterface record;

		// Token: 0x0400039A RID: 922
		private Comment comment;
	}
}
