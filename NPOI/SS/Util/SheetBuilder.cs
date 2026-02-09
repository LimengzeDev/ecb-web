using System;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.SS.Util
{
	// Token: 0x0200056C RID: 1388
	public class SheetBuilder
	{
		// Token: 0x06002E76 RID: 11894 RVA: 0x00094426 File Offset: 0x00092626
		public SheetBuilder(IWorkbook workbook, object[][] cells)
		{
			this.workbook = workbook;
			this.cells = cells;
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x0009443C File Offset: 0x0009263C
		public bool GetCreateEmptyCells()
		{
			return this.shouldCreateEmptyCells;
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x00094444 File Offset: 0x00092644
		public SheetBuilder SetCreateEmptyCells(bool shouldCreateEmptyCells)
		{
			this.shouldCreateEmptyCells = shouldCreateEmptyCells;
			return this;
		}

		// Token: 0x06002E79 RID: 11897 RVA: 0x0009444E File Offset: 0x0009264E
		public SheetBuilder SetSheetName(string sheetName)
		{
			this.sheetName = sheetName;
			return this;
		}

		// Token: 0x06002E7A RID: 11898 RVA: 0x00094458 File Offset: 0x00092658
		public ISheet Build()
		{
			ISheet sheet = (this.sheetName == null) ? this.workbook.CreateSheet() : this.workbook.CreateSheet(this.sheetName);
			for (int i = 0; i < this.cells.Length; i++)
			{
				object[] array = this.cells[i];
				IRow row = sheet.CreateRow(i);
				for (int j = 0; j < array.Length; j++)
				{
					object obj = array[j];
					if (obj != null || this.shouldCreateEmptyCells)
					{
						ICell cell = row.CreateCell(j);
						this.SetCellValue(cell, obj);
					}
				}
			}
			return sheet;
		}

		// Token: 0x06002E7B RID: 11899 RVA: 0x000944F0 File Offset: 0x000926F0
		private void SetCellValue(ICell cell, object value)
		{
			if (value == null || cell == null)
			{
				return;
			}
			if (Number.IsNumber(value))
			{
				double cellValue;
				double.TryParse(value.ToString(), out cellValue);
				cell.SetCellValue(cellValue);
				return;
			}
			if (value is DateTime)
			{
				cell.SetCellValue((DateTime)value);
				return;
			}
			if (this.IsFormulaDefinition(value))
			{
				cell.CellFormula = this.GetFormula(value);
				return;
			}
			cell.SetCellValue(value.ToString());
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x0009455C File Offset: 0x0009275C
		private bool IsFormulaDefinition(object obj)
		{
			if (obj is string)
			{
				string text = (string)obj;
				return text.Length >= 2 && ((string)obj)[0] == '=';
			}
			return false;
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x00094595 File Offset: 0x00092795
		private string GetFormula(object obj)
		{
			return ((string)obj).Substring(1);
		}

		// Token: 0x04001764 RID: 5988
		private IWorkbook workbook;

		// Token: 0x04001765 RID: 5989
		private object[][] cells;

		// Token: 0x04001766 RID: 5990
		private bool shouldCreateEmptyCells;

		// Token: 0x04001767 RID: 5991
		private string sheetName;
	}
}
