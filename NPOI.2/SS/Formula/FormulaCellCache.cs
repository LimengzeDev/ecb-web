using System;
using System.Collections;

namespace NPOI.SS.Formula
{
	// Token: 0x020001CE RID: 462
	public class FormulaCellCache
	{
		// Token: 0x06001162 RID: 4450 RVA: 0x0002E505 File Offset: 0x0002C705
		public FormulaCellCache()
		{
			this._formulaEntriesByCell = new Hashtable();
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0002E518 File Offset: 0x0002C718
		public CellCacheEntry[] GetCacheEntries()
		{
			FormulaCellCacheEntry[] array = new FormulaCellCacheEntry[this._formulaEntriesByCell.Count];
			this._formulaEntriesByCell.Values.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x0002E549 File Offset: 0x0002C749
		public void Clear()
		{
			this._formulaEntriesByCell.Clear();
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0002E556 File Offset: 0x0002C756
		public FormulaCellCacheEntry Get(EvaluationCell cell)
		{
			return (FormulaCellCacheEntry)this._formulaEntriesByCell[cell];
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0002E569 File Offset: 0x0002C769
		public void Put(EvaluationCell cell, FormulaCellCacheEntry entry)
		{
			this._formulaEntriesByCell[cell] = entry;
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0002E578 File Offset: 0x0002C778
		public FormulaCellCacheEntry Remove(EvaluationCell cell)
		{
			FormulaCellCacheEntry result = (FormulaCellCacheEntry)this._formulaEntriesByCell[cell];
			this._formulaEntriesByCell.Remove(cell);
			return result;
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x0002E5A4 File Offset: 0x0002C7A4
		public void ApplyOperation(IEntryOperation operation)
		{
			foreach (object obj in this._formulaEntriesByCell.Values)
			{
				operation.ProcessEntry((FormulaCellCacheEntry)obj);
			}
		}

		// Token: 0x04000786 RID: 1926
		private Hashtable _formulaEntriesByCell;
	}
}
