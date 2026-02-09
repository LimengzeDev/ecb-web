using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020002E4 RID: 740
	public interface IEvaluationListener
	{
		// Token: 0x06001AC8 RID: 6856
		void OnCacheHit(int sheetIndex, int rowIndex, int columnIndex, ValueEval result);

		// Token: 0x06001AC9 RID: 6857
		void OnReadPlainValue(int sheetIndex, int rowIndex, int columnIndex, ICacheEntry entry);

		// Token: 0x06001ACA RID: 6858
		void OnStartEvaluate(EvaluationCell cell, ICacheEntry entry);

		// Token: 0x06001ACB RID: 6859
		void OnEndEvaluate(ICacheEntry entry, ValueEval result);

		// Token: 0x06001ACC RID: 6860
		void OnClearWholeCache();

		// Token: 0x06001ACD RID: 6861
		void OnClearCachedValue(ICacheEntry entry);

		// Token: 0x06001ACE RID: 6862
		void SortDependentCachedValues(ICacheEntry[] formulaCells);

		// Token: 0x06001ACF RID: 6863
		void OnClearDependentCachedValue(ICacheEntry formulaCell, int depth);
	}
}
