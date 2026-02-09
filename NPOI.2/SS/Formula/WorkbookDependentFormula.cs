using System;

namespace NPOI.SS.Formula
{
	// Token: 0x0200000A RID: 10
	public interface WorkbookDependentFormula
	{
		// Token: 0x06000032 RID: 50
		string ToFormulaString(FormulaRenderingWorkbook book);
	}
}
