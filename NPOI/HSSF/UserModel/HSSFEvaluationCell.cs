using System;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200035A RID: 858
	public class HSSFEvaluationCell : IEvaluationCell
	{
		// Token: 0x06002177 RID: 8567 RVA: 0x00071182 File Offset: 0x0006F382
		public HSSFEvaluationCell(ICell cell, IEvaluationSheet evalSheet)
		{
			this._cell = cell;
			this._evalSheet = evalSheet;
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x00071198 File Offset: 0x0006F398
		public HSSFEvaluationCell(ICell cell)
		{
			this._cell = cell;
			this._evalSheet = new HSSFEvaluationSheet((HSSFSheet)cell.Sheet);
		}

		// Token: 0x06002179 RID: 8569 RVA: 0x000711BD File Offset: 0x0006F3BD
		public override int GetHashCode()
		{
			return this._cell.GetHashCode();
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x000711CC File Offset: 0x0006F3CC
		public override bool Equals(object obj)
		{
			ICell cell = ((HSSFEvaluationCell)obj)._cell;
			return this._cell.RowIndex == cell.RowIndex && this._cell.ColumnIndex == cell.ColumnIndex && this._cell.CellFormula == cell.CellFormula && this._cell.Sheet == cell.Sheet;
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x0600217B RID: 8571 RVA: 0x00071238 File Offset: 0x0006F438
		public ICell HSSFCell
		{
			get
			{
				return this._cell;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x0600217C RID: 8572 RVA: 0x00071240 File Offset: 0x0006F440
		public bool BooleanCellValue
		{
			get
			{
				return this._cell.BooleanCellValue;
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x0600217D RID: 8573 RVA: 0x0007124D File Offset: 0x0006F44D
		public CellType CellType
		{
			get
			{
				return this._cell.CellType;
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x0600217E RID: 8574 RVA: 0x0007125A File Offset: 0x0006F45A
		public int ColumnIndex
		{
			get
			{
				return this._cell.ColumnIndex;
			}
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x0600217F RID: 8575 RVA: 0x00071267 File Offset: 0x0006F467
		public int ErrorCellValue
		{
			get
			{
				return (int)this._cell.ErrorCellValue;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x00071274 File Offset: 0x0006F474
		public double NumericCellValue
		{
			get
			{
				return this._cell.NumericCellValue;
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06002181 RID: 8577 RVA: 0x00071281 File Offset: 0x0006F481
		public int RowIndex
		{
			get
			{
				return this._cell.RowIndex;
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06002182 RID: 8578 RVA: 0x0007128E File Offset: 0x0006F48E
		public IEvaluationSheet Sheet
		{
			get
			{
				return this._evalSheet;
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x00071296 File Offset: 0x0006F496
		public string StringCellValue
		{
			get
			{
				return this._cell.RichStringCellValue.String;
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x000712A8 File Offset: 0x0006F4A8
		public object IdentityKey
		{
			get
			{
				return this._cell;
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x000712B0 File Offset: 0x0006F4B0
		public CellType CachedFormulaResultType
		{
			get
			{
				return this._cell.CachedFormulaResultType;
			}
		}

		// Token: 0x0400119E RID: 4510
		private IEvaluationSheet _evalSheet;

		// Token: 0x0400119F RID: 4511
		private ICell _cell;
	}
}
