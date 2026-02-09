using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using NPOI.HPSF;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.XSSF.Model;
using NPOI.XSSF.UserModel;

namespace NPOI.SS.Converter
{
	// Token: 0x0200000D RID: 13
	public class ExcelToHtmlConverter
	{
		// Token: 0x06000093 RID: 147 RVA: 0x00003A18 File Offset: 0x00001C18
		public ExcelToHtmlConverter()
		{
			XmlDocument xmlDocument = new XmlDocument();
			this.htmlDocumentFacade = new HtmlDocumentFacade(xmlDocument);
			this.cssClassTable = this.htmlDocumentFacade.GetOrCreateCssClass("table", "t", "border-collapse:collapse;border-spacing:0;");
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00003A9D File Offset: 0x00001C9D
		protected static int GetColumnWidth(ISheet sheet, int columnIndex)
		{
			return ExcelToHtmlUtils.GetColumnWidthInPx(sheet.GetColumnWidth(columnIndex));
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00003AAB File Offset: 0x00001CAB
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00003AB3 File Offset: 0x00001CB3
		public bool OutputColumnHeaders
		{
			get
			{
				return this.outputColumnHeaders;
			}
			set
			{
				this.outputColumnHeaders = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00003ABC File Offset: 0x00001CBC
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00003AC4 File Offset: 0x00001CC4
		public bool OutputHiddenColumns
		{
			get
			{
				return this.outputHiddenColumns;
			}
			set
			{
				this.outputHiddenColumns = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00003ACD File Offset: 0x00001CCD
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00003AD5 File Offset: 0x00001CD5
		public bool OutputHiddenRows
		{
			get
			{
				return this.outputHiddenRows;
			}
			set
			{
				this.outputHiddenRows = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00003ADE File Offset: 0x00001CDE
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00003AE6 File Offset: 0x00001CE6
		public bool OutputLeadingSpacesAsNonBreaking
		{
			get
			{
				return this.outputLeadingSpacesAsNonBreaking;
			}
			set
			{
				this.outputLeadingSpacesAsNonBreaking = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003AEF File Offset: 0x00001CEF
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00003AF7 File Offset: 0x00001CF7
		public bool OutputRowNumbers
		{
			get
			{
				return this.outputRowNumbers;
			}
			set
			{
				this.outputRowNumbers = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003B00 File Offset: 0x00001D00
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00003B08 File Offset: 0x00001D08
		public bool UseDivsToSpan
		{
			get
			{
				return this.useDivsToSpan;
			}
			set
			{
				this.useDivsToSpan = value;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00003B14 File Offset: 0x00001D14
		public static XmlDocument Process(string excelFile)
		{
			IWorkbook workbook = WorkbookFactory.Create(excelFile);
			ExcelToHtmlConverter excelToHtmlConverter = new ExcelToHtmlConverter();
			excelToHtmlConverter.ProcessWorkbook(workbook);
			return excelToHtmlConverter.Document;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00003B3B File Offset: 0x00001D3B
		public XmlDocument Document
		{
			get
			{
				return this.htmlDocumentFacade.Document;
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00003B48 File Offset: 0x00001D48
		public void ProcessWorkbook(IWorkbook workbook)
		{
			this.ProcessDocumentInformation(workbook);
			if (this.UseDivsToSpan)
			{
				this.cssClassContainerCell = this.htmlDocumentFacade.GetOrCreateCssClass("td", "c", "padding:0;margin:0;align:left;vertical-align:top;");
				this.cssClassContainerDiv = this.htmlDocumentFacade.GetOrCreateCssClass("div", "d", "position:relative;");
			}
			for (int i = 0; i < workbook.NumberOfSheets; i++)
			{
				ISheet sheetAt = workbook.GetSheetAt(i);
				this.ProcessSheet(sheetAt);
			}
			this.htmlDocumentFacade.UpdateStylesheet();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00003BD0 File Offset: 0x00001DD0
		protected void ProcessSheet(ISheet sheet)
		{
			this.ProcessSheetHeader(this.htmlDocumentFacade.Body, sheet);
			int physicalNumberOfRows = sheet.PhysicalNumberOfRows;
			if (physicalNumberOfRows <= 0)
			{
				return;
			}
			XmlElement xmlElement = this.htmlDocumentFacade.CreateTable();
			xmlElement.SetAttribute("class", this.cssClassTable);
			XmlElement xmlElement2 = this.htmlDocumentFacade.CreateTableBody();
			CellRangeAddress[][] mergedRanges = ExcelToHtmlUtils.BuildMergedRangesMap(sheet);
			List<XmlElement> list = new List<XmlElement>(physicalNumberOfRows);
			int num = 1;
			for (int i = 0; i < physicalNumberOfRows; i++)
			{
				IRow row = sheet.GetRow(i);
				if (row != null && (this.OutputHiddenRows || !row.ZeroHeight))
				{
					XmlElement xmlElement3 = this.htmlDocumentFacade.CreateTableRow();
					this.htmlDocumentFacade.AddStyleClass(xmlElement3, "r", "height:" + (float)row.Height / 20f + "pt;");
					int num2 = this.ProcessRow(mergedRanges, row, xmlElement3);
					if (num2 == 0)
					{
						list.Add(xmlElement3);
					}
					else
					{
						if (list.Count > 0)
						{
							foreach (XmlElement newChild in list)
							{
								xmlElement2.AppendChild(newChild);
							}
							list.Clear();
						}
						xmlElement2.AppendChild(xmlElement3);
					}
					num = Math.Max(num, num2);
				}
			}
			this.ProcessColumnWidths(sheet, num, xmlElement);
			if (this.OutputColumnHeaders)
			{
				this.ProcessColumnHeaders(sheet, num, xmlElement);
			}
			xmlElement.AppendChild(xmlElement2);
			this.htmlDocumentFacade.Body.AppendChild(xmlElement);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00003D70 File Offset: 0x00001F70
		protected void ProcessSheetHeader(XmlElement htmlBody, ISheet sheet)
		{
			XmlElement xmlElement = this.htmlDocumentFacade.CreateHeader2();
			xmlElement.AppendChild(this.htmlDocumentFacade.CreateText(sheet.SheetName));
			htmlBody.AppendChild(xmlElement);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00003DAC File Offset: 0x00001FAC
		protected void ProcessDocumentInformation(IWorkbook workbook)
		{
			if (workbook is HSSFWorkbook)
			{
				SummaryInformation summaryInformation = ((HSSFWorkbook)workbook).SummaryInformation;
				if (summaryInformation != null)
				{
					if (!string.IsNullOrEmpty(summaryInformation.Title))
					{
						this.htmlDocumentFacade.Title = summaryInformation.Title;
					}
					if (!string.IsNullOrEmpty(summaryInformation.Author))
					{
						this.htmlDocumentFacade.AddAuthor(summaryInformation.Author);
					}
					if (!string.IsNullOrEmpty(summaryInformation.Keywords))
					{
						this.htmlDocumentFacade.AddKeywords(summaryInformation.Keywords);
					}
					if (!string.IsNullOrEmpty(summaryInformation.Comments))
					{
						this.htmlDocumentFacade.AddDescription(summaryInformation.Comments);
						return;
					}
				}
			}
			else if (workbook is XSSFWorkbook)
			{
				POIXMLProperties properties = ((XSSFWorkbook)workbook).GetProperties();
				if (!string.IsNullOrEmpty(properties.CoreProperties.Title))
				{
					this.htmlDocumentFacade.Title = properties.CoreProperties.Title;
				}
				if (!string.IsNullOrEmpty(properties.CoreProperties.Creator))
				{
					this.htmlDocumentFacade.AddAuthor(properties.CoreProperties.Creator);
				}
				if (!string.IsNullOrEmpty(properties.CoreProperties.Keywords))
				{
					this.htmlDocumentFacade.AddKeywords(properties.CoreProperties.Keywords);
				}
				if (!string.IsNullOrEmpty(properties.CoreProperties.Description))
				{
					this.htmlDocumentFacade.AddDescription(properties.CoreProperties.Description);
				}
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00003F0C File Offset: 0x0000210C
		protected int ProcessRow(CellRangeAddress[][] mergedRanges, IRow row, XmlElement tableRowElement)
		{
			ISheet sheet = row.Sheet;
			int lastCellNum = (int)row.LastCellNum;
			if (lastCellNum <= 0)
			{
				return 0;
			}
			List<XmlElement> list = new List<XmlElement>(lastCellNum);
			if (this.OutputRowNumbers)
			{
				XmlElement xmlElement = this.htmlDocumentFacade.CreateTableHeaderCell();
				this.ProcessRowNumber(row, xmlElement);
				list.Add(xmlElement);
			}
			int num = 0;
			for (int i = 0; i < lastCellNum; i++)
			{
				if (this.OutputHiddenColumns || !sheet.IsColumnHidden(i))
				{
					CellRangeAddress mergedRange = ExcelToHtmlUtils.GetMergedRange(mergedRanges, row.RowNum, i);
					if (mergedRange == null || (mergedRange.FirstColumn == i && mergedRange.FirstRow == row.RowNum))
					{
						ICell cell = row.GetCell(i);
						int num2 = 0;
						if (this.UseDivsToSpan)
						{
							num2 = ExcelToHtmlConverter.GetColumnWidth(sheet, i);
							bool flag = false;
							for (int j = i + 1; j < lastCellNum; j++)
							{
								if (this.OutputHiddenColumns || !sheet.IsColumnHidden(j))
								{
									if (row.GetCell(j) != null && !this.IsTextEmpty(row.GetCell(j)))
									{
										flag = true;
										break;
									}
									num2 += ExcelToHtmlConverter.GetColumnWidth(sheet, j);
								}
							}
							if (!flag)
							{
								num2 = int.MaxValue;
							}
						}
						XmlElement xmlElement2 = this.htmlDocumentFacade.CreateTableCell();
						if (mergedRange != null)
						{
							if (mergedRange.FirstColumn != mergedRange.LastColumn)
							{
								xmlElement2.SetAttribute("colspan", (mergedRange.LastColumn - mergedRange.FirstColumn + 1).ToString());
							}
							if (mergedRange.FirstRow != mergedRange.LastRow)
							{
								xmlElement2.SetAttribute("rowspan", (mergedRange.LastRow - mergedRange.FirstRow + 1).ToString());
							}
						}
						bool flag2 = cell == null || this.ProcessCell(cell, xmlElement2, ExcelToHtmlConverter.GetColumnWidth(sheet, i), num2, (float)row.Height / 20f);
						if (flag2)
						{
							list.Add(xmlElement2);
						}
						else
						{
							foreach (XmlElement newChild in list)
							{
								tableRowElement.AppendChild(newChild);
							}
							list.Clear();
							tableRowElement.AppendChild(xmlElement2);
							num = i;
						}
					}
				}
			}
			return num + 1;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000414C File Offset: 0x0000234C
		private string GetRowName(IRow row)
		{
			return (row.RowNum + 1).ToString();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000416C File Offset: 0x0000236C
		protected void ProcessRowNumber(IRow row, XmlElement tableRowNumberCellElement)
		{
			tableRowNumberCellElement.SetAttribute("class", "rownumber");
			XmlText newChild = this.htmlDocumentFacade.CreateText(this.GetRowName(row));
			tableRowNumberCellElement.AppendChild(newChild);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000041A4 File Offset: 0x000023A4
		protected void ProcessColumnWidths(ISheet sheet, int maxSheetColumns, XmlElement table)
		{
			XmlElement xmlElement = this.htmlDocumentFacade.CreateTableColumnGroup();
			if (this.OutputRowNumbers)
			{
				xmlElement.AppendChild(this.htmlDocumentFacade.CreateTableColumn());
			}
			for (int i = 0; i < maxSheetColumns; i++)
			{
				if (this.OutputHiddenColumns || !sheet.IsColumnHidden(i))
				{
					XmlElement xmlElement2 = this.htmlDocumentFacade.CreateTableColumn();
					xmlElement2.SetAttribute("width", ExcelToHtmlConverter.GetColumnWidth(sheet, i).ToString());
					xmlElement.AppendChild(xmlElement2);
				}
			}
			table.AppendChild(xmlElement);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000422C File Offset: 0x0000242C
		protected void ProcessColumnHeaders(ISheet sheet, int maxSheetColumns, XmlElement table)
		{
			XmlElement xmlElement = this.htmlDocumentFacade.CreateTableHeader();
			table.AppendChild(xmlElement);
			XmlElement xmlElement2 = this.htmlDocumentFacade.CreateTableRow();
			if (this.OutputRowNumbers)
			{
				xmlElement2.AppendChild(this.htmlDocumentFacade.CreateTableHeaderCell());
			}
			for (int i = 0; i < maxSheetColumns; i++)
			{
				if (this.OutputHiddenColumns || !sheet.IsColumnHidden(i))
				{
					XmlElement xmlElement3 = this.htmlDocumentFacade.CreateTableHeaderCell();
					string columnName = this.GetColumnName(i);
					xmlElement3.AppendChild(this.htmlDocumentFacade.CreateText(columnName));
					xmlElement2.AppendChild(xmlElement3);
				}
			}
			xmlElement.AppendChild(xmlElement2);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000042CC File Offset: 0x000024CC
		protected string GetColumnName(int columnIndex)
		{
			return (columnIndex + 1).ToString();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000042E4 File Offset: 0x000024E4
		protected bool IsTextEmpty(ICell cell)
		{
			string value;
			switch (cell.CellType)
			{
			case CellType.NUMERIC:
				value = this._formatter.FormatCellValue(cell);
				break;
			case CellType.STRING:
				value = cell.RichStringCellValue.String;
				break;
			case CellType.FORMULA:
				switch (cell.CachedFormulaResultType)
				{
				case CellType.NUMERIC:
				{
					ICellStyle cellStyle = cell.CellStyle;
					if (cellStyle == null)
					{
						return false;
					}
					value = this._formatter.FormatRawCellContents(cell.NumericCellValue, (int)cellStyle.DataFormat, cellStyle.GetDataFormatString());
					goto IL_112;
				}
				case CellType.STRING:
				{
					IRichTextString richStringCellValue = cell.RichStringCellValue;
					if (richStringCellValue == null || richStringCellValue.Length <= 0)
					{
						return false;
					}
					value = richStringCellValue.ToString();
					goto IL_112;
				}
				case CellType.BOOLEAN:
					value = cell.BooleanCellValue.ToString();
					goto IL_112;
				case CellType.ERROR:
					value = ErrorEval.GetText((int)cell.ErrorCellValue);
					goto IL_112;
				}
				value = string.Empty;
				break;
			case CellType.BLANK:
				value = string.Empty;
				break;
			case CellType.BOOLEAN:
				value = cell.BooleanCellValue.ToString();
				break;
			case CellType.ERROR:
				value = ErrorEval.GetText((int)cell.ErrorCellValue);
				break;
			default:
				return true;
			}
			IL_112:
			return string.IsNullOrEmpty(value);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000440C File Offset: 0x0000260C
		protected bool ProcessCell(ICell cell, XmlElement tableCellElement, int normalWidthPx, int maxSpannedWidthPx, float normalHeightPt)
		{
			ICellStyle cellStyle = cell.CellStyle;
			string text;
			switch (cell.CellType)
			{
			case CellType.NUMERIC:
				text = this._formatter.FormatCellValue(cell);
				break;
			case CellType.STRING:
				text = cell.RichStringCellValue.String;
				break;
			case CellType.FORMULA:
				switch (cell.CachedFormulaResultType)
				{
				case CellType.NUMERIC:
				{
					ICellStyle cellStyle2 = cellStyle;
					if (cellStyle2 == null)
					{
						text = cell.NumericCellValue.ToString();
						goto IL_194;
					}
					text = this._formatter.FormatRawCellContents(cell.NumericCellValue, (int)cellStyle2.DataFormat, cellStyle2.GetDataFormatString());
					goto IL_194;
				}
				case CellType.STRING:
				{
					IRichTextString richStringCellValue = cell.RichStringCellValue;
					if (richStringCellValue != null && richStringCellValue.Length > 0)
					{
						text = richStringCellValue.String;
						goto IL_194;
					}
					text = string.Empty;
					goto IL_194;
				}
				case CellType.BOOLEAN:
					text = cell.BooleanCellValue.ToString();
					goto IL_194;
				case CellType.ERROR:
					text = ErrorEval.GetText((int)cell.ErrorCellValue);
					goto IL_194;
				}
				this.logger.Log(5, "Unexpected cell cachedFormulaResultType (" + cell.CachedFormulaResultType.ToString() + ")");
				text = string.Empty;
				break;
			case CellType.BLANK:
				text = string.Empty;
				break;
			case CellType.BOOLEAN:
				text = cell.BooleanCellValue.ToString();
				break;
			case CellType.ERROR:
				text = ErrorEval.GetText((int)cell.ErrorCellValue);
				break;
			default:
				this.logger.Log(5, "Unexpected cell type (" + cell.CellType.ToString() + ")");
				return true;
			}
			IL_194:
			bool flag = string.IsNullOrEmpty(text);
			bool flag2 = !flag && this.UseDivsToSpan && !cellStyle.WrapText;
			short index = cellStyle.Index;
			if (index != 0)
			{
				IWorkbook workbook = cell.Row.Sheet.Workbook;
				string styleClassName = this.GetStyleClassName(workbook, cellStyle);
				if (flag2)
				{
					tableCellElement.SetAttribute("class", styleClassName + " " + this.cssClassContainerCell);
				}
				else
				{
					tableCellElement.SetAttribute("class", styleClassName);
				}
				if (flag)
				{
					text = "\u00a0";
				}
			}
			if (this.OutputLeadingSpacesAsNonBreaking && text.StartsWith(" "))
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				while (num < text.Length && text[num] == ' ')
				{
					stringBuilder.Append('\u00a0');
					num++;
				}
				if (text.Length != stringBuilder.Length)
				{
					stringBuilder.Append(text.Substring(stringBuilder.Length));
				}
				text = stringBuilder.ToString();
			}
			XmlText newChild = this.htmlDocumentFacade.CreateText(text);
			if (flag2)
			{
				XmlElement xmlElement = this.htmlDocumentFacade.CreateBlock();
				xmlElement.SetAttribute("class", this.cssClassContainerDiv);
				XmlElement xmlElement2 = this.htmlDocumentFacade.CreateBlock();
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("position:absolute;min-width:");
				stringBuilder2.Append(normalWidthPx);
				stringBuilder2.Append("px;");
				if (maxSpannedWidthPx != 2147483647)
				{
					stringBuilder2.Append("max-width:");
					stringBuilder2.Append(maxSpannedWidthPx);
					stringBuilder2.Append("px;");
				}
				stringBuilder2.Append("overflow:hidden;max-height:");
				stringBuilder2.Append(normalHeightPt);
				stringBuilder2.Append("pt;white-space:nowrap;");
				ExcelToHtmlUtils.AppendAlign(stringBuilder2, cellStyle.Alignment);
				this.htmlDocumentFacade.AddStyleClass(xmlElement, "d", stringBuilder2.ToString());
				xmlElement2.AppendChild(newChild);
				xmlElement.AppendChild(xmlElement2);
				tableCellElement.AppendChild(xmlElement);
			}
			else
			{
				tableCellElement.AppendChild(newChild);
			}
			return string.IsNullOrEmpty(text) && index == 0;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000047C4 File Offset: 0x000029C4
		protected string GetStyleClassName(IWorkbook workbook, ICellStyle cellStyle)
		{
			short index = cellStyle.Index;
			if (this.excelStyleToClass.ContainsKey(index))
			{
				return this.excelStyleToClass[index];
			}
			string text = this.BuildStyle(workbook, cellStyle);
			string orCreateCssClass = this.htmlDocumentFacade.GetOrCreateCssClass("td", "c", text);
			this.excelStyleToClass.Add(index, orCreateCssClass);
			return orCreateCssClass;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00004824 File Offset: 0x00002A24
		protected string BuildStyle(IWorkbook workbook, ICellStyle cellStyle)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (workbook is HSSFWorkbook)
			{
				HSSFPalette customPalette = ((HSSFWorkbook)workbook).GetCustomPalette();
				stringBuilder.Append("white-space: pre-wrap; ");
				ExcelToHtmlUtils.AppendAlign(stringBuilder, cellStyle.Alignment);
				if (cellStyle.FillPattern != null)
				{
					if (cellStyle.FillPattern == 1)
					{
						HSSFColor color = customPalette.GetColor(cellStyle.FillForegroundColor);
						if (color != null)
						{
							stringBuilder.AppendFormat("background-color:{0}; ", ExcelToHtmlUtils.GetColor(color));
						}
					}
					else
					{
						HSSFColor color2 = customPalette.GetColor(cellStyle.FillBackgroundColor);
						if (color2 != null)
						{
							stringBuilder.AppendFormat("background-color:{0}; ", ExcelToHtmlUtils.GetColor(color2));
						}
					}
				}
			}
			else
			{
				stringBuilder.Append("white-space: pre-wrap; ");
				ExcelToHtmlUtils.AppendAlign(stringBuilder, cellStyle.Alignment);
				StylesTable stylesSource = ((XSSFWorkbook)workbook).GetStylesSource();
				stylesSource.GetTheme();
				if (cellStyle.FillPattern != null)
				{
					if (cellStyle.FillPattern == 1)
					{
						NPOI.SS.UserModel.IndexedColors indexedColors = NPOI.SS.UserModel.IndexedColors.ValueOf((int)cellStyle.FillForegroundColor);
						string text = null;
						if (indexedColors != null)
						{
							text = indexedColors.HexString;
						}
						else
						{
							XSSFColor xssfcolor = (XSSFColor)cellStyle.FillForegroundColorColor;
							if (xssfcolor != null)
							{
								text = ExcelToHtmlUtils.GetColor(xssfcolor);
							}
						}
						if (text != null)
						{
							stringBuilder.AppendFormat("background-color:{0}; ", text);
						}
					}
					else
					{
						NPOI.SS.UserModel.IndexedColors indexedColors2 = NPOI.SS.UserModel.IndexedColors.ValueOf((int)cellStyle.FillBackgroundColor);
						string text2 = null;
						if (indexedColors2 != null)
						{
							text2 = indexedColors2.HexString;
						}
						else
						{
							XSSFColor xssfcolor2 = (XSSFColor)cellStyle.FillBackgroundColorColor;
							if (xssfcolor2 != null)
							{
								text2 = ExcelToHtmlUtils.GetColor(xssfcolor2);
							}
						}
						if (text2 != null)
						{
							stringBuilder.AppendFormat("background-color:{0}; ", text2);
						}
					}
				}
			}
			this.BuildStyle_Border(workbook, stringBuilder, "top", cellStyle.BorderTop, cellStyle.TopBorderColor);
			this.BuildStyle_Border(workbook, stringBuilder, "right", cellStyle.BorderRight, cellStyle.RightBorderColor);
			this.BuildStyle_Border(workbook, stringBuilder, "bottom", cellStyle.BorderBottom, cellStyle.BottomBorderColor);
			this.BuildStyle_Border(workbook, stringBuilder, "left", cellStyle.BorderLeft, cellStyle.LeftBorderColor);
			IFont font = cellStyle.GetFont(workbook);
			this.BuildStyle_Font(workbook, stringBuilder, font);
			return stringBuilder.ToString();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004A24 File Offset: 0x00002C24
		private void BuildStyle_Border(IWorkbook workbook, StringBuilder style, string type, BorderStyle xlsBorder, short borderColor)
		{
			if (xlsBorder == BorderStyle.NONE)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ExcelToHtmlUtils.GetBorderWidth(xlsBorder));
			stringBuilder.Append(' ');
			stringBuilder.Append(ExcelToHtmlUtils.GetBorderStyle(xlsBorder));
			if (workbook is HSSFWorkbook)
			{
				HSSFColor color = ((HSSFWorkbook)workbook).GetCustomPalette().GetColor(borderColor);
				if (color != null)
				{
					stringBuilder.Append(' ');
					stringBuilder.Append(ExcelToHtmlUtils.GetColor(color));
				}
			}
			else
			{
				NPOI.SS.UserModel.IndexedColors indexedColors = NPOI.SS.UserModel.IndexedColors.ValueOf((int)borderColor);
				if (indexedColors != null)
				{
					stringBuilder.Append(' ');
					stringBuilder.Append(indexedColors.HexString);
				}
				else
				{
					XSSFColor themeColor = ((XSSFWorkbook)workbook).GetStylesSource().GetTheme().GetThemeColor((int)borderColor);
					if (themeColor != null)
					{
						stringBuilder.Append(' ');
						stringBuilder.Append(ExcelToHtmlUtils.GetColor(themeColor));
					}
				}
			}
			style.AppendFormat("border-{0}: {1}; ", type, stringBuilder);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004AFC File Offset: 0x00002CFC
		private void BuildStyle_Font(IWorkbook workbook, StringBuilder style, IFont font)
		{
			short boldweight = font.Boldweight;
			if (boldweight != 400 && boldweight == 700)
			{
				style.Append("font-weight: bold; ");
			}
			if (workbook is HSSFWorkbook)
			{
				HSSFColor color = ((HSSFWorkbook)workbook).GetCustomPalette().GetColor(font.Color);
				if (color != null)
				{
					style.AppendFormat("color:{0}; ", ExcelToHtmlUtils.GetColor(color));
				}
			}
			else
			{
				NPOI.SS.UserModel.IndexedColors indexedColors = NPOI.SS.UserModel.IndexedColors.ValueOf((int)font.Color);
				string text = null;
				if (indexedColors != null)
				{
					text = indexedColors.HexString;
				}
				else
				{
					StylesTable stylesSource = ((XSSFWorkbook)workbook).GetStylesSource();
					XSSFColor xssfcolor;
					if (stylesSource != null && stylesSource.GetTheme() != null)
					{
						xssfcolor = stylesSource.GetTheme().GetThemeColor((int)font.Color);
					}
					else
					{
						xssfcolor = ((XSSFFont)font).GetXSSFColor();
					}
					if (xssfcolor != null)
					{
						text = ExcelToHtmlUtils.GetColor(xssfcolor);
					}
				}
				if (text != null)
				{
					style.AppendFormat("color:{0}; ", text);
				}
			}
			if (font.FontHeightInPoints != 0)
			{
				style.Append("font-size: " + font.FontHeightInPoints + "pt; ");
			}
			if (font.IsItalic)
			{
				style.Append("font-style: italic; ");
			}
		}

		// Token: 0x0400001E RID: 30
		private POILogger logger = POILogFactory.GetLogger(typeof(ExcelToHtmlConverter));

		// Token: 0x0400001F RID: 31
		private DataFormatter _formatter = new DataFormatter();

		// Token: 0x04000020 RID: 32
		private string cssClassContainerCell;

		// Token: 0x04000021 RID: 33
		private string cssClassContainerDiv;

		// Token: 0x04000022 RID: 34
		private string cssClassTable;

		// Token: 0x04000023 RID: 35
		private Dictionary<short, string> excelStyleToClass = new Dictionary<short, string>();

		// Token: 0x04000024 RID: 36
		private HtmlDocumentFacade htmlDocumentFacade;

		// Token: 0x04000025 RID: 37
		private bool outputColumnHeaders = true;

		// Token: 0x04000026 RID: 38
		private bool outputHiddenColumns;

		// Token: 0x04000027 RID: 39
		private bool outputHiddenRows;

		// Token: 0x04000028 RID: 40
		private bool outputLeadingSpacesAsNonBreaking = true;

		// Token: 0x04000029 RID: 41
		private bool outputRowNumbers = true;

		// Token: 0x0400002A RID: 42
		private bool useDivsToSpan;
	}
}
