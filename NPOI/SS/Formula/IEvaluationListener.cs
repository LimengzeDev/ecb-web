using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020004C6 RID: 1222
	public interface IEvaluationListener
	{
		// Token: 0x06002A8E RID: 10894
		void OnCacheHit(int sheetIndex, int rowIndex, int columnIndex, ValueEval result);

		// Token: 0x06002A8F RID: 10895
		void OnReadPlainValue(int sheetIndex, int rowIndex, int columnIndex, ICacheEntry entry);

		// Token: 0x06002A90 RID: 10896
		void OnStartEvaluate(IEvaluationCell cell, ICacheEntry entry);

		// Token: 0x06002A91 RID: 10897
		void OnEndEvaluate(ICacheEntry entry, ValueEval result);

		// Token: 0x06002A92 RID: 10898
		void OnClearWholeCache();

		// Token: 0x06002A93 RID: 10899
		void OnClearCachedValue(ICacheEntry entry);

		// Token: 0x06002A94 RID: 10900
		void SortDependentCachedValues(ICacheEntry[] formulaCells);

		// Token: 0x06002A95 RID: 10901
		void OnClearDependentCachedValue(ICacheEntry formulaCell, int depth);

		// Token: 0x06002A96 RID: 10902
		void OnChangeFromBlankValue(int sheetIndex, int rowIndex, int columnIndex, IEvaluationCell cell, ICacheEntry entry);
	}
}
