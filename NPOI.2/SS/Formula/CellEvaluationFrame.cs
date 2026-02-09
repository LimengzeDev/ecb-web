using System;
using System.Collections;
using System.Text;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x0200012F RID: 303
	internal class CellEvaluationFrame
	{
		// Token: 0x06000A87 RID: 2695 RVA: 0x000188F5 File Offset: 0x00016AF5
		public CellEvaluationFrame(FormulaCellCacheEntry cce)
		{
			this._cce = cce;
			this._sensitiveInputCells = new ArrayList();
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0001890F File Offset: 0x00016B0F
		public CellCacheEntry GetCCE()
		{
			return this._cce;
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00018918 File Offset: 0x00016B18
		public new string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name).Append(" [");
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0001895B File Offset: 0x00016B5B
		public void AddSensitiveInputCell(CellCacheEntry inputCell)
		{
			this._sensitiveInputCells.Add(inputCell);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0001896C File Offset: 0x00016B6C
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

		// Token: 0x06000A8C RID: 2700 RVA: 0x000189B2 File Offset: 0x00016BB2
		public void AddUsedBlankCell(int bookIndex, int sheetIndex, int rowIndex, int columnIndex)
		{
			if (this._usedBlankCellGroup == null)
			{
				this._usedBlankCellGroup = new FormulaUsedBlankCellSet();
			}
			this._usedBlankCellGroup.AddCell(bookIndex, sheetIndex, rowIndex, columnIndex);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x000189D7 File Offset: 0x00016BD7
		public void UpdateFormulaResult(ValueEval result)
		{
			this._cce.UpdateFormulaResult(result, this.GetSensitiveInputCells(), this._usedBlankCellGroup);
		}

		// Token: 0x0400041A RID: 1050
		private FormulaCellCacheEntry _cce;

		// Token: 0x0400041B RID: 1051
		private ArrayList _sensitiveInputCells;

		// Token: 0x0400041C RID: 1052
		private FormulaUsedBlankCellSet _usedBlankCellGroup;
	}
}
