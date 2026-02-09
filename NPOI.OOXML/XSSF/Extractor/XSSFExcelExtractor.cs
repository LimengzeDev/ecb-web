using System;
using System.Collections;
using System.Globalization;
using System.Text;
using NPOI.HSSF.Extractor;
using NPOI.OpenXml4Net.OPC;
using NPOI.SS.Extractor;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace NPOI.XSSF.Extractor
{
	// Token: 0x02000015 RID: 21
	public class XSSFExcelExtractor : POIXMLTextExtractor, IExcelExtractor
	{
		// Token: 0x060000DC RID: 220 RVA: 0x0000693D File Offset: 0x00004B3D
		public XSSFExcelExtractor(string path) : this(new XSSFWorkbook(path))
		{
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000694B File Offset: 0x00004B4B
		public XSSFExcelExtractor(OPCPackage Container) : this(new XSSFWorkbook(Container))
		{
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00006959 File Offset: 0x00004B59
		public XSSFExcelExtractor(XSSFWorkbook workbook) : base(workbook)
		{
			this.workbook = workbook;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00006977 File Offset: 0x00004B77
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000697F File Offset: 0x00004B7F
		public bool IncludeHeaderFooter
		{
			get
			{
				return this.includeHeadersFooters;
			}
			set
			{
				this.includeHeadersFooters = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00006988 File Offset: 0x00004B88
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00006990 File Offset: 0x00004B90
		public bool IncludeSheetNames
		{
			get
			{
				return this.includeSheetNames;
			}
			set
			{
				this.includeSheetNames = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00006999 File Offset: 0x00004B99
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x000069A1 File Offset: 0x00004BA1
		public bool FormulasNotResults
		{
			get
			{
				return this.formulasNotResults;
			}
			set
			{
				this.formulasNotResults = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000069AA File Offset: 0x00004BAA
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x000069B2 File Offset: 0x00004BB2
		public bool IncludeCellComments
		{
			get
			{
				return this.includeCellComments;
			}
			set
			{
				this.includeCellComments = value;
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000069BB File Offset: 0x00004BBB
		public void SetIncludeSheetNames(bool includeSheetNames)
		{
			this.includeSheetNames = includeSheetNames;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000069C4 File Offset: 0x00004BC4
		public void SetFormulasNotResults(bool formulasNotResults)
		{
			this.formulasNotResults = formulasNotResults;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000069CD File Offset: 0x00004BCD
		public void SetIncludeCellComments(bool includeCellComments)
		{
			this.includeCellComments = includeCellComments;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000069D6 File Offset: 0x00004BD6
		public void SetIncludeHeadersFooters(bool includeHeadersFooters)
		{
			this.includeHeadersFooters = includeHeadersFooters;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000069DF File Offset: 0x00004BDF
		public void SetLocale(CultureInfo locale)
		{
			this.locale = locale;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000069E8 File Offset: 0x00004BE8
		public override string Text
		{
			get
			{
				DataFormatter formatter;
				if (this.locale == null)
				{
					formatter = new DataFormatter();
				}
				else
				{
					formatter = new DataFormatter(this.locale);
				}
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this.workbook.NumberOfSheets; i++)
				{
					XSSFSheet xssfsheet = (XSSFSheet)this.workbook.GetSheetAt(i);
					if (this.includeSheetNames)
					{
						stringBuilder.Append(this.workbook.GetSheetName(i) + "\n");
					}
					if (this.includeHeadersFooters)
					{
						stringBuilder.Append(this.ExtractHeaderFooter(xssfsheet.FirstHeader));
						stringBuilder.Append(this.ExtractHeaderFooter(xssfsheet.OddHeader));
						stringBuilder.Append(this.ExtractHeaderFooter(xssfsheet.EvenHeader));
					}
					foreach (object obj in xssfsheet)
					{
						IRow row = (IRow)obj;
						IEnumerator enumerator2 = row.GetEnumerator();
						bool flag = true;
						while (enumerator2.MoveNext())
						{
							if (!flag)
							{
								stringBuilder.Append("\t");
							}
							else
							{
								flag = false;
							}
							ICell cell = (ICell)enumerator2.Current;
							if (cell.CellType == CellType.FORMULA)
							{
								if (this.formulasNotResults)
								{
									stringBuilder.Append(cell.CellFormula);
								}
								else if (cell.CachedFormulaResultType == CellType.STRING)
								{
									this.HandleStringCell(stringBuilder, cell);
								}
								else
								{
									this.HandleNonStringCell(stringBuilder, cell, formatter);
								}
							}
							else if (cell.CellType == CellType.STRING)
							{
								this.HandleStringCell(stringBuilder, cell);
							}
							else
							{
								this.HandleNonStringCell(stringBuilder, cell, formatter);
							}
							IComment cellComment = cell.CellComment;
							if (this.includeCellComments && cellComment != null)
							{
								string value = cellComment.String.String.Replace('\n', ' ');
								stringBuilder.Append(" Comment by ").Append(cellComment.Author).Append(": ").Append(value);
							}
						}
						stringBuilder.Append("\n");
					}
					if (this.includeHeadersFooters)
					{
						stringBuilder.Append(this.ExtractHeaderFooter(xssfsheet.FirstFooter));
						stringBuilder.Append(this.ExtractHeaderFooter(xssfsheet.OddFooter));
						stringBuilder.Append(this.ExtractHeaderFooter(xssfsheet.EvenFooter));
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00006C54 File Offset: 0x00004E54
		private void HandleStringCell(StringBuilder text, ICell cell)
		{
			text.Append(cell.RichStringCellValue.String);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006C68 File Offset: 0x00004E68
		private void HandleNonStringCell(StringBuilder text, ICell cell, DataFormatter formatter)
		{
			CellType cellType = cell.CellType;
			if (cellType == CellType.FORMULA)
			{
				cellType = cell.CachedFormulaResultType;
			}
			if (cellType == CellType.NUMERIC)
			{
				ICellStyle cellStyle = cell.CellStyle;
				if (cellStyle.GetDataFormatString() != null)
				{
					text.Append(formatter.FormatRawCellContents(cell.NumericCellValue, (int)cellStyle.DataFormat, cellStyle.GetDataFormatString()));
					return;
				}
			}
			XSSFCell xssfcell = (XSSFCell)cell;
			text.Append(xssfcell.GetRawValue());
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006CCD File Offset: 0x00004ECD
		private string ExtractHeaderFooter(IHeaderFooter hf)
		{
			return ExcelExtractor.ExtractHeaderFooter(hf);
		}

		// Token: 0x0400006D RID: 109
		public static XSSFRelation[] SUPPORTED_TYPES = new XSSFRelation[]
		{
			XSSFRelation.WORKBOOK,
			XSSFRelation.MACRO_TEMPLATE_WORKBOOK,
			XSSFRelation.MACRO_ADDIN_WORKBOOK,
			XSSFRelation.TEMPLATE_WORKBOOK,
			XSSFRelation.MACROS_WORKBOOK
		};

		// Token: 0x0400006E RID: 110
		private XSSFWorkbook workbook;

		// Token: 0x0400006F RID: 111
		private bool includeSheetNames = true;

		// Token: 0x04000070 RID: 112
		private bool formulasNotResults;

		// Token: 0x04000071 RID: 113
		private bool includeCellComments;

		// Token: 0x04000072 RID: 114
		private bool includeHeadersFooters = true;

		// Token: 0x04000073 RID: 115
		private CultureInfo locale;
	}
}
