using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using NPOI.SS.UserModel;

namespace NPOI.SS.Util
{
	// Token: 0x0200056E RID: 1390
	public class SheetUtil
	{
		// Token: 0x06002E81 RID: 11905 RVA: 0x000945E4 File Offset: 0x000927E4
		public static IRow CopyRow(ISheet sourceSheet, int sourceRowIndex, ISheet targetSheet, int targetRowIndex)
		{
			IRow row = targetSheet.GetRow(targetRowIndex);
			IRow row2 = sourceSheet.GetRow(sourceRowIndex);
			if (row != null)
			{
				targetSheet.RemoveRow(row);
			}
			row = targetSheet.CreateRow(targetRowIndex);
			if (row2 == null)
			{
				throw new ArgumentNullException("source row doesn't exist");
			}
			for (int i = (int)row2.FirstCellNum; i < (int)row2.LastCellNum; i++)
			{
				ICell cell = row2.GetCell(i);
				if (cell != null)
				{
					ICell cell2 = row.CreateCell(i);
					if (cell.CellStyle != null)
					{
						cell2.CellStyle = cell.CellStyle;
					}
					if (cell.CellComment != null)
					{
						cell2.CellComment = cell.CellComment;
					}
					if (cell.Hyperlink != null)
					{
						cell2.Hyperlink = cell.Hyperlink;
					}
					cell2.SetCellType(cell.CellType);
					switch (cell.CellType)
					{
					case CellType.Numeric:
						cell2.SetCellValue(cell.NumericCellValue);
						break;
					case CellType.String:
						cell2.SetCellValue(cell.RichStringCellValue);
						break;
					case CellType.Formula:
						cell2.SetCellFormula(cell.CellFormula);
						break;
					case CellType.Blank:
						cell2.SetCellValue(cell.StringCellValue);
						break;
					case CellType.Boolean:
						cell2.SetCellValue(cell.BooleanCellValue);
						break;
					case CellType.Error:
						cell2.SetCellErrorValue(cell.ErrorCellValue);
						break;
					}
				}
			}
			for (int j = 0; j < sourceSheet.NumMergedRegions; j++)
			{
				CellRangeAddress mergedRegion = sourceSheet.GetMergedRegion(j);
				if (mergedRegion.FirstRow == row2.RowNum)
				{
					CellRangeAddress region = new CellRangeAddress(row.RowNum, row.RowNum + (mergedRegion.LastRow - mergedRegion.FirstRow), mergedRegion.FirstColumn, mergedRegion.LastColumn);
					targetSheet.AddMergedRegion(region);
				}
			}
			return row;
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x0009478C File Offset: 0x0009298C
		public static IRow CopyRow(ISheet sheet, int sourceRowIndex, int targetRowIndex)
		{
			if (sourceRowIndex == targetRowIndex)
			{
				throw new ArgumentException("sourceIndex and targetIndex cannot be same");
			}
			IRow row = sheet.GetRow(targetRowIndex);
			IRow row2 = sheet.GetRow(sourceRowIndex);
			if (row != null)
			{
				sheet.ShiftRows(targetRowIndex, sheet.LastRowNum, 1);
			}
			else
			{
				row = sheet.CreateRow(targetRowIndex);
			}
			for (int i = (int)row2.FirstCellNum; i < (int)row2.LastCellNum; i++)
			{
				ICell cell = row2.GetCell(i);
				if (cell != null)
				{
					ICell cell2 = row.CreateCell(i);
					if (cell.CellStyle != null)
					{
						cell2.CellStyle = cell.CellStyle;
					}
					if (cell.CellComment != null)
					{
						cell2.CellComment = cell.CellComment;
					}
					if (cell.Hyperlink != null)
					{
						cell2.Hyperlink = cell.Hyperlink;
					}
					cell2.SetCellType(cell.CellType);
					switch (cell.CellType)
					{
					case CellType.Numeric:
						cell2.SetCellValue(cell.NumericCellValue);
						break;
					case CellType.String:
						cell2.SetCellValue(cell.RichStringCellValue);
						break;
					case CellType.Formula:
						cell2.SetCellFormula(cell.CellFormula);
						break;
					case CellType.Blank:
						cell2.SetCellValue(cell.StringCellValue);
						break;
					case CellType.Boolean:
						cell2.SetCellValue(cell.BooleanCellValue);
						break;
					case CellType.Error:
						cell2.SetCellErrorValue(cell.ErrorCellValue);
						break;
					}
				}
			}
			for (int j = 0; j < sheet.NumMergedRegions; j++)
			{
				CellRangeAddress mergedRegion = sheet.GetMergedRegion(j);
				if (mergedRegion.FirstRow == row2.RowNum)
				{
					CellRangeAddress region = new CellRangeAddress(row.RowNum, row.RowNum + (mergedRegion.LastRow - mergedRegion.FirstRow), mergedRegion.FirstColumn, mergedRegion.LastColumn);
					sheet.AddMergedRegion(region);
				}
			}
			return row;
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x0009493C File Offset: 0x00092B3C
		public static double GetCellWidth(ICell cell, int defaultCharWidth, DataFormatter formatter, bool useMergedCells)
		{
			ISheet sheet = cell.Sheet;
			IWorkbook workbook = sheet.Workbook;
			IRow row = cell.Row;
			int columnIndex = cell.ColumnIndex;
			int num = 1;
			for (int i = 0; i < sheet.NumMergedRegions; i++)
			{
				CellRangeAddress mergedRegion = sheet.GetMergedRegion(i);
				if (SheetUtil.ContainsCell(mergedRegion, row.RowNum, columnIndex))
				{
					if (!useMergedCells)
					{
						return -1.0;
					}
					cell = row.GetCell(mergedRegion.FirstColumn);
					num = 1 + mergedRegion.LastColumn - mergedRegion.FirstColumn;
				}
			}
			ICellStyle cellStyle = cell.CellStyle;
			CellType cellType = cell.CellType;
			IFont fontAt = workbook.GetFontAt(0);
			Font font = SheetUtil.IFont2Font(fontAt);
			if (cellType == CellType.Formula)
			{
				cellType = cell.CachedFormulaResultType;
			}
			IFont fontAt2 = workbook.GetFontAt(cellStyle.FontIndex);
			double num2 = -1.0;
			using (Bitmap bitmap = new Bitmap(2048, 100))
			{
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					if (cellType == CellType.String)
					{
						IRichTextString richStringCellValue = cell.RichStringCellValue;
						string[] array = richStringCellValue.String.Split("\n".ToCharArray());
						for (int j = 0; j < array.Length; j++)
						{
							string text = array[j] + SheetUtil.defaultChar;
							font = SheetUtil.IFont2Font(fontAt2);
							int numFormattingRuns = richStringCellValue.NumFormattingRuns;
							if (cellStyle.Rotation != 0)
							{
								double num3 = (double)cellStyle.Rotation * 2.0 * 3.141592653589793 / 360.0;
								SizeF sizeF = graphics.MeasureString(text, font);
								double num4 = Math.Abs((double)sizeF.Height * Math.Sin(num3));
								double num5 = Math.Abs((double)sizeF.Width * Math.Cos(num3));
								double num6 = Math.Round(num4 + num5, 0, MidpointRounding.ToEven);
								num2 = Math.Max(num2, num6 / (double)num / (double)defaultCharWidth * 2.0 + (double)cell.CellStyle.Indention);
							}
							else
							{
								double num7 = Math.Round((double)graphics.MeasureString(text, font).Width, 0, MidpointRounding.ToEven);
								num2 = Math.Max(num2, num7 / (double)num / (double)defaultCharWidth * 2.0 + (double)cell.CellStyle.Indention);
							}
						}
					}
					else
					{
						string text2 = null;
						if (cellType == CellType.Numeric)
						{
							try
							{
								text2 = formatter.FormatCellValue(cell, SheetUtil.dummyEvaluator);
								goto IL_281;
							}
							catch (Exception)
							{
								text2 = cell.NumericCellValue.ToString();
								goto IL_281;
							}
						}
						if (cellType == CellType.Boolean)
						{
							text2 = cell.BooleanCellValue.ToString().ToUpper();
						}
						IL_281:
						if (text2 != null)
						{
							string text3 = text2 + SheetUtil.defaultChar;
							font = SheetUtil.IFont2Font(fontAt2);
							if (cellStyle.Rotation != 0)
							{
								double num8 = (double)cellStyle.Rotation * 2.0 * 3.141592653589793 / 360.0;
								SizeF sizeF2 = graphics.MeasureString(text3, font);
								double num9 = (double)sizeF2.Height * Math.Sin(num8);
								double num10 = (double)sizeF2.Width * Math.Cos(num8);
								double num11 = Math.Round(num9 + num10, 0, MidpointRounding.ToEven);
								num2 = Math.Max(num2, num11 / (double)num / (double)defaultCharWidth * 2.0 + (double)cell.CellStyle.Indention);
							}
							else
							{
								double num12 = Math.Round((double)graphics.MeasureString(text3, font).Width, 0, MidpointRounding.ToEven);
								num2 = Math.Max(num2, num12 * 1.0 / (double)num / (double)defaultCharWidth * 2.0 + (double)cell.CellStyle.Indention);
							}
						}
					}
				}
			}
			return num2;
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x00094D48 File Offset: 0x00092F48
		public static double GetColumnWidth(ISheet sheet, int column, bool useMergedCells)
		{
			IWorkbook workbook = sheet.Workbook;
			DataFormatter formatter = new DataFormatter();
			IFont fontAt = workbook.GetFontAt(0);
			Font font = SheetUtil.IFont2Font(fontAt);
			int width = TextRenderer.MeasureText(new string(SheetUtil.defaultChar, 1) ?? "", font).Width;
			double num = -1.0;
			foreach (object obj in sheet)
			{
				IRow row = (IRow)obj;
				ICell cell = row.GetCell(column);
				if (cell != null)
				{
					double cellWidth = SheetUtil.GetCellWidth(cell, width, formatter, useMergedCells);
					num = Math.Max(num, cellWidth);
				}
			}
			return num;
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x00094E14 File Offset: 0x00093014
		public static double GetColumnWidth(ISheet sheet, int column, bool useMergedCells, int firstRow, int lastRow)
		{
			IWorkbook workbook = sheet.Workbook;
			DataFormatter formatter = new DataFormatter();
			IFont fontAt = workbook.GetFontAt(0);
			Font font = SheetUtil.IFont2Font(fontAt);
			int width = TextRenderer.MeasureText(new string(SheetUtil.defaultChar, 1) ?? "", font).Width;
			double num = -1.0;
			for (int i = firstRow; i <= lastRow; i++)
			{
				IRow row = sheet.GetRow(i);
				if (row != null)
				{
					ICell cell = row.GetCell(column);
					if (cell != null)
					{
						double cellWidth = SheetUtil.GetCellWidth(cell, width, formatter, useMergedCells);
						num = Math.Max(num, cellWidth);
					}
				}
			}
			return num;
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x00094EB4 File Offset: 0x000930B4
		internal static Font IFont2Font(IFont font1)
		{
			FontStyle fontStyle = FontStyle.Regular;
			if (font1.Boldweight == 700)
			{
				fontStyle |= FontStyle.Bold;
			}
			if (font1.IsItalic)
			{
				fontStyle |= FontStyle.Italic;
			}
			if (font1.Underline == FontUnderlineType.Single)
			{
				fontStyle |= FontStyle.Underline;
			}
			return new Font(font1.FontName, (float)font1.FontHeightInPoints, fontStyle, GraphicsUnit.Point);
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x00094F03 File Offset: 0x00093103
		public static bool ContainsCell(CellRangeAddress cr, int rowIx, int colIx)
		{
			return cr.FirstRow <= rowIx && cr.LastRow >= rowIx && cr.FirstColumn <= colIx && cr.LastColumn >= colIx;
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x00094F2C File Offset: 0x0009312C
		public static string GetUniqueSheetName(IWorkbook wb, string srcName)
		{
			if (wb.GetSheetIndex(srcName) == -1)
			{
				return srcName;
			}
			int num = 2;
			string text = srcName;
			int num2 = srcName.LastIndexOf('(');
			if (num2 > 0 && srcName.EndsWith(")"))
			{
				string text2 = srcName.Substring(num2 + 1, srcName.Length - num2 - 2);
				try
				{
					num = int.Parse(text2.Trim());
					num++;
					text = srcName.Substring(0, num2).Trim();
				}
				catch (FormatException)
				{
				}
			}
			string text4;
			do
			{
				string text3 = num++.ToString();
				if (text.Length + text3.Length + 2 < 31)
				{
					text4 = text + " (" + text3 + ")";
				}
				else
				{
					text4 = text.Substring(0, 31 - text3.Length - 2) + "(" + text3 + ")";
				}
			}
			while (wb.GetSheetIndex(text4) != -1);
			return text4;
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x00095018 File Offset: 0x00093218
		public static ICell GetCellWithMerges(ISheet sheet, int rowIx, int colIx)
		{
			IRow row = sheet.GetRow(rowIx);
			if (row != null)
			{
				ICell cell = row.GetCell(colIx);
				if (cell != null)
				{
					return cell;
				}
			}
			for (int i = 0; i < sheet.NumMergedRegions; i++)
			{
				CellRangeAddress mergedRegion = sheet.GetMergedRegion(i);
				if (mergedRegion.IsInRange(rowIx, colIx))
				{
					row = sheet.GetRow(mergedRegion.FirstRow);
					if (row != null)
					{
						return row.GetCell(mergedRegion.FirstColumn);
					}
				}
			}
			return null;
		}

		// Token: 0x04001769 RID: 5993
		private static char defaultChar = '0';

		// Token: 0x0400176A RID: 5994
		private static IFormulaEvaluator dummyEvaluator = new SheetUtil.DummyEvaluator();

		// Token: 0x0200056F RID: 1391
		public class DummyEvaluator : IFormulaEvaluator
		{
			// Token: 0x06002E8C RID: 11916 RVA: 0x00095099 File Offset: 0x00093299
			public void ClearAllCachedResultValues()
			{
			}

			// Token: 0x06002E8D RID: 11917 RVA: 0x0009509B File Offset: 0x0009329B
			public void NotifySetFormula(ICell cell)
			{
			}

			// Token: 0x06002E8E RID: 11918 RVA: 0x0009509D File Offset: 0x0009329D
			public void NotifyDeleteCell(ICell cell)
			{
			}

			// Token: 0x06002E8F RID: 11919 RVA: 0x0009509F File Offset: 0x0009329F
			public void NotifyUpdateCell(ICell cell)
			{
			}

			// Token: 0x06002E90 RID: 11920 RVA: 0x000950A1 File Offset: 0x000932A1
			public CellValue Evaluate(ICell cell)
			{
				return null;
			}

			// Token: 0x06002E91 RID: 11921 RVA: 0x000950A4 File Offset: 0x000932A4
			public ICell EvaluateInCell(ICell cell)
			{
				return null;
			}

			// Token: 0x17000CE3 RID: 3299
			// (get) Token: 0x06002E92 RID: 11922 RVA: 0x000950A7 File Offset: 0x000932A7
			// (set) Token: 0x06002E93 RID: 11923 RVA: 0x000950AF File Offset: 0x000932AF
			public bool IgnoreMissingWorkbooks { get; set; }

			// Token: 0x06002E94 RID: 11924 RVA: 0x000950B8 File Offset: 0x000932B8
			public void SetupReferencedWorkbooks(Dictionary<string, IFormulaEvaluator> workbooks)
			{
			}

			// Token: 0x06002E95 RID: 11925 RVA: 0x000950BA File Offset: 0x000932BA
			public void EvaluateAll()
			{
			}

			// Token: 0x06002E96 RID: 11926 RVA: 0x000950BC File Offset: 0x000932BC
			public CellType EvaluateFormulaCell(ICell cell)
			{
				return cell.CachedFormulaResultType;
			}

			// Token: 0x17000CE4 RID: 3300
			// (get) Token: 0x06002E97 RID: 11927 RVA: 0x000950C4 File Offset: 0x000932C4
			// (set) Token: 0x06002E98 RID: 11928 RVA: 0x000950CB File Offset: 0x000932CB
			public bool DebugEvaluationOutputForNextEval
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
		}
	}
}
