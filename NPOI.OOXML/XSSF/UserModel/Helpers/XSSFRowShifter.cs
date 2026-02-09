using System;
using System.Collections.Generic;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util.Collections;

namespace NPOI.XSSF.UserModel.Helpers
{
	// Token: 0x02000037 RID: 55
	public class XSSFRowShifter
	{
		// Token: 0x0600027E RID: 638 RVA: 0x0000C022 File Offset: 0x0000A222
		public XSSFRowShifter(XSSFSheet sh)
		{
			this.sheet = sh;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000C034 File Offset: 0x0000A234
		public List<CellRangeAddress> ShiftMerged(int startRow, int endRow, int n)
		{
			List<CellRangeAddress> list = new List<CellRangeAddress>();
			HashSet<int> hashSet = new HashSet<int>();
			int numMergedRegions = this.sheet.NumMergedRegions;
			for (int i = 0; i < numMergedRegions; i++)
			{
				CellRangeAddress mergedRegion = this.sheet.GetMergedRegion(i);
				bool flag = mergedRegion.FirstRow >= startRow || mergedRegion.LastRow >= startRow;
				bool flag2 = mergedRegion.FirstRow <= endRow || mergedRegion.LastRow <= endRow;
				if (flag && flag2 && !XSSFRowShifter.ContainsCell(mergedRegion, startRow - 1, 0) && !XSSFRowShifter.ContainsCell(mergedRegion, endRow + 1, 0))
				{
					mergedRegion.FirstRow += n;
					mergedRegion.LastRow += n;
					list.Add(mergedRegion);
					hashSet.Add(i);
				}
			}
			if (hashSet.Count > 0)
			{
				this.sheet.RemoveMergedRegions(hashSet);
			}
			foreach (CellRangeAddress region in list)
			{
				this.sheet.AddMergedRegion(region);
			}
			return list;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000C164 File Offset: 0x0000A364
		private static bool ContainsCell(CellRangeAddress cr, int rowIx, int colIx)
		{
			return cr.FirstRow <= rowIx && cr.LastRow >= rowIx && cr.FirstColumn <= colIx && cr.LastColumn >= colIx;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000C190 File Offset: 0x0000A390
		public void UpdateNamedRanges(FormulaShifter shifter)
		{
			IWorkbook workbook = this.sheet.Workbook;
			XSSFEvaluationWorkbook xssfevaluationWorkbook = XSSFEvaluationWorkbook.Create(workbook);
			for (int i = 0; i < workbook.NumberOfNames; i++)
			{
				IName nameAt = workbook.GetNameAt(i);
				string refersToFormula = nameAt.RefersToFormula;
				int sheetIndex = nameAt.SheetIndex;
				Ptg[] array = FormulaParser.Parse(refersToFormula, xssfevaluationWorkbook, FormulaType.NAMEDRANGE, sheetIndex);
				if (shifter.AdjustFormula(array, sheetIndex))
				{
					string refersToFormula2 = FormulaRenderer.ToFormulaString(xssfevaluationWorkbook, array);
					nameAt.RefersToFormula = refersToFormula2;
				}
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000C204 File Offset: 0x0000A404
		public void UpdateFormulas(FormulaShifter shifter)
		{
			this.UpdateSheetFormulas(this.sheet, shifter);
			IWorkbook workbook = this.sheet.Workbook;
			foreach (object obj in workbook)
			{
				XSSFSheet xssfsheet = (XSSFSheet)obj;
				if (this.sheet != xssfsheet)
				{
					this.UpdateSheetFormulas(xssfsheet, shifter);
				}
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000C27C File Offset: 0x0000A47C
		private void UpdateSheetFormulas(XSSFSheet sh, FormulaShifter Shifter)
		{
			foreach (object obj in sh)
			{
				IRow row = (IRow)obj;
				XSSFRow row2 = (XSSFRow)row;
				this.updateRowFormulas(row2, Shifter);
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000C2D8 File Offset: 0x0000A4D8
		private void updateRowFormulas(XSSFRow row, FormulaShifter Shifter)
		{
			foreach (ICell cell in row)
			{
				XSSFCell xssfcell = (XSSFCell)cell;
				CT_Cell ctcell = xssfcell.GetCTCell();
				if (ctcell.IsSetF())
				{
					CT_CellFormula f = ctcell.f;
					string value = f.Value;
					if (value.Length > 0)
					{
						string text = XSSFRowShifter.ShiftFormula(row, value, Shifter);
						if (text != null)
						{
							f.Value = text;
							if (f.t == ST_CellFormulaType.shared)
							{
								int si = (int)f.si;
								CT_CellFormula sharedFormula = ((XSSFSheet)row.Sheet).GetSharedFormula(si);
								sharedFormula.Value = text;
							}
						}
					}
					if (f.isSetRef())
					{
						string @ref = f.@ref;
						string text2 = XSSFRowShifter.ShiftFormula(row, @ref, Shifter);
						if (text2 != null)
						{
							f.@ref = text2;
						}
					}
				}
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000C3C4 File Offset: 0x0000A5C4
		private static string ShiftFormula(XSSFRow row, string formula, FormulaShifter Shifter)
		{
			ISheet sheet = row.Sheet;
			IWorkbook workbook = sheet.Workbook;
			int sheetIndex = workbook.GetSheetIndex(sheet);
			XSSFEvaluationWorkbook xssfevaluationWorkbook = XSSFEvaluationWorkbook.Create(workbook);
			string result;
			try
			{
				Ptg[] array = FormulaParser.Parse(formula, xssfevaluationWorkbook, FormulaType.CELL, sheetIndex);
				string text = null;
				if (Shifter.AdjustFormula(array, sheetIndex))
				{
					text = FormulaRenderer.ToFormulaString(xssfevaluationWorkbook, array);
				}
				result = text;
			}
			catch (FormulaParseException arg)
			{
				Console.WriteLine("Error shifting formula on row {0}, {1}", row.RowNum, arg);
				result = formula;
			}
			return result;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000C448 File Offset: 0x0000A648
		public void UpdateConditionalFormatting(FormulaShifter Shifter)
		{
			IWorkbook workbook = this.sheet.Workbook;
			int sheetIndex = workbook.GetSheetIndex(this.sheet);
			XSSFEvaluationWorkbook xssfevaluationWorkbook = XSSFEvaluationWorkbook.Create(workbook);
			CT_Worksheet ctworksheet = this.sheet.GetCTWorksheet();
			List<CT_ConditionalFormatting> conditionalFormatting = ctworksheet.conditionalFormatting;
			int i = conditionalFormatting.Count - 1;
			while (i >= 0)
			{
				CT_ConditionalFormatting ct_ConditionalFormatting = conditionalFormatting[i];
				List<CellRangeAddress> list = new List<CellRangeAddress>();
				string[] array = ct_ConditionalFormatting.sqref.ToString().Split(new char[]
				{
					' '
				});
				for (int j = 0; j < array.Length; j++)
				{
					list.Add(CellRangeAddress.ValueOf(array[j]));
				}
				bool flag = false;
				List<CellRangeAddress> list2 = new List<CellRangeAddress>();
				for (int k = 0; k < list.Count; k++)
				{
					CellRangeAddress cellRangeAddress = list[k];
					CellRangeAddress cellRangeAddress2 = XSSFRowShifter.ShiftRange(Shifter, cellRangeAddress, sheetIndex);
					if (cellRangeAddress2 == null)
					{
						flag = true;
					}
					else
					{
						list2.Add(cellRangeAddress2);
						if (cellRangeAddress2 != cellRangeAddress)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					goto IL_176;
				}
				if (list2.Count != 0)
				{
					string text = string.Empty;
					foreach (CellRangeAddress cellRangeAddress3 in list2)
					{
						if (text.Length == 0)
						{
							text = cellRangeAddress3.FormatAsString();
						}
						else
						{
							text = text + " " + cellRangeAddress3.FormatAsString();
						}
					}
					ct_ConditionalFormatting.sqref = text;
					goto IL_176;
				}
				conditionalFormatting.RemoveAt(i);
				IL_1FE:
				i--;
				continue;
				IL_176:
				foreach (CT_CfRule ct_CfRule in ct_ConditionalFormatting.cfRule)
				{
					List<string> formula = ct_CfRule.formula;
					for (int l = 0; l < formula.Count; l++)
					{
						string text2 = formula[l];
						Ptg[] array2 = FormulaParser.Parse(text2, xssfevaluationWorkbook, FormulaType.CELL, sheetIndex);
						if (Shifter.AdjustFormula(array2, sheetIndex))
						{
							string value = FormulaRenderer.ToFormulaString(xssfevaluationWorkbook, array2);
							formula[l] = value;
						}
					}
				}
				goto IL_1FE;
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000C680 File Offset: 0x0000A880
		private static CellRangeAddress ShiftRange(FormulaShifter Shifter, CellRangeAddress cra, int currentExternSheetIx)
		{
			AreaPtg areaPtg = new AreaPtg(cra.FirstRow, cra.LastRow, cra.FirstColumn, cra.LastColumn, false, false, false, false);
			Ptg[] array = new Ptg[]
			{
				areaPtg
			};
			if (!Shifter.AdjustFormula(array, currentExternSheetIx))
			{
				return cra;
			}
			Ptg ptg = array[0];
			if (ptg is AreaPtg)
			{
				AreaPtg areaPtg2 = (AreaPtg)ptg;
				return new CellRangeAddress(areaPtg2.FirstRow, areaPtg2.LastRow, areaPtg2.FirstColumn, areaPtg2.LastColumn);
			}
			if (ptg is AreaErrPtg)
			{
				return null;
			}
			throw new InvalidOperationException("Unexpected Shifted ptg class (" + ptg.GetType().Name + ")");
		}

		// Token: 0x040000C3 RID: 195
		private XSSFSheet sheet;
	}
}
