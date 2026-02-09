using System;

namespace NPOI.SS.Formula
{
	// Token: 0x020004D8 RID: 1240
	public interface WorkbookDependentFormula
	{
		// Token: 0x06002B1B RID: 11035
		string ToFormulaString(IFormulaRenderingWorkbook book);
	}
}
