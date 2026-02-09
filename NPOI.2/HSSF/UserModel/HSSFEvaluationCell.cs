using System;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000011 RID: 17
	public class HSSFEvaluationCell : EvaluationCell
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00002EDD File Offset: 0x000010DD
		public HSSFEvaluationCell(Cell cell, EvaluationSheet evalSheet)
		{
			this._cell = cell;
			this._evalSheet = evalSheet;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002EF3 File Offset: 0x000010F3
		public HSSFEvaluationCell(Cell cell)
		{
			this._cell = cell;
			this._evalSheet = new HSSFEvaluationSheet((HSSFSheet)cell.Sheet);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00002F18 File Offset: 0x00001118
		public override int GetHashCode()
		{
			return this._cell.GetHashCode();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002F28 File Offset: 0x00001128
		public override bool Equals(object obj)
		{
			Cell cell = ((HSSFEvaluationCell)obj)._cell;
			return this._cell.RowIndex == cell.RowIndex && this._cell.ColumnIndex == cell.ColumnIndex && this._cell.CellFormula == cell.CellFormula && this._cell.Sheet == cell.Sheet;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002F94 File Offset: 0x00001194
		public Cell HSSFCell
		{
			get
			{
				return this._cell;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00002F9C File Offset: 0x0000119C
		public bool BooleanCellValue
		{
			get
			{
				return this._cell.BooleanCellValue;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00002FA9 File Offset: 0x000011A9
		public CellType CellType
		{
			get
			{
				return this._cell.CellType;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00002FB6 File Offset: 0x000011B6
		public int ColumnIndex
		{
			get
			{
				return this._cell.ColumnIndex;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00002FC3 File Offset: 0x000011C3
		public int ErrorCellValue
		{
			get
			{
				return (int)this._cell.ErrorCellValue;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00002FD0 File Offset: 0x000011D0
		public double NumericCellValue
		{
			get
			{
				return this._cell.NumericCellValue;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00002FDD File Offset: 0x000011DD
		public int RowIndex
		{
			get
			{
				return this._cell.RowIndex;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00002FEA File Offset: 0x000011EA
		public EvaluationSheet Sheet
		{
			get
			{
				return this._evalSheet;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00002FF2 File Offset: 0x000011F2
		public string StringCellValue
		{
			get
			{
				return this._cell.RichStringCellValue.String;
			}
		}

		// Token: 0x04000081 RID: 129
		private EvaluationSheet _evalSheet;

		// Token: 0x04000082 RID: 130
		private Cell _cell;
	}
}
