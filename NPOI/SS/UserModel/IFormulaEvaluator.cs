using System;
using System.Collections.Generic;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000367 RID: 871
	public interface IFormulaEvaluator
	{
		// Token: 0x06002222 RID: 8738
		void ClearAllCachedResultValues();

		// Token: 0x06002223 RID: 8739
		void NotifySetFormula(ICell cell);

		// Token: 0x06002224 RID: 8740
		void NotifyDeleteCell(ICell cell);

		// Token: 0x06002225 RID: 8741
		void NotifyUpdateCell(ICell cell);

		// Token: 0x06002226 RID: 8742
		CellValue Evaluate(ICell cell);

		// Token: 0x06002227 RID: 8743
		void EvaluateAll();

		// Token: 0x06002228 RID: 8744
		CellType EvaluateFormulaCell(ICell cell);

		// Token: 0x06002229 RID: 8745
		ICell EvaluateInCell(ICell cell);

		// Token: 0x0600222A RID: 8746
		void SetupReferencedWorkbooks(Dictionary<string, IFormulaEvaluator> workbooks);

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x0600222B RID: 8747
		// (set) Token: 0x0600222C RID: 8748
		bool IgnoreMissingWorkbooks { get; set; }

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x0600222D RID: 8749
		// (set) Token: 0x0600222E RID: 8750
		bool DebugEvaluationOutputForNextEval { get; set; }
	}
}
