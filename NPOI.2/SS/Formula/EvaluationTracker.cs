using System;
using System.Collections;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020000B5 RID: 181
	public class EvaluationTracker
	{
		// Token: 0x060005B4 RID: 1460 RVA: 0x0000D6A7 File Offset: 0x0000B8A7
		public EvaluationTracker(EvaluationCache cache)
		{
			this._cache = cache;
			this._evaluationFrames = new ArrayList();
			this._currentlyEvaluatingCells = new ArrayList();
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0000D6CC File Offset: 0x0000B8CC
		public bool StartEvaluate(FormulaCellCacheEntry cce)
		{
			if (cce == null)
			{
				throw new ArgumentException("cellLoc must not be null");
			}
			if (this._currentlyEvaluatingCells.Contains(cce))
			{
				return false;
			}
			this._currentlyEvaluatingCells.Add(cce);
			this._evaluationFrames.Add(new CellEvaluationFrame(cce));
			return true;
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0000D70C File Offset: 0x0000B90C
		public void UpdateCacheResult(ValueEval result)
		{
			int count = this._evaluationFrames.Count;
			if (count < 1)
			{
				throw new InvalidOperationException("Call To endEvaluate without matching call To startEvaluate");
			}
			CellEvaluationFrame cellEvaluationFrame = (CellEvaluationFrame)this._evaluationFrames[count - 1];
			cellEvaluationFrame.UpdateFormulaResult(result);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0000D750 File Offset: 0x0000B950
		public void EndEvaluate(CellCacheEntry cce)
		{
			int num = this._evaluationFrames.Count;
			if (num < 1)
			{
				throw new InvalidOperationException("Call To endEvaluate without matching call To startEvaluate");
			}
			num--;
			CellEvaluationFrame cellEvaluationFrame = (CellEvaluationFrame)this._evaluationFrames[num];
			if (cce != cellEvaluationFrame.GetCCE())
			{
				throw new InvalidOperationException("Wrong cell specified. ");
			}
			this._evaluationFrames.RemoveAt(num);
			this._currentlyEvaluatingCells.Remove(cce);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0000D7BC File Offset: 0x0000B9BC
		public void AcceptFormulaDependency(CellCacheEntry cce)
		{
			int num = this._evaluationFrames.Count - 1;
			if (num < 0)
			{
				return;
			}
			CellEvaluationFrame cellEvaluationFrame = (CellEvaluationFrame)this._evaluationFrames[num];
			cellEvaluationFrame.AddSensitiveInputCell(cce);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
		public void AcceptPlainValueDependency(int bookIndex, int sheetIndex, int rowIndex, int columnIndex, ValueEval value)
		{
			int num = this._evaluationFrames.Count - 1;
			if (num < 0)
			{
				return;
			}
			CellEvaluationFrame cellEvaluationFrame = (CellEvaluationFrame)this._evaluationFrames[num];
			if (value == BlankEval.instance)
			{
				cellEvaluationFrame.AddUsedBlankCell(bookIndex, sheetIndex, rowIndex, columnIndex);
				return;
			}
			PlainValueCellCacheEntry plainValueEntry = this._cache.GetPlainValueEntry(bookIndex, sheetIndex, rowIndex, columnIndex, value);
			cellEvaluationFrame.AddSensitiveInputCell(plainValueEntry);
		}

		// Token: 0x0400029D RID: 669
		private IList _evaluationFrames;

		// Token: 0x0400029E RID: 670
		private IList _currentlyEvaluatingCells;

		// Token: 0x0400029F RID: 671
		private EvaluationCache _cache;
	}
}
