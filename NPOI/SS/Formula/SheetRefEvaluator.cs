using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula
{
	// Token: 0x02000511 RID: 1297
	public class SheetRefEvaluator
	{
		// Token: 0x06002C99 RID: 11417 RVA: 0x0008E7DF File Offset: 0x0008C9DF
		public SheetRefEvaluator(WorkbookEvaluator bookEvaluator, EvaluationTracker tracker, int sheetIndex)
		{
			if (sheetIndex < 0)
			{
				throw new ArgumentException("Invalid sheetIndex: " + sheetIndex + ".");
			}
			this._bookEvaluator = bookEvaluator;
			this._tracker = tracker;
			this._sheetIndex = sheetIndex;
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x0008E81B File Offset: 0x0008CA1B
		public string SheetName
		{
			get
			{
				return this._bookEvaluator.GetSheetName(this._sheetIndex);
			}
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x0008E82E File Offset: 0x0008CA2E
		public ValueEval GetEvalForCell(int rowIndex, int columnIndex)
		{
			return this._bookEvaluator.EvaluateReference(this.Sheet, this._sheetIndex, rowIndex, columnIndex, this._tracker);
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06002C9C RID: 11420 RVA: 0x0008E84F File Offset: 0x0008CA4F
		private IEvaluationSheet Sheet
		{
			get
			{
				if (this._sheet == null)
				{
					this._sheet = this._bookEvaluator.GetSheet(this._sheetIndex);
				}
				return this._sheet;
			}
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x0008E878 File Offset: 0x0008CA78
		public bool IsSubTotal(int rowIndex, int columnIndex)
		{
			bool result = false;
			IEvaluationCell cell = this.Sheet.GetCell(rowIndex, columnIndex);
			if (cell != null && cell.CellType == CellType.Formula)
			{
				IEvaluationWorkbook workbook = this._bookEvaluator.Workbook;
				foreach (Ptg ptg in workbook.GetFormulaTokens(cell))
				{
					if (ptg is FuncVarPtg)
					{
						FuncVarPtg funcVarPtg = (FuncVarPtg)ptg;
						if ("SUBTOTAL".Equals(funcVarPtg.Name))
						{
							result = true;
							break;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x040014D2 RID: 5330
		private WorkbookEvaluator _bookEvaluator;

		// Token: 0x040014D3 RID: 5331
		private EvaluationTracker _tracker;

		// Token: 0x040014D4 RID: 5332
		private IEvaluationSheet _sheet;

		// Token: 0x040014D5 RID: 5333
		private int _sheetIndex;
	}
}
