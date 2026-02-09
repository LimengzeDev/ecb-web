using System;
using System.Text;
using NPOI.HSSF.UserModel;
using NPOI.POIFS.FileSystem;
using NPOI.SS.Extractor;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Extractor
{
	// Token: 0x0200017D RID: 381
	public class ExcelExtractor : POIOLE2TextExtractor, IExcelExtractor
	{
		// Token: 0x06000B6F RID: 2927 RVA: 0x0002BBC5 File Offset: 0x00029DC5
		public ExcelExtractor(HSSFWorkbook wb) : base(wb)
		{
			this.wb = wb;
			this._formatter = new HSSFDataFormatter();
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0002BBEE File Offset: 0x00029DEE
		public ExcelExtractor(POIFSFileSystem fs) : this(new HSSFWorkbook(fs))
		{
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0002BBFC File Offset: 0x00029DFC
		// (set) Token: 0x06000B72 RID: 2930 RVA: 0x0002BC04 File Offset: 0x00029E04
		public bool IncludeHeaderFooter
		{
			get
			{
				return this.includeHeaderFooter;
			}
			set
			{
				this.includeHeaderFooter = value;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0002BC0D File Offset: 0x00029E0D
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x0002BC15 File Offset: 0x00029E15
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

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0002BC1E File Offset: 0x00029E1E
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x0002BC26 File Offset: 0x00029E26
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

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0002BC2F File Offset: 0x00029E2F
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x0002BC37 File Offset: 0x00029E37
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

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0002BC40 File Offset: 0x00029E40
		// (set) Token: 0x06000B7A RID: 2938 RVA: 0x0002BC48 File Offset: 0x00029E48
		public bool IncludeBlankCells
		{
			get
			{
				return this.includeBlankCells;
			}
			set
			{
				this.includeBlankCells = value;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0002BC54 File Offset: 0x00029E54
		public override string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				this.wb.MissingCellPolicy = MissingCellPolicy.RETURN_BLANK_AS_NULL;
				for (int i = 0; i < this.wb.NumberOfSheets; i++)
				{
					HSSFSheet hssfsheet = (HSSFSheet)this.wb.GetSheetAt(i);
					if (hssfsheet != null)
					{
						if (this.includeSheetNames)
						{
							string sheetName = this.wb.GetSheetName(i);
							if (sheetName != null)
							{
								stringBuilder.Append(sheetName);
								stringBuilder.Append("\n");
							}
						}
						if (hssfsheet.Header != null && this.includeHeaderFooter)
						{
							stringBuilder.Append(ExcelExtractor.ExtractHeaderFooter(hssfsheet.Header));
						}
						int firstRowNum = hssfsheet.FirstRowNum;
						int lastRowNum = hssfsheet.LastRowNum;
						for (int j = firstRowNum; j <= lastRowNum; j++)
						{
							IRow row = hssfsheet.GetRow(j);
							if (row != null)
							{
								int num = (int)row.FirstCellNum;
								int lastCellNum = (int)row.LastCellNum;
								if (this.includeBlankCells)
								{
									num = 0;
								}
								for (int k = num; k < lastCellNum; k++)
								{
									ICell cell = row.GetCell(k);
									bool flag = true;
									if (cell != null)
									{
										switch (cell.CellType)
										{
										case CellType.Numeric:
											stringBuilder.Append(this._formatter.FormatCellValue(cell));
											break;
										case CellType.String:
											stringBuilder.Append(cell.RichStringCellValue.String);
											break;
										case CellType.Formula:
											if (this.formulasNotResults)
											{
												stringBuilder.Append(cell.CellFormula);
											}
											else
											{
												switch (cell.CachedFormulaResultType)
												{
												case CellType.Numeric:
												{
													HSSFCellStyle hssfcellStyle = (HSSFCellStyle)cell.CellStyle;
													if (hssfcellStyle == null)
													{
														stringBuilder.Append(cell.NumericCellValue);
													}
													else
													{
														stringBuilder.Append(this._formatter.FormatRawCellContents(cell.NumericCellValue, (int)hssfcellStyle.DataFormat, hssfcellStyle.GetDataFormatString()));
													}
													break;
												}
												case CellType.String:
												{
													IRichTextString richStringCellValue = cell.RichStringCellValue;
													if (richStringCellValue != null && richStringCellValue.Length > 0)
													{
														stringBuilder.Append(richStringCellValue.ToString());
													}
													break;
												}
												case CellType.Boolean:
													stringBuilder.Append(cell.BooleanCellValue);
													break;
												case CellType.Error:
													stringBuilder.Append(ErrorEval.GetText((int)cell.ErrorCellValue));
													break;
												}
											}
											break;
										case CellType.Blank:
											goto IL_263;
										case CellType.Boolean:
											stringBuilder.Append(cell.BooleanCellValue);
											break;
										case CellType.Error:
											stringBuilder.Append(ErrorEval.GetText((int)cell.ErrorCellValue));
											break;
										default:
											goto IL_263;
										}
										IComment cellComment = cell.CellComment;
										if (this.includeCellComments && cellComment != null)
										{
											string str = cellComment.String.String.Replace('\n', ' ');
											stringBuilder.Append(" Comment by " + cellComment.Author + ": " + str);
											goto IL_2CF;
										}
										goto IL_2CF;
										IL_263:
										throw new Exception("Unexpected cell type (" + cell.CellType + ")");
									}
									flag = this.includeBlankCells;
									IL_2CF:
									if (flag && k < lastCellNum - 1)
									{
										stringBuilder.Append("\t");
									}
								}
								stringBuilder.Append("\n");
							}
						}
						if (hssfsheet.Footer != null && this.includeHeaderFooter)
						{
							stringBuilder.Append(ExcelExtractor.ExtractHeaderFooter(hssfsheet.Footer));
						}
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0002BFB0 File Offset: 0x0002A1B0
		public static string ExtractHeaderFooter(IHeaderFooter hf)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (hf.Left != null)
			{
				stringBuilder.Append(hf.Left);
			}
			if (hf.Center != null)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("\t");
				}
				stringBuilder.Append(hf.Center);
			}
			if (hf.Right != null)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("\t");
				}
				stringBuilder.Append(hf.Right);
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040007AA RID: 1962
		private HSSFWorkbook wb;

		// Token: 0x040007AB RID: 1963
		private HSSFDataFormatter _formatter;

		// Token: 0x040007AC RID: 1964
		private bool includeSheetNames = true;

		// Token: 0x040007AD RID: 1965
		private bool formulasNotResults;

		// Token: 0x040007AE RID: 1966
		private bool includeCellComments;

		// Token: 0x040007AF RID: 1967
		private bool includeBlankCells;

		// Token: 0x040007B0 RID: 1968
		private bool includeHeaderFooter = true;
	}
}
