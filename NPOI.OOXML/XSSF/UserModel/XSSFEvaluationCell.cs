using System;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200005A RID: 90
	public class XSSFEvaluationCell : IEvaluationCell
	{
		// Token: 0x060005C4 RID: 1476 RVA: 0x0001707E File Offset: 0x0001527E
		public XSSFEvaluationCell(ICell cell, XSSFEvaluationSheet EvaluationSheet)
		{
			this._cell = (XSSFCell)cell;
			this._evalSheet = EvaluationSheet;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00017099 File Offset: 0x00015299
		public XSSFEvaluationCell(ICell cell) : this(cell, new XSSFEvaluationSheet(cell.Sheet))
		{
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x000170AD File Offset: 0x000152AD
		public object IdentityKey
		{
			get
			{
				return this._cell;
			}
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x000170B5 File Offset: 0x000152B5
		public XSSFCell GetXSSFCell()
		{
			return this._cell;
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x000170BD File Offset: 0x000152BD
		public bool BooleanCellValue
		{
			get
			{
				return this._cell.BooleanCellValue;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x000170CA File Offset: 0x000152CA
		public CellType CellType
		{
			get
			{
				return this._cell.CellType;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x000170D7 File Offset: 0x000152D7
		public int ColumnIndex
		{
			get
			{
				return this._cell.ColumnIndex;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x000170E4 File Offset: 0x000152E4
		public int ErrorCellValue
		{
			get
			{
				return (int)this._cell.ErrorCellValue;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x000170F1 File Offset: 0x000152F1
		public double NumericCellValue
		{
			get
			{
				return this._cell.NumericCellValue;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x000170FE File Offset: 0x000152FE
		public int RowIndex
		{
			get
			{
				return this._cell.RowIndex;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001710B File Offset: 0x0001530B
		public IEvaluationSheet Sheet
		{
			get
			{
				return this._evalSheet;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00017113 File Offset: 0x00015313
		public string StringCellValue
		{
			get
			{
				return this._cell.RichStringCellValue.String;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00017125 File Offset: 0x00015325
		public CellType CachedFormulaResultType
		{
			get
			{
				return this._cell.CachedFormulaResultType;
			}
		}

		// Token: 0x04000152 RID: 338
		private IEvaluationSheet _evalSheet;

		// Token: 0x04000153 RID: 339
		private XSSFCell _cell;
	}
}
