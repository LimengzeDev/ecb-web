using System;
using System.Collections;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020003CC RID: 972
	internal class CellEvaluationFrame
	{
		// Token: 0x060026BA RID: 9914 RVA: 0x0007C2DE File Offset: 0x0007A4DE
		public CellEvaluationFrame(FormulaCellCacheEntry cce)
		{
			this._cce = cce;
			this._sensitiveInputCells = new ArrayList();
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x0007C2F8 File Offset: 0x0007A4F8
		public CellCacheEntry GetCCE()
		{
			return this._cce;
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x0007C300 File Offset: 0x0007A500
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x0007C343 File Offset: 0x0007A543
		public void AddSensitiveInputCell(CellCacheEntry inputCell)
		{
			this._sensitiveInputCells.Add(inputCell);
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x0007C354 File Offset: 0x0007A554
		private CellCacheEntry[] GetSensitiveInputCells()
		{
			int count = this._sensitiveInputCells.Count;
			if (count < 1)
			{
				return CellCacheEntry.EMPTY_ARRAY;
			}
			CellCacheEntry[] array = new CellCacheEntry[count];
			return (CellCacheEntry[])this._sensitiveInputCells.ToArray(typeof(CellCacheEntry));
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x0007C39A File Offset: 0x0007A59A
		public void AddUsedBlankCell(int bookIndex, int sheetIndex, int rowIndex, int columnIndex)
		{
			if (this._usedBlankCellGroup == null)
			{
				this._usedBlankCellGroup = new FormulaUsedBlankCellSet();
			}
			this._usedBlankCellGroup.AddCell(bookIndex, sheetIndex, rowIndex, columnIndex);
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x0007C3BF File Offset: 0x0007A5BF
		public void UpdateFormulaResult(ValueEval result)
		{
			this._cce.UpdateFormulaResult(result, this.GetSensitiveInputCells(), this._usedBlankCellGroup);
		}

		// Token: 0x040012BB RID: 4795
		private FormulaCellCacheEntry _cce;

		// Token: 0x040012BC RID: 4796
		private ArrayList _sensitiveInputCells;

		// Token: 0x040012BD RID: 4797
		private FormulaUsedBlankCellSet _usedBlankCellGroup;
	}
}
