using System;
using System.Collections;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020001CC RID: 460
	public class FormulaCellCacheEntry : CellCacheEntry
	{
		// Token: 0x0600115B RID: 4443 RVA: 0x0002E3C6 File Offset: 0x0002C5C6
		public void SetSensitiveInputCells(CellCacheEntry[] sensitiveInputCells)
		{
			this.ChangeConsumingCells((sensitiveInputCells == null) ? CellCacheEntry.EMPTY_ARRAY : sensitiveInputCells);
			this._sensitiveInputCells = sensitiveInputCells;
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x0002E3E0 File Offset: 0x0002C5E0
		public void ClearFormulaEntry()
		{
			CellCacheEntry[] sensitiveInputCells = this._sensitiveInputCells;
			if (sensitiveInputCells != null)
			{
				for (int i = sensitiveInputCells.Length - 1; i >= 0; i--)
				{
					sensitiveInputCells[i].ClearConsumingCell(this);
				}
			}
			this._sensitiveInputCells = null;
			base.ClearValue();
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0002E420 File Offset: 0x0002C620
		private void ChangeConsumingCells(CellCacheEntry[] usedCells)
		{
			CellCacheEntry[] sensitiveInputCells = this._sensitiveInputCells;
			int num = usedCells.Length;
			for (int i = 0; i < num; i++)
			{
				usedCells[i].AddConsumingCell(this);
			}
			if (sensitiveInputCells == null)
			{
				return;
			}
			int num2 = sensitiveInputCells.Length;
			if (num2 < 1)
			{
				return;
			}
			ArrayList arrayList;
			if (num < 1)
			{
				arrayList = new ArrayList();
			}
			else
			{
				arrayList = new ArrayList(num * 3 / 2);
				for (int j = 0; j < num; j++)
				{
					arrayList.Add(usedCells[j]);
				}
			}
			for (int k = 0; k < num2; k++)
			{
				CellCacheEntry cellCacheEntry = sensitiveInputCells[k];
				if (!arrayList.Contains(cellCacheEntry))
				{
					cellCacheEntry.ClearConsumingCell(this);
				}
			}
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0002E4B8 File Offset: 0x0002C6B8
		public void UpdateFormulaResult(ValueEval result, CellCacheEntry[] sensitiveInputCells, FormulaUsedBlankCellSet usedBlankAreas)
		{
			base.UpdateValue(result);
			this.SetSensitiveInputCells(sensitiveInputCells);
			this._usedBlankCellGroup = usedBlankAreas;
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x0002E4D0 File Offset: 0x0002C6D0
		public void NotifyUpdatedBlankCell(BookSheetKey bsk, int rowIndex, int columnIndex, IEvaluationListener evaluationListener)
		{
			if (this._usedBlankCellGroup != null && this._usedBlankCellGroup.ContainsCell(bsk, rowIndex, columnIndex))
			{
				this.ClearFormulaEntry();
				base.RecurseClearCachedFormulaResults(evaluationListener);
			}
		}

		// Token: 0x04000783 RID: 1923
		public new static FormulaCellCacheEntry[] EMPTY_ARRAY = new FormulaCellCacheEntry[0];

		// Token: 0x04000784 RID: 1924
		private CellCacheEntry[] _sensitiveInputCells;

		// Token: 0x04000785 RID: 1925
		private FormulaUsedBlankCellSet _usedBlankCellGroup;
	}
}
