using System;
using System.Collections;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020003D2 RID: 978
	public class EvaluationTracker
	{
		// Token: 0x060026D9 RID: 9945 RVA: 0x0007CD01 File Offset: 0x0007AF01
		public EvaluationTracker(EvaluationCache cache)
		{
			this._cache = cache;
			this._evaluationFrames = new ArrayList();
			this._currentlyEvaluatingCells = new ArrayList();
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x0007CD26 File Offset: 0x0007AF26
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

		// Token: 0x060026DB RID: 9947 RVA: 0x0007CD68 File Offset: 0x0007AF68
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

		// Token: 0x060026DC RID: 9948 RVA: 0x0007CDAC File Offset: 0x0007AFAC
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

		// Token: 0x060026DD RID: 9949 RVA: 0x0007CE18 File Offset: 0x0007B018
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

		// Token: 0x060026DE RID: 9950 RVA: 0x0007CE54 File Offset: 0x0007B054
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

		// Token: 0x040012C9 RID: 4809
		private IList _evaluationFrames;

		// Token: 0x040012CA RID: 4810
		private IList _currentlyEvaluatingCells;

		// Token: 0x040012CB RID: 4811
		private EvaluationCache _cache;
	}
}
