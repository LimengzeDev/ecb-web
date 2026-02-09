using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.HSSF.UserModel;
using NPOI.POIFS.FileSystem;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Extractor
{
	// Token: 0x020002D7 RID: 727
	public class ExcelExtractor : POIOLE2TextExtractor
	{
		// Token: 0x06001A8C RID: 6796 RVA: 0x0004A614 File Offset: 0x00048814
		public ExcelExtractor(HSSFWorkbook wb) : base(wb)
		{
			this.wb = wb;
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x0004A62B File Offset: 0x0004882B
		public ExcelExtractor(POIFSFileSystem fs) : this(new HSSFWorkbook(fs))
		{
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001A8E RID: 6798 RVA: 0x0004A639 File Offset: 0x00048839
		// (set) Token: 0x06001A8F RID: 6799 RVA: 0x0004A641 File Offset: 0x00048841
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

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001A90 RID: 6800 RVA: 0x0004A64A File Offset: 0x0004884A
		// (set) Token: 0x06001A91 RID: 6801 RVA: 0x0004A652 File Offset: 0x00048852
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

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001A92 RID: 6802 RVA: 0x0004A65B File Offset: 0x0004885B
		// (set) Token: 0x06001A93 RID: 6803 RVA: 0x0004A663 File Offset: 0x00048863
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

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001A94 RID: 6804 RVA: 0x0004A66C File Offset: 0x0004886C
		// (set) Token: 0x06001A95 RID: 6805 RVA: 0x0004A674 File Offset: 0x00048874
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

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001A96 RID: 6806 RVA: 0x0004A680 File Offset: 0x00048880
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
						if (hssfsheet.Header != null)
						{
							stringBuilder.Append(this.ExtractHeaderFooter(hssfsheet.Header));
						}
						int firstRowNum = hssfsheet.FirstRowNum;
						int lastRowNum = hssfsheet.LastRowNum;
						for (int j = firstRowNum; j <= lastRowNum; j++)
						{
							Row row = hssfsheet.GetRow(j);
							if (row != null)
							{
								int num = row.FirstCellNum;
								int lastCellNum = row.LastCellNum;
								if (this.includeBlankCells)
								{
									num = 0;
								}
								for (int k = num; k < lastCellNum; k++)
								{
									Cell cell = row.GetCell(k);
									bool flag = true;
									if (cell != null)
									{
										switch (cell.CellType)
										{
										case CellType.NUMERIC:
											stringBuilder.Append(cell.NumericCellValue);
											break;
										case CellType.STRING:
											stringBuilder.Append(cell.RichStringCellValue.String);
											break;
										case CellType.FORMULA:
											if (this.formulasNotResults)
											{
												stringBuilder.Append(cell.CellFormula);
											}
											else
											{
												switch (cell.CachedFormulaResultType)
												{
												case CellType.NUMERIC:
													stringBuilder.Append(cell.NumericCellValue);
													break;
												case CellType.STRING:
												{
													RichTextString richStringCellValue = cell.RichStringCellValue;
													if (richStringCellValue != null && richStringCellValue.Length > 0)
													{
														stringBuilder.Append(richStringCellValue.ToString());
													}
													break;
												}
												case CellType.BOOLEAN:
													stringBuilder.Append(cell.BooleanCellValue);
													break;
												case CellType.ERROR:
													stringBuilder.Append(ErrorEval.GetText((int)cell.ErrorCellValue));
													break;
												}
											}
											break;
										case CellType.BLANK:
											goto IL_20F;
										case CellType.BOOLEAN:
											stringBuilder.Append(cell.BooleanCellValue);
											break;
										case CellType.ERROR:
											stringBuilder.Append(ErrorEval.GetText((int)cell.ErrorCellValue));
											break;
										default:
											goto IL_20F;
										}
										Comment cellComment = cell.CellComment;
										if (this.includeCellComments && cellComment != null)
										{
											string str = cellComment.String.String.Replace('\n', ' ');
											stringBuilder.Append(" Comment by " + cellComment.Author + ": " + str);
											goto IL_27B;
										}
										goto IL_27B;
										IL_20F:
										throw new Exception("Unexpected cell type (" + cell.CellType + ")");
									}
									flag = this.includeBlankCells;
									IL_27B:
									if (flag && k < lastCellNum - 1)
									{
										stringBuilder.Append("\t");
									}
								}
								stringBuilder.Append("\n");
							}
						}
						if (hssfsheet.Footer != null)
						{
							stringBuilder.Append(this.ExtractHeaderFooter(hssfsheet.Footer));
						}
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x0004A980 File Offset: 0x00048B80
		private string ExtractHeaderFooter(NPOI.SS.UserModel.HeaderFooter hf)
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

		// Token: 0x04000C90 RID: 3216
		private HSSFWorkbook wb;

		// Token: 0x04000C91 RID: 3217
		private bool includeSheetNames = true;

		// Token: 0x04000C92 RID: 3218
		private bool formulasNotResults;

		// Token: 0x04000C93 RID: 3219
		private bool includeCellComments;

		// Token: 0x04000C94 RID: 3220
		private bool includeBlankCells;
	}
}
