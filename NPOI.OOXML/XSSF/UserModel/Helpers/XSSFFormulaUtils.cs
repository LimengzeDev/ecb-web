using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.Formula;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel.Helpers
{
	// Token: 0x02000036 RID: 54
	public class XSSFFormulaUtils
	{
		// Token: 0x06000279 RID: 633 RVA: 0x0000BD56 File Offset: 0x00009F56
		public XSSFFormulaUtils(XSSFWorkbook wb)
		{
			this._wb = wb;
			this._fpwb = XSSFEvaluationWorkbook.Create(this._wb);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000BD78 File Offset: 0x00009F78
		public void UpdateSheetName(int sheetIndex, string oldName, string newName)
		{
			for (int i = 0; i < this._wb.NumberOfNames; i++)
			{
				IName nameAt = this._wb.GetNameAt(i);
				if (nameAt.SheetIndex == -1 || nameAt.SheetIndex == sheetIndex)
				{
					this.UpdateName(nameAt, oldName, newName);
				}
			}
			foreach (object obj in this._wb)
			{
				ISheet sheet = (ISheet)obj;
				foreach (object obj2 in sheet)
				{
					IRow row = (IRow)obj2;
					foreach (ICell cell in row)
					{
						if (cell.CellType == CellType.FORMULA)
						{
							this.UpdateFormula((XSSFCell)cell, oldName, newName);
						}
					}
				}
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000BEA8 File Offset: 0x0000A0A8
		private void UpdateFormula(XSSFCell cell, string oldName, string newName)
		{
			CT_CellFormula f = cell.GetCTCell().f;
			if (f != null)
			{
				string value = f.Value;
				if (value != null && value.Length > 0)
				{
					int sheetIndex = this._wb.GetSheetIndex(cell.Sheet);
					Ptg[] array = FormulaParser.Parse(value, this._fpwb, FormulaType.CELL, sheetIndex);
					foreach (Ptg ptg in array)
					{
						this.UpdatePtg(ptg, oldName, newName);
					}
					string value2 = FormulaRenderer.ToFormulaString(this._fpwb, array);
					if (!value.Equals(value2))
					{
						f.Value = value2;
					}
				}
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000BF40 File Offset: 0x0000A140
		private void UpdateName(IName name, string oldName, string newName)
		{
			string refersToFormula = name.RefersToFormula;
			if (refersToFormula != null)
			{
				int sheetIndex = name.SheetIndex;
				Ptg[] array = FormulaParser.Parse(refersToFormula, this._fpwb, FormulaType.NAMEDRANGE, sheetIndex);
				foreach (Ptg ptg in array)
				{
					this.UpdatePtg(ptg, oldName, newName);
				}
				string text = FormulaRenderer.ToFormulaString(this._fpwb, array);
				if (!refersToFormula.Equals(text))
				{
					name.RefersToFormula = text;
				}
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000BFB4 File Offset: 0x0000A1B4
		private void UpdatePtg(Ptg ptg, string oldName, string newName)
		{
			if (ptg is Pxg)
			{
				Pxg pxg = (Pxg)ptg;
				if (pxg.ExternalWorkbookNumber < 1)
				{
					if (pxg.SheetName != null && pxg.SheetName.Equals(oldName))
					{
						pxg.SheetName = newName;
					}
					if (pxg is Pxg3D)
					{
						Pxg3D pxg3D = (Pxg3D)pxg;
						if (pxg3D.LastSheetName != null && pxg3D.LastSheetName.Equals(oldName))
						{
							pxg3D.LastSheetName = newName;
						}
					}
				}
			}
		}

		// Token: 0x040000C1 RID: 193
		private XSSFWorkbook _wb;

		// Token: 0x040000C2 RID: 194
		private XSSFEvaluationWorkbook _fpwb;
	}
}
