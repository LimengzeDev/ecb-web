using System;
using System.Globalization;
using System.IO;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.HSSF.Record.Aggregates;
using NPOI.SS;
using NPOI.SS.Formula;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.SS.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000349 RID: 841
	[Serializable]
	public class HSSFCell : ICell
	{
		// Token: 0x06002006 RID: 8198 RVA: 0x0006DC64 File Offset: 0x0006BE64
		public HSSFCell(HSSFWorkbook book, HSSFSheet sheet, int row, short col) : this(book, sheet, row, col, CellType.Blank)
		{
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x0006DC74 File Offset: 0x0006BE74
		public HSSFCell(HSSFWorkbook book, HSSFSheet sheet, int row, short col, CellType type)
		{
			this.CheckBounds((int)col);
			this.cellType = CellType.Unknown;
			this.stringValue = null;
			this.book = book;
			this._sheet = sheet;
			short xfindexForColAt = sheet.Sheet.GetXFIndexForColAt(col);
			this.SetCellType(type, false, row, (int)col, xfindexForColAt);
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x0006DCC8 File Offset: 0x0006BEC8
		public HSSFCell(HSSFWorkbook book, HSSFSheet sheet, CellValueRecordInterface cval)
		{
			this._record = cval;
			this.cellType = this.DetermineType(cval);
			this.stringValue = null;
			this.book = book;
			this._sheet = sheet;
			switch (this.cellType)
			{
			case CellType.String:
				this.stringValue = new HSSFRichTextString(book.Workbook, (LabelSSTRecord)cval);
				return;
			case CellType.Formula:
				this.stringValue = new HSSFRichTextString(((FormulaRecordAggregate)cval).StringValue);
				break;
			case CellType.Blank:
				break;
			default:
				return;
			}
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x0006DD4E File Offset: 0x0006BF4E
		private HSSFCell()
		{
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x0006DD58 File Offset: 0x0006BF58
		private CellType DetermineType(CellValueRecordInterface cval)
		{
			if (cval is FormulaRecordAggregate)
			{
				return CellType.Formula;
			}
			Record record = (Record)cval;
			int sid = (int)record.Sid;
			int num = sid;
			if (num == -2000)
			{
				return CellType.Formula;
			}
			if (num != 253)
			{
				switch (num)
				{
				case 513:
					return CellType.Blank;
				case 515:
					return CellType.Numeric;
				case 517:
				{
					BoolErrRecord boolErrRecord = (BoolErrRecord)record;
					if (!boolErrRecord.IsBoolean)
					{
						return CellType.Error;
					}
					return CellType.Boolean;
				}
				}
				throw new Exception("Bad cell value rec (" + cval.GetType().Name + ")");
			}
			return CellType.String;
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x0600200B RID: 8203 RVA: 0x0006DDEB File Offset: 0x0006BFEB
		public InternalWorkbook BoundWorkbook
		{
			get
			{
				return this.book.Workbook;
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x0600200C RID: 8204 RVA: 0x0006DDF8 File Offset: 0x0006BFF8
		public ISheet Sheet
		{
			get
			{
				return this._sheet;
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x0600200D RID: 8205 RVA: 0x0006DE00 File Offset: 0x0006C000
		public IRow Row
		{
			get
			{
				int rowIndex = this.RowIndex;
				return this._sheet.GetRow(rowIndex);
			}
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x0006DE20 File Offset: 0x0006C020
		public void SetCellType(CellType cellType)
		{
			this.NotifyFormulaChanging();
			if (this.IsPartOfArrayFormulaGroup)
			{
				this.NotifyArrayFormulaChanging();
			}
			int row = this._record.Row;
			int column = this._record.Column;
			short xfindex = this._record.XFIndex;
			this.SetCellType(cellType, true, row, column, xfindex);
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x0006DE70 File Offset: 0x0006C070
		private void SetCellType(CellType cellType, bool setValue, int row, int col, short styleIndex)
		{
			if (cellType > CellType.Error)
			{
				throw new Exception("I have no idea what type that Is!");
			}
			switch (cellType)
			{
			case CellType.Numeric:
			{
				NumberRecord numberRecord;
				if (cellType != this.cellType)
				{
					numberRecord = new NumberRecord();
				}
				else
				{
					numberRecord = (NumberRecord)this._record;
				}
				numberRecord.Column = col;
				if (setValue)
				{
					numberRecord.Value = this.NumericCellValue;
				}
				numberRecord.XFIndex = styleIndex;
				numberRecord.Row = row;
				this._record = numberRecord;
				break;
			}
			case CellType.String:
			{
				LabelSSTRecord labelSSTRecord;
				if (cellType != this.cellType)
				{
					labelSSTRecord = new LabelSSTRecord();
				}
				else
				{
					labelSSTRecord = (LabelSSTRecord)this._record;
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
				this._record = labelSSTRecord;
				break;
			}
			case CellType.Formula:
			{
				FormulaRecordAggregate formulaRecordAggregate;
				if (cellType != this.cellType)
				{
					formulaRecordAggregate = this._sheet.Sheet.RowsAggregate.CreateFormula(row, col);
				}
				else
				{
					formulaRecordAggregate = (FormulaRecordAggregate)this._record;
				}
				formulaRecordAggregate.Column = col;
				if (setValue)
				{
					formulaRecordAggregate.FormulaRecord.Value = this.NumericCellValue;
				}
				formulaRecordAggregate.XFIndex = styleIndex;
				formulaRecordAggregate.Row = row;
				this._record = formulaRecordAggregate;
				break;
			}
			case CellType.Blank:
			{
				BlankRecord blankRecord;
				if (cellType != this.cellType)
				{
					blankRecord = new BlankRecord();
				}
				else
				{
					blankRecord = (BlankRecord)this._record;
				}
				blankRecord.Column = col;
				blankRecord.XFIndex = styleIndex;
				blankRecord.Row = row;
				this._record = blankRecord;
				break;
			}
			case CellType.Boolean:
			{
				BoolErrRecord boolErrRecord;
				if (cellType != this.cellType)
				{
					boolErrRecord = new BoolErrRecord();
				}
				else
				{
					boolErrRecord = (BoolErrRecord)this._record;
				}
				boolErrRecord.Column = col;
				if (setValue)
				{
					boolErrRecord.SetValue(this.ConvertCellValueToBoolean());
				}
				boolErrRecord.XFIndex = styleIndex;
				boolErrRecord.Row = row;
				this._record = boolErrRecord;
				break;
			}
			case CellType.Error:
			{
				BoolErrRecord boolErrRecord2;
				if (cellType != this.cellType)
				{
					boolErrRecord2 = new BoolErrRecord();
				}
				else
				{
					boolErrRecord2 = (BoolErrRecord)this._record;
				}
				boolErrRecord2.Column = col;
				if (setValue)
				{
					boolErrRecord2.SetValue(15);
				}
				boolErrRecord2.XFIndex = styleIndex;
				boolErrRecord2.Row = row;
				this._record = boolErrRecord2;
				break;
			}
			}
			if (cellType != this.cellType && this.cellType != CellType.Unknown)
			{
				this._sheet.Sheet.ReplaceValueRecord(this._record);
			}
			this.cellType = cellType;
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06002010 RID: 8208 RVA: 0x0006E123 File Offset: 0x0006C323
		public CellType CellType
		{
			get
			{
				return this.cellType;
			}
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x0006E12C File Offset: 0x0006C32C
		private string ConvertCellValueToString()
		{
			switch (this.cellType)
			{
			case CellType.Numeric:
				return NumberToTextConverter.ToText(((NumberRecord)this._record).Value);
			case CellType.String:
			{
				int sstindex = ((LabelSSTRecord)this._record).SSTIndex;
				return this.book.Workbook.GetSSTString(sstindex).String;
			}
			case CellType.Formula:
			{
				FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)this._record;
				FormulaRecord formulaRecord = formulaRecordAggregate.FormulaRecord;
				switch (formulaRecord.CachedResultType)
				{
				case CellType.Numeric:
					return NumberToTextConverter.ToText(formulaRecord.Value);
				case CellType.String:
					return formulaRecordAggregate.StringValue;
				case CellType.Boolean:
					if (!formulaRecord.CachedBooleanValue)
					{
						return "FALSE";
					}
					return "TRUE";
				case CellType.Error:
					return HSSFErrorConstants.GetText(formulaRecord.CachedErrorValue);
				}
				throw new InvalidDataException("Unexpected formula result type (" + this.cellType + ")");
			}
			case CellType.Blank:
				return "";
			case CellType.Boolean:
				if (!((BoolErrRecord)this._record).BooleanValue)
				{
					return "FALSE";
				}
				return "TRUE";
			case CellType.Error:
				return HSSFErrorConstants.GetText((int)((BoolErrRecord)this._record).ErrorValue);
			default:
				throw new InvalidDataException("Unexpected cell type (" + this.cellType + ")");
			}
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x0006E288 File Offset: 0x0006C488
		public void SetCellValue(double value)
		{
			if (double.IsInfinity(value))
			{
				this.SetCellErrorValue(FormulaError.DIV0.Code);
				return;
			}
			if (double.IsNaN(value))
			{
				this.SetCellErrorValue(FormulaError.NUM.Code);
				return;
			}
			int row = this._record.Row;
			int column = this._record.Column;
			short xfindex = this._record.XFIndex;
			switch (this.cellType)
			{
			case CellType.Numeric:
				((NumberRecord)this._record).Value = value;
				return;
			case CellType.Formula:
				((FormulaRecordAggregate)this._record).SetCachedDoubleResult(value);
				return;
			}
			this.SetCellType(CellType.Numeric, false, row, column, xfindex);
			((NumberRecord)this._record).Value = value;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x0006E346 File Offset: 0x0006C546
		public void SetCellValue(DateTime value)
		{
			this.SetCellValue(DateUtil.GetExcelDate(value, this.book.Workbook.IsUsing1904DateWindowing));
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x0006E364 File Offset: 0x0006C564
		public void SetCellValue(string value)
		{
			HSSFRichTextString cellValue = new HSSFRichTextString(value);
			this.SetCellValue(cellValue);
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x0006E380 File Offset: 0x0006C580
		public void SetCellErrorValue(byte errorCode)
		{
			int row = this._record.Row;
			int column = this._record.Column;
			short xfindex = this._record.XFIndex;
			CellType cellType = this.cellType;
			if (cellType == CellType.Formula)
			{
				((FormulaRecordAggregate)this._record).SetCachedErrorResult((int)errorCode);
				return;
			}
			if (cellType == CellType.Error)
			{
				((BoolErrRecord)this._record).SetValue(errorCode);
				return;
			}
			this.SetCellType(CellType.Error, false, row, column, xfindex);
			((BoolErrRecord)this._record).SetValue(errorCode);
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x0006E400 File Offset: 0x0006C600
		public void SetCellValue(IRichTextString value)
		{
			int row = this._record.Row;
			int column = this._record.Column;
			short xfindex = this._record.XFIndex;
			if (value == null)
			{
				this.NotifyFormulaChanging();
				this.SetCellType(CellType.Blank, false, row, column, xfindex);
				return;
			}
			if (value.Length > SpreadsheetVersion.EXCEL97.MaxTextLength)
			{
				throw new ArgumentException("The maximum length of cell contents (text) is 32,767 characters");
			}
			if (this.cellType == CellType.Formula)
			{
				FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)this._record;
				formulaRecordAggregate.SetCachedStringResult(value.String);
				this.stringValue = new HSSFRichTextString(value.String);
				return;
			}
			if (this.cellType != CellType.String)
			{
				this.SetCellType(CellType.String, false, row, column, xfindex);
			}
			HSSFRichTextString hssfrichTextString = (HSSFRichTextString)value;
			UnicodeString unicodeString = hssfrichTextString.UnicodeString;
			int num = this.book.Workbook.AddSSTString(unicodeString);
			((LabelSSTRecord)this._record).SSTIndex = num;
			this.stringValue = hssfrichTextString;
			this.stringValue.SetWorkbookReferences(this.book.Workbook, (LabelSSTRecord)this._record);
			this.stringValue.UnicodeString = this.book.Workbook.GetSSTString(num);
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x0006E52A File Offset: 0x0006C72A
		private void NotifyFormulaChanging()
		{
			if (this._record is FormulaRecordAggregate)
			{
				((FormulaRecordAggregate)this._record).NotifyFormulaChanging();
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06002018 RID: 8216 RVA: 0x0006E549 File Offset: 0x0006C749
		// (set) Token: 0x06002019 RID: 8217 RVA: 0x0006E582 File Offset: 0x0006C782
		public string CellFormula
		{
			get
			{
				if (!(this._record is FormulaRecordAggregate))
				{
					throw this.TypeMismatch(CellType.Formula, this.cellType, true);
				}
				return HSSFFormulaParser.ToFormulaString(this.book, ((FormulaRecordAggregate)this._record).FormulaTokens);
			}
			set
			{
				this.SetCellFormula(value);
			}
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x0006E58C File Offset: 0x0006C78C
		public void SetCellFormula(string formula)
		{
			if (this.IsPartOfArrayFormulaGroup)
			{
				this.NotifyArrayFormulaChanging();
			}
			int row = this._record.Row;
			int column = this._record.Column;
			short xfindex = this._record.XFIndex;
			if (string.IsNullOrEmpty(formula))
			{
				this.NotifyFormulaChanging();
				this.SetCellType(CellType.Blank, false, row, column, xfindex);
				return;
			}
			int sheetIndex = this.book.GetSheetIndex(this._sheet);
			Ptg[] parsedExpression = HSSFFormulaParser.Parse(formula, this.book, FormulaType.Cell, sheetIndex);
			this.SetCellType(CellType.Formula, false, row, column, xfindex);
			FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)this._record;
			FormulaRecord formulaRecord = formulaRecordAggregate.FormulaRecord;
			formulaRecord.Options = 2;
			formulaRecord.Value = 0.0;
			if (formulaRecordAggregate.XFIndex == 0)
			{
				formulaRecordAggregate.XFIndex = 15;
			}
			formulaRecordAggregate.SetParsedExpression(parsedExpression);
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x0600201B RID: 8219 RVA: 0x0006E65C File Offset: 0x0006C85C
		public double NumericCellValue
		{
			get
			{
				switch (this.cellType)
				{
				case CellType.Numeric:
					return ((NumberRecord)this._record).Value;
				case CellType.Formula:
				{
					FormulaRecord formulaRecord = ((FormulaRecordAggregate)this._record).FormulaRecord;
					this.CheckFormulaCachedValueType(CellType.Numeric, formulaRecord);
					return formulaRecord.Value;
				}
				case CellType.Blank:
					return 0.0;
				}
				throw this.TypeMismatch(CellType.Numeric, this.cellType, false);
			}
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x0006E6D4 File Offset: 0x0006C8D4
		private string GetCellTypeName(CellType cellTypeCode)
		{
			switch (cellTypeCode)
			{
			case CellType.Numeric:
				return "numeric";
			case CellType.String:
				return "text";
			case CellType.Formula:
				return "formula";
			case CellType.Blank:
				return "blank";
			case CellType.Boolean:
				return "boolean";
			case CellType.Error:
				return "error";
			default:
				return "#unknown cell type (" + cellTypeCode + ")#";
			}
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x0006E73C File Offset: 0x0006C93C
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

		// Token: 0x0600201E RID: 8222 RVA: 0x0006E7A4 File Offset: 0x0006C9A4
		private void CheckFormulaCachedValueType(CellType expectedTypeCode, FormulaRecord fr)
		{
			CellType cachedResultType = fr.CachedResultType;
			if (cachedResultType != expectedTypeCode)
			{
				throw this.TypeMismatch(expectedTypeCode, cachedResultType, true);
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x0600201F RID: 8223 RVA: 0x0006E7C8 File Offset: 0x0006C9C8
		public DateTime DateCellValue
		{
			get
			{
				if (this.cellType == CellType.Blank)
				{
					return DateTime.MaxValue;
				}
				if (this.cellType == CellType.String)
				{
					throw new InvalidDataException("You cannot get a date value from a String based cell");
				}
				if (this.cellType == CellType.Boolean)
				{
					throw new InvalidDataException("You cannot get a date value from a bool cell");
				}
				if (this.cellType == CellType.Error)
				{
					throw new InvalidDataException("You cannot get a date value from an error cell");
				}
				double numericCellValue = this.NumericCellValue;
				if (this.book.Workbook.IsUsing1904DateWindowing)
				{
					return DateUtil.GetJavaDate(numericCellValue, true);
				}
				return DateUtil.GetJavaDate(numericCellValue, false);
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06002020 RID: 8224 RVA: 0x0006E848 File Offset: 0x0006CA48
		public string StringCellValue
		{
			get
			{
				IRichTextString richStringCellValue = this.RichStringCellValue;
				return richStringCellValue.String;
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06002021 RID: 8225 RVA: 0x0006E864 File Offset: 0x0006CA64
		public IRichTextString RichStringCellValue
		{
			get
			{
				switch (this.cellType)
				{
				case CellType.String:
					return this.stringValue;
				case CellType.Formula:
				{
					FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)this._record;
					this.CheckFormulaCachedValueType(CellType.String, formulaRecordAggregate.FormulaRecord);
					string text = formulaRecordAggregate.StringValue;
					return new HSSFRichTextString((text == null) ? "" : text);
				}
				case CellType.Blank:
					return new HSSFRichTextString("");
				default:
					throw this.TypeMismatch(CellType.String, this.cellType, false);
				}
			}
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x0006E8E0 File Offset: 0x0006CAE0
		public void SetCellValue(bool value)
		{
			int row = this._record.Row;
			int column = this._record.Column;
			short xfindex = this._record.XFIndex;
			switch (this.cellType)
			{
			case CellType.Formula:
				((FormulaRecordAggregate)this._record).SetCachedBooleanResult(value);
				return;
			case CellType.Boolean:
				((BoolErrRecord)this._record).SetValue(value);
				return;
			}
			this.SetCellType(CellType.Boolean, false, row, column, xfindex);
			((BoolErrRecord)this._record).SetValue(value);
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x0006E970 File Offset: 0x0006CB70
		private bool ConvertCellValueToBoolean()
		{
			switch (this.cellType)
			{
			case CellType.Numeric:
				return ((NumberRecord)this._record).Value != 0.0;
			case CellType.String:
			{
				int sstindex = ((LabelSSTRecord)this._record).SSTIndex;
				string @string = this.book.Workbook.GetSSTString(sstindex).String;
				return Convert.ToBoolean(@string, CultureInfo.CurrentCulture);
			}
			case CellType.Formula:
			{
				FormulaRecord formulaRecord = ((FormulaRecordAggregate)this._record).FormulaRecord;
				this.CheckFormulaCachedValueType(CellType.Boolean, formulaRecord);
				return formulaRecord.CachedBooleanValue;
			}
			case CellType.Blank:
			case CellType.Error:
				return false;
			case CellType.Boolean:
				return ((BoolErrRecord)this._record).BooleanValue;
			default:
				throw new Exception("Unexpected cell type (" + this.cellType + ")");
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06002024 RID: 8228 RVA: 0x0006EA4C File Offset: 0x0006CC4C
		public bool BooleanCellValue
		{
			get
			{
				switch (this.cellType)
				{
				case CellType.Formula:
				{
					FormulaRecord formulaRecord = ((FormulaRecordAggregate)this._record).FormulaRecord;
					this.CheckFormulaCachedValueType(CellType.Boolean, formulaRecord);
					return formulaRecord.CachedBooleanValue;
				}
				case CellType.Blank:
					return false;
				case CellType.Boolean:
					return ((BoolErrRecord)this._record).BooleanValue;
				default:
					throw this.TypeMismatch(CellType.Boolean, this.cellType, false);
				}
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06002025 RID: 8229 RVA: 0x0006EAB8 File Offset: 0x0006CCB8
		public byte ErrorCellValue
		{
			get
			{
				CellType cellType = this.cellType;
				if (cellType == CellType.Formula)
				{
					FormulaRecord formulaRecord = ((FormulaRecordAggregate)this._record).FormulaRecord;
					this.CheckFormulaCachedValueType(CellType.Error, formulaRecord);
					return (byte)formulaRecord.CachedErrorValue;
				}
				if (cellType == CellType.Error)
				{
					return ((BoolErrRecord)this._record).ErrorValue;
				}
				throw this.TypeMismatch(CellType.Error, this.cellType, false);
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06002026 RID: 8230 RVA: 0x0006EB14 File Offset: 0x0006CD14
		// (set) Token: 0x06002027 RID: 8231 RVA: 0x0006EB4C File Offset: 0x0006CD4C
		public ICellStyle CellStyle
		{
			get
			{
				short xfindex = this._record.XFIndex;
				ExtendedFormatRecord exFormatAt = this.book.Workbook.GetExFormatAt((int)xfindex);
				return new HSSFCellStyle(xfindex, exFormatAt, this.book);
			}
			set
			{
				if (value == null)
				{
					this._record.XFIndex = 15;
					return;
				}
				((HSSFCellStyle)value).VerifyBelongsToWorkbook(this.book);
				short xfindex;
				if (((HSSFCellStyle)value).UserStyleName != null)
				{
					xfindex = this.ApplyUserCellStyle((HSSFCellStyle)value);
				}
				else
				{
					xfindex = value.Index;
				}
				this._record.XFIndex = xfindex;
			}
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x0006EBAC File Offset: 0x0006CDAC
		private short ApplyUserCellStyle(HSSFCellStyle style)
		{
			if (style.UserStyleName == null)
			{
				throw new ArgumentException("Expected user-defined style");
			}
			InternalWorkbook workbook = this.book.Workbook;
			short num = -1;
			int numExFormats = workbook.NumExFormats;
			short num2 = 0;
			while ((int)num2 < numExFormats)
			{
				ExtendedFormatRecord exFormatAt = workbook.GetExFormatAt((int)num2);
				if (exFormatAt.XFType == 0 && exFormatAt.ParentIndex == style.Index)
				{
					num = num2;
					break;
				}
				num2 += 1;
			}
			short result;
			if (num == -1)
			{
				ExtendedFormatRecord extendedFormatRecord = workbook.CreateCellXF();
				extendedFormatRecord.CloneStyleFrom(workbook.GetExFormatAt((int)style.Index));
				extendedFormatRecord.IndentionOptions = 0;
				extendedFormatRecord.XFType = 0;
				extendedFormatRecord.ParentIndex = style.Index;
				result = (short)numExFormats;
			}
			else
			{
				result = num;
			}
			return result;
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06002029 RID: 8233 RVA: 0x0006EC5A File Offset: 0x0006CE5A
		public CellValueRecordInterface CellValueRecord
		{
			get
			{
				return this._record;
			}
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x0006EC64 File Offset: 0x0006CE64
		private void CheckBounds(int cellIndex)
		{
			if (cellIndex < 0 || cellIndex > HSSFCell.LAST_COLUMN_NUMBER)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Invalid column index (",
					cellIndex,
					").  Allowable column range for BIFF8 is (0..",
					HSSFCell.LAST_COLUMN_NUMBER,
					") or ('A'..'",
					HSSFCell.LAST_COLUMN_NAME,
					"')"
				}));
			}
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x0006ECD0 File Offset: 0x0006CED0
		public void SetAsActiveCell()
		{
			int row = this._record.Row;
			int column = this._record.Column;
			this._sheet.Sheet.SetActiveCell(row, column);
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x0006ED08 File Offset: 0x0006CF08
		public override string ToString()
		{
			switch (this.CellType)
			{
			case CellType.Numeric:
			{
				this.CellStyle.GetDataFormatString();
				DataFormatter dataFormatter = new DataFormatter();
				return dataFormatter.FormatCellValue(this);
			}
			case CellType.String:
				return this.StringCellValue;
			case CellType.Formula:
				return this.CellFormula;
			case CellType.Blank:
				return "";
			case CellType.Boolean:
				if (!this.BooleanCellValue)
				{
					return "FALSE";
				}
				return "TRUE";
			case CellType.Error:
				return ErrorEval.GetText((int)((BoolErrRecord)this._record).ErrorValue);
			default:
				return "Unknown Cell Type: " + this.CellType;
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x0600202D RID: 8237 RVA: 0x0006EDA9 File Offset: 0x0006CFA9
		// (set) Token: 0x0600202E RID: 8238 RVA: 0x0006EDE0 File Offset: 0x0006CFE0
		public IComment CellComment
		{
			get
			{
				if (this.comment == null)
				{
					this.comment = this._sheet.FindCellComment(this._record.Row, this._record.Column);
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
				value.Row = this._record.Row;
				value.Column = this._record.Column;
				this.comment = value;
			}
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x0006EE18 File Offset: 0x0006D018
		public void RemoveCellComment()
		{
			HSSFComment hssfcomment = this._sheet.FindCellComment(this._record.Row, this._record.Column);
			this.comment = null;
			if (hssfcomment == null)
			{
				return;
			}
			(this._sheet.DrawingPatriarch as HSSFPatriarch).RemoveShape(hssfcomment);
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06002030 RID: 8240 RVA: 0x0006EE69 File Offset: 0x0006D069
		public int ColumnIndex
		{
			get
			{
				return this._record.Column & 65535;
			}
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x0006EE7C File Offset: 0x0006D07C
		internal void UpdateCellNum(int num)
		{
			this._record.Column = num;
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06002032 RID: 8242 RVA: 0x0006EE8A File Offset: 0x0006D08A
		public int RowIndex
		{
			get
			{
				return this._record.Row;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06002033 RID: 8243 RVA: 0x0006EE98 File Offset: 0x0006D098
		// (set) Token: 0x06002034 RID: 8244 RVA: 0x0006EF14 File Offset: 0x0006D114
		public IHyperlink Hyperlink
		{
			get
			{
				foreach (object obj in this._sheet.Sheet.Records)
				{
					RecordBase recordBase = (RecordBase)obj;
					if (recordBase is HyperlinkRecord)
					{
						HyperlinkRecord hyperlinkRecord = (HyperlinkRecord)recordBase;
						if (hyperlinkRecord.FirstColumn == this._record.Column && hyperlinkRecord.FirstRow == this._record.Row)
						{
							return new HSSFHyperlink(hyperlinkRecord);
						}
					}
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					this.RemoveHyperlink();
					return;
				}
				HSSFHyperlink hssfhyperlink = (HSSFHyperlink)value;
				value.FirstRow = this._record.Row;
				value.LastRow = this._record.Row;
				value.FirstColumn = this._record.Column;
				value.LastColumn = this._record.Column;
				switch (hssfhyperlink.Type)
				{
				case HyperlinkType.Url:
				case HyperlinkType.Email:
					value.Label = "url";
					break;
				case HyperlinkType.Document:
					value.Label = "place";
					break;
				case HyperlinkType.File:
					value.Label = "file";
					break;
				}
				int index = this._sheet.Sheet.FindFirstRecordLocBySid(10);
				this._sheet.Sheet.Records.Insert(index, hssfhyperlink.record);
			}
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x0006EFEC File Offset: 0x0006D1EC
		public void RemoveHyperlink()
		{
			RecordBase recordBase = null;
			foreach (RecordBase recordBase2 in this._sheet.Sheet.Records)
			{
				if (recordBase2 is HyperlinkRecord)
				{
					HyperlinkRecord hyperlinkRecord = (HyperlinkRecord)recordBase2;
					if (hyperlinkRecord.FirstColumn == this._record.Column && hyperlinkRecord.FirstRow == this._record.Row)
					{
						recordBase = recordBase2;
						break;
					}
				}
			}
			if (recordBase != null)
			{
				this._sheet.Sheet.Records.Remove(recordBase);
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06002036 RID: 8246 RVA: 0x0006F07A File Offset: 0x0006D27A
		public CellType CachedFormulaResultType
		{
			get
			{
				if (this.cellType != CellType.Formula)
				{
					throw new InvalidOperationException("Only formula cells have cached results");
				}
				return ((FormulaRecordAggregate)this._record).FormulaRecord.CachedResultType;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06002037 RID: 8247 RVA: 0x0006F0A5 File Offset: 0x0006D2A5
		public bool IsPartOfArrayFormulaGroup
		{
			get
			{
				return this.cellType == CellType.Formula && ((FormulaRecordAggregate)this._record).IsPartOfArrayFormula;
			}
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x0006F0C4 File Offset: 0x0006D2C4
		internal void SetCellArrayFormula(CellRangeAddress range)
		{
			int row = this._record.Row;
			int column = this._record.Column;
			short xfindex = this._record.XFIndex;
			this.SetCellType(CellType.Formula, false, row, column, xfindex);
			Ptg[] parsedExpression = new Ptg[]
			{
				new ExpPtg(range.FirstRow, range.FirstColumn)
			};
			FormulaRecordAggregate formulaRecordAggregate = (FormulaRecordAggregate)this._record;
			formulaRecordAggregate.SetParsedExpression(parsedExpression);
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06002039 RID: 8249 RVA: 0x0006F138 File Offset: 0x0006D338
		public CellRangeAddress ArrayFormulaRange
		{
			get
			{
				if (this.cellType != CellType.Formula)
				{
					string str = new CellReference(this).FormatAsString();
					throw new InvalidOperationException("Cell " + str + " is not part of an array formula.");
				}
				return ((FormulaRecordAggregate)this._record).GetArrayFormulaRange();
			}
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x0006F180 File Offset: 0x0006D380
		public ICell CopyCellTo(int targetIndex)
		{
			return this.Row.CopyCell(this.ColumnIndex, targetIndex);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x0006F194 File Offset: 0x0006D394
		internal void NotifyArrayFormulaChanging(string msg)
		{
			CellRangeAddress arrayFormulaRange = this.ArrayFormulaRange;
			if (arrayFormulaRange.NumberOfCells > 1)
			{
				throw new InvalidOperationException(msg);
			}
			this.Row.Sheet.RemoveArrayFormula(this);
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x0006F1CC File Offset: 0x0006D3CC
		internal void NotifyArrayFormulaChanging()
		{
			CellReference cellReference = new CellReference(this);
			string msg = "Cell " + cellReference.FormatAsString() + " is part of a multi-cell array formula. You cannot change part of an array.";
			this.NotifyArrayFormulaChanging(msg);
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x0600203D RID: 8253 RVA: 0x0006F200 File Offset: 0x0006D400
		public bool IsMergedCell
		{
			get
			{
				foreach (CellRangeAddress cellRangeAddress in this._sheet.Sheet.MergedRecords.MergedRegions)
				{
					if (cellRangeAddress.FirstColumn <= this.ColumnIndex && cellRangeAddress.LastColumn >= this.ColumnIndex && cellRangeAddress.FirstRow <= this.RowIndex && cellRangeAddress.LastRow >= this.RowIndex)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x04001176 RID: 4470
		public const short ENCODING_UNCHANGED = -1;

		// Token: 0x04001177 RID: 4471
		public const short ENCODING_COMPRESSED_UNICODE = 0;

		// Token: 0x04001178 RID: 4472
		public const short ENCODING_UTF_16 = 1;

		// Token: 0x04001179 RID: 4473
		private const string FILE_FORMAT_NAME = "BIFF8";

		// Token: 0x0400117A RID: 4474
		private CellType cellType;

		// Token: 0x0400117B RID: 4475
		private HSSFRichTextString stringValue;

		// Token: 0x0400117C RID: 4476
		private HSSFWorkbook book;

		// Token: 0x0400117D RID: 4477
		private HSSFSheet _sheet;

		// Token: 0x0400117E RID: 4478
		private CellValueRecordInterface _record;

		// Token: 0x0400117F RID: 4479
		private IComment comment;

		// Token: 0x04001180 RID: 4480
		public static readonly int LAST_COLUMN_NUMBER = SpreadsheetVersion.EXCEL97.LastColumnIndex;

		// Token: 0x04001181 RID: 4481
		private static readonly string LAST_COLUMN_NAME = SpreadsheetVersion.EXCEL97.LastColumnName;
	}
}
