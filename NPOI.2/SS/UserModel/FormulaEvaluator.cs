using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000161 RID: 353
	public interface FormulaEvaluator
	{
		// Token: 0x06000D42 RID: 3394
		void ClearAllCachedResultValues();

		// Token: 0x06000D43 RID: 3395
		void NotifySetFormula(Cell cell);

		// Token: 0x06000D44 RID: 3396
		void NotifyDeleteCell(Cell cell);

		// Token: 0x06000D45 RID: 3397
		CellValue Evaluate(Cell cell);

		// Token: 0x06000D46 RID: 3398
		CellType EvaluateFormulaCell(Cell cell);

		// Token: 0x06000D47 RID: 3399
		Cell EvaluateInCell(Cell cell);
	}
}
