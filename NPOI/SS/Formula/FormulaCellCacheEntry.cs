using System;
using System.Collections;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x02000400 RID: 1024
	public class FormulaCellCacheEntry : CellCacheEntry
	{
		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x060027B0 RID: 10160 RVA: 0x0007FB79 File Offset: 0x0007DD79
		public bool IsInputSensitive
		{
			get
			{
				return (this._sensitiveInputCells != null && this._sensitiveInputCells.Length > 0) || (this._usedBlankCellGroup != null && !this._usedBlankCellGroup.IsEmpty);
			}
		}

		// Token: 0x060027B1 RID: 10161 RVA: 0x0007FBA8 File Offset: 0x0007DDA8
		public void SetSensitiveInputCells(CellCacheEntry[] sensitiveInputCells)
		{
			this.ChangeConsumingCells((sensitiveInputCells == null) ? CellCacheEntry.EMPTY_ARRAY : sensitiveInputCells);
			this._sensitiveInputCells = sensitiveInputCells;
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x0007FBC4 File Offset: 0x0007DDC4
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

		// Token: 0x060027B3 RID: 10163 RVA: 0x0007FC04 File Offset: 0x0007DE04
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

		// Token: 0x060027B4 RID: 10164 RVA: 0x0007FC9C File Offset: 0x0007DE9C
		public void UpdateFormulaResult(ValueEval result, CellCacheEntry[] sensitiveInputCells, FormulaUsedBlankCellSet usedBlankAreas)
		{
			base.UpdateValue(result);
			this.SetSensitiveInputCells(sensitiveInputCells);
			this._usedBlankCellGroup = usedBlankAreas;
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x0007FCB4 File Offset: 0x0007DEB4
		public void NotifyUpdatedBlankCell(BookSheetKey bsk, int rowIndex, int columnIndex, IEvaluationListener evaluationListener)
		{
			if (this._usedBlankCellGroup != null && this._usedBlankCellGroup.ContainsCell(bsk, rowIndex, columnIndex))
			{
				this.ClearFormulaEntry();
				base.RecurseClearCachedFormulaResults(evaluationListener);
			}
		}

		// Token: 0x04001317 RID: 4887
		public new static FormulaCellCacheEntry[] EMPTY_ARRAY = new FormulaCellCacheEntry[0];

		// Token: 0x04001318 RID: 4888
		private CellCacheEntry[] _sensitiveInputCells;

		// Token: 0x04001319 RID: 4889
		private FormulaUsedBlankCellSet _usedBlankCellGroup;
	}
}
