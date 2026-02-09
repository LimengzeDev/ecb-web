using System;
using System.Globalization;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS;
using NPOI.SS.Formula;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000045 RID: 69
	public class XSSFCell : ICell
	{
		// Token: 0x060002B2 RID: 690 RVA: 0x0000CE08 File Offset: 0x0000B008
		public XSSFCell(XSSFRow row, CT_Cell cell)
		{
			this._cell = cell;
			this._row = row;
			if (cell.r != null)
			{
				this._cellNum = (int)new CellReference(cell.r).Col;
			}
			else
			{
				int lastCellNum = (int)row.LastCellNum;
				if (lastCellNum != -1)
				{
					this._cellNum = row.GetCell(lastCellNum - 1, MissingCellPolicy.RETURN_NULL_AND_BLANK).ColumnIndex + 1;
				}
			}
			this._sharedStringSource = ((XSSFWorkbook)row.Sheet.Workbook).GetSharedStringSource();
			this._stylesSource = ((XSSFWorkbook)row.Sheet.Workbook).GetStylesSource();
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000CEA5 File Offset: 0x0000B0A5
		protected SharedStringsTable GetSharedStringSource()
		{
			return this._sharedStringSource;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000CEAD File Offset: 0x0000B0AD
		protected StylesTable GetStylesSource()
		{
			return this._stylesSource;
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000CEB5 File Offset: 0x0000B0B5
		public ISheet Sheet
		{
			get
			{
				return this._row.Sheet;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000CEC2 File Offset: 0x0000B0C2
		public IRow Row
		{
			get
			{
				return this._row;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000CECC File Offset: 0x0000B0CC
		public bool BooleanCellValue
		{
			get
			{
				CellType cellType = this.CellType;
				switch (cellType)
				{
				case CellType.FORMULA:
					return this._cell.IsSetV() && XSSFCell.TRUE_AS_STRING.Equals(this._cell.v);
				case CellType.BLANK:
					return false;
				case CellType.BOOLEAN:
					return this._cell.IsSetV() && XSSFCell.TRUE_AS_STRING.Equals(this._cell.v);
				default:
					throw XSSFCell.TypeMismatch(CellType.BOOLEAN, cellType, false);
				}
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000CF4C File Offset: 0x0000B14C
		public void SetCellValue(bool value)
		{
			this._cell.t = ST_CellType.b;
			this._cell.v = (value ? XSSFCell.TRUE_AS_STRING : XSSFCell.FALSE_AS_STRING);
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000CF74 File Offset: 0x0000B174
		public double NumericCellValue
		{
			get
			{
				CellType cellType = this.CellType;
				switch (cellType)
				{
				case CellType.NUMERIC:
				case CellType.FORMULA:
					if (this._cell.IsSetV())
					{
						if (string.IsNullOrEmpty(this._cell.v))
						{
							return 0.0;
						}
						try
						{
							return double.Parse(this._cell.v, CultureInfo.InvariantCulture);
						}
						catch (FormatException)
						{
							throw XSSFCell.TypeMismatch(CellType.NUMERIC, CellType.STRING, false);
						}
					}
					return 0.0;
				case CellType.BLANK:
					return 0.0;
				}
				throw XSSFCell.TypeMismatch(CellType.NUMERIC, cellType, false);
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000D01C File Offset: 0x0000B21C
		public void SetCellValue(double value)
		{
			if (double.IsInfinity(value))
			{
				this._cell.t = ST_CellType.e;
				this._cell.v = FormulaError.DIV0.String;
				return;
			}
			if (double.IsNaN(value))
			{
				this._cell.t = ST_CellType.e;
				this._cell.v = FormulaError.NUM.String;
				return;
			}
			this._cell.t = ST_CellType.n;
			this._cell.v = value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000D0A0 File Offset: 0x0000B2A0
		public string StringCellValue
		{
			get
			{
				IRichTextString richStringCellValue = this.RichStringCellValue;
				if (richStringCellValue != null)
				{
					return richStringCellValue.String;
				}
				return null;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000D0C0 File Offset: 0x0000B2C0
		public IRichTextString RichStringCellValue
		{
			get
			{
				CellType cellType = this.CellType;
				XSSFRichTextString xssfrichTextString;
				switch (cellType)
				{
				case CellType.STRING:
					if (this._cell.t == ST_CellType.inlineStr)
					{
						if (this._cell.IsSetIs())
						{
							xssfrichTextString = new XSSFRichTextString(this._cell.@is);
						}
						else if (this._cell.IsSetV())
						{
							xssfrichTextString = new XSSFRichTextString(this._cell.v);
						}
						else
						{
							xssfrichTextString = new XSSFRichTextString("");
						}
					}
					else if (this._cell.t == ST_CellType.str)
					{
						xssfrichTextString = new XSSFRichTextString(this._cell.IsSetV() ? this._cell.v : "");
					}
					else if (this._cell.IsSetV())
					{
						int idx = int.Parse(this._cell.v);
						xssfrichTextString = new XSSFRichTextString(this._sharedStringSource.GetEntryAt(idx));
					}
					else
					{
						xssfrichTextString = new XSSFRichTextString("");
					}
					break;
				case CellType.FORMULA:
					XSSFCell.CheckFormulaCachedValueType(CellType.STRING, this.GetBaseCellType(false));
					xssfrichTextString = new XSSFRichTextString(this._cell.IsSetV() ? this._cell.v : "");
					break;
				case CellType.BLANK:
					xssfrichTextString = new XSSFRichTextString("");
					break;
				default:
					throw XSSFCell.TypeMismatch(CellType.STRING, cellType, false);
				}
				xssfrichTextString.SetStylesTableReference(this._stylesSource);
				return xssfrichTextString;
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000D221 File Offset: 0x0000B421
		private static void CheckFormulaCachedValueType(CellType expectedTypeCode, CellType cachedValueType)
		{
			if (cachedValueType != expectedTypeCode)
			{
				throw XSSFCell.TypeMismatch(expectedTypeCode, cachedValueType, true);
			}
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000D230 File Offset: 0x0000B430
		public void SetCellValue(string str)
		{
			this.SetCellValue((str == null) ? null : new XSSFRichTextString(str));
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000D244 File Offset: 0x0000B444
		public void SetCellValue(IRichTextString str)
		{
			if (str == null || string.IsNullOrEmpty(str.String))
			{
				this.SetCellType(CellType.BLANK);
				return;
			}
			if (str.Length > SpreadsheetVersion.EXCEL2007.MaxTextLength)
			{
				throw new ArgumentException("The maximum length of cell contents (text) is 32,767 characters");
			}
			CellType cellType = this.CellType;
			CellType cellType2 = cellType;
			if (cellType2 == CellType.FORMULA)
			{
				this._cell.v = str.String;
				this._cell.t = ST_CellType.str;
				return;
			}
			if (this._cell.t == ST_CellType.inlineStr)
			{
				this._cell.v = str.String;
				return;
			}
			this._cell.t = ST_CellType.s;
			XSSFRichTextString xssfrichTextString = (XSSFRichTextString)str;
			xssfrichTextString.SetStylesTableReference(this._stylesSource);
			int num = this._sharedStringSource.AddEntry(xssfrichTextString.GetCTRst());
			this._cell.v = num.ToString();
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000D314 File Offset: 0x0000B514
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000D381 File Offset: 0x0000B581
		public string CellFormula
		{
			get
			{
				CellType cellType = this.CellType;
				if (cellType != CellType.FORMULA)
				{
					throw XSSFCell.TypeMismatch(CellType.FORMULA, cellType, false);
				}
				CT_CellFormula f = this._cell.f;
				if (this.IsPartOfArrayFormulaGroup && f == null)
				{
					ICell firstCellInArrayFormula = ((XSSFSheet)this.Sheet).GetFirstCellInArrayFormula(this);
					return firstCellInArrayFormula.CellFormula;
				}
				if (f.t == ST_CellFormulaType.shared)
				{
					return this.ConvertSharedFormula((int)f.si);
				}
				return f.Value;
			}
			set
			{
				this.SetCellFormula(value);
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000D38C File Offset: 0x0000B58C
		private string ConvertSharedFormula(int si)
		{
			XSSFSheet xssfsheet = (XSSFSheet)this.Sheet;
			CT_CellFormula sharedFormula = xssfsheet.GetSharedFormula(si);
			if (sharedFormula == null)
			{
				throw new InvalidOperationException("Master cell of a shared formula with sid=" + si + " was not found");
			}
			string value = sharedFormula.Value;
			string @ref = sharedFormula.@ref;
			CellRangeAddress cellRangeAddress = CellRangeAddress.ValueOf(@ref);
			int sheetIndex = xssfsheet.Workbook.GetSheetIndex(xssfsheet);
			XSSFEvaluationWorkbook xssfevaluationWorkbook = XSSFEvaluationWorkbook.Create(xssfsheet.Workbook);
			SharedFormula sharedFormula2 = new SharedFormula(SpreadsheetVersion.EXCEL2007);
			Ptg[] array = FormulaParser.Parse(value, xssfevaluationWorkbook, FormulaType.CELL, sheetIndex);
			Ptg[] array2 = sharedFormula2.ConvertSharedFormulas(array, this.RowIndex - cellRangeAddress.FirstRow, this.ColumnIndex - cellRangeAddress.FirstColumn);
			return FormulaRenderer.ToFormulaString(xssfevaluationWorkbook, array2);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000D445 File Offset: 0x0000B645
		public void SetCellFormula(string formula)
		{
			if (this.IsPartOfArrayFormulaGroup)
			{
				this.NotifyArrayFormulaChanging();
			}
			this.SetFormula(formula, FormulaType.CELL);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000D460 File Offset: 0x0000B660
		internal void SetCellArrayFormula(string formula, CellRangeAddress range)
		{
			this.SetFormula(formula, FormulaType.ARRAY);
			CT_CellFormula f = this._cell.f;
			f.t = ST_CellFormulaType.array;
			f.@ref = range.FormatAsString();
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000D494 File Offset: 0x0000B694
		private void SetFormula(string formula, FormulaType formulaType)
		{
			IWorkbook workbook = this._row.Sheet.Workbook;
			if (formula == null)
			{
				((XSSFWorkbook)workbook).OnDeleteFormula(this);
				if (this._cell.IsSetF())
				{
					this._cell.unsetF();
				}
				return;
			}
			IFormulaParsingWorkbook formulaParsingWorkbook = XSSFEvaluationWorkbook.Create(workbook);
			FormulaParser.Parse(formula, formulaParsingWorkbook, formulaType, workbook.GetSheetIndex(this.Sheet));
			CT_CellFormula ct_CellFormula = new CT_CellFormula();
			ct_CellFormula.Value = formula;
			this._cell.f = ct_CellFormula;
			if (this._cell.IsSetV())
			{
				this._cell.unsetV();
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000D527 File Offset: 0x0000B727
		public int ColumnIndex
		{
			get
			{
				return this._cellNum;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000D52F File Offset: 0x0000B72F
		public int RowIndex
		{
			get
			{
				return this._row.RowNum;
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000D53C File Offset: 0x0000B73C
		public string GetReference()
		{
			string r = this._cell.r;
			if (r == null)
			{
				return new CellReference(this).FormatAsString();
			}
			return r;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000D568 File Offset: 0x0000B768
		// (set) Token: 0x060002CA RID: 714 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		public ICellStyle CellStyle
		{
			get
			{
				XSSFCellStyle result = null;
				if (this._stylesSource != null && this._stylesSource.NumCellStyles > 0)
				{
					long num = (long)((ulong)(this._cell.IsSetS() ? this._cell.s : 0U));
					result = this._stylesSource.GetStyleAt((int)num);
				}
				return result;
			}
			set
			{
				if (value == null)
				{
					if (this._cell.IsSetS())
					{
						this._cell.unsetS();
						return;
					}
				}
				else
				{
					XSSFCellStyle xssfcellStyle = (XSSFCellStyle)value;
					xssfcellStyle.VerifyBelongsToStylesSource(this._stylesSource);
					long num = (long)this._stylesSource.PutStyle(xssfcellStyle);
					this._cell.s = (uint)num;
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002CB RID: 715 RVA: 0x0000D613 File Offset: 0x0000B813
		public CellType CellType
		{
			get
			{
				if (this._cell.f != null || ((XSSFSheet)this.Sheet).IsCellInArrayFormulaContext(this))
				{
					return CellType.FORMULA;
				}
				return this.GetBaseCellType(true);
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000D63E File Offset: 0x0000B83E
		public CellType CachedFormulaResultType
		{
			get
			{
				if (this._cell.f == null)
				{
					throw new InvalidOperationException("Only formula cells have cached results");
				}
				return this.GetBaseCellType(false);
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000D660 File Offset: 0x0000B860
		private CellType GetBaseCellType(bool blankCells)
		{
			switch (this._cell.t)
			{
			case ST_CellType.b:
				return CellType.BOOLEAN;
			case ST_CellType.n:
				if (!this._cell.IsSetV() && blankCells)
				{
					return CellType.BLANK;
				}
				return CellType.NUMERIC;
			case ST_CellType.e:
				return CellType.ERROR;
			case ST_CellType.s:
			case ST_CellType.str:
			case ST_CellType.inlineStr:
				return CellType.STRING;
			default:
				throw new InvalidOperationException("Illegal cell type: " + this._cell.t);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000D6D4 File Offset: 0x0000B8D4
		public DateTime DateCellValue
		{
			get
			{
				CellType cellType = this.CellType;
				if (cellType == CellType.BLANK)
				{
					return DateTime.MinValue;
				}
				double numericCellValue = this.NumericCellValue;
				bool use1904windowing = ((XSSFWorkbook)this.Sheet.Workbook).IsDate1904();
				return DateUtil.GetJavaDate(numericCellValue, use1904windowing);
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000D718 File Offset: 0x0000B918
		public void SetCellValue(DateTime value)
		{
			bool use1904windowing = ((XSSFWorkbook)this.Sheet.Workbook).IsDate1904();
			this.SetCellValue(DateUtil.GetExcelDate(value, use1904windowing));
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000D748 File Offset: 0x0000B948
		public string ErrorCellString
		{
			get
			{
				CellType baseCellType = this.GetBaseCellType(true);
				if (baseCellType != CellType.ERROR)
				{
					throw XSSFCell.TypeMismatch(CellType.ERROR, baseCellType, false);
				}
				return this._cell.v;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000D778 File Offset: 0x0000B978
		public byte ErrorCellValue
		{
			get
			{
				string errorCellString = this.ErrorCellString;
				if (errorCellString == null)
				{
					return 0;
				}
				return FormulaError.ForString(errorCellString).Code;
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000D79C File Offset: 0x0000B99C
		public void SetCellErrorValue(byte errorCode)
		{
			FormulaError cellErrorValue = FormulaError.ForInt(errorCode);
			this.SetCellErrorValue(cellErrorValue);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000D7B7 File Offset: 0x0000B9B7
		public void SetCellErrorValue(FormulaError error)
		{
			this._cell.t = ST_CellType.e;
			this._cell.v = error.String;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000D7D6 File Offset: 0x0000B9D6
		public void SetAsActiveCell()
		{
			((XSSFSheet)this.Sheet).SetActiveCell(this.GetReference());
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
		private void SetBlank()
		{
			CT_Cell ct_Cell = new CT_Cell();
			ct_Cell.r = this._cell.r;
			if (this._cell.IsSetS())
			{
				ct_Cell.s = this._cell.s;
			}
			this._cell.Set(ct_Cell);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000D840 File Offset: 0x0000BA40
		internal void SetCellNum(int num)
		{
			XSSFCell.CheckBounds(num);
			this._cellNum = num;
			string r = new CellReference(this.RowIndex, this.ColumnIndex).FormatAsString();
			this._cell.r = r;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000D880 File Offset: 0x0000BA80
		public void SetCellType(CellType cellType)
		{
			CellType cellType2 = this.CellType;
			if (this.IsPartOfArrayFormulaGroup)
			{
				this.NotifyArrayFormulaChanging();
			}
			if (cellType2 == CellType.FORMULA && cellType != CellType.FORMULA)
			{
				((XSSFWorkbook)this.Sheet.Workbook).OnDeleteFormula(this);
			}
			switch (cellType)
			{
			case CellType.NUMERIC:
				this._cell.t = ST_CellType.n;
				break;
			case CellType.STRING:
				if (cellType2 != CellType.STRING)
				{
					string str = this.ConvertCellValueToString();
					XSSFRichTextString xssfrichTextString = new XSSFRichTextString(str);
					xssfrichTextString.SetStylesTableReference(this._stylesSource);
					int num = this._sharedStringSource.AddEntry(xssfrichTextString.GetCTRst());
					this._cell.v = num.ToString();
				}
				this._cell.t = ST_CellType.s;
				break;
			case CellType.FORMULA:
				if (!this._cell.IsSetF())
				{
					CT_CellFormula ct_CellFormula = new CT_CellFormula();
					ct_CellFormula.Value = "0";
					this._cell.f = ct_CellFormula;
					if (this._cell.IsSetT())
					{
						this._cell.unsetT();
					}
				}
				break;
			case CellType.BLANK:
				this.SetBlank();
				break;
			case CellType.BOOLEAN:
			{
				string v = this.ConvertCellValueToBoolean() ? XSSFCell.TRUE_AS_STRING : XSSFCell.FALSE_AS_STRING;
				this._cell.t = ST_CellType.b;
				this._cell.v = v;
				break;
			}
			case CellType.ERROR:
				this._cell.t = ST_CellType.e;
				break;
			default:
				throw new ArgumentException("Illegal cell type: " + cellType);
			}
			if (cellType != CellType.FORMULA && this._cell.IsSetF())
			{
				this._cell.unsetF();
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000DA10 File Offset: 0x0000BC10
		public override string ToString()
		{
			switch (this.CellType)
			{
			case CellType.NUMERIC:
				if (DateUtil.IsCellDateFormatted(this))
				{
					FormatBase formatBase = new SimpleDateFormat("dd-MMM-yyyy");
					return formatBase.Format(this.DateCellValue, CultureInfo.CurrentCulture);
				}
				return this.NumericCellValue.ToString();
			case CellType.STRING:
				return this.RichStringCellValue.ToString();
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
				return ErrorEval.GetText((int)this.ErrorCellValue);
			default:
				return "Unknown Cell Type: " + this.CellType;
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000DACB File Offset: 0x0000BCCB
		public string GetRawValue()
		{
			return this._cell.v;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000DAD8 File Offset: 0x0000BCD8
		private static string GetCellTypeName(CellType cellTypeCode)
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
				return "bool";
			case CellType.ERROR:
				return "error";
			default:
				return "#unknown cell type (" + cellTypeCode + ")#";
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000DB40 File Offset: 0x0000BD40
		private static Exception TypeMismatch(CellType expectedTypeCode, CellType actualTypeCode, bool IsFormulaCell)
		{
			string message = string.Concat(new string[]
			{
				"Cannot get a ",
				XSSFCell.GetCellTypeName(expectedTypeCode),
				" value from a ",
				XSSFCell.GetCellTypeName(actualTypeCode),
				" ",
				IsFormulaCell ? "formula " : "",
				"cell"
			});
			return new InvalidOperationException(message);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000DBA8 File Offset: 0x0000BDA8
		private static void CheckBounds(int cellIndex)
		{
			SpreadsheetVersion excel = SpreadsheetVersion.EXCEL2007;
			int lastColumnIndex = SpreadsheetVersion.EXCEL2007.LastColumnIndex;
			if (cellIndex < 0 || cellIndex > lastColumnIndex)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Invalid column index (",
					cellIndex,
					").  Allowable column range for ",
					excel.ToString(),
					" is (0..",
					lastColumnIndex,
					") or ('A'..'",
					excel.LastColumnName,
					"')"
				}));
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000DC2E File Offset: 0x0000BE2E
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0000DC4C File Offset: 0x0000BE4C
		public IComment CellComment
		{
			get
			{
				return this.Sheet.GetCellComment(this._row.RowNum, this.ColumnIndex);
			}
			set
			{
				if (value == null)
				{
					this.RemoveCellComment();
					return;
				}
				value.Row = this.RowIndex;
				value.Column = this.ColumnIndex;
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000DC70 File Offset: 0x0000BE70
		public void RemoveCellComment()
		{
			IComment cellComment = this.CellComment;
			if (cellComment != null)
			{
				string reference = this.GetReference();
				XSSFSheet xssfsheet = (XSSFSheet)this.Sheet;
				xssfsheet.GetCommentsTable(false).RemoveComment(reference);
				xssfsheet.GetVMLDrawing(false).RemoveCommentShape(this.RowIndex, this.ColumnIndex);
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000DCC1 File Offset: 0x0000BEC1
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x0000DCE4 File Offset: 0x0000BEE4
		public IHyperlink Hyperlink
		{
			get
			{
				return ((XSSFSheet)this.Sheet).GetHyperlink(this._row.RowNum, this._cellNum);
			}
			set
			{
				if (value == null)
				{
					this.RemoveHyperlink();
					return;
				}
				XSSFHyperlink xssfhyperlink = (XSSFHyperlink)value;
				xssfhyperlink.SetCellReference(new CellReference(this._row.RowNum, this._cellNum).FormatAsString());
				((XSSFSheet)this.Sheet).AddHyperlink(xssfhyperlink);
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000DD34 File Offset: 0x0000BF34
		public void RemoveHyperlink()
		{
			((XSSFSheet)this.Sheet).RemoveHyperlink(this._row.RowNum, this._cellNum);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000DD57 File Offset: 0x0000BF57
		internal CT_Cell GetCTCell()
		{
			return this._cell;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000DD60 File Offset: 0x0000BF60
		private bool ConvertCellValueToBoolean()
		{
			CellType cellType = this.CellType;
			if (cellType == CellType.FORMULA)
			{
				cellType = this.GetBaseCellType(false);
			}
			switch (cellType)
			{
			case CellType.NUMERIC:
				return double.Parse(this._cell.v, CultureInfo.InvariantCulture) != 0.0;
			case CellType.STRING:
			{
				int idx = int.Parse(this._cell.v);
				XSSFRichTextString xssfrichTextString = new XSSFRichTextString(this._sharedStringSource.GetEntryAt(idx));
				string @string = xssfrichTextString.String;
				return bool.Parse(@string);
			}
			case CellType.BLANK:
			case CellType.ERROR:
				return false;
			case CellType.BOOLEAN:
				return XSSFCell.TRUE_AS_STRING.Equals(this._cell.v);
			}
			throw new RuntimeException("Unexpected cell type (" + cellType + ")");
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000DE2C File Offset: 0x0000C02C
		private string ConvertCellValueToString()
		{
			CellType cellType = this.CellType;
			switch (cellType)
			{
			case CellType.NUMERIC:
			case CellType.ERROR:
				return this._cell.v;
			case CellType.STRING:
			{
				int idx = int.Parse(this._cell.v);
				XSSFRichTextString xssfrichTextString = new XSSFRichTextString(this._sharedStringSource.GetEntryAt(idx));
				return xssfrichTextString.String;
			}
			case CellType.FORMULA:
			{
				cellType = this.GetBaseCellType(false);
				string v = this._cell.v;
				switch (cellType)
				{
				case CellType.NUMERIC:
				case CellType.STRING:
				case CellType.ERROR:
					return v;
				case CellType.BOOLEAN:
					if (XSSFCell.TRUE_AS_STRING.Equals(v))
					{
						return "TRUE";
					}
					if (XSSFCell.FALSE_AS_STRING.Equals(v))
					{
						return "FALSE";
					}
					throw new InvalidOperationException("Unexpected bool cached formula value '" + v + "'.");
				}
				throw new InvalidOperationException("Unexpected formula result type (" + cellType + ")");
			}
			case CellType.BLANK:
				return "";
			case CellType.BOOLEAN:
				if (!XSSFCell.TRUE_AS_STRING.Equals(this._cell.v))
				{
					return "FALSE";
				}
				return "TRUE";
			default:
				throw new InvalidOperationException("Unexpected cell type (" + cellType + ")");
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0000DF70 File Offset: 0x0000C170
		public CellRangeAddress ArrayFormulaRange
		{
			get
			{
				XSSFCell firstCellInArrayFormula = ((XSSFSheet)this.Sheet).GetFirstCellInArrayFormula(this);
				if (firstCellInArrayFormula == null)
				{
					throw new InvalidOperationException("Cell " + this.GetReference() + " is not part of an array formula.");
				}
				string @ref = firstCellInArrayFormula._cell.f.@ref;
				return CellRangeAddress.ValueOf(@ref);
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000DFC4 File Offset: 0x0000C1C4
		public bool IsPartOfArrayFormulaGroup
		{
			get
			{
				return ((XSSFSheet)this.Sheet).IsCellInArrayFormulaContext(this);
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000DFD8 File Offset: 0x0000C1D8
		internal void NotifyArrayFormulaChanging(string msg)
		{
			if (this.IsPartOfArrayFormulaGroup)
			{
				CellRangeAddress arrayFormulaRange = this.ArrayFormulaRange;
				if (arrayFormulaRange.NumberOfCells > 1)
				{
					throw new InvalidOperationException(msg);
				}
				this.Row.Sheet.RemoveArrayFormula(this);
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000E018 File Offset: 0x0000C218
		internal void NotifyArrayFormulaChanging()
		{
			CellReference cellReference = new CellReference(this);
			string msg = "Cell " + cellReference.FormatAsString() + " is part of a multi-cell array formula. You cannot change part of an array.";
			this.NotifyArrayFormulaChanging(msg);
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000E049 File Offset: 0x0000C249
		public bool IsMergedCell
		{
			get
			{
				return this.Sheet.IsMergedRegion(new CellRangeAddress(this.RowIndex, this.RowIndex, this.ColumnIndex, this.ColumnIndex));
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000E073 File Offset: 0x0000C273
		public ICell CopyCellTo(int targetIndex)
		{
			return CellUtil.CopyCell(this.Row, this.ColumnIndex, targetIndex);
		}

		// Token: 0x04000106 RID: 262
		private static string FALSE_AS_STRING = "0";

		// Token: 0x04000107 RID: 263
		private static string TRUE_AS_STRING = "1";

		// Token: 0x04000108 RID: 264
		private CT_Cell _cell;

		// Token: 0x04000109 RID: 265
		private XSSFRow _row;

		// Token: 0x0400010A RID: 266
		private int _cellNum;

		// Token: 0x0400010B RID: 267
		private SharedStringsTable _sharedStringSource;

		// Token: 0x0400010C RID: 268
		private StylesTable _stylesSource;
	}
}
