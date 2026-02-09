using System;
using System.Collections;

namespace NPOI.SS.Formula
{
	// Token: 0x020003FF RID: 1023
	public class FormulaCellCache
	{
		// Token: 0x060027A8 RID: 10152 RVA: 0x0007FA83 File Offset: 0x0007DC83
		public FormulaCellCache()
		{
			this._formulaEntriesByCell = new Hashtable();
		}

		// Token: 0x060027A9 RID: 10153 RVA: 0x0007FA98 File Offset: 0x0007DC98
		public CellCacheEntry[] GetCacheEntries()
		{
			FormulaCellCacheEntry[] array = new FormulaCellCacheEntry[this._formulaEntriesByCell.Count];
			this._formulaEntriesByCell.Values.CopyTo(array, 0);
			return array;
		}

		// Token: 0x060027AA RID: 10154 RVA: 0x0007FAC9 File Offset: 0x0007DCC9
		public void Clear()
		{
			this._formulaEntriesByCell.Clear();
		}

		// Token: 0x060027AB RID: 10155 RVA: 0x0007FAD6 File Offset: 0x0007DCD6
		public FormulaCellCacheEntry Get(IEvaluationCell cell)
		{
			return (FormulaCellCacheEntry)this._formulaEntriesByCell[cell.IdentityKey];
		}

		// Token: 0x060027AC RID: 10156 RVA: 0x0007FAEE File Offset: 0x0007DCEE
		public void Put(IEvaluationCell cell, FormulaCellCacheEntry entry)
		{
			this._formulaEntriesByCell[cell.IdentityKey] = entry;
		}

		// Token: 0x060027AD RID: 10157 RVA: 0x0007FB04 File Offset: 0x0007DD04
		public FormulaCellCacheEntry Remove(IEvaluationCell cell)
		{
			FormulaCellCacheEntry result = (FormulaCellCacheEntry)this._formulaEntriesByCell[cell.IdentityKey];
			this._formulaEntriesByCell.Remove(cell);
			return result;
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x0007FB38 File Offset: 0x0007DD38
		public void ApplyOperation(IEntryOperation operation)
		{
			foreach (object obj in this._formulaEntriesByCell.Values)
			{
				operation.ProcessEntry((FormulaCellCacheEntry)obj);
			}
		}

		// Token: 0x04001316 RID: 4886
		private Hashtable _formulaEntriesByCell;
	}
}
